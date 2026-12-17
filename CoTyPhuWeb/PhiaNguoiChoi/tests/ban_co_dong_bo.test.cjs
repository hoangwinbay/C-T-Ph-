const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const vm = require('node:vm');
const test = require('node:test');

const source = fs.readFileSync(path.join(__dirname, '../xu_ly_giao_dien/ban_co.js'), 'utf8');
const between = (start, end) => source.slice(source.indexOf(start), source.indexOf(end, source.indexOf(start)));
const noop = () => {};

function boardSync(game) {
  const context = vm.createContext({
    game, thongTinPhong: {}, gheCuaToi: 0, tkHienTai: { maTaiKhoan: 7 },
    laNguoiDieuPhoiBot: false, dangApDungDongBo: false, lastAppliedSeq: 8, pendingOutgoingSync: null,
    capNhatQuyenDieuPhoiBot: noop, kiemTraKhoaNutVaKichHoatBot: noop,
  });
  vm.runInContext(between('  function soHuuLuot(', '\n  try {') + '\n'
    + between('  function apDungTrangThaiTuMayChu(', '  function kiemTraKhoaNutVaKichHoatBot()'), context);
  return context;
}

test('explicit server correction replaces speculative money and jail state at the same revision', () => {
  const player = { index: 0, name: 'Sói', money: 900, inJail: false };
  const notifications = [];
  const game = {
    players: [player], turnEpoch: 1, clearPendingTurnTimers: noop, resetTransientUIState: noop,
    cancelActiveAnimations: noop, snapAllPlayersToTiles: noop, syncAllTileSunkenStates: noop,
    updateStatusDisplay: noop, updateFinanceUI: noop, showToast: (...args) => notifications.push(args),
  };
  const sync = boardSync(game);
  const snapshot = { seq: 8, players: [{ index: 0, money: 650, inJail: true, currentTileIndex: 10 }] };
  sync.apDungTrangThaiTuMayChu(snapshot);
  assert.equal(player.money, 900);
  sync.apDungTrangThaiTuMayChu(snapshot, true);
  assert.equal(player.money, 650);
  assert.equal(player.inJail, true);
  assert.equal(player.currentTileIndex, 10);
  assert.equal(notifications.length, 1);
  sync.apDungTrangThaiTuMayChu({ seq: 7, players: [{ index: 0, money: 900 }] }, true);
  assert.equal(player.money, 650);
  sync.apDungTrangThaiTuMayChu(snapshot, true);
  assert.equal(notifications.length, 1);
});

test('local bankrupt seat can publish a handoff but cannot take an action', () => {
  const player = { index: 0, maTaiKhoan: 7, isBankrupt: true };
  const game = { players: [player], currentPlayerIndex: 0 };
  const sync = boardSync(game);
  assert.equal(game.shouldHandleTurnLocally(player), false);
  assert.equal(sync.denLuotMayKhachKhac(), false);
});

test('spectator clock at zero waits for the current turn owner to settle the result', () => {
  let tick;
  let resolved = 0;
  const context = vm.createContext({
    window: { addEventListener: noop }, document: { getElementById: () => null },
    setInterval: (fn) => { tick = fn; return 1; }, clearInterval: noop,
  });
  const game = Object.create(vm.runInContext(`${source}\nCoTyPhu3D.prototype`, context));
  const player = {};
  let ownsTurn = false;
  Object.assign(game, {
    currentPlayerIndex: 0, players: [player], matchTimeLeftSec: 1,
    shouldHandleTurnLocally: () => ownsTurn, resolveTimeUpVictory: () => { resolved++; },
  });
  game.startMatchTimer();
  tick();
  assert.equal(game.matchTimeLeftSec, 0);
  assert.equal(resolved, 0);
  ownsTurn = true;
  tick();
  assert.equal(resolved, 1);
});
