const {chromium}=require('playwright');
const base='http://localhost:18081';
(async()=>{
 const browser=await chromium.launch({channel:'chrome',args:['--use-fake-device-for-media-stream','--use-fake-ui-for-media-stream']});
 try {
 const pages=[];
 let code;
 for(let i=0;i<4;i++){
 const p=await browser.newPage();
 pages.push(p);
 p.on('pageerror',e=>console.log(i,e.message));
 await p.addInitScript(forceRelay=>{
 window.pcs=[];
 window.RTCPeerConnection=class extends RTCPeerConnection {constructor(config){super(forceRelay ? {...config, iceTransportPolicy:"relay"} : config);pcs.push(this)}};
 },process.env.TEST_TURN==='1');
 await p.goto(base+'/giao_dien/dang_nhap.html',{waitUntil:'domcontentloaded'});
 code=await p.evaluate(async({i,code})=>{
 const k=KetNoiMayChu;
 const name='vt'+Date.now()+i;
 const tk=await k.goiApi('/api/tai-khoan/dang-ky',{method:'POST',body:{tenDangNhap:name,hoTen:name,email:name+'@example.com',matKhau:crypto.randomUUID(),nhanVat:0}});
 k.luuTaiKhoanHienTai(tk);
 return code || (await k.goiApi('/api/phong/tao',{method:'POST',body:{maTaiKhoan:tk.maTaiKhoan,tenHienThi:name,tenPhong:name,soNguoiToiDa:4,mucCuocXu:0,vonKhoiDiem:15000,thoiGianTranPhut:20,choPhepBot:true,nhanVat:0}})).maCode;
 },{i,code});
 await p.goto(base+'/giao_dien/phong_cho.html?phong='+code,{waitUntil:'domcontentloaded'});
 await p.waitForTimeout(800);
 await p.locator('#btn-room-mic-fab').click({timeout:3500});
 if(i)await check('lobby');
 }
 async function check(stage){
   const count=pages.length-1;
   await Promise.all(pages.map(p=>p.waitForFunction(async n=>{
     const audio=[...document.querySelectorAll('audio')].filter(a=>a.srcObject);
     const active=pcs.filter(pc=>pc.connectionState==='connected');
     if(active.length!==n||audio.length!==n||audio.some(a=>a.paused||a.muted))return false;
     const values=await Promise.all(active.map(async pc=>[...(await pc.getStats()).values()].find(s=>s.type==='inbound-rtp')?.totalAudioEnergy));
     if(!values.every(v=>v>0))return false;
     if(window.first?.length!==n)window.first=values;
     return values.every((v,i)=>v>window.first[i]+0.02);
   },count,{timeout:25000})));
   console.log(stage,count*pages.length,'active streams');
 }
 
 for(const p of pages){
   const btn=p.locator('#btn-ready-toggle');
   if(await btn.isVisible() && !(await btn.innerText()).toLowerCase().includes('hủy'))await btn.click({timeout:3000});
 }
 await pages[0].locator('#btn-start-match').click({timeout:5000});
 await Promise.all(pages.map(async p=>{
   await p.waitForURL('**/ban_co.html*',{timeout:12000,waitUntil:'domcontentloaded'});
   await p.locator('#btn-ban-co-mic').click({timeout:12000});
 }));
 await check('board');
 } finally {await browser.close()}
})();
