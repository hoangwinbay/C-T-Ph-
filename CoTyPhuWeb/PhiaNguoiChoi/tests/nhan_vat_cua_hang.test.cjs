const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const vm = require('node:vm');
const test = require('node:test');

const root = path.join(__dirname, '..');
const read = (name) => fs.readFileSync(path.join(root, 'xu_ly_giao_dien', name + '.js'), 'utf8');
const shared = read('ket_noi_may_chu');
const home = read('trang_chu');
const board = read('ban_co');
const noop = () => {};
const between = (source, start, end) => source.slice(source.indexOf(start), source.indexOf(end, source.indexOf(start)));

function storage(items = {}) {
  const data = new Map(Object.entries(items));
  return { getItem: (key) => data.get(key) ?? null, setItem: (key, value) => data.set(key, value), removeItem: (key) => data.delete(key) };
}

function connect({ account, selected, fetch } = {}) {
  const sessionStorage = storage(account ? { cotyphu_phien_tab: JSON.stringify(account) } : {});
  const localStorage = storage({ cotyphu_owned_chars_7: '[4,5,8]', ...(selected === undefined ? {} : { selectedCharacterIndex: String(selected) }) });
  const window = { location: { protocol: 'https:', origin: 'https://game.example' } };
  const context = vm.createContext({ window, document: { addEventListener: noop }, sessionStorage, localStorage, fetch, AbortSignal });
  vm.runInContext(shared, context);
  return { api: window.KetNoiMayChu, window, context, sessionStorage, localStorage };
}

test('four new characters have two distinct PNG frames, not recycled IDs', () => {
  const { api } = connect();
  assert.deepEqual(Array.from(Object.keys(api.NHAN_VAT)), ['0', '1', '2', '3', '6', '7', '8', '9']);
  const names = ['Cáo Quạt', 'Hươu Cao Cổ', 'Lừa Cà Rốt', 'Ếch Rapper'];
  for (const [i, ten] of names.entries()) {
    const nv = api.NHAN_VAT[i + 6];
    assert.equal(nv.ten, ten);
    const frames = Array.from(nv.frames).map((src) => fs.readFileSync(path.join(root, 'giao_dien', src)));
    assert.equal(frames.length, 2);
    assert.ok(frames.every((frame) => frame.readUInt32BE(0) === 0x89504e47));
    assert.notDeepEqual(frames[0], frames[1]);
  }
});

test('retired defaults and old ownership cache cannot unlock paid characters', () => {
  const retired = connect({ account: { maTaiKhoan: 7, nhanVatMacDinh: 5, nhanVatSoHuu: [4, 5, 7, '8'] }, selected: 4 });
  assert.deepEqual(Array.from(retired.api.layDanhSachSoHuu()), [0, 1, 2, 3, 7]);
  assert.equal(retired.api.layNhanVatDaChon(), 0);
  assert.equal(retired.api.layNhanVatDaChon(4), 0);
  assert.equal(retired.api.layNhanVatDaChon(7), 7);
  assert.deepEqual(Array.from(connect({ account: { maTaiKhoan: 7 } }).api.layDanhSachSoHuu()), [0, 1, 2, 3]);
});

test('logout attempts server session invalidation and clears account on failure', async () => {
  const requests = [];
  const { api, window, localStorage } = connect({ account: { maTaiKhoan: 7 }, selected: 6, fetch: async (url, options) => {
    requests.push([url, options.method, options.credentials]);
    throw new Error('offline');
  } });
  await api.dangXuat();
  assert.deepEqual(requests, [['https://game.example/api/tai-khoan/dang-xuat', 'POST', 'same-origin']]);
  assert.equal(api.layTaiKhoanHienTai(), null);
  assert.equal(localStorage.getItem('selectedCharacterIndex'), null);
  assert.equal(window.location.href, 'dang_nhap.html');
});

test('offline board uses the selected character frames and keeps four seats', () => {
  const { api, window, context } = connect({ account: { maTaiKhoan: 7, nhanVatMacDinh: 0, nhanVatSoHuu: [8] }, selected: 8 });
  Object.assign(window, { addEventListener: noop, PLAYER_SPRITES: { 0: ['old-a', 'old-b'] } });
  class Node {
    constructor() { this.position = this.center = this.scale = { set: noop }; this.rotation = {}; }
    add() {}
  }
  Object.assign(context, { THREE: { Texture: class { constructor(image) { this.image = image; } }, CircleGeometry: Node, SpriteMaterial: Node, Sprite: Node, Group: Node, MeshBasicMaterial: Node, Mesh: Node }, Image: class {} });
  const game = Object.create(vm.runInContext(`${board}\nCoTyPhu3D.prototype`, context));
  Object.assign(game, { tileCenters: [{ x: 0, z: 0 }], scene: { add: noop } });
  game.buildPlayerPieces();
  assert.equal(game.players.length, 4);
  assert.equal(game.players[0].nhanVat, 8);
  assert.equal(game.players[0].name, 'Lừa Cà Rốt');
  assert.deepEqual(Array.from(game.players[0].spriteFrames, (frame) => frame.image.src), Array.from(api.NHAN_VAT[8].frames));
});

test('shop uses server prices and does not unlock without an authenticated successful response', async () => {
  const { api, context } = connect();
  let user = null;
  let response = { soDuXu: 1, nhanVatSoHuu: [] };
  const requests = [];
  Object.assign(context, { NHAN_VAT: api.NHAN_VAT, layDanhSachSoHuu: () => user?.nhanVatSoHuu ?? [0, 1, 2, 3], layTaiKhoanHienTai: () => user,
    luuTaiKhoanHienTai: (next) => { user = next; }, hienThongBao: noop, renderShop: noop, capNhatTrangThaiKhoaTheNhanVat: noop,
    goiApi: async (route, options) => {
      requests.push([route, options]);
      return options ? response : [{ id: 6, ten: 'unused', giaXu: 20000 }, { id: 4, giaXu: 1 }];
    } });
  vm.runInContext(between(home, '  const giaNhanVat =', '  function renderShop()') + '\nthis.readPrice = id => giaNhanVat.get(id);', context);
  await context.taiGiaNhanVat();
  assert.equal(context.readPrice(6), 20000);
  assert.equal(context.readPrice(4), undefined);
  await context.muaHoacDungNhanVat(api.NHAN_VAT[6]);
  assert.equal(requests.length, 1);
  user = { maTaiKhoan: 7, soDuXu: 20001, nhanVatSoHuu: [0, 1, 2, 3] };
  await context.muaHoacDungNhanVat(api.NHAN_VAT[6]);
  assert.equal(requests[1][0], '/api/xu/mua-nhan-vat');
  assert.equal(requests[1][1].credentials, 'same-origin');
  assert.equal(requests[1][1].body.maTaiKhoan, 7);
  assert.deepEqual(user.nhanVatSoHuu, [0, 1, 2, 3]);
  assert.equal(user.soDuXu, 20001);
  response = { soDuXu: 1, nhanVatSoHuu: [0, 1, 2, 3, 6] };
  await context.muaHoacDungNhanVat(api.NHAN_VAT[6]);
  assert.equal(user.nhanVatSoHuu.includes(6), true);
  assert.equal(user.soDuXu, 1);
});
