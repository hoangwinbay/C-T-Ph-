const { chromium } = require('playwright');

(async () => {
  const browser = await chromium.launch({ channel: 'chrome', args: [
    '--use-fake-device-for-media-stream', '--use-fake-ui-for-media-stream',
    '--autoplay-policy=no-user-gesture-required'
  ] });
  try {
    const page = await browser.newPage();
    await page.route('http://localhost/**', route => route.fulfill({ contentType: 'text/html', body: '<body></body>' }));
    await page.goto('http://localhost/');
    await page.addScriptTag({ path: 'CoTyPhuWeb/PhiaNguoiChoi/xu_ly_giao_dien/ket_noi_may_chu.js' });
    await page.evaluate(async () => {
      const clients = [];
      const connections = [];
      window.RTCPeerConnection = class extends RTCPeerConnection {
        constructor() { super(); connections.push(this); }
      };
      for (let i = 0; i < 4; i++) {
        const client = KetNoiMayChu.khoiTaoMicPhong({
          nutMic: document.createElement('button'),
          guiTinHieu(msg) {
            const recipients = clients.slice();
            setTimeout(() => recipients.forEach(c => c.xuLyTinHieu(msg)), 0);
          }
        });
        clients.push(client);
        client.khiKetNoi();
        await client.batTatMic();
      }
      window.clients = clients;
      window.energy = () => Promise.all(connections.map(async pc => {
        const stats = await pc.getStats();
        return [...stats.values()].find(s => s.type === 'inbound-rtp')?.totalAudioEnergy || 0;
      }));
    });
    for (let round = 0; round < 2; round++) {
      const received = await page.evaluate(async () => {
        for (let attempt = 0; attempt < 60; attempt++) {
          await new Promise(resolve => setTimeout(resolve, 200));
          const values = await energy();
          if (values.length === 12 && values.every((v,i) => v > (window.previous?.[i] || 0)) &&
            document.querySelectorAll('audio').length === 12 &&
            [...document.querySelectorAll('audio')].every(a => !a.paused && !a.muted)) return true;
        }
        return false;
      });
      require('node:assert/strict').ok(received, '12 active audio streams');
      if (!round) await page.evaluate(async () => {
        await Promise.all(clients.map(c => c.batTatMic()));
        clients[0].datTatLoa(true);
        if ([...document.querySelectorAll('audio')].filter(a => a.muted).length !== 3) throw Error('speaker');
        clients[0].datTatLoa(false);
        window.previous = await energy();
        await Promise.all(clients.map(c => c.batTatMic()));
      });
    }
  } finally { await browser.close(); }
})();
