const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const vm = require('node:vm');
const test = require('node:test');

const source = fs.readFileSync(path.join(__dirname, '../xu_ly_giao_dien/ban_co.js'), 'utf8');

for (const id of [0, 1, 2, 3, 4, 5]) {
  test(`character ${id} plays four jumps without an extra pause before the final line`, () => {
    const hasVoice = id >= 4;
    let now = 0;
    const queue = [];
    const { prototype } = vm.runInNewContext(`${source}\nCoTyPhu3D`, {
      window: { addEventListener() {} }, performance: { now: () => now },
      THREE: { MathUtils: { lerp: (a, b, t) => a + (b - a) * t } },
      requestAnimationFrame: fn => queue.push(() => fn(now += 35)),
      setTimeout: (fn, delay) => queue.push(() => { now += delay; fn(); }),
    });
    const sources = [];
    const effects = [];
    const game = Object.create(prototype);
    const transform = { position: { set() {} }, scale: { set() {} } };
    const player = { nhanVat: id, currentTileIndex: 0, offset: { x: 0, z: 0 }, group: transform, shadow: transform };
    Object.assign(game, {
      _animToken: 0, soundEnabled: true, charVoiceData: { [id]: {} },
      charVoiceBuffers: hasVoice ? { [id]: { hop: { type: 'hop', duration: .31 }, land: { type: 'land', duration: 1.2 } } } : {},
      audioCtx: {
        get currentTime() { return now / 1000; },
        createOscillator() { return {
          frequency: { setValueAtTime() {}, exponentialRampToValueAtTime() {} },
          connect() {}, disconnect() {},
          start() { this.startedAt = now; effects.push(this); },
          stop(end) { this.end = end; },
        }; },
        createGain() { return { gain: { setValueAtTime() {}, exponentialRampToValueAtTime() {} }, connect() {} }; },
        createBufferSource() { return {
        playbackRate: { value: 1 }, connect() {}, start() { this.startedAt = now; sources.push(this); },
        stop() { this.stopped = true; },
      }; } },
      tileCenters: Array.from({ length: 5 }, () => ({ x: 0, z: 0 })), tileMeshes: [],
      isAnyPlayerOnTile: () => false, setTileSunken() {},
    });
    game.hopPlayerSteps(4, { playerOverride: player, visualOnly: true });
    while (queue.length) queue.shift()();
    if (hasVoice) {
      assert.deepEqual(sources.map(s => [s.buffer.type, s.startedAt]), [['hop', 0], ['hop', 245], ['hop', 490], ['land', 735]]);
      assert.ok(sources.every(s => !s.stopped));
      assert.ok(sources[0].buffer.duration / sources[0].playbackRate.value <= .2100001);
      assert.equal(sources[3].playbackRate.value, 1);
      assert.equal(effects.length, 0);
    } else {
      assert.equal(sources.length, 0);
      assert.deepEqual(effects.map(s => [s.type, s.startedAt]), [['triangle', 0], ['triangle', 245], ['triangle', 490], ['triangle', 735]]);
      assert.ok(effects.every(s => s.end - s.startedAt / 1000 <= .21));
    }
  });
}
