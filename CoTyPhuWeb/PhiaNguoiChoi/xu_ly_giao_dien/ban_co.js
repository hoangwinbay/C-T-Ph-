// D:\Cờ tỉ phú\web3d\game.js
// Cờ Tỷ Phú Việt Nam 3D - Bản Cải Tiến: Xoay Chữ 2 Cạnh 90°, Đồng Bộ Cỡ Font & Khắc Phục Lỗi Font Tiếng Việt

const TILE_DISPLAY = {
  0:  { isCorner: true, name: "XUẤT PHÁT", icon: "🚩" },
  1:  { l1: "VĂN MIẾU", l2: "QUỐ TỬ GIÁM" },
  2:  { l1: "CƠ", l2: "HỘI" },
  3:  { l1: "HOÀNG THÀNH", l2: "THĂNG LONG" },
  4:  { l1: "CHÙA", l2: "MỘT CỘT" },
  5:  { l1: "VỊNH", l2: "HẠ LONG" },
  6:  { l1: "ĐỀN", l2: "TRẦN" },
  7:  { l1: "TAM", l2: "ĐẢO" },
  8:  { l1: "PHỐ CỔ", l2: "HÀ NỘI" },
  9:  { l1: "ĐÓNG", l2: "THUẾ" },
  10: { isCorner: true, name: "NHÀ TÙ\nCÔN ĐẢO", icon: "⛓️" },
  11: { l1: "TRÀNG", l2: "AN" },
  12: { l1: "KHÍ", l2: "VẬN" },
  13: { l1: "PHONG NHA", l2: "KẺ BÀNG" },
  14: { l1: "SA", l2: "PA" },
  15: { l1: "THÁC", l2: "PONGOUR" },
  16: { l1: "MÙ CANG", l2: "CHẢI" },
  17: { l1: "DỊCH", l2: "CHUYỂN" },
  18: { l1: "PHÚ", l2: "QUỐC" },
  19: { l1: "HANG SƠN", l2: "ĐOÒNG" },
  20: { isCorner: true, name: "VÀO TÙ", icon: "🚨" },
  21: { l1: "RỪNG TRÀM", l2: "TRÀ SƯ" },
  22: { l1: "CƠ", l2: "HỘI" },
  23: { l1: "CHỢ BẾN", l2: "THÀNH" },
  24: { l1: "ĐỊA ĐẠO", l2: "CỦ CHI" },
  25: { l1: "MŨI", l2: "CÀ MAU" },
  26: { l1: "BẾN NHÀ", l2: "RỒNG" },
  27: { l1: "LỄ HỘI", l2: "DI SẢN" },
  28: { l1: "DINH", l2: "ĐỘC LẬP" },
  29: { l1: "NHÀ THỜ", l2: "ĐỨC BÀ" },
  30: { isCorner: true, name: "SÂN BAY", icon: "✈️" },
  31: { l1: "CỐ ĐÔ", l2: "HUẾ" },
  32: { l1: "KHÍ", l2: "VẬN" },
  33: { l1: "CHÙA", l2: "THIÊN MỤ" },
  34: { l1: "CẦU TRƯỜNG", l2: "TIỀN" },
  35: { l1: "BÀ NÀ", l2: "HILLS" },
  36: { l1: "THÁNH ĐỊA", l2: "MỸ SƠN" },
  37: { l1: "VẬN", l2: "RỦI" },
  38: { l1: "CẦU RỒNG", l2: "ĐÀ NẴNG" },
  39: { l1: "THÁP", l2: "CHÀM" }
};

class CoTyPhu3D {
  constructor() {
    this.container = document.getElementById('canvas-container');
    this.data = window.BOARD_DATA || {};
    this.tiles = this.data.tiles || [];
    this.colorGroups = this.data.color_groups || {};

    this.boardSpan = 29.2;
    this.cornerRatio = 2.05;
    this.tileMeshes = [];
    this.tileCenters = [];

    this.players = [];
    this.currentPlayerIndex = 0;
    this.isMoving = false;
    this.isRolling = false;
    this.isGameOver = false;
    this.lastRollDoubles = false;
    this.soundEnabled = localStorage.getItem('soundSfxEnabled') !== 'false';
    this.activePopAnimations = 0;
    this._hasActiveSpring = false;
    this._lastRenderTime = 0;

    // Quản lý quyền sở hữu, lễ hội, khiên & cúp điện trên 40 ô cờ
    this.tileOwnership = new Array(40).fill(null);
    this.tileFestivalMult = new Array(40).fill(1);
    this.tileShield = new Array(40).fill(false);
    this.tileBlackoutTurns = new Array(40).fill(0);
    this.totalTurnsPlayed = 0;
    this.matchTimeLeftSec = 20 * 60;
    this.matchTimerInterval = null;
    this.turnDurationSec = 15;
    this.turnTimeLeftSec = 15;
    this.turnTimerInterval = null;
    this.turnEpoch = 0;
    this._nextTurnTimer = null;
    this._turnTaskTimer = null;
    this._botActionTimer = null;
    this._animToken = 0;
    this._hopTimer = null;
    this.movingPlayer = null;
    this.chatBubbles = new Map();
    this._bubbleProjVec = new THREE.Vector3();

    this.initAudio();
    this.initThree();
    this.calculateTilePositions();
    this.buildCenterTable();
    this.buildChunkyTiles();
    this.buildPlayerPieces();
    this.buildPlayerMoneyStacks();
    this.build3DDice();
    this.setupUI();
    this.setupEvents();
    this.initInitialFestivals();
    this.startMatchTimer();
    this.resetTurnTimer();

    // Chờ Font Be Vietnam Pro tải hoàn tất để render lại sắc nét tuyệt đối (Khắc phục 100% lỗi font)
    if (document.fonts) {
      document.fonts.ready.then(() => {
        this.refreshAllTileTextures();
      });
    }

    this.animate = this.animate.bind(this);
    requestAnimationFrame(this.animate);

    this.selectTile(0);
  }

  // ==========================================
  // 1. ÂM THANH WEB AUDIO SYNTHESIZER
  // ==========================================
  initAudio() {
    this.charVoiceBuffers = {};
    try {
      const AudioContext = window.AudioContext || window.webkitAudioContext;
      this.audioCtx = new AudioContext();
    } catch (e) {
      console.warn("AudioContext not supported", e);
    }
    if (this.audioCtx) this.loadCharacterVoices();
  }

  async loadCharacterVoices() {
    try {
      const apiGoc = (window.KetNoiMayChu && window.KetNoiMayChu.API_GOC) || 'http://localhost:8080';
      const res = await fetch(`${apiGoc}/api/am-thanh-nhan-vat`);
      if (!res.ok) return;
      const data = await res.json();
      if (!data || typeof data !== 'object') return;
      for (const [key, item] of Object.entries(data)) {
        if (!item) continue;
        this.charVoiceBuffers[key] = {};
        for (const [type, field] of [['hop', 'amThanhNhay'], ['land', 'amThanhDapDat']]) {
          const uri = item[field];
          if (!uri) continue;
          fetch(uri)
            .then((r) => r.arrayBuffer())
            .then((ab) => this.audioCtx.decodeAudioData(ab))
            .then((buf) => { this.charVoiceBuffers[key][type] = buf; })
            .catch(() => {});
        }
      }
    } catch (_) {}
  }

  playCharacterVoice(nhanVat, type, maxSeconds = Infinity) {
    if (!this.soundEnabled || !this.audioCtx) return false;
    const buffer = this.charVoiceBuffers[nhanVat]?.[type];
    if (!buffer) return false;
    this.ensureAudioUnlocked();
    const source = this.audioCtx.createBufferSource();
    source.buffer = buffer;
    source.playbackRate.value = Math.max(1, buffer.duration / maxSeconds);
    source.connect(this.audioCtx.destination);
    source.onended = () => source.disconnect();
    source.start();
    return true;
  }

  ensureAudioUnlocked() {
    if (this.audioCtx && this.audioCtx.state === 'suspended') {
      this.audioCtx.resume();
    }
  }

  playHopSound(player, maxSeconds) {
    if (!this.soundEnabled || !this.audioCtx) return;
    if (this.playCharacterVoice(player?.nhanVat, 'hop', maxSeconds)) return;
    this.ensureAudioUnlocked();
    const osc = this.audioCtx.createOscillator();
    const gain = this.audioCtx.createGain();
    const now = this.audioCtx.currentTime;

    if (player) {
      osc.type = 'triangle';
      osc.frequency.setValueAtTime(240, now);
      osc.frequency.exponentialRampToValueAtTime(620, now + 0.035);
      osc.frequency.exponentialRampToValueAtTime(300, now + 0.11);
      gain.gain.setValueAtTime(0.001, now);
      gain.gain.exponentialRampToValueAtTime(0.24, now + 0.012);
    } else {
      osc.type = 'sine';
      osc.frequency.setValueAtTime(320, now);
      osc.frequency.exponentialRampToValueAtTime(580, now + 0.08);
      gain.gain.setValueAtTime(0.25, now);
    }

    const end = now + (player ? 0.13 : 0.11);
    gain.gain.exponentialRampToValueAtTime(0.001, end - 0.01);
    osc.connect(gain);
    gain.connect(this.audioCtx.destination);
    osc.onended = () => { osc.disconnect(); gain.disconnect(); };
    osc.start(now);
    osc.stop(end);
  }

  playDiceClatter() {
    if (!this.soundEnabled || !this.audioCtx) return;
    this.ensureAudioUnlocked();
    const now = this.audioCtx.currentTime;
    for (let i = 0; i < 3; i++) {
      const t = now + i * 0.09;
      const osc = this.audioCtx.createOscillator();
      const gain = this.audioCtx.createGain();
      osc.type = 'triangle';
      osc.frequency.setValueAtTime(180 + Math.random() * 80, t);
      gain.gain.setValueAtTime(0.25, t);
      gain.gain.exponentialRampToValueAtTime(0.001, t + 0.06);
      osc.connect(gain);
      gain.connect(this.audioCtx.destination);
      osc.start(t);
      osc.stop(t + 0.07);
    }
  }

  playCheerSound() {
    if (!this.soundEnabled || !this.audioCtx) return;
    this.ensureAudioUnlocked();
    const notes = [523.25, 659.25, 783.99, 1046.5];
    const now = this.audioCtx.currentTime;
    notes.forEach((freq, idx) => {
      const osc = this.audioCtx.createOscillator();
      const gain = this.audioCtx.createGain();
      const t = now + idx * 0.08;
      osc.type = 'sine';
      osc.frequency.setValueAtTime(freq, t);
      gain.gain.setValueAtTime(0.2, t);
      gain.gain.exponentialRampToValueAtTime(0.001, t + 0.3);
      osc.connect(gain);
      gain.connect(this.audioCtx.destination);
      osc.start(t);
      osc.stop(t + 0.32);
    });
  }

  playBuySound() {
    if (!this.soundEnabled || !this.audioCtx) return;
    this.ensureAudioUnlocked();
    const now = this.audioCtx.currentTime;
    [987.77, 1318.51].forEach((freq, idx) => {
      const osc = this.audioCtx.createOscillator();
      const gain = this.audioCtx.createGain();
      const t = now + idx * 0.09;
      osc.type = 'triangle';
      osc.frequency.setValueAtTime(freq, t);
      gain.gain.setValueAtTime(0.22, t);
      gain.gain.exponentialRampToValueAtTime(0.001, t + 0.28);
      osc.connect(gain);
      gain.connect(this.audioCtx.destination);
      osc.start(t);
      osc.stop(t + 0.3);
    });
  }

  playUpgradeSound() {
    if (!this.soundEnabled || !this.audioCtx) return;
    this.ensureAudioUnlocked();
    const now = this.audioCtx.currentTime;
    [523.25, 659.25, 783.99, 1046.5].forEach((freq, idx) => {
      const osc = this.audioCtx.createOscillator();
      const gain = this.audioCtx.createGain();
      const t = now + idx * 0.07;
      osc.type = 'sine';
      osc.frequency.setValueAtTime(freq, t);
      gain.gain.setValueAtTime(0.24, t);
      gain.gain.exponentialRampToValueAtTime(0.001, t + 0.25);
      osc.connect(gain);
      gain.connect(this.audioCtx.destination);
      osc.start(t);
      osc.stop(t + 0.26);
    });
  }

  playRentSound() {
    if (!this.soundEnabled || !this.audioCtx) return;
    this.ensureAudioUnlocked();
    const now = this.audioCtx.currentTime;
    const coins = [
      { freq: 1760, t: 0, d: 0.08 },
      { freq: 2349, t: 0.06, d: 0.1 },
      { freq: 1975, t: 0.14, d: 0.12 },
      { freq: 1318, t: 0.22, d: 0.18 }
    ];
    coins.forEach(c => {
      const osc = this.audioCtx.createOscillator();
      const gain = this.audioCtx.createGain();
      const start = now + c.t;
      osc.type = 'triangle';
      osc.frequency.setValueAtTime(c.freq, start);
      osc.frequency.exponentialRampToValueAtTime(c.freq * 0.9, start + c.d);
      gain.gain.setValueAtTime(0.24, start);
      gain.gain.exponentialRampToValueAtTime(0.001, start + c.d);
      osc.connect(gain);
      gain.connect(this.audioCtx.destination);
      osc.start(start);
      osc.stop(start + c.d + 0.01);
    });
  }

  // ==========================================
  // 2. ORTHOGRAPHIC CAMERA & BÀN CỜ HÌNH THOI (45°)
  // ==========================================
  initThree() {
    this.scene = new THREE.Scene();

    // Để nền trong suốt để hiển thị hình nền sân cỏ (background.jpg) ấm áp, sinh động
    this.frustumSize = 17.2;
    this.camera = new THREE.OrthographicCamera(-1, 1, 1, -1, 0.1, 1000);
    this.updateCameraFrustum();

    // CỐ ĐỊNH GÓC NHÌN 2.5D ISOMETRIC - KHÔNG XOAY, KHÔNG ZOOM, KHÔNG KÉO
    // Góc nhìn tối ưu chuẩn mực, hiển thị toàn bộ 40 ô rõ ràng sắc nét
    this.camera.position.set(0, 40, 38);
    this.camera.lookAt(0, 0, 0);

    this.renderer = new THREE.WebGLRenderer({ antialias: false, alpha: true, powerPreference: "high-performance" });
    this.renderer.setSize(window.innerWidth, window.innerHeight);
    this.renderer.setPixelRatio(1);
    this.renderer.shadowMap.enabled = false;
    this.renderer.outputEncoding = THREE.sRGBEncoding;
    this.renderer.setClearColor(0x000000, 0);
    this.container.appendChild(this.renderer.domElement);

    // Không dùng OrbitControls -> Không bắt sự kiện chuột kéo xoay hay zoom cuộn
    // Cực kỳ nhẹ mượt như game 2D, giữ trọn hiệu ứng 3D khối
    this.boardGroup = new THREE.Group();
    this.boardGroup.rotation.y = Math.PI / 4;
    this.scene.add(this.boardGroup);

    // Ánh sáng dịu — không lóa, không bị overexposed trên nền sân cỏ sáng
    this.ambientLight = new THREE.AmbientLight(0xf5e8d0, 0.62);
    this.scene.add(this.ambientLight);

    this.sunLight = new THREE.DirectionalLight(0xffe4b8, 0.68);
    this.sunLight.position.set(-24, 42, 24);
    this.sunLight.castShadow = false;
    this.scene.add(this.sunLight);

    this.fillLight = new THREE.DirectionalLight(0xafdb93, 0.15);
    this.fillLight.position.set(24, 25, -20);
    this.scene.add(this.fillLight);

    this.raycaster = new THREE.Raycaster();
    this.pointerNDC = new THREE.Vector2();
    this.airportSelectState = null;

    // Mặt phẳng bóng tĩnh gọn dưới bàn cờ thay cho ShadowMaterial toàn màn hình
    const floorGeo = new THREE.PlaneGeometry(this.boardSpan + 3.2, this.boardSpan + 3.2);
    const floorMat = new THREE.MeshBasicMaterial({
      color: 0x000000,
      transparent: true,
      opacity: 0.25,
      depthWrite: false
    });
    const floor = new THREE.Mesh(floorGeo, floorMat);
    floor.rotation.x = -Math.PI / 2;
    floor.rotation.z = Math.PI / 4;
    floor.position.y = -0.91;
    this.scene.add(floor);
  }

  // ==========================================
  // 3. TÍNH TOÁN VỊ TRÍ 40 Ô CỜ
  // ==========================================
  calculateTilePositions() {
    this.tileCenters = new Array(40);
    this.tileDimensions = new Array(40);

    const totalUnits = 2 * this.cornerRatio + 9;
    const unitSize = this.boardSpan / totalUnits;
    const cornerSize = this.cornerRatio * unitSize;
    const halfBoard = this.boardSpan / 2;

    this.tiles.forEach(tile => {
      const r = tile.row;
      const c = tile.col;

      let x = 0, w = 0;
      if (c === 1) { x = 0; w = cornerSize; }
      else if (c === 11) { x = cornerSize + 9 * unitSize; w = cornerSize; }
      else { x = cornerSize + (c - 2) * unitSize; w = unitSize; }

      let z = 0, h = 0;
      if (r === 1) { z = 0; h = cornerSize; }
      else if (r === 11) { z = cornerSize + 9 * unitSize; h = cornerSize; }
      else { z = cornerSize + (r - 2) * unitSize; h = unitSize; }

      const localX = (x + w / 2) - halfBoard;
      const localZ = (z + h / 2) - halfBoard;
      const localY = 0.55;

      this.tileDimensions[tile.index] = { w, h, isCorner: tile.edge === 'corner', edge: tile.edge };

      const angle = Math.PI / 4;
      const worldX = localX * Math.cos(angle) + localZ * Math.sin(angle);
      const worldZ = -localX * Math.sin(angle) + localZ * Math.cos(angle);

      this.tileCenters[tile.index] = new THREE.Vector3(worldX, localY, worldZ);
      this.tileCenters[tile.index].local = new THREE.Vector3(localX, localY, localZ);
    });
  }

  // ==========================================
  // 4. MẶT BÀN TRUNG TÂM
  // ==========================================
  buildCenterTable() {
    const baseGeo = new THREE.BoxGeometry(this.boardSpan + 0.8, 0.9, this.boardSpan + 0.8);
    const baseMat = new THREE.MeshLambertMaterial({ color: 0x2e1a0e });
    const baseMesh = new THREE.Mesh(baseGeo, baseMat);
    baseMesh.position.y = -0.45;
    this.boardGroup.add(baseMesh);

    const rimGeo = new THREE.BoxGeometry(this.boardSpan + 1.1, 0.25, this.boardSpan + 1.1);
    const rimMat = new THREE.MeshLambertMaterial({ color: 0xd4af37 });
    const rimMesh = new THREE.Mesh(rimGeo, rimMat);
    rimMesh.position.y = -0.3;
    this.boardGroup.add(rimMesh);

    const innerSize = this.boardSpan - (2 * this.cornerRatio * (this.boardSpan / (2 * this.cornerRatio + 9))) + 0.2;
    const centerCanvas = document.createElement('canvas');
    centerCanvas.width = 512;
    centerCanvas.height = 512;
    const cctx = centerCanvas.getContext('2d');
    cctx.scale(0.5, 0.5);

    const grad = cctx.createRadialGradient(512, 512, 100, 512, 512, 500);
    grad.addColorStop(0, '#2b465c');
    grad.addColorStop(1, '#1a2b3a');
    cctx.fillStyle = grad;
    cctx.fillRect(0, 0, 1024, 1024);

    cctx.save();
    cctx.beginPath();
    cctx.arc(512, 512, 380, 0, Math.PI * 2);
    cctx.strokeStyle = 'rgba(255, 255, 255, 0.12)';
    cctx.lineWidth = 6;
    cctx.stroke();

    cctx.beginPath();
    cctx.arc(512, 512, 320, 0, Math.PI * 2);
    cctx.strokeStyle = 'rgba(255, 255, 255, 0.08)';
    cctx.lineWidth = 3;
    cctx.setLineDash([16, 16]);
    cctx.stroke();
    cctx.restore();

    cctx.fillStyle = 'rgba(255, 255, 255, 0.2)';
    cctx.font = '900 68px "Be Vietnam Pro", "Segoe UI", Arial, sans-serif';
    cctx.textAlign = 'center';
    cctx.textBaseline = 'middle';
    cctx.fillText('CỜ TỶ PHÚ', 512, 512);

    const centerTex = new THREE.CanvasTexture(centerCanvas);
    centerTex.encoding = THREE.sRGBEncoding;
    const centerGeo = new THREE.BoxGeometry(innerSize, 0.2, innerSize);
    const centerMat = new THREE.MeshLambertMaterial({ map: centerTex });
    const centerMesh = new THREE.Mesh(centerGeo, centerMat);
    centerMesh.position.y = 0.05;
    this.boardGroup.add(centerMesh);

    this.boardDimTargets = [
      { mat: baseMat, orig: 0x2e1a0e },
      { mat: rimMat, orig: 0xd4af37 },
      { mat: centerMat, orig: 0xffffff }
    ];
  }

  // ==========================================
  // 5. TỪNG Ô LÀ MỘT KHỐI 3D VỚI CHỮ KHỔNG LỒ & ĐỒNG BỘ
  // ==========================================
  buildChunkyTiles() {
    this.tileMeshes = new Array(40);

    const groupColors = {
      group1: { bg: '#96c94c', text: '#1c1712' },
      group2: { bg: '#6cbbe3', text: '#1c1712' },
      group3: { bg: '#e58378', text: '#1c1712' },
      group4: { bg: '#eab657', text: '#1c1712' },
      group5: { bg: '#e082ae', text: '#1c1712' },
      group6: { bg: '#b28cd9', text: '#1c1712' },
      group7: { bg: '#67c2af', text: '#1c1712' },
      group8: { bg: '#7d9ce0', text: '#1c1712' },
      specialPurple: { bg: '#b07dd6', text: '#1c1712' },
      chance: { bg: '#efe8dc', text: '#1c1712' },
      fate:   { bg: '#e8e3f2', text: '#1c1712' },
      tax:    { bg: '#e5dcd3', text: '#1c1712' },
      misfortune: { bg: '#f0dbe0', text: '#1c1712' },
      teleport:   { bg: '#d8ecf5', text: '#1c1712' },
      festival:   { bg: '#fde68a', text: '#78350f' },
      empty:  { bg: '#dfebd7', text: '#1c1712' },
      corner: { bg: '#f5efe2', text: '#1a1511' }
    };

    this.groupColors = groupColors;

    const sharedBodyMat = new THREE.MeshLambertMaterial({ color: 0xfbf8f5 });
    this.sharedBodyMat = sharedBodyMat;

    this.tiles.forEach(tile => {
      const idx = tile.index;
      const dim = this.tileDimensions[idx];
      const pos = this.tileCenters[idx].local;

      const gap = 0.08;
      const meshW = dim.w - gap;
      const meshH = dim.h - gap;
      // Nâng tất cả các ô nổi lên bằng với 4 ô góc (chiều cao 0.75)
      const tileHeight = 0.75;

      const topTex = this.createTileTopTexture(tile, TILE_DISPLAY[idx], groupColors);

      const topMat = new THREE.MeshLambertMaterial({ map: topTex });

      const materials = [
        sharedBodyMat, sharedBodyMat,
        topMat, sharedBodyMat,
        sharedBodyMat, sharedBodyMat
      ];

      const geo = new THREE.BoxGeometry(meshW, tileHeight, meshH);
      const mesh = new THREE.Mesh(geo, materials);
      const defaultY = tileHeight / 2; // 0.375
      mesh.position.set(pos.x, defaultY, pos.z);
      mesh.castShadow = true;
      mesh.receiveShadow = true;
      mesh.userData = {
        tileIndex: idx,
        isCorner: dim.isCorner,
        isLand: tile.type === 'property' || tile.group === 'specialPurple',
        defaultY: defaultY,
        targetY: defaultY,
        vy: 0
      };

      this.boardGroup.add(mesh);
      this.tileMeshes[idx] = mesh;
    });

    this.landTileMeshes = this.tileMeshes.filter(m => m && m.userData.isLand);
  }

  // TẠO TEXTURE: NỀN ĐẤT MÀU TRƠN + DẢI TRẮNG PHÍA TRONG CHỈ HIỆN GIÁ KHI CÓ NHÀ
  createTileTopTexture(tile, displayInfo, colorPalette) {
    const isCorner = (tile.edge === 'corner');
    let theme = colorPalette[tile.group] || colorPalette[tile.type] || { bg: '#e6e2da', text: '#2a231c' };
    if (isCorner) theme = colorPalette.corner;

    const canvas = document.createElement('canvas');
    if (isCorner) {
      canvas.width = 320;
      canvas.height = 320;
    } else if (tile.edge === 'left' || tile.edge === 'right') {
      canvas.width = 480;
      canvas.height = 240;
    } else {
      canvas.width = 240;
      canvas.height = 480;
    }
    const ctx = canvas.getContext('2d');

    if (isCorner) {
      ctx.fillStyle = theme.bg;
      ctx.fillRect(0, 0, 320, 320);

      ctx.strokeStyle = 'rgba(0, 0, 0, 0.24)';
      ctx.lineWidth = 6;
      ctx.strokeRect(3, 3, 314, 314);

      ctx.strokeStyle = '#d8b85a';
      ctx.lineWidth = 6;
      ctx.strokeRect(10, 10, 300, 300);

      ctx.font = '88px sans-serif';
      ctx.textAlign = 'center';
      ctx.textBaseline = 'middle';
      ctx.fillText(displayInfo.icon || '🚩', 160, 118);

      ctx.fillStyle = theme.text;
      const lines = displayInfo.name.split('\n');
      if (lines.length === 1) {
        ctx.font = '900 38px "Be Vietnam Pro", "Segoe UI", Arial, sans-serif';
        ctx.fillText(lines[0], 160, 238);
      } else {
        ctx.font = '900 32px "Be Vietnam Pro", "Segoe UI", Arial, sans-serif';
        ctx.fillText(lines[0], 160, 216);
        ctx.fillText(lines[1], 160, 258);
      }
    } else {
      ctx.save();
      // Xoay về hệ tọa độ đứng 240x480 dễ đọc từ góc camera cho 2 cạnh trái/phải
      if (tile.edge === 'left' || tile.edge === 'right') {
        ctx.translate(480, 0);
        ctx.rotate(Math.PI / 2);
      }

      const fitText = (text, x, y, maxW, basePx, minPx) => {
        if (!text) return;
        ctx.font = `900 ${basePx}px "Be Vietnam Pro", "Segoe UI", Arial, sans-serif`;
        const measured = ctx.measureText(text).width;
        if (measured > maxW) {
          const fitSize = Math.max(minPx, Math.floor(basePx * (maxW / measured)));
          ctx.font = `900 ${fitSize}px "Be Vietnam Pro", "Segoe UI", Arial, sans-serif`;
        }
        ctx.fillText(text, x, y);
      };

      const isLandTile = (tile.type === 'property' || tile.group === 'specialPurple');
      const l1 = displayInfo.l1 || '';
      const l2 = displayInfo.l2 || '';

      if (isLandTile) {
        // Giữ dải trắng luôn quay vào lòng bàn cờ, nền đất màu dịu hướng ra ngoài
        const whiteAtBottom = (tile.edge === 'top' || tile.edge === 'right');
        const plotY = whiteAtBottom ? 0 : 158;
        const plotH = 322;
        const stripY = whiteAtBottom ? 322 : 0;
        const stripH = 158;

        ctx.fillStyle = theme.bg;
        ctx.fillRect(0, plotY, 240, plotH);

        ctx.fillStyle = '#f4efe6';
        ctx.fillRect(0, stripY, 240, stripH);

        // Viền ngăn giữa phần đất và dải trắng + viền ô nhẹ
        ctx.fillStyle = 'rgba(0, 0, 0, 0.24)';
        ctx.fillRect(0, whiteAtBottom ? 320 : 156, 240, 4);
        ctx.strokeStyle = 'rgba(0, 0, 0, 0.24)';
        ctx.lineWidth = 6;
        ctx.strokeRect(3, 3, 234, 474);

        // Tên địa danh màu tối gọn sát mép trong vùng đất màu
        ctx.fillStyle = theme.text;
        ctx.textAlign = 'center';
        ctx.textBaseline = 'middle';
        const nameY1 = whiteAtBottom ? 248 : 192;
        const nameY2 = whiteAtBottom ? 288 : 232;
        fitText(l1, 120, nameY1, 212, 34, 21);
        fitText(l2, 120, nameY2, 212, 34, 21);

        // Badge Lễ hội Di sản (×2 / ×3) & Khiên bảo vệ
        const festMult = (this.tileFestivalMult && this.tileFestivalMult[tile.index]) || 1;
        const hasShield = !!(this.tileShield && this.tileShield[tile.index]);
        const blackoutLeft = (this.tileBlackoutTurns && this.tileBlackoutTurns[tile.index]) || 0;
        if (festMult > 1) {
          const pillY = whiteAtBottom ? 22 : 418;
          ctx.fillStyle = 'rgba(180, 83, 9, 0.92)';
          ctx.fillRect(48, pillY, 144, 38);
          ctx.fillStyle = '#fef3c7';
          fitText(`🎆 ×${festMult}`, 120, pillY + 20, 132, 24, 16);
        }
        if (hasShield) {
          ctx.font = '32px sans-serif';
          ctx.fillText('🛡️', 202, whiteAtBottom ? 42 : 438);
        }

        // Chỉ hiện giá thuê trên dải trắng khi đã có nhà được xây (level >= 1) hoặc đang cúp điện
        const ownership = this.tileOwnership && this.tileOwnership[tile.index];
        if (blackoutLeft > 0) {
          ctx.fillStyle = 'rgba(30, 27, 24, 0.92)';
          ctx.fillRect(0, stripY, 240, stripH);
          ctx.fillStyle = '#fde047';
          fitText('⚡ CÚP ĐIỆN', 120, stripY + stripH / 2 + 2, 212, 30, 18);
        } else if (ownership && ownership.level >= 1) {
          const { rent } = this.calculateRent(tile.index, ownership.owner);
          ctx.fillStyle = '#1e1b18';
          fitText(this.formatMoney(rent), 120, stripY + stripH / 2 + 2, 212, 44, 22);
        }
      } else {
        // Ô chức năng: nền màu dịu toàn ô + icon + chữ
        ctx.fillStyle = theme.bg;
        ctx.fillRect(0, 0, 240, 480);

        ctx.strokeStyle = 'rgba(0, 0, 0, 0.24)';
        ctx.lineWidth = 6;
        ctx.strokeRect(3, 3, 234, 474);

        ctx.textAlign = 'center';
        ctx.textBaseline = 'middle';
        if (tile.icon) {
          ctx.font = '82px sans-serif';
          ctx.fillText(tile.icon, 120, 165);
        }

        ctx.fillStyle = theme.text;
        fitText(l1, 120, 316, 212, 40, 24);
        fitText(l2, 120, 368, 212, 40, 24);
      }

      ctx.restore();
    }

    const tex = new THREE.CanvasTexture(canvas);
    tex.generateMipmaps = true;
    tex.minFilter = THREE.LinearMipmapLinearFilter;
    tex.magFilter = THREE.LinearFilter;
    tex.encoding = THREE.sRGBEncoding;
    return tex;
  }

  refreshTileTexture(idx) {
    const tile = this.tiles[idx];
    const mesh = this.tileMeshes[idx];
    if (!tile || !mesh) return;
    const topMat = mesh.material[2];
    const oldTex = topMat.map;
    const newTex = this.createTileTopTexture(tile, TILE_DISPLAY[idx], this.groupColors);
    topMat.map = newTex;
    if (topMat.emissiveMap === oldTex) {
      topMat.emissiveMap = newTex;
    }
    topMat.needsUpdate = true;
    this._lastRenderTime = 0;
    if (oldTex) oldTex.dispose();
  }

  refreshGroupTileTextures(tileIndex) {
    const tile = this.tiles[tileIndex];
    this.refreshTileTexture(tileIndex);
    if (!tile || tile.type !== 'property' || !tile.group) return;
    this.tiles.forEach(t => {
      if (t.index !== tileIndex && t.group === tile.group && t.type === 'property') {
        const o = this.tileOwnership[t.index];
        if (o && o.level >= 1) this.refreshTileTexture(t.index);
      }
    });
  }

  // Tự động làm mới toàn bộ texture khi font web Be Vietnam Pro đã nạp xong
  refreshAllTileTextures() {
    this.tiles.forEach(tile => this.refreshTileTexture(tile.index));
  }

  // ==========================================
  // 6. QUÂN CỜ SPRITE 2D (4 Nhân vật dễ thương)
  // ==========================================
  characterSpriteUris(id) {
    return window.KetNoiMayChu?.NHAN_VAT[id]?.frames || window.PLAYER_SPRITES?.[id];
  }

  buildPlayerPieces() {
    this.players = [];
    this.spriteInterval = 450; // ms đổi frame luân phiên

    const loadFrame = (src) => {
      const img = new Image();
      const tex = new THREE.Texture(img);
      img.onload = () => {
        tex.needsUpdate = true;
      };
      img.src = src;
      tex.minFilter = THREE.LinearFilter;
      tex.magFilter = THREE.LinearFilter;
      tex.format = THREE.RGBAFormat;
      tex.encoding = THREE.sRGBEncoding;
      return tex;
    };

    const characterConfigs = [
      {
        name: "Sói Xám",
        icon: "🐺",
        color: "#3498db",
        offset: { x: -0.50, z: -0.28 },
        scale: { w: 2.80, h: 3.70 },
        bobOffset: 0
      },
      {
        name: "Mèo Lái Tàu",
        icon: "🐱",
        color: "#e67e22",
        offset: { x: 0.50, z: -0.28 },
        scale: { w: 2.65, h: 3.70 },
        bobOffset: Math.PI * 0.5
      },
      {
        name: "Cún Váy Xanh",
        icon: "🐶",
        color: "#2ecc71",
        offset: { x: -0.50, z: 0.32 },
        scale: { w: 2.65, h: 3.70 },
        bobOffset: Math.PI * 1.0
      },
      {
        name: "Chó Becgie",
        icon: "🐕",
        color: "#9b59b6",
        offset: { x: 0.50, z: 0.32 },
        scale: { w: 2.65, h: 3.70 },
        bobOffset: Math.PI * 1.5
      }
    ];

    const p0 = this.tileCenters[0];
    const initialSurfaceY = 0.75;
    const shadowGeo = new THREE.CircleGeometry(0.70, 32);

    const ketNoi = window.KetNoiMayChu;
    const saved = localStorage.getItem('selectedCharacterIndex');
    const selected = saved === null ? ketNoi?.layNhanVatDaChon() : ketNoi?.layNhanVatDaChon(Number(saved));

    characterConfigs.forEach((cfg, idx) => {
      const id = idx === 0 ? (selected ?? 0) : idx;
      const meta = ketNoi?.NHAN_VAT[id];
      const spriteFrames = (this.characterSpriteUris(id) || []).map(loadFrame);

      const spriteMat = new THREE.SpriteMaterial({
        map: spriteFrames[0] || null,
        transparent: true,
        depthTest: true,
        depthWrite: false
      });

      const sprite = new THREE.Sprite(spriteMat);
      sprite.center.set(0.5, 0.05);
      sprite.scale.set(cfg.scale.w, cfg.scale.h, 1);
      sprite.renderOrder = (cfg.offset.z > 0) ? 960 : 940;

      const group = new THREE.Group();
      group.add(sprite);

      const shadowMat = new THREE.MeshBasicMaterial({
        color: 0x000000,
        transparent: true,
        opacity: 0.35,
        depthWrite: false
      });
      const shadow = new THREE.Mesh(shadowGeo, shadowMat);
      shadow.rotation.x = -Math.PI / 2;
      shadow.renderOrder = 900;

      // Tất cả ban đầu đều đứng ở ô xuất phát (Tile 0)
      const posX = p0.x + cfg.offset.x;
      const posZ = p0.z + cfg.offset.z;
      group.position.set(posX, initialSurfaceY, posZ);
      shadow.position.set(posX, initialSurfaceY + 0.01, posZ);

      this.scene.add(group);
      this.scene.add(shadow);

      this.players.push({
        index: idx,
        nhanVat: id,
        name: meta?.ten || cfg.name,
        icon: meta?.bieuTuong || cfg.icon,
        color: cfg.color,
        themeIndex: idx,
        offset: cfg.offset,
        scale: cfg.scale,
        bobOffset: cfg.bobOffset,
        currentTileIndex: 0,
        money: 15000,
        properties: [],
        netWorth: 15000,
        isBankrupt: false,
        inJail: false,
        jailTurns: 0,
        consecutiveDoubles: 0,
        jailFreeCards: 0,
        doubleRentNext: false,
        spriteFrames,
        spriteFrameIndex: 0,
        spriteLastSwitch: 0,
        spriteMat,
        group,
        shadow
      });
    });
  }

  isAnyPlayerOnTile(tileIndex, excludePlayer = null) {
    return this.players.some(p => p !== excludePlayer && !p.isBankrupt && p.currentTileIndex === tileIndex);
  }

  // ==========================================
  // 6B. CỤM TIỀN 500K / 200K / 100K / 50K VNĐ Ở 4 CẠNH BÀN CỜ
  // ==========================================
  getMoneyBundleMaterials(denom = 500) {
    if (!this._moneyBundleMaterialsMap) this._moneyBundleMaterialsMap = {};
    if (this._moneyBundleMaterialsMap[denom]) return this._moneyBundleMaterialsMap[denom];

    const MONEY_DENOM_STYLES = {
      500: {
        fallback: '#8fd8d2', border: '#246e6b',
        longBase: '#6ec4bd', longHi: '#a8e6e0', longMid: '#4b9c96', longBot: '#246e6b',
        shortBase: '#58afa8', shortHi: '#8ad4ce', shortMid: '#3e8a84', shortBot: '#1d5e5b',
        bottomHex: 0x3b8580
      },
      200: {
        fallback: '#f6cfa0', border: '#9c4b23',
        longBase: '#e8a264', longHi: '#fbd1a2', longMid: '#c47436', longBot: '#8f441d',
        shortBase: '#d48b4e', shortHi: '#f0bc88', shortMid: '#a85f28', shortBot: '#733414',
        bottomHex: 0x9c4b23
      },
      100: {
        fallback: '#b8dc7c', border: '#3e6e24',
        longBase: '#8fc454', longHi: '#c4e890', longMid: '#689935', longBot: '#3e6e24',
        shortBase: '#78ad40', shortHi: '#add477', shortMid: '#558228', shortBot: '#2f5719',
        bottomHex: 0x4b7d2c
      },
      50: {
        fallback: '#eab8c8', border: '#8c3b58',
        longBase: '#d98ca6', longHi: '#f5c2d3', longMid: '#b5607d', longBot: '#82344f',
        shortBase: '#c27590', shortHi: '#e3aac0', shortMid: '#994b67', shortBot: '#6b273f',
        bottomHex: 0x8c3b58
      }
    };

    const st = MONEY_DENOM_STYLES[denom] || MONEY_DENOM_STYLES[500];
    const maxAniso = this.renderer ? Math.min(8, this.renderer.capabilities.getMaxAnisotropy()) : 1;

    // Mặt trên (+Y): Tờ tiền VNĐ tương ứng mệnh giá đã làm mượt (POT 512x256 + mipmap + anisotropy)
    const topCanvas = document.createElement('canvas');
    topCanvas.width = 512;
    topCanvas.height = 256;
    const tctx = topCanvas.getContext('2d');

    const drawFrameAndStrap = () => {
      tctx.strokeStyle = st.border;
      tctx.lineWidth = 10;
      tctx.strokeRect(5, 5, 502, 246);

      tctx.fillStyle = '#ffef7a';
      tctx.fillRect(216, 0, 52, 256);
      tctx.fillStyle = '#fff9bd';
      tctx.fillRect(224, 0, 10, 256);
      tctx.fillStyle = '#c9961a';
      tctx.fillRect(216, 0, 4, 256);
      tctx.fillRect(264, 0, 4, 256);
    };

    tctx.fillStyle = st.fallback;
    tctx.fillRect(0, 0, 512, 256);
    drawFrameAndStrap();

    const topTex = new THREE.CanvasTexture(topCanvas);
    topTex.generateMipmaps = true;
    topTex.minFilter = THREE.LinearMipmapLinearFilter;
    topTex.magFilter = THREE.LinearFilter;
    topTex.anisotropy = maxAniso;
    topTex.encoding = THREE.sRGBEncoding;

    const dataUri = window.VN_BANKNOTE_TEXTURES && window.VN_BANKNOTE_TEXTURES[denom];
    if (dataUri) {
      const img = new Image();
      img.onload = () => {
        tctx.clearRect(0, 0, 512, 256);
        tctx.drawImage(img, 0, 0, 512, 256);
        drawFrameAndStrap();
        topTex.needsUpdate = true;
        this._lastRenderTime = 0;
      };
      img.src = dataUri;
    }

    // Cạnh bên hoạt hình phẳng sạch, đồng bộ tông màu từng mệnh giá
    const makeCartoonEdgeTexture = (width, isLongSide) => {
      const c = document.createElement('canvas');
      c.width = width;
      c.height = 64;
      const ctx = c.getContext('2d');

      ctx.fillStyle = isLongSide ? st.longBase : st.shortBase;
      ctx.fillRect(0, 0, width, 64);

      ctx.fillStyle = isLongSide ? st.longHi : st.shortHi;
      ctx.fillRect(0, 0, width, isLongSide ? 10 : 8);

      ctx.fillStyle = isLongSide ? st.longMid : st.shortMid;
      ctx.fillRect(0, 30, width, 4);

      ctx.fillStyle = isLongSide ? st.longBot : st.shortBot;
      ctx.fillRect(0, 52, width, 12);

      if (isLongSide) {
        ctx.fillStyle = '#f2d84b';
        ctx.fillRect(216, 0, 52, 52);
        ctx.fillStyle = '#c79a1e';
        ctx.fillRect(216, 52, 52, 12);
        ctx.fillStyle = '#b58512';
        ctx.fillRect(216, 0, 4, 64);
        ctx.fillRect(264, 0, 4, 64);
      }

      const tex = new THREE.CanvasTexture(c);
      tex.generateMipmaps = true;
      tex.minFilter = THREE.LinearMipmapLinearFilter;
      tex.magFilter = THREE.LinearFilter;
      tex.anisotropy = maxAniso;
      tex.encoding = THREE.sRGBEncoding;
      return tex;
    };

    const topMat = new THREE.MeshLambertMaterial({ map: topTex });
    const longSideMat = new THREE.MeshLambertMaterial({ map: makeCartoonEdgeTexture(512, true) });
    const shortSideMat = new THREE.MeshLambertMaterial({ map: makeCartoonEdgeTexture(256, false) });
    const bottomMat = new THREE.MeshLambertMaterial({ color: st.bottomHex });

    if (this.boardDimTargets) {
      this.boardDimTargets.push(
        { mat: topMat, orig: 0xffffff },
        { mat: longSideMat, orig: 0xffffff },
        { mat: shortSideMat, orig: 0xffffff },
        { mat: bottomMat, orig: st.bottomHex }
      );
    }

    // BoxGeometry face order: +X, -X, +Y (top), -Y (bottom), +Z, -Z
    const mats = [
      shortSideMat,
      shortSideMat,
      topMat,
      bottomMat,
      longSideMat,
      longSideMat
    ];
    this._moneyBundleMaterialsMap[denom] = mats;
    return mats;
  }

  getMoneyBundleColumns(money, isBankrupt = false) {
    if (isBankrupt || !money || money <= 0) {
      return { columns: [], total: 0, key: '' };
    }

    const MAX_STACK_H = 5;
    const MAX_COLS = 9;
    const MAX_ROWS = 2;
    // shortcut: giới hạn hiển thị tối đa 140 cuộn/người để giữ gọn ngoài cạnh bàn, ưu tiên giữ lại các tờ lẻ
    const MAX_BUNDLES = 140;

    let rem = Math.max(50, Math.round(money / 50) * 50);
    let c500 = Math.floor(rem / 500); rem %= 500;
    const c200 = Math.floor(rem / 200); rem %= 200;
    const c100 = Math.floor(rem / 100); rem %= 100;
    const c50 = Math.floor(rem / 50);

    c500 = Math.min(c500, Math.max(0, MAX_BUNDLES - (c200 + c100 + c50)));

    const columns = [];
    const changeCols = (c200 > 0 ? 1 : 0) + (c100 > 0 ? 1 : 0) + (c50 > 0 ? 1 : 0);
    const maxCols500 = MAX_ROWS * MAX_COLS - changeCols;

    if (c500 > 0) {
      if (c500 <= maxCols500 * MAX_STACK_H) {
        const fullCols = Math.floor(c500 / MAX_STACK_H);
        const rem500 = c500 % MAX_STACK_H;
        for (let i = 0; i < fullCols; i++) {
          columns.push({ denom: 500, count: MAX_STACK_H });
        }
        if (rem500 > 0) {
          columns.push({ denom: 500, count: rem500 });
        }
      } else {
        const base = Math.floor(c500 / maxCols500);
        const extra = c500 % maxCols500;
        for (let i = 0; i < maxCols500; i++) {
          columns.push({ denom: 500, count: base + (i < extra ? 1 : 0) });
        }
      }
    }

    if (c200 > 0) columns.push({ denom: 200, count: c200 });
    if (c100 > 0) columns.push({ denom: 100, count: c100 });
    if (c50 > 0) columns.push({ denom: 50, count: c50 });

    return {
      columns,
      total: c500 + c200 + c100 + c50,
      key: `${c500},${c200},${c100},${c50}`
    };
  }

  buildPlayerMoneyStacks() {
    this._moneyBundleGeo = new THREE.BoxGeometry(2.72, 0.30, 1.26);
    this._moneyBundleShadowGeo = new THREE.PlaneGeometry(1, 1);
    this._moneyBundleShadowMat = new THREE.MeshBasicMaterial({
      color: 0x000000,
      transparent: true,
      opacity: 0.18,
      depthWrite: false
    });

    const baseY = -0.58;
    const edgeDist = this.boardSpan / 2 + 3.65;
    // Khớp 4 góc HUD: P0 Trên-Trái, P1 Trên-Phải, P2 Dưới-Trái, P3 Dưới-Phải
    const edgeConfigs = [
      { x: 0, y: baseY, z: -edgeDist, rotY: Math.PI / 2 },
      { x: edgeDist, y: baseY, z: 0, rotY: 0 },
      { x: -edgeDist, y: baseY, z: 0, rotY: Math.PI },
      { x: 0, y: baseY, z: edgeDist, rotY: -Math.PI / 2 }
    ];

    this.playerMoneyGroups = edgeConfigs.map(cfg => {
      const group = new THREE.Group();
      group.position.set(cfg.x, cfg.y, cfg.z);
      group.rotation.y = cfg.rotY;

      const shadow = new THREE.Mesh(this._moneyBundleShadowGeo, this._moneyBundleShadowMat);
      shadow.rotation.x = -Math.PI / 2;
      shadow.position.set(0, 0.005, 0);
      shadow.visible = false;
      group.add(shadow);

      group.userData = { pool: [], shadow };
      this.boardGroup.add(group);
      return group;
    });

    this.updatePlayerMoneyStacks();
  }

  updatePlayerMoneyStacks() {
    if (!this.playerMoneyGroups || !this.players || this.players.length === 0) return;

    const MAX_COLS = 9;
    const colStep = 1.38;
    const rowStep = 3.05;
    const layerStep = 0.315;

    this.players.forEach((player, idx) => {
      const group = this.playerMoneyGroups[idx];
      if (!group) return;

      const { columns, total, key } = this.getMoneyBundleColumns(player.money, player.isBankrupt);
      if (player._moneyBundleKey === key) return;
      player._moneyBundleKey = key;

      const { pool, shadow } = group.userData;
      while (pool.length < total) {
        const mesh = new THREE.Mesh(this._moneyBundleGeo, this.getMoneyBundleMaterials(500));
        group.add(mesh);
        pool.push(mesh);
      }

      let meshIdx = 0;
      columns.forEach((col, colIdx) => {
        const row = Math.floor(colIdx / MAX_COLS);
        const colInRow = colIdx % MAX_COLS;
        const colsInRow = (row === 0) ? Math.min(MAX_COLS, columns.length) : (columns.length - MAX_COLS);
        const x = row * rowStep;
        const z = (colInRow - (colsInRow - 1) / 2) * colStep;
        const mats = this.getMoneyBundleMaterials(col.denom);

        for (let layer = 0; layer < col.count; layer++) {
          const mesh = pool[meshIdx++];
          if (mesh.material !== mats) mesh.material = mats;
          mesh.position.set(x, layer * layerStep + 0.15, z);
          mesh.visible = true;
        }
      });

      for (let i = total; i < pool.length; i++) {
        pool[i].visible = false;
      }

      if (shadow) {
        if (total === 0) {
          shadow.visible = false;
        } else {
          const hasSecondRow = columns.length > MAX_COLS;
          const colsRow0 = Math.min(MAX_COLS, columns.length);
          const spanX = hasSecondRow ? (2.72 + rowStep + 0.35) : (2.72 + 0.35);
          const spanZ = colsRow0 * colStep + 0.25;
          shadow.scale.set(spanX, spanZ, 1);
          shadow.position.set(hasSecondRow ? rowStep / 2 : 0, 0.005, 0);
          shadow.visible = true;
        }
      }
    });

    this._lastRenderTime = 0;
  }

  // Bay từng cuộn tiền thuê từ cụm người trả ra giữa bàn cờ (0.5s) rồi vào cụm chủ đất (0.5s)
  animateRentMoneyTransfer(fromPlayerIdx, toPlayerIdx, rentAmount, onComplete = null) {
    const fromGroup = this.playerMoneyGroups && this.playerMoneyGroups[fromPlayerIdx];
    const toGroup = this.playerMoneyGroups && this.playerMoneyGroups[toPlayerIdx];
    if (!fromGroup || !toGroup || !this._moneyBundleGeo || !rentAmount || rentAmount <= 0) {
      if (onComplete) onComplete();
      return;
    }

    const { columns } = this.getMoneyBundleColumns(rentAmount, false);
    let denoms = [];
    columns.forEach(col => {
      for (let k = 0; k < col.count; k++) denoms.push(col.denom);
    });

    // shortcut: giới hạn tối đa 18 cục tiền bay cùng lúc để animation mượt và dễ nhìn trong 0.5s
    const MAX_FLYING = 18;
    if (denoms.length > MAX_FLYING) {
      const changeDenoms = denoms.filter(d => d !== 500);
      const count500 = Math.max(0, MAX_FLYING - changeDenoms.length);
      denoms = new Array(count500).fill(500).concat(changeDenoms).slice(0, MAX_FLYING);
    }

    const n = denoms.length;
    if (n === 0) {
      if (onComplete) onComplete();
      return;
    }

    const PHASE_MS = 500;
    const stagger = n > 1 ? Math.min(60, 260 / (n - 1)) : 0;
    const flightDur = PHASE_MS - (n - 1) * stagger;
    const totalCols = Math.ceil(n / 6);

    const lerpAngle = (a, b, t) => {
      const delta = ((b - a + Math.PI * 3) % (Math.PI * 2)) - Math.PI;
      return a + delta * t;
    };

    const items = denoms.map((denom, i) => {
      const mesh = new THREE.Mesh(this._moneyBundleGeo, this.getMoneyBundleMaterials(denom));
      mesh.visible = false;
      this.boardGroup.add(mesh);

      const jitter = ((i % 5) - 2) * 0.35;
      const fromIsZEdge = Math.abs(Math.sin(fromGroup.rotation.y)) > 0.5;
      const toIsZEdge = Math.abs(Math.sin(toGroup.rotation.y)) > 0.5;

      const startPos = {
        x: fromGroup.position.x + (fromIsZEdge ? jitter : 0),
        y: fromGroup.position.y + 0.9 + (i % 4) * 0.12,
        z: fromGroup.position.z + (fromIsZEdge ? 0 : jitter)
      };

      const col = Math.floor(i / 6);
      const layer = i % 6;
      const midPos = {
        x: 0,
        y: 1.75 + layer * 0.30,
        z: (col - (totalCols - 1) / 2) * 1.38
      };

      const endPos = {
        x: toGroup.position.x + (toIsZEdge ? jitter : 0),
        y: toGroup.position.y + 1.0 + (i % 4) * 0.12,
        z: toGroup.position.z + (toIsZEdge ? 0 : jitter)
      };

      const rev = n - 1 - i;
      return {
        mesh,
        startPos,
        midPos,
        endPos,
        startRotY: fromGroup.rotation.y,
        midRotY: 0,
        endRotY: toGroup.rotation.y,
        t1Start: i * stagger,
        t1End: i * stagger + flightDur,
        t2Start: PHASE_MS + rev * stagger,
        t2End: PHASE_MS + rev * stagger + flightDur
      };
    });

    this.activePopAnimations++;
    const animStart = performance.now();

    const step = (now) => {
      const elapsed = now - animStart;

      items.forEach(item => {
        const { mesh, startPos, midPos, endPos, startRotY, midRotY, endRotY, t1Start, t1End, t2Start, t2End } = item;

        if (elapsed < t1Start) {
          mesh.visible = false;
        } else if (elapsed < t1End) {
          const u = (elapsed - t1Start) / flightDur;
          const ease = 1 - Math.pow(1 - u, 3);
          mesh.visible = true;
          mesh.position.set(
            THREE.MathUtils.lerp(startPos.x, midPos.x, ease),
            THREE.MathUtils.lerp(startPos.y, midPos.y, ease),
            THREE.MathUtils.lerp(startPos.z, midPos.z, ease)
          );
          mesh.rotation.y = lerpAngle(startRotY, midRotY, ease);
          mesh.scale.setScalar(1);
        } else if (elapsed < t2Start) {
          mesh.visible = true;
          mesh.position.set(midPos.x, midPos.y, midPos.z);
          mesh.rotation.y = midRotY;
          mesh.scale.setScalar(1);
        } else if (elapsed < t2End) {
          const u = (elapsed - t2Start) / flightDur;
          const ease = u < 0.5 ? 4 * u * u * u : 1 - Math.pow(-2 * u + 2, 3) / 2;
          mesh.visible = true;
          mesh.position.set(
            THREE.MathUtils.lerp(midPos.x, endPos.x, ease),
            THREE.MathUtils.lerp(midPos.y, endPos.y, ease),
            THREE.MathUtils.lerp(midPos.z, endPos.z, ease)
          );
          mesh.rotation.y = lerpAngle(midRotY, endRotY, ease);
          mesh.scale.setScalar(1);
        } else {
          mesh.visible = false;
        }
      });

      if (elapsed < PHASE_MS * 2) {
        requestAnimationFrame(step);
      } else {
        items.forEach(item => this.boardGroup.remove(item.mesh));
        this.activePopAnimations = Math.max(0, this.activePopAnimations - 1);
        this._lastRenderTime = 0;
        if (onComplete) onComplete();
      }
    };

    requestAnimationFrame(step);
  }

  // ==========================================
  // 7. XÚC XẮC 3D
  // ==========================================
  build3DDice() {
    this.diceGroup = new THREE.Group();

    const size = 1.45;
    const dieGeo = new THREE.BoxGeometry(size, size, size);
    const dieMaterials = [];
    for (let face = 1; face <= 6; face++) {
      const canvas = document.createElement('canvas');
      canvas.width = 128;
      canvas.height = 128;
      const ctx = canvas.getContext('2d');

      ctx.fillStyle = '#ffffff';
      ctx.fillRect(0, 0, 128, 128);

      ctx.strokeStyle = '#d7ccc8';
      ctx.lineWidth = 6;
      ctx.strokeRect(3, 3, 122, 122);

      const drawDot = (dx, dy, isRed = false) => {
        ctx.beginPath();
        ctx.arc(dx, dy, isRed ? 20 : 13, 0, Math.PI * 2);
        ctx.fillStyle = isRed ? '#e53935' : '#263238';
        ctx.fill();
      };

      if (face === 1) drawDot(64, 64, true);
      else if (face === 2) { drawDot(36, 36); drawDot(92, 92); }
      else if (face === 3) { drawDot(32, 32); drawDot(64, 64); drawDot(96, 96); }
      else if (face === 4) { drawDot(36, 36); drawDot(92, 36); drawDot(36, 92); drawDot(92, 92); }
      else if (face === 5) { drawDot(34, 34); drawDot(94, 34); drawDot(64, 64); drawDot(34, 94); drawDot(94, 94); }
      else if (face === 6) {
        drawDot(36, 30); drawDot(36, 64); drawDot(36, 98);
        drawDot(92, 30); drawDot(92, 64); drawDot(92, 98);
      }

      const tex = new THREE.CanvasTexture(canvas);
      tex.encoding = THREE.sRGBEncoding;
      dieMaterials.push(new THREE.MeshLambertMaterial({ map: tex }));
    }

    this.dice1 = new THREE.Mesh(dieGeo, dieMaterials);
    this.dice2 = new THREE.Mesh(dieGeo, dieMaterials);

    this.dice1.position.set(-1.4, 0.95, 0);
    this.dice2.position.set(1.4, 0.95, 0);
    this.orientDieToValue(this.dice1, 1, -0.2);
    this.orientDieToValue(this.dice2, 1, 0.2);

    this.diceGroup.add(this.dice1);
    this.diceGroup.add(this.dice2);

    this.diceGroup.position.set(0, 0, 0);
    this.scene.add(this.diceGroup);
  }

  // ==========================================
  // 8. TUNG XÚC XẮC (NÉM TỪ NGOÀI MÀN HÌNH VÀO TỪ 1 HƯỚNG) & NHẢY BƯỚC
  // ==========================================
  animateDiceThrow(onComplete, presetDice = null) {
    if (this.isGameOver || this.isRolling || this.isMoving) return;
    const token = ++this._animToken;
    this.isRolling = true;
    this.btnRoll.disabled = true;

    this.playDiceClatter();

    const [d1, d2] = presetDice || [
      Math.floor(Math.random() * 6) + 1,
      Math.floor(Math.random() * 6) + 1
    ];

    // Ném từ ngoài màn hình vào từ cùng 1 hướng (Góc dưới bên phải - phía người chơi)
    const start1 = new THREE.Vector3(21.0, 16.0, 42.0);
    const start2 = new THREE.Vector3(23.0, 16.5, 43.5);
    this.dice1.position.copy(start1);
    this.dice2.position.copy(start2);

    const target1 = new THREE.Vector3(-1.3 + (Math.random() - 0.5) * 1.0, 0.95, -0.5 + (Math.random() - 0.5) * 0.8);
    const target2 = new THREE.Vector3(1.3 + (Math.random() - 0.5) * 1.0, 0.95, 0.5 + (Math.random() - 0.5) * 0.8);

    const yaw1 = (Math.random() - 0.5) * 0.7;
    const yaw2 = (Math.random() - 0.5) * 0.7;
    const rotSpeed1 = { x: -22 - Math.random() * 8, y: (Math.random() - 0.5) * 14, z: -20 - Math.random() * 8 };
    const rotSpeed2 = { x: -20 - Math.random() * 8, y: (Math.random() - 0.5) * 14, z: -22 - Math.random() * 8 };

    const startTime = performance.now();
    const duration = 1150;
    let clatter1 = false;
    let clatter2 = false;

    const animateRoll = (now) => {
      if (token !== this._animToken || this.isGameOver) {
        this.isRolling = false;
        return;
      }
      const progress = Math.min((now - startTime) / duration, 1);
      const easeXZ = 1 - Math.pow(1 - progress, 2.8);

      this.dice1.position.x = THREE.MathUtils.lerp(start1.x, target1.x, easeXZ);
      this.dice1.position.z = THREE.MathUtils.lerp(start1.z, target1.z, easeXZ);
      this.dice2.position.x = THREE.MathUtils.lerp(start2.x, target2.x, easeXZ);
      this.dice2.position.z = THREE.MathUtils.lerp(start2.z, target2.z, easeXZ);

      let y1 = 0.95;
      let y2 = 0.95;
      if (progress < 0.54) {
        const p = progress / 0.54;
        y1 = 0.95 + (start1.y - 0.95) * Math.pow(1 - p, 1.8);
        y2 = 0.95 + (start2.y - 0.95) * Math.pow(1 - p, 1.8);
      } else if (progress < 0.80) {
        if (!clatter1) {
          this.playDiceClatter();
          clatter1 = true;
        }
        const p = (progress - 0.54) / 0.26;
        y1 = 0.95 + Math.sin(p * Math.PI) * 2.4;
        y2 = 0.95 + Math.sin(p * Math.PI) * 2.16;
      } else {
        if (!clatter2) {
          this.playDiceClatter();
          clatter2 = true;
        }
        const p = (progress - 0.80) / 0.20;
        y1 = 0.95 + Math.sin(p * Math.PI) * 0.5;
        y2 = 0.95 + Math.sin(p * Math.PI) * 0.4;
      }

      this.dice1.position.y = Math.max(0.95, y1);
      this.dice2.position.y = Math.max(0.95, y2);

      if (progress < 0.80) {
        const spinFactor = 1 - progress * 0.7;
        this.dice1.rotation.x += rotSpeed1.x * spinFactor * 0.035;
        this.dice1.rotation.y += rotSpeed1.y * spinFactor * 0.035;
        this.dice1.rotation.z += rotSpeed1.z * spinFactor * 0.035;
        this.dice2.rotation.x += rotSpeed2.x * spinFactor * 0.035;
        this.dice2.rotation.y += rotSpeed2.y * spinFactor * 0.035;
        this.dice2.rotation.z += rotSpeed2.z * spinFactor * 0.035;
      } else {
        this.orientDieToValue(this.dice1, d1, yaw1);
        this.orientDieToValue(this.dice2, d2, yaw2);
      }

      if (progress < 1) {
        requestAnimationFrame(animateRoll);
      } else {
        this.orientDieToValue(this.dice1, d1, yaw1);
        this.orientDieToValue(this.dice2, d2, yaw2);
        this.dice1.position.copy(target1);
        this.dice2.position.copy(target2);

        this.isRolling = false;
        onComplete(d1, d2);
      }
    };

    requestAnimationFrame(animateRoll);
  }

  // Tăng tỉ lệ ra tổng bước rơi vào ô đất chưa có chủ trong 12 ô tới; nếu hết đất trống thì về xác suất đều gốc
  rollWeightedDice(player) {
    const startIdx = player ? player.currentTileIndex : 0;
    const outcomes = [];
    let totalWeight = 0;
    let hasUnownedAhead = false;

    for (let d1 = 1; d1 <= 6; d1++) {
      for (let d2 = 1; d2 <= 6; d2++) {
        const targetIdx = (startIdx + d1 + d2) % 40;
        const tile = this.tiles[targetIdx];
        const isUnowned = !!(tile && (tile.type === 'property' || tile.group === 'specialPurple') && !this.tileOwnership[targetIdx]);
        if (isUnowned) hasUnownedAhead = true;
        const w = isUnowned ? 4 : 1;
        totalWeight += w;
        outcomes.push({ d1, d2, w });
      }
    }

    if (!hasUnownedAhead) {
      return [Math.floor(Math.random() * 6) + 1, Math.floor(Math.random() * 6) + 1];
    }

    let r = Math.random() * totalWeight;
    for (const o of outcomes) {
      r -= o.w;
      if (r <= 0) return [o.d1, o.d2];
    }
    return [outcomes[outcomes.length - 1].d1, outcomes[outcomes.length - 1].d2];
  }

  rollDice(opts = {}) {
    const currentPlayer = this.players[this.currentPlayerIndex];
    if (!currentPlayer || currentPlayer.isBankrupt || !this.shouldHandleTurnLocally(currentPlayer)) return;
    if (currentPlayer.isBot && !opts.byBot) return;
    if (!currentPlayer.isBot && !this.canLocalHumanControl(currentPlayer)) return;

    this.stopTurnTimer();
    // Chỉ ưu tiên xúc xắc tìm đất trống trong 3 vòng đầu cho mở màn nhanh hơn
    const useWeighted = this.totalTurnsPlayed < (this.players.length * 3);
    const presetDice = useWeighted ? this.rollWeightedDice(currentPlayer) : null;
    this.totalTurnsPlayed++;
    this.animateDiceThrow((d1, d2) => {
      const player = this.players[this.currentPlayerIndex];
      const isDoubles = (d1 === d2);
      player.consecutiveDoubles = isDoubles ? (player.consecutiveDoubles || 0) + 1 : 0;

      // Quy tắc xúc xắc liên tiếp: Đổ đôi 3 lần liên tiếp -> Bị phạt tống giam ngay vào tù!
      if (player.consecutiveDoubles === 3) {
        this.lastRollDoubles = false;
        this.showToast(`🚨 ĐỔ ĐÔI 3 LẦN`, `${player.name} vào Côn Đảo`);
        this.sendPlayerToJail(player, 'Đổ đôi 3 lần liên tiếp');
        return;
      }

      this.lastRollDoubles = isDoubles;
      this.hopPlayerSteps(d1 + d2);
    }, presetDice);
  }

  orientDieToValue(die, val, yaw = 0) {
    die.rotation.set(0, 0, 0);
    switch (val) {
      case 1: die.rotation.set(0, 0, Math.PI / 2); break;
      case 2: die.rotation.set(0, 0, -Math.PI / 2); break;
      case 3: die.rotation.set(0, 0, 0); break;
      case 4: die.rotation.set(Math.PI, 0, 0); break;
      case 5: die.rotation.set(-Math.PI / 2, 0, 0); break;
      case 6: die.rotation.set(Math.PI / 2, 0, 0); break;
    }
    if (yaw !== 0) {
      die.rotateOnWorldAxis(new THREE.Vector3(0, 1, 0), yaw);
    }
  }

  hopPlayerSteps(totalSteps, opts = {}) {
    const token = ++this._animToken;
    if (this._hopTimer) {
      clearTimeout(this._hopTimer);
      this._hopTimer = null;
    }
    this.isMoving = true;
    const visualOnly = !!opts.visualOnly;
    const player = opts.playerOverride || this.players[this.currentPlayerIndex];
    this.movingPlayer = player;
    player.spriteFrameIndex = 0;
    let stepCount = 0;
    let passedGoThisTurn = false;

    const hopNext = () => {
      if (token !== this._animToken || this.isGameOver) {
        this.isMoving = false;
        this.movingPlayer = null;
        return;
      }
      if (stepCount >= totalSteps) {
        this.isMoving = false;
        this.movingPlayer = null;
        player.spriteFrameIndex = 0;
        if (visualOnly) {
          if (opts.onDone) opts.onDone();
          return;
        }
        this.updateStatusDisplay();
        this.onPlayerLanded(player, player.currentTileIndex);
        return;
      }

      const prevIndex = player.currentTileIndex;
      const nextIndex = (player.currentTileIndex + 1) % 40;
      player.currentTileIndex = nextIndex;

      // Khi nhân vật rời khỏi ô trước đó: nếu không còn ai ở ô cũ thì ô cũ đàn hồi trở lại vị trí cũ
      if (!this.isAnyPlayerOnTile(prevIndex, player)) {
        this.setTileSunken(prevIndex, false);
      }

      const p1 = this.tileCenters[prevIndex];
      const p2 = this.tileCenters[nextIndex];

      const duration = 210;
      const startTime = performance.now();
      const isLastHop = (stepCount === totalSteps - 1);
      const playLandingVoice = isLastHop && !!this.charVoiceBuffers[player.nhanVat]?.land;

      if (!playLandingVoice) {
        this.playHopSound(player, duration / 1000);
      } else if (totalSteps > 1) {
        // Start the full line on the last hop to keep the same beat as the earlier hops.
        this.playCharacterVoice(player.nhanVat, 'land');
      }

      let sinkTriggered = false;

      const animateHop = (now) => {
        if (token !== this._animToken || this.isGameOver) {
          player.group.scale.set(1, 1, 1);
          this.isMoving = false;
          this.movingPlayer = null;
          return;
        }
        const elapsed = now - startTime;
        const t = Math.min(elapsed / duration, 1);

        // Khi nhân vật bắt đầu tiếp đất (t >= 0.55): ô đích bị lún xuống (nếu không phải góc)
        if (t >= 0.55 && !sinkTriggered) {
          this.setTileSunken(nextIndex, true);
          sinkTriggered = true;
          if (playLandingVoice && totalSteps === 1) this.playCharacterVoice(player.nhanVat, 'land');
        }

        const arcY = Math.sin(t * Math.PI) * 2.2;
        const currentX = THREE.MathUtils.lerp(p1.x, p2.x, t) + player.offset.x;
        const currentZ = THREE.MathUtils.lerp(p1.z, p2.z, t) + player.offset.z;

        const m1 = this.tileMeshes[prevIndex];
        const m2 = this.tileMeshes[nextIndex];
        const y1 = m1 ? m1.position.y + 0.375 : 0.75;
        const y2 = m2 ? m2.position.y + 0.375 : 0.75;
        const currentBaseY = THREE.MathUtils.lerp(y1, y2, t);

        player.group.position.set(currentX, currentBaseY + arcY, currentZ);
        player.shadow.position.set(currentX, currentBaseY + 0.01, currentZ);
        const shadowScale = THREE.MathUtils.lerp(1.0, 0.45, arcY / 2.2);
        player.shadow.scale.set(shadowScale, shadowScale, 1);

        if (t < 0.5) {
          player.group.scale.set(0.9, 1.25, 0.9);
        } else {
          const squashT = (t - 0.5) * 2;
          player.group.scale.set(
            THREE.MathUtils.lerp(0.9, 1.25, squashT),
            THREE.MathUtils.lerp(1.25, 0.85, squashT),
            THREE.MathUtils.lerp(0.9, 1.25, squashT)
          );
        }

        if (t < 1) {
          requestAnimationFrame(animateHop);
        } else {
          player.group.scale.set(1, 1, 1);
          stepCount++;

          // Logic vòng cờ (Pass GO): Kiểm tra đi qua hoặc dừng lại đúng tại Ô 0 (Bắt đầu)
          if (player.currentTileIndex === 0 && !passedGoThisTurn) {
            passedGoThisTurn = true;
            if (!visualOnly) this.handlePassGo(player);
          }

          this._hopTimer = setTimeout(() => {
            this._hopTimer = null;
            hopNext();
          }, 35);
        }
      };

      requestAnimationFrame(animateHop);
    };

    hopNext();
  }

  // ==========================================
  // 9. QUẢN LÝ TÀI CHÍNH & VÒNG CỜ (PASS GO)
  // ==========================================
  handlePassGo(player) {
    const startTile = this.tiles[0] || {};
    const reward = startTile.reward || 2000;

    // Tự động cộng +2000M vào ví tiền
    player.money = (player.money || 0) + reward;
    player.netWorth = this.calculateNetWorth(player);

    // Phát âm thanh cheer
    this.playCheerSound();

    // Hiệu ứng confetti chúc mừng qua ô Bắt Đầu
    if (window.confetti) {
      window.confetti({
        particleCount: 80,
        spread: 70,
        origin: { y: 0.55 }
      });
    }

    // Hiển thị thông báo popup nhỏ "+2.000M Tiền xuất phát"
    this.showPassGoToast(player, reward);

    // Cập nhật đồng bộ giao diện HUD tài sản
    this.updateFinanceUI();
  }

  getTotalPropertyValue(player) {
    if (!player || !Array.isArray(player.properties)) return 0;
    return player.properties.reduce((sum, id) => {
      const ownership = this.tileOwnership ? this.tileOwnership[id] : null;
      if (ownership && ownership.totalValue !== undefined) return sum + ownership.totalValue;
      const tile = this.tiles[id];
      return sum + (tile && tile.price ? tile.price : 0);
    }, 0);
  }

  calculateNetWorth(player) {
    if (!player) return 0;
    return (player.money || 0) + this.getTotalPropertyValue(player);
  }

  formatMoney(amount) {
    const num = Number(amount || 0);
    const sign = num < 0 ? '-' : '';
    const abs = Math.abs(num);
    if (abs >= 1000) {
      const ty = +(abs / 1000).toFixed(3);
      return `${sign}${ty.toLocaleString('en-US', { maximumFractionDigits: 3 })} Tỷ`;
    }
    return `${sign}${abs.toLocaleString('en-US')} Triệu`;
  }

  updateFinanceUI() {
    if (!this.players || this.players.length === 0) return;

    this.players.forEach((p, idx) => {
      p.netWorth = this.calculateNetWorth(p);

      const moneyElem = document.getElementById(`hud-money-${idx}`);
      const netWorthElem = document.getElementById(`hud-networth-${idx}`);
      const card = document.getElementById(`hud-player-${idx}`);

      if (moneyElem) {
        moneyElem.textContent = this.formatMoney(p.money);
      }
      if (netWorthElem) {
        netWorthElem.textContent = this.formatMoney(p.netWorth);
      }

      if (card) {
        const isCurrent = (idx === this.currentPlayerIndex) && !p.isBankrupt;
        card.classList.toggle('active-turn', isCurrent);
        card.classList.toggle('bankrupt', !!p.isBankrupt);
      }
    });

    this.updatePlayerMoneyStacks();
  }

  appendToast(toast, duration = 2200) {
    const container = document.getElementById('game-toast-container') || document.body;
    container.appendChild(toast);
    setTimeout(() => {
      toast.classList.add('fade-out');
      setTimeout(() => toast.remove(), 400);
    }, duration);
  }

  showPassGoToast(player, reward = 2000) {
    const toast = document.createElement('div');
    toast.className = 'game-toast';

    const formattedAmount = '+' + this.formatMoney(reward);
    toast.innerHTML = `
      <div class="toast-content">
        <div class="toast-title">🚩 Ô XUẤT PHÁT (${formattedAmount})</div>
        <div class="toast-subtitle">${player.name}</div>
      </div>
    `;

    this.appendToast(toast, 2200);
    this.showFloatMoney(player.index, formattedAmount);
  }

  showToast(title, subtitle = '') {
    const toast = document.createElement('div');
    toast.className = 'game-toast';
    toast.innerHTML = `
      <div class="toast-content">
        <div class="toast-title">${title}</div>
        ${subtitle ? `<div class="toast-subtitle">${subtitle}</div>` : ''}
      </div>
    `;
    this.appendToast(toast, 2600);
  }

  showRentToast(guestPlayer, ownerPlayer, rentAmount, isMonopoly = false) {
    const toast = document.createElement('div');
    toast.className = 'game-toast rent-toast';

    const formattedAmount = this.formatMoney(rentAmount);
    const ownerName = ownerPlayer ? ownerPlayer.name : 'Chủ nhà';
    const monopolyTag = isMonopoly
      ? `<div class="toast-monopoly-tag">🔥 ×2 Bộ màu</div>`
      : '';

    toast.innerHTML = `
      <div class="toast-content">
        <div class="toast-title rent-title">💸 TIỀN THUÊ ${formattedAmount}</div>
        <div class="toast-subtitle">${guestPlayer.name} → ${ownerName}</div>
        ${monopolyTag}
      </div>
    `;
    this.appendToast(toast, 2200);
  }

  showFloatMoney(playerIndex, text) {
    const isNegative = String(text).trim().startsWith('-');
    const card = document.getElementById(`hud-player-${playerIndex}`);
    if (card) {
      const floatEl = document.createElement('div');
      floatEl.className = `hud-float-money ${isNegative ? 'negative' : 'positive'}`;
      floatEl.textContent = text;
      card.appendChild(floatEl);

      setTimeout(() => {
        if (floatEl.parentNode) {
          floatEl.parentNode.removeChild(floatEl);
        }
      }, 1600);
    }

    const player = this.players && this.players[playerIndex];
    const uiLayer = document.getElementById('ui-layer');
    if (player && !player.isBankrupt && player.group && this.camera && uiLayer) {
      this.camera.updateMatrixWorld();
      const headY = player.group.position.y + ((player.scale && player.scale.h) || 3.7) * 0.92;
      const p = new THREE.Vector3(player.group.position.x, headY, player.group.position.z).project(this.camera);
      const headEl = document.createElement('div');
      headEl.className = `player-head-float-money ${isNegative ? 'negative' : 'positive'}`;
      headEl.textContent = text;
      headEl.style.left = `${(p.x + 1) * 50}%`;
      headEl.style.top = `${(1 - p.y) * 50}%`;
      uiLayer.appendChild(headEl);
      setTimeout(() => headEl.remove(), 1500);
    }
  }

  // ==========================================
  // 10. UI & SỰ KIỆN
  // ==========================================
  setupUI() {
    this.btnRoll = document.getElementById('btn-roll');

    // Nhấn nút trung tâm ("QUAY", "BÁN" khi trả nợ, hoặc "BỎ QUA" khi chọn ô trên bàn cờ)
    this.btnRoll.addEventListener('click', () => {
      const cur = this.players[this.currentPlayerIndex];
      if (!this.canLocalHumanControl(cur)) return;
      if (this.liquidationState) {
        if (!this.canLocalHumanControl(this.liquidationState.player)) return;
        this.confirmLiquidationSale();
      } else if (this.tileSelectState) {
        if (!this.canLocalHumanControl(this.tileSelectState.player)) return;
        const cb = this.tileSelectState.onCancel;
        this.exitTileSelectMode();
        if (cb) cb();
      } else {
        this.rollDice();
      }
    });

    // Click vào mục Tài sản trên HUD để mở bảng Quản lý Bất động sản
    document.querySelectorAll('[data-open-assets]').forEach(el => {
      el.addEventListener('click', () => {
        const playerIdx = parseInt(el.getAttribute('data-open-assets'), 10);
        if (!Number.isNaN(playerIdx)) {
          this.showAssetManagerModal(playerIdx);
        }
      });
    });

    this.players.forEach((p, idx) => {
      const imgEl = document.getElementById(`hud-avatar-img-${idx}`);
      const src = this.characterSpriteUris(p.nhanVat)?.[0];
      const nameEl = document.getElementById(`hud-player-${idx}`)?.querySelector('.hud-player-name');
      if (nameEl) nameEl.textContent = p.name;
      if (imgEl && src) {
        imgEl.src = src;
        imgEl.alt = p.name;
      }
    });

    this.updateRollButtonPosition();
    this.updateStatusDisplay();
    this.updateFinanceUI();
  }

  updateStatusDisplay() {
    if (!this.players[this.currentPlayerIndex]) return;
    // Đồng bộ highlight và tài chính trên HUD 4 góc
    this.updateFinanceUI();
  }

  setTileSunken(index, isSunken) {
    const mesh = this.tileMeshes[index];
    if (!mesh) return;

    const isCorner = this.tileDimensions[index] && this.tileDimensions[index].isCorner;
    if (isCorner) {
      // 4 ô góc vẫn giữ nguyên khi nhân vật nhảy vào
      mesh.userData.targetY = 0.375;
      return;
    }

    // Các ô thường: lún xuống khi nhân vật đứng trên, đàn hồi lại khi rời đi
    const defaultY = 0.375;
    const sinkDepth = 0.16; // Độ lún rõ ràng và đẹp mắt
    mesh.userData.targetY = isSunken ? (defaultY - sinkDepth) : defaultY;
  }

  selectTile(index) {
    const player = this.players[this.currentPlayerIndex];
    if (!player) return;

    if (player.currentTileIndex !== index) {
      if (!this.isAnyPlayerOnTile(player.currentTileIndex, player)) {
        this.setTileSunken(player.currentTileIndex, false);
      }
    }

    player.currentTileIndex = index;
    this.setTileSunken(index, true);

    const targetPos = this.tileCenters[index];
    const mesh = this.tileMeshes[index];
    const surfaceY = mesh ? mesh.position.y + 0.375 : 0.75;
    if (player.group && targetPos) {
      player.group.position.set(targetPos.x + player.offset.x, surfaceY, targetPos.z + player.offset.z);
      player.shadow.position.set(targetPos.x + player.offset.x, surfaceY + 0.01, targetPos.z + player.offset.z);
    }

    this.updateStatusDisplay();
  }

  updateCameraFrustum() {
    const aspect = window.innerWidth / window.innerHeight;
    // Tự động căn chỉnh frustum sao cho bàn cờ luôn hiển thị trọn vẹn, không bị cắt xén
    const effectiveFrustum = aspect >= 1 ? this.frustumSize : this.frustumSize / Math.max(aspect, 0.6);
    this.camera.left = -effectiveFrustum * aspect;
    this.camera.right = effectiveFrustum * aspect;
    this.camera.top = effectiveFrustum;
    this.camera.bottom = -effectiveFrustum;
    this.camera.updateProjectionMatrix();
  }

  updateRollButtonPosition() {
    if (!this.btnRoll || !this.camera) return;
    this.camera.updateMatrixWorld();
    const p = new THREE.Vector3(0, 0.2, 5.4).project(this.camera);
    this.btnRoll.style.left = `${(p.x + 1) * 50}%`;
    this.btnRoll.style.top = `${(1 - p.y) * 50}%`;
  }

  setupEvents() {
    window.addEventListener('resize', () => {
      this.updateCameraFrustum();
      this.updateRollButtonPosition();
      this.updateLiquidationOverlays();
      this.positionBoardSelectBanner(this.tileSelectState?.bannerEl || this.airportSelectState?.bannerEl);
      this.renderer.setSize(window.innerWidth, window.innerHeight);
    });

    document.addEventListener('visibilitychange', () => {
      if (!document.hidden) {
        this._lastRenderTime = 0;
        this.updateRollButtonPosition();
      }
    });

    // Đóng Modal khi bấm phím Escape
    window.addEventListener('keydown', (e) => {
      if (e.key === 'Escape') {
        if (this.tileSelectState) {
          if (!this.canLocalHumanControl(this.tileSelectState.player)) return;
          const cb = this.tileSelectState.onCancel;
          this.exitTileSelectMode();
          if (cb) cb();
          return;
        }
        const assetsOverlay = document.getElementById('assets-modal-overlay');
        if (assetsOverlay && !assetsOverlay.classList.contains('hidden') && !this.pendingLiquidation) {
          this.closeAssetsModal();
          return;
        }
        const overlay = document.getElementById('property-modal-overlay');
        if (overlay && !overlay.classList.contains('hidden')) {
          const cur = this.players[this.currentPlayerIndex];
          if (!this.canLocalHumanControl(cur)) return;
          this.closeModal();
          this.nextTurn();
        }
      }
    });

    // Tương tác trực tiếp trên bàn cờ 3D khi chọn điểm đến từ ô Sân Bay, chọn ô thẻ bài/lễ hội hoặc chọn bán ô đất
    const canvasEl = this.renderer.domElement;
    canvasEl.addEventListener('pointermove', (e) => {
      if (this.liquidationState) {
        if (!this.canLocalHumanControl(this.liquidationState.player)) {
          canvasEl.style.cursor = '';
          return;
        }
        const hitIdx = this.getHitLandTileIndex(e.clientX, e.clientY);
        const isOwned = hitIdx !== null && this.liquidationState.ownedTiles.includes(hitIdx);
        canvasEl.style.cursor = isOwned ? 'pointer' : '';
        return;
      }
      if (this.tileSelectState) {
        if (!this.canLocalHumanControl(this.tileSelectState.player)) {
          canvasEl.style.cursor = '';
          return;
        }
        const hitIdx = this.getHitLandTileIndex(e.clientX, e.clientY);
        const validIdx = (hitIdx !== null && this.tileSelectState.allowedSet.has(hitIdx)) ? hitIdx : null;
        this.setBoardSelectHoverTile(validIdx);
        canvasEl.style.cursor = validIdx !== null ? 'pointer' : '';
        return;
      }
      if (!this.airportSelectState || !this.canLocalHumanControl(this.airportSelectState.player)) {
        canvasEl.style.cursor = '';
        return;
      }
      const hitIdx = this.getHitLandTileIndex(e.clientX, e.clientY);
      this.setAirportHoverTile(hitIdx);
      canvasEl.style.cursor = hitIdx !== null ? 'pointer' : '';
    });

    canvasEl.addEventListener('click', (e) => {
      if (this.liquidationState) {
        if (!this.canLocalHumanControl(this.liquidationState.player)) return;
        const hitIdx = this.getHitLandTileIndex(e.clientX, e.clientY);
        if (hitIdx !== null && this.liquidationState.ownedTiles.includes(hitIdx)) {
          this.toggleLiquidationTile(hitIdx);
        }
        return;
      }
      if (this.tileSelectState) {
        if (!this.canLocalHumanControl(this.tileSelectState.player)) return;
        const hitIdx = this.getHitLandTileIndex(e.clientX, e.clientY);
        if (hitIdx !== null && this.tileSelectState.allowedSet.has(hitIdx)) {
          this.selectBoardTargetTile(hitIdx);
        }
        return;
      }
      if (!this.airportSelectState || !this.canLocalHumanControl(this.airportSelectState.player)) return;
      const hitIdx = this.getHitLandTileIndex(e.clientX, e.clientY);
      if (hitIdx !== null) {
        this.selectAirportDestination(hitIdx);
      }
    });
  }

  // ==========================================
  // 10. LOGIC MUA ĐẤT, NÂNG CẤP & MODAL GIAO DIỆN
  // ==========================================

  // Xử lý sự kiện khi nhân vật dừng chân tại ô
  onPlayerLanded(player, tileIndex) {
    if (this.isGameOver) return;
    const tile = this.tiles[tileIndex];
    if (!tile) {
      this.scheduleNextTurn(600);
      return;
    }

    // 1. Ô Vào Tù (Ô 20) -> Áp giải ngay về Nhà tù Côn Đảo (Ô 10)
    if (tileIndex === 20 || tile.type === 'go_to_jail') {
      this.sendPlayerToJail(player, 'Dừng chân đúng vào ô Vào Tù (Ô 20)');
      return;
    }

    // 2. Ô Nhà tù Côn Đảo (Ô 10) -> Quy tắc Thăm tù (Visitor Fee)
    if (tileIndex === 10 || tile.type === 'jail') {
      if (!player.inJail) {
        // Khách ghé thăm tù
        const prisoners = this.players.filter(p => p !== player && !p.isBankrupt && p.inJail);
        if (prisoners.length > 0) {
          const fee = 50;
          const prisonerNames = prisoners.map(p => `${p.icon} ${p.name}`).join(', ');
          this.requirePaymentOrLiquidate(player, fee, {
            reason: `Phí thăm tù Côn Đảo (${prisonerNames})`,
            creditor: null,
            onPaid: () => {
              player.money -= fee;
              this.showFloatMoney(player.index, `-${this.formatMoney(fee)}`);
              this.playRentSound();
              this.updateFinanceUI();
              this.showToast(`👮 PHÍ THĂM TÙ`, `${player.name} nộp ${this.formatMoney(fee)}`);
              this.scheduleNextTurn(1400);
            }
          });
          return;
        } else {
          this.showToast(`🏰 THĂM CÔN ĐẢO`, `Miễn phí`);
        }
      }
      this.scheduleNextTurn(1400);
      return;
    }

    // 3. Ô 30: Sân Bay Di Sản (Flight Hub) -> Làm tối bàn cờ, sáng các ô đất để chọn trực tiếp trên 3D
    if (tileIndex === 30 || tile.type === 'airport') {
      this.enterAirportSelectMode(player);
      return;
    }

    // 4. Ô 9: Thuế Tài Sản (5% tổng tài sản = tiền mặt + giá trị bất động sản)
    if (tileIndex === 9 || tile.type === 'tax') {
      this.handlePropertyTax(player);
      return;
    }

    // 5. Ô 27: Lễ Hội Di Sản (tăng hệ số thuê +1, tối đa ×3)
    if (tileIndex === 27 || tile.type === 'festival') {
      this.handleFestivalTile(player);
      return;
    }

    // 6. Ô 17: Dịch Chuyển Ngẫu Nhiên (Teleport Portal)
    if (tileIndex === 17 || tile.type === 'teleport') {
      this.handleTeleport(player);
      return;
    }

    // 6b. Ô Thẻ bài: Cơ Hội / Khí Vận / Vận Rủi
    if (tile.type === 'chance' || tile.type === 'fate' || tile.type === 'misfortune') {
      this.handleCardTile(player, tile.type);
      return;
    }

    // 7. Xử lý 4 địa danh đặc biệt (Tam Đảo, Thác Pongour, Mũi Cà Mau, Bà Nà Hills)
    if (tile.group === 'specialPurple') {
      const ownership = this.tileOwnership[tileIndex];
      if (!ownership) {
        // Chưa ai mua: Mở Modal cho mua với giá 500M
        this.showBuySpecialPropertyModal(player, tileIndex);
        return;
      } else if (ownership.owner === player.index) {
        // Sau khi mua, không hiện modal nâng cấp ở các lần sau (tuyệt đối không nâng cấp)
        this.scheduleNextTurn(600);
        return;
      } else {
        // Đất của người khác: Nộp tiền thuê danh thắng
        this.handlePayRent(player, tileIndex);
        return;
      }
    }

    // 4. Chỉ áp dụng logic mua đất/nâng cấp đối với ô địa danh thường (type === 'property')
    if (tile && tile.type === 'property') {
      const ownership = this.tileOwnership[tileIndex];

      if (!ownership) {
        // 1. Ô chưa có chủ: Hiện Modal thông báo thông tin địa danh, Giá mua Cấp 0
        this.showBuyPropertyModal(player, tileIndex);
        return;
      } else if (ownership.owner === player.index) {
        // 2. Ô thuộc sở hữu của chính người chơi:
        if (ownership.level < 4) {
          // Cấp < 4: Hiện Modal nâng cấp
          this.showUpgradePropertyModal(player, tileIndex);
          return;
        } else {
          // Cấp 4 (Biệt thự): không hiện gì lên
          this.scheduleNextTurn(600);
          return;
        }
      } else {
        // 3. Ô thuộc người chơi khác: Nộp tiền thuê & kích hoạt hiệu ứng x2 nếu đủ bộ màu
        this.handlePayRent(player, tileIndex);
        return;
      }
    }

    // Các ô khác: chuyển lượt sau 600ms
    this.scheduleNextTurn(600);
  }

  // Kiểm tra chủ đất có sở hữu trọn bộ 3 ô cùng màu trong nhóm không
  checkColorGroupMonopoly(groupKey, ownerIndex) {
    if (!groupKey || ownerIndex === null || ownerIndex === undefined) return false;
    const groupTiles = this.tiles.filter(t => t.group === groupKey && t.type === 'property');
    return groupTiles.length === 3 && groupTiles.every(t => {
      const o = this.tileOwnership[t.index];
      return o && o.owner === ownerIndex;
    });
  }

  // Tính tiền thuê đất chuẩn xác theo cấp độ, nhân đôi x2 khi đủ bộ màu và nhân hệ số Lễ hội
  calculateRent(tileIndex, ownerIndex = null) {
    const tile = this.tiles[tileIndex];
    if (!tile) return { rent: 0, baseRent: 0, isMonopoly: false, isBlackout: false, festivalMult: 1 };

    const ownership = this.tileOwnership[tileIndex];
    const actualOwner = (ownerIndex !== null && ownerIndex !== undefined) ? ownerIndex : (ownership ? ownership.owner : null);

    if (this.tileBlackoutTurns && this.tileBlackoutTurns[tileIndex] > 0) {
      return {
        rent: 0,
        baseRent: 0,
        isMonopoly: false,
        isBlackout: true,
        festivalMult: 1,
        level: ownership ? ownership.level : 0,
        totalVal: (ownership && ownership.totalValue) || tile.price || 0
      };
    }

    // Tiền thuê cho ô Danh Thắng Đặc Biệt (specialPurple)
    if (tile.group === 'specialPurple') {
      const specialTiles = [7, 15, 25, 35];
      const ownedCount = specialTiles.filter(t => this.tileOwnership[t] && this.tileOwnership[t].owner === actualOwner).length;
      const rentTable = { 1: 100, 2: 250, 3: 500, 4: 1000 };
      const rent = rentTable[ownedCount] || 100;
      return {
        rent,
        baseRent: rent,
        isMonopoly: (ownedCount === 4),
        isBlackout: false,
        festivalMult: 1,
        level: 0,
        totalVal: 500
      };
    }

    if (tile.type !== 'property') return { rent: 0, baseRent: 0, isMonopoly: false, isBlackout: false, festivalMult: 1 };

    const level = ownership ? ownership.level : 0;
    const info = this.getUpgradeInfo(tileIndex);
    const P0 = info ? info.P0 : (tile.price || 0);
    const totalVal = (ownership && ownership.totalValue) ? ownership.totalValue : (info ? info.totalValues[level] : P0);

    let baseRent = 0;
    if (level === 0) {
      baseRent = Math.round(0.1 * P0);
    } else if (level >= 1 && level <= 3) {
      baseRent = Math.round(0.3 * totalVal);
    } else if (level === 4) {
      baseRent = Math.round(0.7 * totalVal);
    }

    const isMonopoly = this.checkColorGroupMonopoly(tile.group, actualOwner);
    const festivalMult = (this.tileFestivalMult && this.tileFestivalMult[tileIndex]) || 1;
    const finalRent = (isMonopoly ? baseRent * 2 : baseRent) * festivalMult;

    return {
      rent: finalRent,
      baseRent,
      isMonopoly,
      isBlackout: false,
      festivalMult,
      level,
      totalVal
    };
  }

  // Xử lý nộp tiền thuê khi dừng chân tại đất của người khác
  handlePayRent(player, tileIndex) {
    const ownership = this.tileOwnership[tileIndex];
    if (!ownership) {
      this.scheduleNextTurn(600);
      return;
    }

    const owner = this.players[ownership.owner];
    const tile = this.tiles[tileIndex] || { name: `Ô ${tileIndex}` };
    const rentCalc = this.calculateRent(tileIndex, ownership.owner);

    if (rentCalc.isBlackout) {
      this.showToast(`⚡ CÚP ĐIỆN`, `${tile.name} miễn tiền thuê`);
      this.scheduleNextTurn(1100);
      return;
    }

    let rent = rentCalc.rent;
    let doubledByMark = false;
    if (player.doubleRentNext && rent > 0) {
      rent *= 2;
      player.doubleRentNext = false;
      doubledByMark = true;
    }

    this.requirePaymentOrLiquidate(player, rent, {
      reason: `Tiền thuê ${tile.name} cho ${owner ? owner.name : 'Chủ nhà'}`,
      creditor: owner || null,
      onPaid: () => {
        player.money -= rent;
        this.updateFinanceUI();
        this.showFloatMoney(player.index, `-${this.formatMoney(rent)}`);
        this.playRentSound();
        if (doubledByMark) {
          this.showToast(`🏴 ĐÁNH DẤU ×2`, `${tile.name}: -${this.formatMoney(rent)}`);
        }

        const finishRentPayment = () => {
          if (owner) {
            owner.money = (owner.money || 0) + rent;
            this.showFloatMoney(owner.index, `+${this.formatMoney(rent)}`);
            this.playBuySound();
          }
          this.updateFinanceUI();

          // Khóa mua lại nếu là Cấp 4 (Chung cư) hoặc đang có Khiên Di Sản
          const buyoutPrice = Math.round((rentCalc.totalVal || tile.price || 0) * 2);
          const isProtectedLevel4 = (ownership.level || 0) >= 4;
          const isShielded = !!(this.tileShield && this.tileShield[tileIndex]);
          const canBuyout = !this.isGameOver && !player.isBankrupt && tile.type === 'property'
            && !isProtectedLevel4 && !isShielded
            && owner && !owner.isBankrupt && owner !== player && buyoutPrice > 0 && player.money >= buyoutPrice;

          if (!isProtectedLevel4 && isShielded && tile.type === 'property' && player.money >= buyoutPrice) {
            this.showToast(`🛡️ KHIÊN DI SẢN`, `${tile.name} được bảo vệ`);
          }

          this.scheduleTurnTask(canBuyout ? 350 : 900, () => {
            if (canBuyout) {
              this.showBuyoutPropertyModal(player, tileIndex, owner, buyoutPrice);
            } else {
              this.nextTurn();
            }
          });
        };

        if (owner && owner !== player && rent > 0) {
          this.animateRentMoneyTransfer(player.index, owner.index, rent, finishRentPayment);
        } else {
          finishRentPayment();
        }
      }
    });
  }

  canLocalHumanControl(player) {
    return !!player && !player.isBot && !player.isBankrupt && this.shouldHandleTurnLocally(player);
  }

  clearPendingTurnTimers() {
    if (this._nextTurnTimer) {
      clearTimeout(this._nextTurnTimer);
      this._nextTurnTimer = null;
    }
    if (this._turnTaskTimer) {
      clearTimeout(this._turnTaskTimer);
      this._turnTaskTimer = null;
    }
    if (this._botActionTimer) {
      clearTimeout(this._botActionTimer);
      this._botActionTimer = null;
    }
  }

  scheduleNextTurn(delayMs = 600) {
    if (this._nextTurnTimer) clearTimeout(this._nextTurnTimer);
    const epoch = this.turnEpoch;
    this._nextTurnTimer = setTimeout(() => {
      this._nextTurnTimer = null;
      if (this.turnEpoch !== epoch || this.isGameOver) return;
      this.nextTurn();
    }, delayMs);
  }

  scheduleTurnTask(delayMs, fn) {
    if (this._turnTaskTimer) clearTimeout(this._turnTaskTimer);
    const epoch = this.turnEpoch;
    this._turnTaskTimer = setTimeout(() => {
      this._turnTaskTimer = null;
      if (this.turnEpoch !== epoch || this.isGameOver) return;
      fn();
    }, delayMs);
  }

  scheduleBotAction(player, delayMs, fn) {
    if (this._botActionTimer) clearTimeout(this._botActionTimer);
    const epoch = this.turnEpoch;
    this._botActionTimer = setTimeout(() => {
      this._botActionTimer = null;
      if (this.turnEpoch !== epoch || this.isGameOver) return;
      if (!player || !player.isBot || player.isBankrupt) return;
      if (this.players[this.currentPlayerIndex] !== player) return;
      if (!this.shouldHandleTurnLocally(player)) return;
      fn();
    }, delayMs);
  }

  syncAllTileSunkenStates() {
    if (!this.tileMeshes) return;
    for (let i = 0; i < 40; i++) {
      this.setTileSunken(i, this.isAnyPlayerOnTile(i));
    }
    this._lastRenderTime = 0;
  }

  snapAllPlayersToTiles() {
    if (!this.players) return;
    this.players.forEach(p => {
      if (!p) return;
      if (p.isBankrupt) {
        if (p.group) p.group.visible = false;
        if (p.shadow) p.shadow.visible = false;
        return;
      }
      if (this.isMoving && this.movingPlayer === p) return;
      const c = this.tileCenters[p.currentTileIndex];
      const m = this.tileMeshes[p.currentTileIndex];
      const tileTop = m ? m.position.y + 0.375 : 0.75;
      if (p.group && c) {
        p.group.visible = true;
        p.group.scale.set(1, 1, 1);
        p.group.rotation.y = 0;
        p.group.position.set(c.x + p.offset.x, tileTop, c.z + p.offset.z);
      }
      if (p.shadow && c) {
        p.shadow.visible = true;
        p.shadow.scale.set(1, 1, 1);
        p.shadow.position.set(c.x + p.offset.x, tileTop + 0.01, c.z + p.offset.z);
      }
    });
    this._lastRenderTime = 0;
  }

  cancelActiveAnimations() {
    this._animToken++;
    if (this._hopTimer) {
      clearTimeout(this._hopTimer);
      this._hopTimer = null;
    }
    this.isRolling = false;
    this.isMoving = false;
    this.movingPlayer = null;
    this.snapAllPlayersToTiles();
    this.syncAllTileSunkenStates();
  }

  resetTransientUIState() {
    this.stopTurnTimer();
    this.pendingLiquidation = null;
    this._jailTurnPendingFor = null;
    const propOverlay = document.getElementById('property-modal-overlay');
    if (propOverlay) propOverlay.classList.add('hidden');
    const jailOverlay = document.getElementById('jail-modal-overlay');
    if (jailOverlay) jailOverlay.classList.add('hidden');
    const assetsOverlay = document.getElementById('assets-modal-overlay');
    if (assetsOverlay) assetsOverlay.classList.add('hidden');

    this.exitAirportSelectMode();
    this.exitTileSelectMode();
    this.exitLiquidationBoardMode();

    document.querySelectorAll('.board-select-banner, .liquidation-tile-badge, .liquidation-debt-banner')
      .forEach(el => el.remove());

    if (document.body.classList.contains('airport-selecting')) {
      this.restoreBoardDimAndHighlight();
    }
  }

  nextTurn() {
    if (this.isGameOver) return;
    this.turnEpoch++;
    this.clearPendingTurnTimers();

    const alivePlayers = this.players.filter(p => !p.isBankrupt);
    if (alivePlayers.length <= 1) {
      if (alivePlayers.length === 1) {
        this.triggerVictory(alivePlayers[0], {
          tag: 'QUÁN QUÂN TỶ PHÚ',
          title: 'QUÁN QUÂN TỶ PHÚ!',
          subtitle: `${alivePlayers[0].name} là tỷ phú duy nhất còn trụ vững trên bàn cờ!`,
          showLandmarks: false
        });
      }
      return;
    }

    const currentPlayer = this.players[this.currentPlayerIndex];
    // Nếu vừa đổ xúc xắc đôi và không bị vào tù / phá sản: Người chơi được tung thêm 1 lượt nữa!
    if (this.lastRollDoubles && currentPlayer && !currentPlayer.isBankrupt && !currentPlayer.inJail && currentPlayer.consecutiveDoubles < 3 && currentPlayer.consecutiveDoubles > 0) {
      this.lastRollDoubles = false;
      this.showToast(`🎲 ĐỔ ĐÔI (${currentPlayer.consecutiveDoubles}/3)`, `${currentPlayer.name} thêm 1 lượt`);
      this.updateStatusDisplay();
      if (this.canLocalHumanControl(currentPlayer)) {
        this.btnRoll.disabled = false;
        this.resetTurnTimer();
      } else {
        this.btnRoll.disabled = true;
        this.stopTurnTimer();
      }
      return;
    }

    this.lastRollDoubles = false;
    if (currentPlayer) currentPlayer.consecutiveDoubles = 0;

    // Bỏ qua toàn bộ người chơi đã phá sản khỏi vòng quay lượt
    let nextIdx = this.currentPlayerIndex;
    for (let step = 0; step < this.players.length; step++) {
      nextIdx = (nextIdx + 1) % this.players.length;
      if (!this.players[nextIdx].isBankrupt) break;
    }

    this.currentPlayerIndex = nextIdx;
    const nextPlayer = this.players[this.currentPlayerIndex];

    // Giảm thời gian cúp điện trên các ô thuộc sở hữu của người vừa tới lượt
    if (nextPlayer && Array.isArray(nextPlayer.properties)) {
      nextPlayer.properties.forEach(id => {
        if (this.tileBlackoutTurns && this.tileBlackoutTurns[id] > 0) {
          this.tileBlackoutTurns[id] -= 1;
          if (this.tileBlackoutTurns[id] === 0) {
            this.refreshTileTexture(id);
          }
        }
      });
    }

    this.updateStatusDisplay();

    // Nếu người chơi tiếp theo đang thụ án trong tù: Gọi xử lý lượt trong tù
    if (nextPlayer.inJail) {
      this.btnRoll.disabled = true;
      this.scheduleJailTurn(nextPlayer);
      return;
    }

    if (this.canLocalHumanControl(nextPlayer)) {
      this.btnRoll.disabled = false;
      this.resetTurnTimer();
    } else {
      this.btnRoll.disabled = true;
      this.stopTurnTimer();
    }
  }

  // Tính toán bảng giá & chi phí nâng cấp theo quy tắc chuẩn:
  // Cấp 0: Giá gốc P0
  // Cấp 1: Phí nâng = 50% Cấp 0 (0.5 * P0). Tổng giá trị = 1.5 * P0
  // Cấp 2: Phí nâng = 50% Cấp 1 (0.75 * P0). Tổng giá trị = 2.25 * P0
  // Cấp 3: Phí nâng = 50% Cấp 2 (1.125 * P0). Tổng giá trị = 3.375 * P0
  // Cấp 4 (Biệt thự): Phí nâng = 100% Cấp 3 (3.375 * P0). Tổng giá trị = 6.75 * P0
  getUpgradeInfo(tileIndex) {
    const tile = this.tiles[tileIndex];
    if (!tile || tile.type !== 'property') return null;

    const P0 = tile.price || 0;
    const ownership = this.tileOwnership[tileIndex];
    const currentLevel = ownership ? ownership.level : -1;

    const stepCost = [
      P0,
      Math.round(0.5 * P0),
      Math.round(0.75 * P0),
      Math.round(1.125 * P0),
      Math.round(3.375 * P0)
    ];

    const totalValues = [
      P0,
      P0 + stepCost[1],
      P0 + stepCost[1] + stepCost[2],
      P0 + stepCost[1] + stepCost[2] + stepCost[3],
      P0 + stepCost[1] + stepCost[2] + stepCost[3] + stepCost[4]
    ];

    const costLevel3Instant = totalValues[3];

    return {
      P0,
      currentLevel,
      stepCost,
      totalValues,
      costLevel3Instant
    };
  }

  populatePropertyModalHeader(player, tile, badgeText, badgeClass, groupText, fallbackIcon = '🏛️') {
    const overlay = document.getElementById('property-modal-overlay');
    if (!overlay) return null;

    const badge = document.getElementById('modal-type-badge');
    badge.textContent = badgeText;
    badge.className = badgeClass;
    document.getElementById('modal-player-icon').textContent = player.icon;
    document.getElementById('modal-player-name').textContent = player.name;
    document.getElementById('modal-player-money').textContent = this.formatMoney(player.money);
    document.getElementById('modal-tile-icon').textContent = tile.icon || fallbackIcon;
    document.getElementById('modal-tile-name').textContent = tile.name;
    document.getElementById('modal-tile-group').textContent = groupText;
    document.getElementById('modal-tile-desc').textContent = tile.desc || '';

    return {
      overlay,
      bodyContent: document.getElementById('modal-body-content'),
      footerActions: document.getElementById('modal-footer-actions')
    };
  }

  getPlayerTheme(player) {
    const themes = [
      { light: '#38bdf8', dark: '#0284c7', headerBg: 'linear-gradient(180deg, #38bdf8 0%, #0284c7 100%)' }, // Xanh dương
      { light: '#ffa726', dark: '#d35400', headerBg: 'linear-gradient(180deg, #ffa726 0%, #e65100 100%)' }, // Cam
      { light: '#4cd137', dark: '#1e8449', headerBg: 'linear-gradient(180deg, #34d399 0%, #059669 100%)' }, // Xanh lá
      { light: '#b366ff', dark: '#7e22ce', headerBg: 'linear-gradient(180deg, #a855f7 0%, #7e22ce 100%)' }  // Tím
    ];
    const themeIdx = typeof player?.themeIndex === 'number' ? player.themeIndex : (player?.index ?? 0);
    return themes[((themeIdx % 4) + 4) % 4] || themes[0];
  }

  getIsometricBuildingShapes(tier, theme) {
    const polys = [];
    const lines = [];
    const pushHouse = (tx, ty, s = 1) => {
      const m = (pts) => pts.map(([x, y]) => [tx + x * s, ty + y * s]);
      polys.push(
        { pts: m([[0, 12], [-14, 5], [-14, -7], [0, 0]]), fill: '#f3f5f8' },
        { pts: m([[0, 12], [14, 5], [14, -7], [0, 0]]), fill: '#dce3ec' },
        { pts: m([[0, -16], [-16, -7], [0, 1]]), fill: theme.light },
        { pts: m([[0, -16], [16, -7], [0, 1]]), fill: theme.dark },
        { pts: m([[-8, 2], [-4, 4], [-4, 9], [-8, 7]]), fill: '#46334a' },
        { pts: m([[5, 1], [10, -1], [10, 3], [5, 5]]), fill: '#5e4b63' }
      );
    };

    if (tier === 0) {
      polys.push(
        { pts: [[52, 51], [64, 57], [52, 63], [40, 57]], fill: '#ffffff', stroke: theme.dark, lw: 1.6 },
        { pts: [[52, 33], [69, 38], [52, 44]], fill: theme.light }
      );
      lines.push({ x1: 52, y1: 57, x2: 52, y2: 33, stroke: theme.dark, lw: 2.4 });
    } else if (tier === 1) {
      pushHouse(52, 54, 1.05);
    } else if (tier === 2) {
      pushHouse(62, 46, 0.85);
      pushHouse(42, 56, 0.9);
    } else if (tier === 3) {
      const m = (pts) => pts.map(([x, y]) => [52 + x, 32 + y]);
      polys.push(
        { pts: m([[0, 24], [-12, 18], [-12, -8], [0, -2]]), fill: '#f3f5f8' },
        { pts: m([[0, 24], [12, 18], [12, -8], [0, -2]]), fill: '#dce3ec' },
        { pts: m([[0, -14], [-14, -8], [0, -2]]), fill: theme.light },
        { pts: m([[0, -14], [14, -8], [0, -2]]), fill: theme.dark },
        { pts: m([[-8, 1], [-5, 2.5], [-5, 6.5], [-8, 5]]), fill: '#5e4b63' },
        { pts: m([[4, 5], [7, 3.5], [7, 7.5], [4, 9]]), fill: '#5e4b63' }
      );
      pushHouse(66, 53, 0.78);
      pushHouse(40, 56, 0.82);
    } else {
      // Chung cư cao tầng isometric (khối đế thương mại rộng + tháp 4 tầng cửa sổ), chân đế tại y=67
      const m = (pts) => pts.map(([x, y]) => [52 + x, 67 + y]);
      const isoRect = (x0, x1, yOff, h, dir) => {
        const slope = dir === -1 ? 0.5 : -0.5;
        return m([
          [x0, yOff + x0 * slope],
          [x1, yOff + x1 * slope],
          [x1, yOff + x1 * slope - h],
          [x0, yOff + x0 * slope - h]
        ]);
      };

      polys.push(
        // Khối đế tầng trệt rộng hơn
        { pts: m([[0, 0], [-22, -11], [-22, -25], [0, -14]]), fill: '#f1f5f9' },
        { pts: m([[0, 0], [22, -11], [22, -25], [0, -14]]), fill: '#d5dee8' },
        { pts: m([[0, -14], [-22, -25], [0, -36], [22, -25]]), fill: '#ffffff' },
        // Viền màu người chơi trên mái khối đế
        { pts: isoRect(-22, 0, -14, 2.6, -1), fill: theme.light },
        { pts: isoRect(0, 22, -14, 2.6, 1), fill: theme.dark },
        // Sảnh cửa kính tầng trệt + mái hiên màu người chơi
        { pts: isoRect(-14.5, -7, 0, 8.8, -1), fill: '#334155' },
        { pts: isoRect(-15.8, -5.8, -8.8, 2.2, -1), fill: theme.light },
        { pts: isoRect(4, 10, -2.8, 6.2, 1), fill: '#475569' },
        { pts: isoRect(12.5, 18.5, -2.8, 6.2, 1), fill: '#475569' },

        // Tháp căn hộ cao tầng ở giữa
        { pts: m([[0, -17], [-16, -25], [-16, -57], [0, -49]]), fill: '#f8fafc' },
        { pts: m([[0, -17], [16, -25], [16, -57], [0, -49]]), fill: '#dde4ec' },
        // Mái bằng & dải vương miện màu người chơi quanh đỉnh tháp
        { pts: m([[0, -49], [-16, -57], [0, -65], [16, -57]]), fill: '#e2e8f0' },
        { pts: isoRect(-16.2, 0, -45.2, 3.8, -1), fill: theme.light },
        { pts: isoRect(0, 16.2, -45.2, 3.8, 1), fill: theme.dark },

        // Tum thang máy trên sân thượng
        { pts: m([[0, -52], [-6, -55], [-6, -60.5], [0, -57.5]]), fill: '#f8fafc' },
        { pts: m([[0, -52], [6, -55], [6, -60.5], [0, -57.5]]), fill: '#cbd5e1' },
        { pts: m([[0, -57.5], [-6, -60.5], [0, -63.5], [6, -60.5]]), fill: theme.light }
      );

      // 4 tầng cửa sổ đôi gọn gàng trên cả 2 mặt tháp chung cư
      [-21, -27.5, -34, -40.5].forEach(yBase => {
        polys.push(
          { pts: isoRect(-12.5, -9, yBase, 4.2, -1), fill: '#475569' },
          { pts: isoRect(-6.5, -3, yBase, 4.2, -1), fill: '#475569' },
          { pts: isoRect(3, 6.5, yBase, 4.2, 1), fill: '#475569' },
          { pts: isoRect(9, 12.5, yBase, 4.2, 1), fill: '#475569' }
        );
      });
    }
    return { polys, lines };
  }

  getBuildTierSvg(tier, theme) {
    const { polys, lines } = this.getIsometricBuildingShapes(tier, theme);
    const grassBase = `
      <polygon points="52,40 96,60 52,80 8,60" fill="#b4df56"/>
      <polygon points="8,60 52,80 52,85 8,65" fill="#89b533"/>
      <polygon points="96,60 52,80 52,85 96,65" fill="#6f9725"/>
    `;
    const polySvg = polys.map(p => {
      const pts = p.pts.map(([x, y]) => `${x.toFixed(1)},${y.toFixed(1)}`).join(' ');
      const stroke = p.stroke ? ` stroke="${p.stroke}" stroke-width="${p.lw || 1.5}"` : '';
      return `<polygon points="${pts}" fill="${p.fill}"${stroke}/>`;
    }).join('');
    const lineSvg = lines.map(l =>
      `<line x1="${l.x1}" y1="${l.y1}" x2="${l.x2}" y2="${l.y2}" stroke="${l.stroke}" stroke-width="${l.lw}" stroke-linecap="round"/>`
    ).join('');
    return `<svg viewBox="0 0 104 88" aria-hidden="true">${grassBase}${polySvg}${lineSvg}</svg>`;
  }

  renderBuildPropertyModal(player, tileIndex, isUpgrade) {
    const tile = this.tiles[tileIndex];
    const info = this.getUpgradeInfo(tileIndex);
    if (!tile || !info) {
      this.nextTurn();
      return;
    }

    const overlay = document.getElementById('property-modal-overlay');
    const modalEl = document.getElementById('property-modal');
    const closeX = document.getElementById('btn-modal-close-x');
    const bodyContent = document.getElementById('modal-body-content');
    const footerActions = document.getElementById('modal-footer-actions');
    if (!overlay || !modalEl) return;

    const theme = this.getPlayerTheme(player);
    modalEl.classList.remove('buyout-compact');
    modalEl.classList.add('build-modal');
    modalEl.style.setProperty('--build-header-bg', theme.headerBg);
    if (closeX) closeX.classList.remove('hidden');
    document.getElementById('modal-tile-name').textContent = tile.name;

    const curLvl = info.currentLevel;
    const nextLvl = isUpgrade ? curLvl + 1 : 0;
    const tiers = (isUpgrade && curLvl === 3) ? [0, 1, 2, 4] : [0, 1, 2, 3];
    const tierNames = { 0: 'Đất trống', 1: 'Nhà 1', 2: 'Nhà 2', 3: 'Nhà 3', 4: 'Chung cư' };
    const getTierCost = (lvl) => isUpgrade ? info.stepCost[lvl] : info.totalValues[lvl];
    let selectedTier = isUpgrade
      ? nextLvl
      : ([3, 2, 1, 0].find(lvl => player.money >= getTierCost(lvl)) ?? 0);

    bodyContent.innerHTML = `
      <div class="build-tiers-grid">
        ${tiers.map(lvl => {
          const isOwned = isUpgrade && lvl <= curLvl;
          const isLocked = isUpgrade && lvl > nextLvl;
          const canAfford = player.money >= getTierCost(lvl);
          const isDisabled = isOwned || isLocked || !canAfford;
          const isChecked = isOwned || lvl === selectedTier;
          return `
            <div class="build-tier-card ${lvl === selectedTier ? 'selected' : ''} ${isOwned ? 'owned' : ''} ${isDisabled ? 'disabled' : ''}" data-tier="${lvl}">
              <div class="build-tier-art">${this.getBuildTierSvg(lvl, theme)}</div>
              <div class="build-tier-label-row">
                <span class="build-tier-name">${tierNames[lvl]}</span>
                <span class="build-tier-check">${isChecked ? '✓' : ''}</span>
              </div>
            </div>
          `;
        }).join('')}
      </div>
    `;

    footerActions.innerHTML = `<button id="btn-modal-action" class="btn-build-buy"></button>`;
    const btnAction = document.getElementById('btn-modal-action');
    const cards = bodyContent.querySelectorAll('.build-tier-card');

    const syncState = () => {
      const cost = getTierCost(selectedTier);
      const canAfford = player.money >= cost;
      const actionVerb = isUpgrade ? 'NÂNG CẤP VỚI GIÁ' : 'MUA VỚI GIÁ';
      btnAction.disabled = !canAfford;
      btnAction.innerHTML = canAfford
        ? `<span>${actionVerb} ${this.formatMoney(cost)}</span><span>💵</span>`
        : `<span>KHÔNG ĐỦ TIỀN (${this.formatMoney(cost)})</span>`;

      cards.forEach(card => {
        const lvl = parseInt(card.getAttribute('data-tier'), 10);
        const isOwned = isUpgrade && lvl <= curLvl;
        const isSelected = lvl === selectedTier;
        card.classList.toggle('selected', isSelected);
        card.querySelector('.build-tier-check').textContent = (isOwned || isSelected) ? '✓' : '';
      });
    };

    if (!isUpgrade) {
      cards.forEach(card => {
        const lvl = parseInt(card.getAttribute('data-tier'), 10);
        if (player.money >= getTierCost(lvl)) {
          card.addEventListener('click', () => {
            selectedTier = lvl;
            syncState();
          });
        }
      });
    }

    syncState();

    let handled = false;
    btnAction.onclick = () => {
      if (handled || !this.canLocalHumanControl(player)) return;
      handled = true;
      this.closeModal();
      if (isUpgrade) {
        this.upgradeProperty(player, tileIndex);
      } else {
        this.buyProperty(player, tileIndex, selectedTier);
      }
    };

    if (closeX) {
      closeX.onclick = () => {
        if (handled || !this.canLocalHumanControl(player)) return;
        handled = true;
        this.closeModal();
        this.nextTurn();
      };
    }

    overlay.classList.remove('hidden');
    this.resetTurnTimer();
  }

  // Hiển thị Modal Mua Đất Trống (Hỗ trợ Đất trống, Nhà 1, Nhà 2, Nhà 3)
  showBuyPropertyModal(player, tileIndex) {
    if (!this.shouldHandleTurnLocally(player)) return;
    const info = this.getUpgradeInfo(tileIndex);
    if (!info || player.money < info.P0) {
      this.scheduleNextTurn(600);
      return;
    }
    if (player.isBot) {
      this.scheduleBotAction(player, 650, () => {
        const tier = [3, 2, 1, 0].find(lvl =>
          player.money >= info.totalValues[lvl]
          && (lvl === 0 ? player.money >= 1400 : (player.money - info.totalValues[lvl]) >= 1200)
        );
        if (tier !== undefined) {
          this.buyProperty(player, tileIndex, tier);
        } else {
          this.nextTurn();
        }
      });
      return;
    }
    this.renderBuildPropertyModal(player, tileIndex, false);
  }

  // Hiển thị Modal Nâng Cấp Bất Động Sản (Tối đa 1 cấp khi vào đất của mình)
  showUpgradePropertyModal(player, tileIndex) {
    if (!this.shouldHandleTurnLocally(player)) return;
    const info = this.getUpgradeInfo(tileIndex);
    const nextCost = info ? info.stepCost[info.currentLevel + 1] : Infinity;
    if (!info || info.currentLevel >= 4 || player.money < nextCost) {
      this.scheduleNextTurn(600);
      return;
    }
    if (player.isBot) {
      this.scheduleBotAction(player, 650, () => {
        if (player.money >= nextCost && player.money >= 1400) {
          this.upgradeProperty(player, tileIndex);
        } else {
          this.nextTurn();
        }
      });
      return;
    }
    this.renderBuildPropertyModal(player, tileIndex, true);
  }

  // Hiển thị Modal Mua Lại Nhà Của Người Khác (bố cục đơn giản giống bảng mua nhà)
  showBuyoutPropertyModal(player, tileIndex, owner, buyoutPrice) {
    if (!this.shouldHandleTurnLocally(player)) return;
    const tile = this.tiles[tileIndex];
    const ownership = this.tileOwnership[tileIndex];
    if (!tile || !ownership || !owner || player.money < buyoutPrice) {
      this.nextTurn();
      return;
    }
    if (player.isBot) {
      this.scheduleBotAction(player, 650, () => {
        if (player.money >= buyoutPrice && player.money >= 1400) {
          this.buyoutProperty(player, tileIndex, buyoutPrice);
        } else {
          this.nextTurn();
        }
      });
      return;
    }

    const overlay = document.getElementById('property-modal-overlay');
    const modalEl = document.getElementById('property-modal');
    const closeX = document.getElementById('btn-modal-close-x');
    const bodyContent = document.getElementById('modal-body-content');
    const footerActions = document.getElementById('modal-footer-actions');
    if (!overlay || !modalEl) {
      this.nextTurn();
      return;
    }

    const theme = this.getPlayerTheme(player);
    const tierNames = { 0: 'Đất trống', 1: 'Nhà 1', 2: 'Nhà 2', 3: 'Nhà 3', 4: 'Chung cư' };
    const level = ownership.level || 0;

    modalEl.classList.add('build-modal', 'buyout-compact');
    modalEl.style.setProperty('--build-header-bg', theme.headerBg);
    if (closeX) closeX.classList.remove('hidden');
    document.getElementById('modal-tile-name').textContent = tile.name;

    bodyContent.innerHTML = `
      <div class="buyout-card-wrap">
        <div class="build-tier-card selected">
          <div class="build-tier-art">${this.getBuildTierSvg(level, theme)}</div>
          <div class="build-tier-label-row">
            <span class="build-tier-name">${tierNames[level] || 'Nhà'}</span>
            <span class="build-tier-check">✓</span>
          </div>
        </div>
        <div class="buyout-owner-note">Mua lại từ ${owner.icon} ${owner.name}</div>
      </div>
    `;

    footerActions.innerHTML = `
      <button id="btn-modal-action" class="btn-build-buy">
        <span>MUA LẠI VỚI GIÁ ${this.formatMoney(buyoutPrice)}</span><span>💵</span>
      </button>
    `;

    let handled = false;
    document.getElementById('btn-modal-action').onclick = () => {
      if (handled || !this.canLocalHumanControl(player)) return;
      handled = true;
      this.closeModal();
      this.buyoutProperty(player, tileIndex, buyoutPrice);
    };

    if (closeX) {
      closeX.onclick = () => {
        if (handled || !this.canLocalHumanControl(player)) return;
        handled = true;
        this.closeModal();
        this.nextTurn();
      };
    }

    overlay.classList.remove('hidden');
    this.resetTurnTimer();
  }

  // Thực hiện mua lại bất động sản từ người chơi khác
  buyoutProperty(player, tileIndex, buyoutPrice) {
    const ownership = this.tileOwnership[tileIndex];
    const tile = this.tiles[tileIndex];
    const info = this.getUpgradeInfo(tileIndex);
    if (!ownership || !tile || !info || player.money < buyoutPrice) {
      this.nextTurn();
      return;
    }

    const oldOwner = this.players[ownership.owner];
    const level = ownership.level || 0;

    player.money -= buyoutPrice;
    if (oldOwner && oldOwner !== player) {
      oldOwner.money = (oldOwner.money || 0) + buyoutPrice;
      oldOwner.properties = (oldOwner.properties || []).filter(id => id !== tileIndex);
      this.showFloatMoney(oldOwner.index, `+${this.formatMoney(buyoutPrice)}`);
    }

    if (!player.properties.includes(tileIndex)) {
      player.properties.push(tileIndex);
    }

    this.tileOwnership[tileIndex] = {
      owner: player.index,
      level,
      totalValue: info.totalValues[level] ?? info.P0
    };

    this.playBuySound();
    this.showFloatMoney(player.index, `-${this.formatMoney(buyoutPrice)}`);
    this.updateTileBuildingMesh(tileIndex, player.index, level);
    this.refreshGroupTileTextures(tileIndex);
    this.updateFinanceUI();
    this.showToast(`🤝 MUA LẠI`, `${player.name} • ${tile.name} (-${this.formatMoney(buyoutPrice)})`);

    if (this.checkMonopolyVictory(player)) return;
    this.scheduleNextTurn(700);
  }

  closeModal() {
    this.stopTurnTimer();
    const overlay = document.getElementById('property-modal-overlay');
    if (overlay) {
      overlay.classList.add('hidden');
    }
  }

  // Hiển thị Modal Mua Ô Đặc Biệt (Tam Đảo, Thác Pongour, Mũi Cà Mau, Bà Nà Hills)
  showBuySpecialPropertyModal(player, tileIndex) {
    if (!this.shouldHandleTurnLocally(player)) return;
    const tile = this.tiles[tileIndex];
    const price = tile ? (tile.price || 500) : Infinity;
    if (!tile || player.money < price) {
      this.scheduleNextTurn(600);
      return;
    }
    if (player.isBot) {
      this.scheduleBotAction(player, 650, () => {
        if (player.money >= price && player.money >= 1400) {
          this.buySpecialProperty(player, tileIndex);
        } else {
          this.nextTurn();
        }
      });
      return;
    }

    const overlay = document.getElementById('property-modal-overlay');
    const modalEl = document.getElementById('property-modal');
    const closeX = document.getElementById('btn-modal-close-x');
    const bodyContent = document.getElementById('modal-body-content');
    const footerActions = document.getElementById('modal-footer-actions');
    if (!overlay || !modalEl) return;

    modalEl.classList.remove('buyout-compact');
    modalEl.classList.add('build-modal');
    modalEl.style.setProperty('--build-header-bg', 'linear-gradient(180deg, #a855f7 0%, #7e22ce 100%)');
    if (closeX) closeX.classList.remove('hidden');
    document.getElementById('modal-tile-name').textContent = tile.name;

    const specialTiles = [
      { index: 7, name: 'Tam Đảo', icon: '⛰️' },
      { index: 15, name: 'Thác Pongour', icon: '🌊' },
      { index: 25, name: 'Mũi Cà Mau', icon: '🧭' },
      { index: 35, name: 'Bà Nà Hills', icon: '🏰' }
    ];

    const currentOwnedCount = specialTiles.filter(st => this.tileOwnership[st.index]?.owner === player.index).length;

    bodyContent.innerHTML = `
      <div class="build-tiers-grid">
        ${specialTiles.map(st => {
          const isOwned = this.tileOwnership[st.index]?.owner === player.index;
          const isCurrent = (st.index === tileIndex);
          const isChecked = isOwned || isCurrent;
          return `
            <div class="build-tier-card ${isCurrent ? 'selected' : ''} ${isOwned ? 'owned' : ''} ${!isCurrent ? 'disabled' : ''}">
              <div class="special-col-art">${st.icon}</div>
              <div class="build-tier-label-row">
                <span class="build-tier-name">${st.name}</span>
                <span class="build-tier-check">${isChecked ? '✓' : ''}</span>
              </div>
            </div>
          `;
        }).join('')}
      </div>
      <div class="special-mini-note">⚡ Đủ 4 danh thắng = Thắng ngay (${currentOwnedCount}/4)</div>
    `;

    footerActions.innerHTML = `
      <button id="btn-modal-action" class="btn-build-buy">
        <span>MUA VỚI GIÁ ${this.formatMoney(price)}</span><span>💵</span>
      </button>
    `;

    let handled = false;
    document.getElementById('btn-modal-action').onclick = () => {
      if (handled || !this.canLocalHumanControl(player)) return;
      handled = true;
      this.closeModal();
      this.buySpecialProperty(player, tileIndex);
    };

    if (closeX) {
      closeX.onclick = () => {
        if (handled || !this.canLocalHumanControl(player)) return;
        handled = true;
        this.closeModal();
        this.nextTurn();
      };
    }

    overlay.classList.remove('hidden');
    this.resetTurnTimer();
  }

  // Thực hiện mua ô Đặc Biệt
  buySpecialProperty(player, tileIndex) {
    const tile = this.tiles[tileIndex];
    const cost = tile?.price || 500;

    if (player.money < cost) {
      this.nextTurn();
      return;
    }

    player.money -= cost;
    if (!player.properties.includes(tileIndex)) {
      player.properties.push(tileIndex);
    }

    this.tileOwnership[tileIndex] = {
      owner: player.index,
      level: 0,
      totalValue: cost
    };

    this.playBuySound();
    this.showFloatMoney(player.index, `-${this.formatMoney(cost)}`);
    this.updateTileBuildingMesh(tileIndex, player.index, 0);
    this.updateFinanceUI();

    if (this.checkMonopolyVictory(player)) return;

    this.scheduleNextTurn(700);
  }

  // Kích hoạt Chiến Thắng (dùng chung cho Thắng Đột Tử 4 Danh Thắng & Quán Quân Tỷ Phú cuối cùng)
  triggerVictory(player, {
    tag = 'VÔ ĐỊCH BÀN CỜ',
    title = 'CHIẾN THẮNG ĐỘT TỬ!',
    subtitle = 'Người chơi đã sở hữu trọn vẹn 4 Danh thắng Đất Việt!',
    showLandmarks = true
  } = {}) {
    this.isGameOver = true;
    this.turnEpoch++;
    this.clearPendingTurnTimers();
    this.resetTransientUIState();
    this.cancelActiveAnimations();
    if (this.matchTimerInterval) {
      clearInterval(this.matchTimerInterval);
      this.matchTimerInterval = null;
    }
    this.updateFinanceUI();
    if (this.btnRoll) {
      this.btnRoll.disabled = true;
      this.btnRoll.textContent = 'KẾT THÚC';
    }

    // Âm thanh reo hò chiến thắng
    this.playCheerSound();

    // Bắn pháo hoa rực rỡ toàn màn hình (confetti.min.js)
    if (window.confetti) {
      window.confetti({
        particleCount: 160,
        spread: 120,
        origin: { y: 0.6 },
        zIndex: 99999
      });

      const duration = 6 * 1000;
      const animationEnd = Date.now() + duration;
      const confettiInterval = setInterval(() => {
        const timeLeft = animationEnd - Date.now();
        if (timeLeft <= 0) {
          clearInterval(confettiInterval);
          return;
        }
        window.confetti({
          particleCount: 7,
          angle: 60,
          spread: 60,
          origin: { x: 0, y: 0.75 },
          zIndex: 99999
        });
        window.confetti({
          particleCount: 7,
          angle: 120,
          spread: 60,
          origin: { x: 1, y: 0.75 },
          zIndex: 99999
        });
      }, 180);
    }

    // Hiển thị Modal Chiến Thắng
    const victoryOverlay = document.getElementById('victory-modal-overlay');
    const tagEl = document.getElementById('victory-tag');
    const titleEl = document.getElementById('victory-title');
    const subtitleEl = document.getElementById('victory-subtitle');
    const landmarksEl = document.getElementById('victory-landmarks-showcase');
    const avatarEl = document.getElementById('victory-player-avatar');
    const nameEl = document.getElementById('victory-player-name');
    const statEl = document.getElementById('victory-player-stat');
    const btnRestart = document.getElementById('btn-restart-game');

    if (tagEl) tagEl.textContent = tag;
    if (titleEl) titleEl.textContent = `🏆 ${title}`;
    if (subtitleEl) subtitleEl.textContent = subtitle;
    if (landmarksEl) landmarksEl.classList.toggle('hidden', !showLandmarks);

    if (avatarEl) {
      avatarEl.textContent = player.icon;
      avatarEl.style.borderColor = player.color || '#f59e0b';
    }
    if (nameEl) {
      nameEl.textContent = player.name;
      nameEl.style.color = '#2b241d';
    }
    if (statEl) {
      statEl.textContent = `${this.formatMoney(player.netWorth)} 💵`;
    }

    if (btnRestart) {
      btnRestart.onclick = () => {
        window.location.reload();
      };
    }

    if (victoryOverlay) {
      victoryOverlay.classList.remove('hidden');
    }
  }

  // Thực hiện giao dịch mua đất
  buyProperty(player, tileIndex, targetLevel = 0) {
    const info = this.getUpgradeInfo(tileIndex);
    if (!info) {
      this.nextTurn();
      return;
    }

    const level = Math.max(0, Math.min(3, targetLevel || 0));
    const cost = info.totalValues[level] ?? info.P0;

    if (player.money < cost) {
      this.nextTurn();
      return;
    }

    player.money -= cost;
    if (!player.properties.includes(tileIndex)) {
      player.properties.push(tileIndex);
    }

    this.tileOwnership[tileIndex] = {
      owner: player.index,
      level: level,
      totalValue: cost
    };

    this.playBuySound();
    this.showFloatMoney(player.index, `-${this.formatMoney(cost)}`);
    this.updateTileBuildingMesh(tileIndex, player.index, level);
    this.refreshGroupTileTextures(tileIndex);
    this.updateFinanceUI();

    if (this.checkMonopolyVictory(player)) return;

    this.scheduleNextTurn(700);
  }

  // Thực hiện nâng cấp 1 cấp
  upgradeProperty(player, tileIndex) {
    const ownership = this.tileOwnership[tileIndex];
    const info = this.getUpgradeInfo(tileIndex);
    if (!ownership || !info || ownership.level >= 4) {
      this.nextTurn();
      return;
    }

    const nextLevel = ownership.level + 1;
    const fee = info.stepCost[nextLevel];
    const newTotal = info.totalValues[nextLevel];

    if (player.money < fee) {
      this.nextTurn();
      return;
    }

    player.money -= fee;
    ownership.level = nextLevel;
    ownership.totalValue = newTotal;

    this.playUpgradeSound();

    if (nextLevel === 4) {
      if (window.confetti) {
        window.confetti({
          particleCount: 110,
          spread: 80,
          origin: { y: 0.55 }
        });
      }
      this.playCheerSound();
    }

    this.showFloatMoney(player.index, `-${this.formatMoney(fee)}`);
    this.updateTileBuildingMesh(tileIndex, player.index, nextLevel);
    this.refreshGroupTileTextures(tileIndex);
    this.updateFinanceUI();

    this.scheduleNextTurn(800);
  }

  // ==========================================
  // 11. ĐỒ HỌA 2D ISOMETRIC SPRITE: DẢI VIỀN & CÔNG TRÌNH THEO MÀU NGƯỜI CHƠI
  // ==========================================

  getBuildingAssets() {
    if (this._buildingAssets) return this._buildingAssets;
    this._buildingAssets = {
      ribbonMats: {},
      spriteMats: {}
    };
    return this._buildingAssets;
  }

  getBuildingSpriteMaterial(player, level) {
    const assets = this.getBuildingAssets();
    const themeIdx = typeof player?.themeIndex === 'number' ? player.themeIndex : (player?.index ?? 0);
    const key = `${themeIdx}_${level}`;
    if (assets.spriteMats[key]) return assets.spriteMats[key];

    const theme = this.getPlayerTheme(player);
    const { polys, lines } = this.getIsometricBuildingShapes(level, theme);

    const w = 512, h = 432;
    const canvas = document.createElement('canvas');
    canvas.width = w;
    canvas.height = h;
    const ctx = canvas.getContext('2d');
    ctx.scale(w / 104, h / 88);

    polys.forEach(p => {
      ctx.beginPath();
      p.pts.forEach(([x, y], idx) => (idx === 0 ? ctx.moveTo(x, y) : ctx.lineTo(x, y)));
      ctx.closePath();
      ctx.fillStyle = p.fill;
      ctx.fill();
      if (p.stroke) {
        ctx.strokeStyle = p.stroke;
        ctx.lineWidth = p.lw || 1.5;
        ctx.stroke();
      }
    });

    lines.forEach(l => {
      ctx.beginPath();
      ctx.moveTo(l.x1, l.y1);
      ctx.lineTo(l.x2, l.y2);
      ctx.strokeStyle = l.stroke;
      ctx.lineWidth = l.lw;
      ctx.lineCap = 'round';
      ctx.stroke();
    });

    const tex = new THREE.CanvasTexture(canvas);
    tex.minFilter = THREE.LinearFilter;
    tex.magFilter = THREE.LinearFilter;
    tex.encoding = THREE.sRGBEncoding;
    const mat = new THREE.SpriteMaterial({
      map: tex,
      transparent: true,
      depthTest: true,
      depthWrite: false
    });
    assets.spriteMats[key] = mat;
    return mat;
  }

  removeBuildingGroup(tileMesh) {
    if (!tileMesh || !tileMesh.userData.buildingGroup) return;
    const group = tileMesh.userData.buildingGroup;
    group.traverse(child => {
      if (child.userData && child.userData.disposeGeo && child.geometry) {
        child.geometry.dispose();
      }
      if (child.userData && child.userData.disposeMatOnly && child.material) {
        child.material.dispose();
      }
    });
    tileMesh.remove(group);
    tileMesh.userData.buildingGroup = null;
  }

  // Dải viền màu người chơi sở hữu (vật liệu riêng từng ô để làm tối độc lập khi chọn ô)
  createOwnerRibbonMesh(player, edge, tileW, tileH) {
    const ribbonMat = new THREE.MeshLambertMaterial({
      color: player.color,
      emissive: player.color,
      emissiveIntensity: 0.2
    });
    ribbonMat.userData = { origColor: player.color };

    const ribbonGroup = new THREE.Group();
    let geo, posX = 0, posZ = 0;
    if (edge === 'top' || edge === 'bottom') {
      geo = new THREE.BoxGeometry(tileW * 0.94, 0.05, 0.16);
      posZ = (edge === 'top') ? -(tileH / 2 - 0.11) : (tileH / 2 - 0.11);
    } else {
      geo = new THREE.BoxGeometry(0.16, 0.05, tileH * 0.94);
      posX = (edge === 'left') ? -(tileW / 2 - 0.11) : (tileW / 2 - 0.11);
    }

    const mesh = new THREE.Mesh(geo, ribbonMat);
    mesh.position.set(posX, 0.025, posZ);
    mesh.userData.disposeGeo = true;
    mesh.userData.disposeMatOnly = true;
    ribbonGroup.add(mesh);
    return ribbonGroup;
  }

  // Cập nhật công trình 2D isometric sprite nhẹ lên mặt ô cờ
  updateTileBuildingMesh(tileIndex, ownerIndex, level) {
    const tileMesh = this.tileMeshes[tileIndex];
    const tile = this.tiles[tileIndex];
    const player = this.players[ownerIndex];
    if (!tileMesh || !tile || !player) return;

    this.removeBuildingGroup(tileMesh);

    const dim = this.tileDimensions[tileIndex];
    const gap = 0.08;
    const meshW = dim.w - gap;
    const meshH = dim.h - gap;
    const edge = tile.edge;

    const buildingGroup = new THREE.Group();
    buildingGroup.position.set(0, 0.375, 0);

    // 1. Dải viền màu người chơi sở hữu
    buildingGroup.add(this.createOwnerRibbonMesh(player, edge, meshW, meshH));

    // 2. Sprite 2D góc nhìn isometric (nhẹ, không lag, clone material để làm tối độc lập theo từng ô)
    const sprite = new THREE.Sprite(this.getBuildingSpriteMaterial(player, level).clone());
    sprite.userData.disposeMatOnly = true;
    sprite.center.set(0.5, 0.27);
    sprite.renderOrder = 500;

    let posX = 0, posZ = 0;
    if (edge === 'top') posZ = -(meshH * 0.22);
    else if (edge === 'bottom') posZ = +(meshH * 0.22);
    else if (edge === 'left') posX = -(meshW * 0.22);
    else if (edge === 'right') posX = +(meshW * 0.22);
    sprite.position.set(posX, 0.02, posZ);

    const baseScale = level === 0 ? [3.10, 2.62] : (level === 4 ? [5.20, 4.40] : [4.25, 3.60]);
    buildingGroup.add(sprite);

    tileMesh.add(buildingGroup);
    tileMesh.userData.buildingGroup = buildingGroup;

    // Hiệu ứng Pop-in nảy nhẹ ngay tại chỗ đứng của công trình
    sprite.scale.set(baseScale[0] * 0.1, baseScale[1] * 0.1, 1);
    this.activePopAnimations++;
    const startTime = performance.now();
    const animPop = (now) => {
      if (tileMesh.userData.buildingGroup !== buildingGroup || this.isGameOver) {
        this.activePopAnimations = Math.max(0, this.activePopAnimations - 1);
        return;
      }
      const p = Math.min((now - startTime) / 360, 1);
      const s = 1.6;
      const p1 = p - 1;
      const k = (p === 1) ? 1 : (p1 * p1 * ((s + 1) * p1 + s) + 1);
      sprite.scale.set(baseScale[0] * k, baseScale[1] * k, 1);
      if (p < 1) {
        requestAnimationFrame(animPop);
      } else {
        this.activePopAnimations = Math.max(0, this.activePopAnimations - 1);
      }
    };
    requestAnimationFrame(animPop);
  }

  // ==========================================
  // HỆ THỐNG CÁC Ô CHỨC NĂNG ĐẶC BIỆT (SÂN BAY, THUẾ, DỊCH CHUYỂN) & NHÀ TÙ
  // ==========================================

  // Hiệu ứng bay/dịch chuyển nhân vật trực tiếp tới ô đích (dùng chung cho Sân bay, Dịch chuyển, Vào tù)
  flyPlayerToTile(player, targetIndex, { mode = 'flight', onArrive = null } = {}) {
    const targetPos = this.tileCenters[targetIndex];
    if (!targetPos) {
      if (onArrive) onArrive();
      return;
    }

    const token = ++this._animToken;
    if (this._hopTimer) {
      clearTimeout(this._hopTimer);
      this._hopTimer = null;
    }

    const oldIndex = player.currentTileIndex;
    if (!this.isAnyPlayerOnTile(oldIndex, player)) {
      this.setTileSunken(oldIndex, false);
    }

    const pStart = {
      x: player.group.position.x,
      y: player.group.position.y,
      z: player.group.position.z
    };
    const targetMesh = this.tileMeshes[targetIndex];
    const targetSurfaceY = targetMesh ? targetMesh.position.y + 0.375 : 0.75;
    const pEnd = {
      x: targetPos.x + player.offset.x,
      y: targetSurfaceY,
      z: targetPos.z + player.offset.z
    };

    // Giữ isMoving = true để vòng animate() không ghi đè vị trí khi nhân vật đang bay
    this.isMoving = true;
    this.movingPlayer = player;
    player.currentTileIndex = targetIndex;

    const duration = mode === 'teleport' ? 700 : 780;
    const startTime = performance.now();

    const step = (now) => {
      if (token !== this._animToken || this.isGameOver) {
        player.group.scale.set(1, 1, 1);
        player.group.rotation.y = 0;
        this.isMoving = false;
        this.movingPlayer = null;
        return;
      }
      const t = Math.min((now - startTime) / duration, 1);

      if (mode === 'teleport') {
        // Pha 1 (0..0.5): thu nhỏ xoáy biến mất tại ô cũ; Pha 2 (0.5..1): phóng to xuất hiện tại ô mới
        if (t < 0.5) {
          const p = t / 0.5;
          const s = Math.max(0.05, 1 - p);
          player.group.position.set(pStart.x, pStart.y + p * 1.8, pStart.z);
          player.group.scale.set(s, s, s);
          player.group.rotation.y = p * Math.PI * 4;
          player.shadow.scale.set(s, s, 1);
        } else {
          const p = (t - 0.5) / 0.5;
          const s = Math.max(0.05, p);
          player.group.position.set(pEnd.x, pEnd.y + (1 - p) * 1.8, pEnd.z);
          player.group.scale.set(s, s, s);
          player.group.rotation.y = (1 - p) * Math.PI * 4;
          player.shadow.position.set(pEnd.x, pEnd.y + 0.01, pEnd.z);
          player.shadow.scale.set(s, s, 1);
        }
      } else {
        const arc = Math.sin(t * Math.PI) * 5.0;
        const curX = THREE.MathUtils.lerp(pStart.x, pEnd.x, t);
        const curY = THREE.MathUtils.lerp(pStart.y, pEnd.y, t) + arc;
        const curZ = THREE.MathUtils.lerp(pStart.z, pEnd.z, t);
        player.group.position.set(curX, curY, curZ);
        player.shadow.position.set(curX, 0.76, curZ);
        const shadowScale = THREE.MathUtils.lerp(1.0, 0.4, Math.sin(t * Math.PI));
        player.shadow.scale.set(shadowScale, shadowScale, 1);
      }

      if (t < 1) {
        requestAnimationFrame(step);
      } else {
        player.group.scale.set(1, 1, 1);
        player.group.rotation.y = 0;
        player.group.position.set(pEnd.x, pEnd.y, pEnd.z);
        player.shadow.position.set(pEnd.x, pEnd.y + 0.01, pEnd.z);
        player.shadow.scale.set(1, 1, 1);
        this.isMoving = false;
        this.movingPlayer = null;
        this.setTileSunken(targetIndex, true);
        this.updateStatusDisplay();
        this.updateFinanceUI();
        if (onArrive) onArrive();
      }
    };

    requestAnimationFrame(step);
  }

  // ==========================================
  // LỄ HỘI DI SẢN, ĐỒNG HỒ TRẬN, ĐỘC QUYỀN & THẺ BÀI
  // ==========================================
  initInitialFestivals() {
    const props = this.tiles.filter(t => t.type === 'property').map(t => t.index);
    for (let i = props.length - 1; i > 0; i--) {
      const j = Math.floor(Math.random() * (i + 1));
      [props[i], props[j]] = [props[j], props[i]];
    }
    const chosen = props.slice(0, 3);
    chosen.forEach(idx => {
      this.tileFestivalMult[idx] = 2;
      this.refreshTileTexture(idx);
    });
    const names = chosen.map(idx => this.tiles[idx]?.name).filter(Boolean).join(', ');
    if (names) {
      this.showToast(`🎆 LỄ HỘI ×2`, names);
    }
  }

  startMatchTimer() {
    const textEl = document.getElementById('match-timer-text');
    const pillEl = document.getElementById('match-timer-pill');
    const renderTime = () => {
      const m = Math.floor(this.matchTimeLeftSec / 60);
      const s = this.matchTimeLeftSec % 60;
      if (textEl) textEl.textContent = `${String(m).padStart(2, '0')}:${String(s).padStart(2, '0')}`;
      if (pillEl) pillEl.classList.toggle('warning', this.matchTimeLeftSec <= 120);
    };
    renderTime();
    if (this.matchTimerInterval) clearInterval(this.matchTimerInterval);
    this.matchTimerInterval = setInterval(() => {
      if (this.isGameOver) {
        clearInterval(this.matchTimerInterval);
        this.matchTimerInterval = null;
        return;
      }
      this.matchTimeLeftSec = Math.max(0, this.matchTimeLeftSec - 1);
      renderTime();
      if (this.matchTimeLeftSec <= 0 && this.shouldHandleTurnLocally(this.players[this.currentPlayerIndex])) {
        clearInterval(this.matchTimerInterval);
        this.matchTimerInterval = null;
        this.resolveTimeUpVictory();
      }
    }, 1000);
  }

  stopTurnTimer() {
    if (this.turnTimerInterval) {
      clearInterval(this.turnTimerInterval);
      this.turnTimerInterval = null;
    }
  }

  resetTurnTimer(seconds = this.turnDurationSec) {
    this.stopTurnTimer();
    if (this.isGameOver) return;
    const cur = this.players[this.currentPlayerIndex];
    if (!cur || cur.isBot || !this.canLocalHumanControl(cur)) return;
    this.turnTimeLeftSec = seconds;

    const textEl = document.getElementById('turn-timer-text');
    const wrapEl = document.getElementById('turn-timer-wrap');
    const renderTurnTime = () => {
      if (textEl) textEl.textContent = `${this.turnTimeLeftSec}s`;
      if (wrapEl) wrapEl.classList.toggle('warning', this.turnTimeLeftSec <= 5);
    };
    renderTurnTime();

    this.turnTimerInterval = setInterval(() => {
      if (this.isGameOver) {
        this.stopTurnTimer();
        return;
      }
      // Không trừ giờ lượt trong lúc xúc xắc đang tung hoặc quân cờ đang nhảy
      if (this.isRolling || this.isMoving) return;

      this.turnTimeLeftSec = Math.max(0, this.turnTimeLeftSec - 1);
      renderTurnTime();
      if (this.turnTimeLeftSec <= 0) {
        this.stopTurnTimer();
        this.handleTurnTimeout();
      }
    }, 1000);
  }

  handleTurnTimeout() {
    if (this.isGameOver || this.isRolling || this.isMoving) return;
    const player = this.players[this.currentPlayerIndex];
    if (!player || player.isBankrupt || player.isBot || !this.canLocalHumanControl(player)) {
      this.stopTurnTimer();
      return;
    }

    if (this.liquidationState) {
      this.showToast(`⏱️ HẾT GIỜ`, `${player.name} tự bán trả nợ`);
      this.confirmLiquidationSale(true);
      return;
    }

    if (this.tileSelectState) {
      const cb = this.tileSelectState.onCancel;
      this.exitTileSelectMode();
      this.showToast(`⏱️ HẾT GIỜ`, `${player.name} tự bỏ qua`);
      if (cb) cb();
      return;
    }

    if (this.pendingLiquidation) {
      const ctx = this.pendingLiquidation;
      const owned = (ctx.player.properties || []).slice();
      for (const tileIdx of owned) {
        if ((ctx.player.money || 0) >= ctx.amount) break;
        this.sellProperty(ctx.player, tileIdx);
      }
      this.pendingLiquidation = null;
      this.closeAssetsModal();
      if ((ctx.player.money || 0) >= ctx.amount) {
        if (ctx.onPaid) ctx.onPaid();
      } else {
        this.declareBankruptcy(ctx.player, { reason: ctx.reason, creditor: ctx.creditor });
      }
      return;
    }

    if (this.airportSelectState) {
      const landTiles = this.tiles.filter(t => t.type === 'property' || t.group === 'specialPurple');
      const unowned = landTiles.find(t => !this.tileOwnership[t.index]);
      const target = unowned || landTiles[0];
      if (target) {
        this.showToast(`⏱️ HẾT GIỜ`, `${player.name} → ${target.name}`);
        this.selectAirportDestination(target.index);
      } else {
        this.exitAirportSelectMode();
        this.nextTurn();
      }
      return;
    }

    const jailOverlay = document.getElementById('jail-modal-overlay');
    if (jailOverlay && !jailOverlay.classList.contains('hidden')) {
      this.closeJailModal();
      this.showToast(`⏱️ HẾT GIỜ`, `${player.name} tự xử lý tù`);
      if (player.jailTurns < 3) {
        this.rollDiceForJail(player);
      } else {
        this.forcePayJailBail(player);
      }
      return;
    }

    const propOverlay = document.getElementById('property-modal-overlay');
    if (propOverlay && !propOverlay.classList.contains('hidden')) {
      this.closeModal();
      this.showToast(`⏱️ HẾT GIỜ`, `${player.name} tự bỏ qua`);
      this.nextTurn();
      return;
    }

    if (this.btnRoll && !this.btnRoll.disabled) {
      this.closeAssetsModal();
      this.showToast(`⏱️ HẾT GIỜ`, `${player.name} tự tung xúc xắc`);
      this.rollDice();
    }
  }

  resolveTimeUpVictory() {
    if (this.isGameOver) return;
    const alive = this.players.filter(p => !p.isBankrupt);
    if (alive.length === 0) return;
    alive.sort((a, b) => this.calculateNetWorth(b) - this.calculateNetWorth(a));
    const winner = alive[0];
    this.triggerVictory(winner, {
      tag: 'HẾT GIỜ • TỔNG TÀI SẢN CAO NHẤT',
      title: 'HẾT THỜI GIAN TRẬN ĐẤU!',
      subtitle: `${winner.name} chiến thắng với tổng tài sản ${this.formatMoney(this.calculateNetWorth(winner))}!`,
      showLandmarks: false
    });
  }

  checkMonopolyVictory(player) {
    if (!player || player.isBankrupt || this.isGameOver) return false;
    const specialTiles = [7, 15, 25, 35];
    if (specialTiles.every(t => this.tileOwnership[t]?.owner === player.index)) {
      setTimeout(() => this.triggerVictory(player), 400);
      return true;
    }

    const groupKeys = Object.keys(this.colorGroups || {}).filter(k => k !== 'specialPurple');
    const ownedGroups = groupKeys.filter(k => this.checkColorGroupMonopoly(k, player.index));
    if (ownedGroups.length >= 3) {
      setTimeout(() => {
        this.triggerVictory(player, {
          tag: 'ĐỘC QUYỀN 3 MÀU',
          title: 'CHIẾN THẮNG 3 BỘ MÀU!',
          subtitle: `${player.name} đã thâu tóm trọn vẹn ${ownedGroups.length} nhóm màu di sản!`,
          showLandmarks: false
        });
      }, 400);
      return true;
    }

    const edgeNames = { top: 'Cạnh Trên', left: 'Cạnh Trái', bottom: 'Cạnh Dưới', right: 'Cạnh Phải' };
    for (const edge of Object.keys(edgeNames)) {
      const edgeProps = this.tiles.filter(t => t.edge === edge && t.type === 'property');
      if (edgeProps.length > 0 && edgeProps.every(t => this.tileOwnership[t.index]?.owner === player.index)) {
        setTimeout(() => {
          this.triggerVictory(player, {
            tag: 'ĐỘC QUYỀN 1 CẠNH',
            title: 'CHIẾN THẮNG ĐỘC QUYỀN TUYẾN!',
            subtitle: `${player.name} đã sở hữu toàn bộ địa danh trên ${edgeNames[edge]}!`,
            showLandmarks: false
          });
        }, 400);
        return true;
      }
    }
    return false;
  }

  positionBoardSelectBanner(bannerEl) {
    if (!bannerEl || !this.btnRoll) return;
    const left = this.btnRoll.style.left || '50%';
    const top = this.btnRoll.style.top || '62%';
    bannerEl.style.left = left;
    bannerEl.style.top = `calc(${top} - 36px)`;
  }

  setTileBuildingDimmed(tileMesh, isDimmed) {
    const group = tileMesh && tileMesh.userData && tileMesh.userData.buildingGroup;
    if (!group) return;
    group.traverse(child => {
      const mat = child.material;
      if (!mat) return;
      if (child.isSprite) {
        mat.color.setHex(isDimmed ? 0x262626 : 0xffffff);
        mat.opacity = isDimmed ? 0.55 : 1;
        mat.needsUpdate = true;
      } else if (mat.userData && mat.userData.origColor) {
        if (isDimmed) {
          mat.color.setHex(0x222222);
          mat.emissive.setHex(0x000000);
          mat.emissiveIntensity = 0;
        } else {
          mat.color.set(mat.userData.origColor);
          mat.emissive.set(mat.userData.origColor);
          mat.emissiveIntensity = 0.2;
        }
        mat.needsUpdate = true;
      }
    });
  }

  applyBoardDimAndHighlight(getTileVisual) {
    document.body.classList.add('airport-selecting');
    if (this.ambientLight) this.ambientLight.intensity = 0.22;
    if (this.sunLight) this.sunLight.intensity = 0.20;
    if (this.fillLight) this.fillLight.intensity = 0.05;

    (this.boardDimTargets || []).forEach(({ mat }) => mat.color.setHex(0x404040));
    if (this.sharedBodyMat) this.sharedBodyMat.color.setHex(0x454545);

    this.tileMeshes.forEach((mesh, idx) => {
      if (!mesh) return;
      const topMat = mesh.material[2];
      const vis = getTileVisual(mesh, idx);
      if (vis && vis.highlighted) {
        topMat.color.setHex(0xffffff);
        topMat.emissive.setHex(0xffffff);
        topMat.emissiveMap = topMat.map;
        topMat.emissiveIntensity = vis.intensity ?? 0.62;
        topMat.needsUpdate = true;
        mesh.userData.targetY = mesh.userData.defaultY + (vis.liftY ?? 0.10);
        this.setTileBuildingDimmed(mesh, false);
      } else {
        topMat.color.setHex(0x1e1e1e);
        topMat.emissive.setHex(0x000000);
        topMat.emissiveMap = null;
        topMat.emissiveIntensity = 1;
        topMat.needsUpdate = true;
        mesh.userData.targetY = mesh.userData.defaultY;
        this.setTileBuildingDimmed(mesh, true);
      }
    });
  }

  restoreBoardDimAndHighlight() {
    this.renderer.domElement.style.cursor = '';
    document.body.classList.remove('airport-selecting');

    if (this.ambientLight) this.ambientLight.intensity = 0.62;
    if (this.sunLight) this.sunLight.intensity = 0.68;
    if (this.fillLight) this.fillLight.intensity = 0.15;

    (this.boardDimTargets || []).forEach(({ mat, orig }) => mat.color.setHex(orig));
    if (this.sharedBodyMat) this.sharedBodyMat.color.setHex(0xfbf8f5);

    this.tileMeshes.forEach((mesh, idx) => {
      if (!mesh) return;
      const topMat = mesh.material[2];
      topMat.color.setHex(0xffffff);
      topMat.emissive.setHex(0x000000);
      topMat.emissiveMap = null;
      topMat.emissiveIntensity = 1;
      topMat.needsUpdate = true;
      this.setTileBuildingDimmed(mesh, false);
      this.setTileSunken(idx, this.isAnyPlayerOnTile(idx));
    });
  }

  // Làm tối bàn cờ và chỉ làm sáng các ô hợp lệ để bấm chọn trực tiếp trên bàn cờ 3D
  openTileChoiceModal(player, { badge, title, desc, icon, tileIndices, onSelect, onCancel }) {
    if (!this.shouldHandleTurnLocally(player)) return;
    if (!tileIndices || tileIndices.length === 0) {
      if (onCancel) onCancel();
      return;
    }
    if (player.isBot) {
      this.scheduleBotAction(player, 650, () => {
        if (onSelect) onSelect(tileIndices[0]);
      });
      return;
    }

    this.exitAirportSelectMode();
    this.exitTileSelectMode();

    const allowedSet = new Set(tileIndices);
    const uiLayer = document.getElementById('ui-layer') || document.body;
    const bannerEl = document.createElement('div');
    bannerEl.className = 'board-select-banner';
    bannerEl.textContent = `${icon || '🎯'} ${desc || title}`;
    uiLayer.appendChild(bannerEl);
    this.positionBoardSelectBanner(bannerEl);

    this.tileSelectState = {
      player,
      allowedSet,
      hoveredIndex: null,
      onSelect,
      onCancel,
      bannerEl
    };

    this.applyBoardDimAndHighlight((_mesh, idx) =>
      allowedSet.has(idx) ? { highlighted: true, intensity: 0.62, liftY: 0.10 } : null
    );

    if (this.btnRoll) {
      this.btnRoll.classList.remove('sell-mode', 'bankrupt-mode');
      this.btnRoll.classList.add('skip-mode');
      this.btnRoll.textContent = 'BỎ QUA';
      this.btnRoll.disabled = false;
    }

    this.resetTurnTimer();
  }

  setBoardSelectHoverTile(tileIndex) {
    if (!this.tileSelectState || this.tileSelectState.hoveredIndex === tileIndex) return;
    const prevIdx = this.tileSelectState.hoveredIndex;
    if (prevIdx !== null && this.tileMeshes[prevIdx]) {
      const prevMesh = this.tileMeshes[prevIdx];
      prevMesh.material[2].emissiveIntensity = 0.62;
      prevMesh.userData.targetY = prevMesh.userData.defaultY + 0.10;
    }
    this.tileSelectState.hoveredIndex = tileIndex;
    if (tileIndex !== null && this.tileMeshes[tileIndex]) {
      const mesh = this.tileMeshes[tileIndex];
      mesh.material[2].emissiveIntensity = 0.96;
      mesh.userData.targetY = mesh.userData.defaultY + 0.22;
    }
  }

  exitTileSelectMode() {
    const state = this.tileSelectState;
    if (!state) return;
    this.stopTurnTimer();
    this.tileSelectState = null;

    this.restoreBoardDimAndHighlight();

    if (state.bannerEl) state.bannerEl.remove();

    if (this.btnRoll) {
      this.btnRoll.classList.remove('skip-mode');
      this.btnRoll.textContent = 'QUAY';
      this.btnRoll.disabled = true;
    }
  }

  selectBoardTargetTile(tileIndex) {
    if (!this.tileSelectState) return;
    const { onSelect } = this.tileSelectState;
    this.exitTileSelectMode();
    if (onSelect) onSelect(tileIndex);
  }

  handleFestivalTile(player) {
    const eligible = (player.properties || []).filter(idx => {
      const t = this.tiles[idx];
      return t && t.type === 'property' && this.tileOwnership[idx]?.owner === player.index && (this.tileFestivalMult[idx] || 1) < 3;
    });
    if (eligible.length === 0) {
      this.showToast(`🎆 LỄ HỘI`, `Chưa có ô hợp lệ`);
      this.scheduleNextTurn(1100);
      return;
    }
    this.openTileChoiceModal(player, {
      badge: 'LỄ HỘI DI SẢN',
      title: 'Tổ chức Lễ hội Di sản',
      desc: 'Chọn ô mở Lễ hội (+1 thuê)',
      icon: '🎆',
      tileIndices: eligible,
      onSelect: (idx) => {
        this.tileFestivalMult[idx] = Math.min(3, (this.tileFestivalMult[idx] || 1) + 1);
        this.refreshTileTexture(idx);
        this.playCheerSound();
        this.showToast(`🎆 LỄ HỘI ×${this.tileFestivalMult[idx]}`, `${this.tiles[idx].name}`);
        this.scheduleNextTurn(900);
      },
      onCancel: () => this.scheduleNextTurn(400)
    });
  }

  handleCardTile(player, deckType) {
    const decks = {
      chance: [
        { id: 'shield', name: '🛡️ Khiên Di Sản', desc: 'Bảo vệ 1 địa danh của bạn khỏi bị mua lại hoặc phá hoại.' },
        { id: 'blackout', name: '⚡ Cúp Điện', desc: 'Vô hiệu hóa tiền thuê 1 địa danh của đối thủ trong 2 lượt của chủ đất.' },
        { id: 'jail_free', name: '🔑 Thẻ Đặc Xá', desc: 'Giữ lại để thoát Nhà tù Côn Đảo miễn phí bất cứ lúc nào.' },
        { id: 'birthday', name: '🎂 Mừng Lễ Hội', desc: 'Nhận 200 Triệu từ mỗi đối thủ còn trụ trên bàn cờ.' },
        { id: 'festival', name: '🎆 Đẩy Mạnh Du Lịch', desc: 'Tăng +1 hệ số thuê cho 1 địa danh của bạn (tối đa ×3).' },
        { id: 'flight', name: '✈️ Vé Bay Khẩn Cấp', desc: 'Chọn bất kỳ ô đất nào trên bàn cờ để bay thẳng tới.' },
        { id: 'pass_go', name: '🚩 Tiến Về Xuất Phát', desc: 'Bay thẳng về Ô Xuất Phát (Ô 0) và nhận lương!' }
      ],
      fate: [
        { id: 'sabotage', name: '💥 Phá Hoại Công Trình', desc: 'Hạ 1 cấp nhà của đối thủ (không áp dụng với Cấp 4).' },
        { id: 'forced_sale', name: '🔨 Bán Cưỡng Chế', desc: 'Ép đối thủ bán 1 ô đất thường (trừ Cấp 4), thu hồi 70% giá trị.' },
        { id: 'bonus', name: '💎 Tài Trợ Di Sản', desc: 'Ngân hàng thưởng nóng +800 Triệu.' },
        { id: 'shield', name: '🛡️ Khiên Di Sản', desc: 'Bảo vệ 1 địa danh của bạn khỏi bị mua lại.' },
        { id: 'teleport', name: '🌀 Cổng Dịch Chuyển', desc: 'Dịch chuyển tới một vị trí ngẫu nhiên trên bản đồ.' }
      ],
      misfortune: [
        { id: 'black_mark', name: '🏴 Đánh Dấu Đen', desc: 'Lần trả tiền thuê tiếp theo của bạn bị nhân đôi (×2)!' },
        { id: 'fine', name: '💸 Phạt Vi Phạm', desc: 'Nộp phạt 400 Triệu vào ngân hàng.' },
        { id: 'go_jail', name: '🚨 Áp Giải Vào Tù', desc: 'Đi thẳng tới Nhà tù Côn Đảo!' },
        { id: 'go_tax', name: '🧾 Kiểm Toán Tài Sản', desc: 'Di chuyển thẳng tới Ô Thuế (10% tổng tài sản).' },
        { id: 'repair', name: '🔧 Bảo Trì Công Trình', desc: 'Trả 150 Triệu cho mỗi bất động sản bạn đang sở hữu.' }
      ]
    };

    const pool = decks[deckType] || decks.chance;
    const card = pool[Math.floor(Math.random() * pool.length)];
    const deckLabel = deckType === 'fate' ? '🔮 KHÍ VẬN' : (deckType === 'misfortune' ? '⚡ VẬN RỦI' : '❓ CƠ HỘI');
    this.showToast(`${deckLabel}: ${card.name}`, card.desc);

    const ownProps = (player.properties || []).filter(id => this.tiles[id]?.type === 'property' && this.tileOwnership[id]?.owner === player.index);
    const enemyProps = this.tiles
      .filter(t => t.type === 'property' && this.tileOwnership[t.index] && this.tileOwnership[t.index].owner !== player.index)
      .map(t => t.index);

    switch (card.id) {
      case 'jail_free':
        player.jailFreeCards = (player.jailFreeCards || 0) + 1;
        this.playCheerSound();
        this.scheduleNextTurn(1300);
        return;

      case 'black_mark':
        player.doubleRentNext = true;
        this.playRentSound();
        this.scheduleNextTurn(1300);
        return;

      case 'bonus':
        player.money += 800;
        this.playCheerSound();
        this.showFloatMoney(player.index, `+${this.formatMoney(800)}`);
        this.updateFinanceUI();
        this.scheduleNextTurn(1200);
        return;

      case 'birthday': {
        const payers = this.players.filter(p => p !== player && !p.isBankrupt && p.money >= 200);
        let collected = 0;
        payers.forEach(p => {
          p.money -= 200;
          collected += 200;
          this.showFloatMoney(p.index, `-${this.formatMoney(200)}`);
        });
        if (collected > 0) {
          player.money += collected;
          this.showFloatMoney(player.index, `+${this.formatMoney(collected)}`);
          this.playCheerSound();
          this.updateFinanceUI();
        }
        this.scheduleNextTurn(1300);
        return;
      }

      case 'flight':
        this.scheduleTurnTask(650, () => this.enterAirportSelectMode(player));
        return;

      case 'pass_go':
        this.scheduleTurnTask(650, () => {
          this.flyPlayerToTile(player, 0, {
            mode: 'flight',
            onArrive: () => {
              this.handlePassGo(player);
              this.scheduleNextTurn(900);
            }
          });
        });
        return;

      case 'teleport':
        this.handleTeleport(player);
        return;

      case 'go_jail':
        this.scheduleTurnTask(650, () => this.sendPlayerToJail(player, 'Thẻ Vận Rủi'));
        return;

      case 'go_tax':
        this.scheduleTurnTask(650, () => {
          this.flyPlayerToTile(player, 9, {
            mode: 'flight',
            onArrive: () => this.handlePropertyTax(player)
          });
        });
        return;

      case 'fine':
      case 'repair': {
        const fee = card.id === 'fine' ? 400 : (ownProps.length * 150);
        if (fee <= 0) {
          this.scheduleNextTurn(1100);
          return;
        }
        this.requirePaymentOrLiquidate(player, fee, {
          reason: card.name,
          creditor: null,
          onPaid: () => {
            player.money -= fee;
            this.showFloatMoney(player.index, `-${this.formatMoney(fee)}`);
            this.playRentSound();
            this.updateFinanceUI();
            this.scheduleNextTurn(1100);
          }
        });
        return;
      }

      case 'shield': {
        const targets = ownProps.filter(id => !this.tileShield[id]);
        if (targets.length === 0) {
          this.scheduleNextTurn(1100);
          return;
        }
        this.openTileChoiceModal(player, {
          badge: 'KHIÊN DI SẢN',
          title: 'Đặt Khiên Bảo Vệ',
          desc: 'Chọn ô muốn bảo vệ',
          icon: '🛡️',
          tileIndices: targets,
          onSelect: (idx) => {
            this.tileShield[idx] = true;
            this.refreshTileTexture(idx);
            this.playBuySound();
            this.scheduleNextTurn(800);
          },
          onCancel: () => this.scheduleNextTurn(400)
        });
        return;
      }

      case 'festival':
        this.handleFestivalTile(player);
        return;

      case 'blackout': {
        const targets = enemyProps.filter(id => !this.tileShield[id]);
        if (targets.length === 0) {
          this.scheduleNextTurn(1100);
          return;
        }
        this.openTileChoiceModal(player, {
          badge: 'CÚP ĐIỆN',
          title: 'Cúp Điện Thành Phố',
          desc: 'Chọn ô muốn cúp điện',
          icon: '⚡',
          tileIndices: targets,
          onSelect: (idx) => {
            this.tileBlackoutTurns[idx] = 2;
            this.refreshTileTexture(idx);
            this.playRentSound();
            this.scheduleNextTurn(800);
          },
          onCancel: () => this.scheduleNextTurn(400)
        });
        return;
      }

      case 'sabotage': {
        const targets = enemyProps.filter(id => {
          const ow = this.tileOwnership[id];
          return ow && ow.level > 0 && ow.level < 4 && !this.tileShield[id];
        });
        if (targets.length === 0) {
          this.scheduleNextTurn(1100);
          return;
        }
        this.openTileChoiceModal(player, {
          badge: 'PHÁ HOẠI',
          title: 'Hạ Cấp Công Trình',
          desc: 'Chọn nhà muốn hạ cấp',
          icon: '💥',
          tileIndices: targets,
          onSelect: (idx) => {
            const ow = this.tileOwnership[idx];
            const info = this.getUpgradeInfo(idx);
            if (ow && info && ow.level > 0) {
              ow.level -= 1;
              ow.totalValue = info.totalValues[ow.level] ?? info.P0;
              this.updateTileBuildingMesh(idx, ow.owner, ow.level);
              this.refreshGroupTileTextures(idx);
              this.updateFinanceUI();
            }
            this.playRentSound();
            this.scheduleNextTurn(800);
          },
          onCancel: () => this.scheduleNextTurn(400)
        });
        return;
      }

      case 'forced_sale': {
        const targets = enemyProps.filter(id => {
          const ow = this.tileOwnership[id];
          return ow && ow.level < 4 && !this.tileShield[id];
        });
        if (targets.length === 0) {
          this.scheduleNextTurn(1100);
          return;
        }
        this.openTileChoiceModal(player, {
          badge: 'BÁN CƯỠNG CHẾ',
          title: 'Ép Bán Địa Danh',
          desc: 'Chọn ô muốn ép bán',
          icon: '🔨',
          tileIndices: targets,
          onSelect: (idx) => {
            const ow = this.tileOwnership[idx];
            const owner = ow ? this.players[ow.owner] : null;
            if (owner) this.sellProperty(owner, idx);
            this.scheduleNextTurn(800);
          },
          onCancel: () => this.scheduleNextTurn(400)
        });
        return;
      }
    }
  }

  // Ô 9: Thuế tài sản trên tổng tài sản hiện có (tiền mặt + giá trị bất động sản)
  handlePropertyTax(player) {
    const taxRate = (this.tiles[9] && this.tiles[9].taxRate) || 0.10;
    const taxPct = Math.round(taxRate * 100);
    const totalAssets = this.calculateNetWorth(player);
    const tax = Math.max(0, Math.round(totalAssets * taxRate));

    const subtitle = `${player.name} đóng ${taxPct}% trên tổng tài sản ${this.formatMoney(totalAssets)}.`;

    if (tax <= 0) {
      this.showToast(`💸 THUẾ ${taxPct}%`, `${player.name} -0 Triệu`);
      this.scheduleNextTurn(1600);
      return;
    }

    this.requirePaymentOrLiquidate(player, tax, {
      reason: `Thuế tài sản ${taxPct}% (Ô 9)`,
      creditor: null,
      onPaid: () => {
        player.money -= tax;
        this.showFloatMoney(player.index, `-${this.formatMoney(tax)}`);
        this.playRentSound();
        this.updateFinanceUI();
        this.showToast(`💸 THUẾ ${taxPct}%`, `${player.name} -${this.formatMoney(tax)}`);
        this.scheduleNextTurn(1600);
      }
    });
  }

  // Ô 30: Làm tối bàn cờ & chỉ làm sáng các ô đất để người chơi bấm chọn trực tiếp trên bàn cờ 3D
  enterAirportSelectMode(player) {
    if (!this.shouldHandleTurnLocally(player)) return;
    if (player.isBot) {
      this.scheduleBotAction(player, 650, () => {
        const lands = this.tiles.filter(t => t.type === 'property' || t.group === 'specialPurple');
        const target = lands.find(t => !this.tileOwnership[t.index]) || lands[0];
        if (!target) {
          this.nextTurn();
          return;
        }
        this.playUpgradeSound();
        this.showToast(`✈️ SÂN BAY`, `${player.name} → ${target.name}`);
        this.flyPlayerToTile(player, target.index, {
          mode: 'flight',
          onArrive: () => this.onPlayerLanded(player, target.index)
        });
      });
      return;
    }

    this.exitAirportSelectMode();
    this.exitTileSelectMode();

    const uiLayer = document.getElementById('ui-layer') || document.body;
    const bannerEl = document.createElement('div');
    bannerEl.className = 'board-select-banner';
    bannerEl.textContent = '✈️ Chọn ô muốn bay tới';
    uiLayer.appendChild(bannerEl);
    this.positionBoardSelectBanner(bannerEl);

    this.airportSelectState = { player, hoveredIndex: null, bannerEl };
    this.btnRoll.disabled = true;
    this.applyBoardDimAndHighlight((mesh) =>
      mesh.userData.isLand ? { highlighted: true, intensity: 0.58, liftY: 0.08 } : null
    );

    if (this.statusTileName) {
      this.statusTileName.textContent = '✈️ Chọn ô muốn bay tới';
    }
    this.resetTurnTimer();
  }

  getHitLandTileIndex(clientX, clientY) {
    if (!this.landTileMeshes || !this.raycaster) return null;
    this.pointerNDC.x = (clientX / window.innerWidth) * 2 - 1;
    this.pointerNDC.y = -(clientY / window.innerHeight) * 2 + 1;
    this.raycaster.setFromCamera(this.pointerNDC, this.camera);
    const hits = this.raycaster.intersectObjects(this.landTileMeshes, false);
    return hits.length > 0 ? hits[0].object.userData.tileIndex : null;
  }

  setAirportHoverTile(tileIndex) {
    if (!this.airportSelectState || this.airportSelectState.hoveredIndex === tileIndex) return;
    const prevIdx = this.airportSelectState.hoveredIndex;
    if (prevIdx !== null && this.tileMeshes[prevIdx]) {
      const prevMesh = this.tileMeshes[prevIdx];
      prevMesh.material[2].emissiveIntensity = 0.58;
      prevMesh.userData.targetY = prevMesh.userData.defaultY + 0.08;
    }

    this.airportSelectState.hoveredIndex = tileIndex;
    if (tileIndex !== null && this.tileMeshes[tileIndex]) {
      const mesh = this.tileMeshes[tileIndex];
      mesh.material[2].emissiveIntensity = 0.95;
      mesh.userData.targetY = mesh.userData.defaultY + 0.18;
    }
  }

  exitAirportSelectMode() {
    if (!this.airportSelectState) return;
    this.stopTurnTimer();
    const { bannerEl } = this.airportSelectState;
    if (bannerEl) bannerEl.remove();
    this.airportSelectState = null;
    this.restoreBoardDimAndHighlight();
  }

  selectAirportDestination(tileIndex) {
    if (!this.airportSelectState) return;
    const { player } = this.airportSelectState;
    const tile = this.tiles[tileIndex];
    if (!tile) return;

    this.exitAirportSelectMode();
    this.playUpgradeSound();
    this.showToast(`✈️ SÂN BAY`, `${player.name} → ${tile.name}`);
    this.flyPlayerToTile(player, tileIndex, {
      mode: 'flight',
      onArrive: () => {
        this.onPlayerLanded(player, tileIndex);
      }
    });
  }

  // Ô 17: Dịch chuyển ngẫu nhiên sang 1 ô bất kỳ từ 0..39 (khác ô 17) và kích hoạt sự kiện ô mới
  handleTeleport(player) {
    let targetIndex = Math.floor(Math.random() * 39);
    if (targetIndex >= 17) targetIndex += 1;
    const targetTile = this.tiles[targetIndex] || { name: `Ô ${targetIndex}` };

    this.playUpgradeSound();
    this.showToast(`🌀 DỊCH CHUYỂN`, `${player.name} → ${targetTile.name}`);

    this.scheduleTurnTask(450, () => {
      this.flyPlayerToTile(player, targetIndex, {
        mode: 'teleport',
        onArrive: () => {
          if (targetIndex === 0) this.handlePassGo(player);
          this.onPlayerLanded(player, targetIndex);
        }
      });
    });
  }

  // Áp giải người chơi vào Nhà tù Côn Đảo (Ô 10)
  sendPlayerToJail(player, reason = '') {
    player.inJail = true;
    player.jailTurns = 0;
    player.consecutiveDoubles = 0;
    this.lastRollDoubles = false;

    this.playRentSound();
    this.showToast(`🚨 VÀO TÙ CÔN ĐẢO`, `${player.name}${reason ? ` (${reason})` : ''}`);

    this.flyPlayerToTile(player, 10, {
      mode: 'flight',
      onArrive: () => {
        this.scheduleNextTurn(1200);
      }
    });
  }

  shouldHandleTurnLocally(player) {
    return true;
  }

  scheduleJailTurn(player, delayMs = 500) {
    if (this.isGameOver || !player || !player.inJail) return;
    if (!this.shouldHandleTurnLocally(player)) {
      this.closeJailModal();
      return;
    }
    const overlay = document.getElementById('jail-modal-overlay');
    if (!player.isBot && overlay && !overlay.classList.contains('hidden')) return;
    if (this._jailTurnPendingFor === player.index) return;
    this._jailTurnPendingFor = player.index;
    this.btnRoll.disabled = true;
    this.scheduleTurnTask(delayMs, () => {
      if (this._jailTurnPendingFor === player.index) this._jailTurnPendingFor = null;
      if (this.isGameOver || this.players[this.currentPlayerIndex] !== player || !player.inJail) return;
      if (!this.shouldHandleTurnLocally(player)) {
        this.closeJailModal();
        return;
      }
      this.handleJailTurn(player);
    });
  }

  // Xử lý lượt đi của người đang ở trong tù
  handleJailTurn(player) {
    if (this.isGameOver || !player || !player.inJail || this.players[this.currentPlayerIndex] !== player) return;
    if (!this.shouldHandleTurnLocally(player)) {
      this.closeJailModal();
      return;
    }

    player.jailTurns = (player.jailTurns || 0) + 1;
    this.updateFinanceUI();
    this.updateStatusDisplay();

    // Bot tự xử lý lượt trong tù, không bao giờ bật modal để người chơi chọn hộ
    if (player.isBot) {
      this.closeJailModal();
      const rollAfterFree = () => {
        this.scheduleBotAction(player, 550, () => {
          if (!player.inJail && !this.isRolling && !this.isMoving) {
            this.rollDice({ byBot: true });
          }
        });
      };

      if ((player.jailFreeCards || 0) > 0) {
        player.jailFreeCards -= 1;
        player.inJail = false;
        player.jailTurns = 0;
        player.consecutiveDoubles = 0;
        this.playCheerSound();
        this.showToast(`🔑 THẺ ĐẶC XÁ`, `${player.name} thoát tù miễn phí`);
        this.updateFinanceUI();
        this.updateStatusDisplay();
        rollAfterFree();
      } else if (player.jailTurns >= 3) {
        this.forcePayJailBail(player, rollAfterFree);
      } else if ((player.money || 0) >= 2200) {
        this.payJailBail(player);
        rollAfterFree();
      } else {
        this.rollDiceForJail(player);
      }
      return;
    }

    const overlay = document.getElementById('jail-modal-overlay');
    const badge = document.getElementById('jail-badge');
    const desc = document.getElementById('jail-desc');
    const avatar = document.getElementById('jail-player-avatar');
    const name = document.getElementById('jail-player-name');
    const money = document.getElementById('jail-player-money');
    const optionsContainer = document.getElementById('jail-options-container');

    if (!overlay || !optionsContainer) return;

    if (badge) badge.textContent = `${player.jailTurns}/3`;
    if (avatar) avatar.textContent = player.icon;
    if (name) name.textContent = player.name;
    if (money) money.textContent = this.formatMoney(player.money);

    const canAffordBail = (player.money >= 300);
    const hasJailCard = (player.jailFreeCards || 0) > 0;
    let handled = false;

    if (player.jailTurns < 3) {
      optionsContainer.classList.remove('single');
      if (desc) desc.textContent = '';
      optionsContainer.innerHTML = `
        <div class="jail-option-card ${!canAffordBail ? 'disabled' : ''}" id="btn-jail-bail">
          <div class="jail-option-icon">💰</div>
          <div class="jail-option-title">BẢO LÃNH</div>
          <div class="jail-option-sub">300 Triệu</div>
        </div>

        <div class="jail-option-card" id="btn-jail-roll">
          <div class="jail-option-icon">🎲</div>
          <div class="jail-option-title">TUNG ĐÔI</div>
          <div class="jail-option-sub">Thoát tù</div>
        </div>

        ${hasJailCard ? `
        <div class="jail-option-card" id="btn-jail-card">
          <div class="jail-option-icon">🔑</div>
          <div class="jail-option-title">THẺ ĐẶC XÁ</div>
          <div class="jail-option-sub">Miễn phí (Còn ${player.jailFreeCards})</div>
        </div>` : ''}
      `;

      const btnBail = document.getElementById('btn-jail-bail');
      const btnRoll = document.getElementById('btn-jail-roll');
      const btnCard = document.getElementById('btn-jail-card');

      if (btnBail && canAffordBail) {
        btnBail.onclick = () => {
          if (handled || !this.canLocalHumanControl(player)) return;
          handled = true;
          this.closeJailModal();
          this.payJailBail(player);
        };
      }

      if (btnRoll) {
        btnRoll.onclick = () => {
          if (handled || !this.canLocalHumanControl(player)) return;
          handled = true;
          this.closeJailModal();
          this.rollDiceForJail(player);
        };
      }

      if (btnCard && hasJailCard) {
        btnCard.onclick = () => {
          if (handled || !this.canLocalHumanControl(player)) return;
          handled = true;
          this.closeJailModal();
          player.jailFreeCards -= 1;
          player.inJail = false;
          player.jailTurns = 0;
          player.consecutiveDoubles = 0;
          this.playCheerSound();
          this.showToast(`🔑 THẺ ĐẶC XÁ`, `${player.name} thoát tù miễn phí`);
          this.updateFinanceUI();
          this.updateStatusDisplay();
          this.btnRoll.disabled = false;
          this.resetTurnTimer();
        };
      }
    } else {
      // Đã đến hạn 3 lượt trong tù -> Cho phép dùng Thẻ Đặc Xá hoặc bắt buộc nộp 300 Triệu
      optionsContainer.classList.toggle('single', !hasJailCard);
      if (desc) desc.textContent = '';
      optionsContainer.innerHTML = `
        ${hasJailCard ? `
        <button class="btn-build-buy" id="btn-jail-card">
          <span>DÙNG THẺ ĐẶC XÁ (MIỄN PHÍ)</span><span>🔑</span>
        </button>` : ''}
        <button class="btn-build-buy danger" id="btn-jail-force">
          <span>NỘP PHẠT 300 TRIỆU</span><span>💵</span>
        </button>
      `;

      const btnCard = document.getElementById('btn-jail-card');
      if (btnCard && hasJailCard) {
        btnCard.onclick = () => {
          if (handled || !this.canLocalHumanControl(player)) return;
          handled = true;
          this.closeJailModal();
          player.jailFreeCards -= 1;
          player.inJail = false;
          player.jailTurns = 0;
          player.consecutiveDoubles = 0;
          this.playCheerSound();
          this.showToast(`🔑 THẺ ĐẶC XÁ`, `${player.name} thoát tù miễn phí`);
          this.updateFinanceUI();
          this.updateStatusDisplay();
          this.btnRoll.disabled = false;
          this.resetTurnTimer();
        };
      }

      const btnForce = document.getElementById('btn-jail-force');
      if (btnForce) {
        btnForce.onclick = () => {
          if (handled || !this.canLocalHumanControl(player)) return;
          handled = true;
          this.closeJailModal();
          this.forcePayJailBail(player);
        };
      }
    }

    overlay.classList.remove('hidden');
    this.resetTurnTimer();
  }

  closeJailModal() {
    this.stopTurnTimer();
    const overlay = document.getElementById('jail-modal-overlay');
    if (overlay) overlay.classList.add('hidden');
  }

  // Tự nguyện nộp 300 Triệu bảo lãnh
  payJailBail(player) {
    const bail = 300;
    if (player.money < bail) return;

    player.money -= bail;
    player.inJail = false;
    player.jailTurns = 0;
    player.consecutiveDoubles = 0;

    this.playBuySound();
    this.showFloatMoney(player.index, `-${this.formatMoney(bail)}`);
    this.showToast(`🎉 THOÁT TÙ`, `${player.name} (-${this.formatMoney(bail)})`);

    this.updateFinanceUI();
    this.updateStatusDisplay();
    if (this.canLocalHumanControl(player)) {
      this.btnRoll.disabled = false;
      this.resetTurnTimer();
    } else {
      this.btnRoll.disabled = true;
    }
  }

  // Bắt buộc nộp 300 Triệu sau khi hết 3 lượt giam
  forcePayJailBail(player, onFreed = null) {
    const bail = 300;
    this.requirePaymentOrLiquidate(player, bail, {
      reason: 'Phí bảo lãnh bắt buộc sau 3 lượt trong tù',
      creditor: null,
      onPaid: () => {
        player.money -= bail;
        player.inJail = false;
        player.jailTurns = 0;
        player.consecutiveDoubles = 0;

        this.playRentSound();
        this.showFloatMoney(player.index, `-${this.formatMoney(bail)}`);
        this.showToast(`🔓 HẾT HẠN TÙ`, `${player.name} (-${this.formatMoney(bail)})`);

        this.updateFinanceUI();
        this.updateStatusDisplay();
        if (this.canLocalHumanControl(player)) {
          this.btnRoll.disabled = false;
          this.resetTurnTimer();
        } else {
          this.btnRoll.disabled = true;
        }
        if (onFreed) onFreed();
      }
    });
  }

  // ==========================================
  // HỆ THỐNG THANH LÝ BẤT ĐỘNG SẢN (70%) & PHÁ SẢN
  // ==========================================

  // Giá bán thu về = 70% tổng chi phí đã đầu tư xây dựng (Giá đất + Phí cấp 1 + Phí cấp 2 + ...)
  getPropertySellValue(tileIndex) {
    const ownership = this.tileOwnership[tileIndex];
    const tile = this.tiles[tileIndex];
    let totalInvested = 0;
    if (ownership && ownership.totalValue !== undefined) {
      totalInvested = ownership.totalValue;
    } else if (tile && tile.price) {
      totalInvested = tile.price;
    }
    return Math.round(totalInvested * 0.7);
  }

  // Thanh lý 1 bất động sản, hoàn 70% tiền mặt & gỡ công trình 3D khỏi bàn cờ
  sellProperty(player, tileIndex) {
    const ownership = this.tileOwnership[tileIndex];
    if (!player || !ownership || ownership.owner !== player.index) return 0;

    const refund = this.getPropertySellValue(tileIndex);
    const tile = this.tiles[tileIndex] || { name: `Ô ${tileIndex}` };

    player.money = (player.money || 0) + refund;
    player.properties = (player.properties || []).filter(id => id !== tileIndex);
    this.tileOwnership[tileIndex] = null;
    if (this.tileShield) this.tileShield[tileIndex] = false;
    if (this.tileBlackoutTurns) this.tileBlackoutTurns[tileIndex] = 0;

    this.removeBuildingGroup(this.tileMeshes[tileIndex]);
    this.refreshGroupTileTextures(tileIndex);

    this.playBuySound();
    this.showFloatMoney(player.index, `+${this.formatMoney(refund)}`);
    this.showToast(`💰 BÁN ${tile.name}`, `+${this.formatMoney(refund)}`);
    this.updateFinanceUI();
    return refund;
  }

  // Kiểm tra tiền mặt trước khi thanh toán; nếu thiếu -> bật chế độ chọn bán đất trực tiếp trên bàn cờ 3D
  requirePaymentOrLiquidate(player, amount, { reason = 'Thanh toán bắt buộc', creditor = null, onPaid = null } = {}) {
    if (!player || player.isBankrupt) return;
    if (amount <= 0 || (player.money || 0) >= amount) {
      if (onPaid) onPaid();
      return;
    }

    this.closeAssetsModal();
    this.enterLiquidationBoardMode(player, amount, { reason, creditor, onPaid });
  }

  enterLiquidationBoardMode(player, amount, { reason = 'Thanh toán bắt buộc', creditor = null, onPaid = null } = {}) {
    if (!this.shouldHandleTurnLocally(player)) return;
    const ownedTiles = (player.properties || []).filter(id => this.tileOwnership[id]?.owner === player.index);
    if (ownedTiles.length === 0) {
      this.btnRoll.disabled = true;
      this.showToast(`💀 HẾT TÀI SẢN`, `${player.name} thiếu ${this.formatMoney(amount)}`);
      this.scheduleTurnTask(700, () => this.declareBankruptcy(player, { reason, creditor }));
      return;
    }

    // Ưu tiên tự động tích chọn các ô có giá trị bán lại thấp hơn trước cho tới khi đủ nợ
    const sortedOwned = ownedTiles.slice().sort((a, b) => this.getPropertySellValue(a) - this.getPropertySellValue(b));

    if (player.isBot) {
      this.scheduleBotAction(player, 650, () => {
        const maxRefund = sortedOwned.reduce((sum, idx) => sum + this.getPropertySellValue(idx), 0);
        if ((player.money || 0) + maxRefund < amount) {
          this.declareBankruptcy(player, { reason, creditor });
          return;
        }
        for (const idx of sortedOwned) {
          if ((player.money || 0) >= amount) break;
          this.sellProperty(player, idx);
        }
        if ((player.money || 0) >= amount) {
          if (onPaid) onPaid();
        } else {
          this.declareBankruptcy(player, { reason, creditor });
        }
      });
      return;
    }

    this.exitAirportSelectMode();
    this.exitTileSelectMode();
    this.exitLiquidationBoardMode();

    const selectedSet = new Set();
    let acc = 0;
    for (const idx of sortedOwned) {
      if ((player.money || 0) + acc >= amount) break;
      selectedSet.add(idx);
      acc += this.getPropertySellValue(idx);
    }

    this.liquidationState = {
      player,
      amount,
      reason,
      creditor,
      onPaid,
      ownedTiles: sortedOwned,
      selectedSet,
      badges: new Map(),
      bannerEl: null
    };

    document.body.classList.add('airport-selecting');
    if (this.ambientLight) this.ambientLight.intensity = 0.22;
    if (this.sunLight) this.sunLight.intensity = 0.20;
    if (this.fillLight) this.fillLight.intensity = 0.05;

    (this.boardDimTargets || []).forEach(({ mat }) => mat.color.setHex(0x404040));
    if (this.sharedBodyMat) this.sharedBodyMat.color.setHex(0x454545);

    const uiLayer = document.getElementById('ui-layer') || document.body;
    sortedOwned.forEach(idx => {
      const badge = document.createElement('button');
      badge.type = 'button';
      badge.className = 'liquidation-tile-badge';
      badge.onclick = (ev) => {
        ev.stopPropagation();
        this.toggleLiquidationTile(idx);
      };
      uiLayer.appendChild(badge);
      this.liquidationState.badges.set(idx, badge);
    });

    const bannerEl = document.createElement('div');
    bannerEl.className = 'liquidation-debt-banner';
    uiLayer.appendChild(bannerEl);
    this.liquidationState.bannerEl = bannerEl;

    this.refreshLiquidationVisuals();
    this.showToast(`💰 BÁN ĐẤT TRẢ NỢ`, `Thiếu ${this.formatMoney(Math.max(0, amount - (player.money || 0)))}`);
    this.resetTurnTimer();
  }

  toggleLiquidationTile(tileIndex) {
    const state = this.liquidationState;
    if (!state || !state.ownedTiles.includes(tileIndex)) return;
    if (state.selectedSet.has(tileIndex)) {
      state.selectedSet.delete(tileIndex);
    } else {
      state.selectedSet.add(tileIndex);
    }
    this.playHopSound();
    this.refreshLiquidationVisuals();
  }

  updateLiquidationOverlays() {
    const state = this.liquidationState;
    if (!state || !this.camera) return;
    this.camera.updateMatrixWorld();

    state.badges.forEach((badge, idx) => {
      const center = this.tileCenters[idx];
      if (!center) return;
      const p = new THREE.Vector3(center.x, 1.35, center.z).project(this.camera);
      badge.style.left = `${(p.x + 1) * 50}%`;
      badge.style.top = `${(1 - p.y) * 50}%`;
    });

    if (state.bannerEl && this.btnRoll) {
      const left = this.btnRoll.style.left || '50%';
      const top = this.btnRoll.style.top || '62%';
      state.bannerEl.style.left = left;
      state.bannerEl.style.top = `calc(${top} - 34px)`;
    }
  }

  refreshLiquidationVisuals() {
    const state = this.liquidationState;
    if (!state) return;

    let selectedRefund = 0;
    let maxRefund = 0;
    state.ownedTiles.forEach(idx => {
      const val = this.getPropertySellValue(idx);
      maxRefund += val;
      if (state.selectedSet.has(idx)) selectedRefund += val;
    });

    this.applyBoardDimAndHighlight((_mesh, idx) => {
      if (!state.ownedTiles.includes(idx)) return null;
      const isChecked = state.selectedSet.has(idx);
      return {
        highlighted: true,
        intensity: isChecked ? 0.95 : 0.45,
        liftY: isChecked ? 0.24 : 0.08
      };
    });

    state.badges.forEach((badge, idx) => {
      const isChecked = state.selectedSet.has(idx);
      const val = this.getPropertySellValue(idx);
      badge.classList.toggle('checked', isChecked);
      badge.innerHTML = `<span class="liquidation-badge-check">${isChecked ? '✓' : ''}</span><span>+${this.formatMoney(val)}</span>`;
    });

    const cash = state.player.money || 0;
    const shortfall = Math.max(0, state.amount - cash);
    if (state.bannerEl) {
      state.bannerEl.textContent = `Cần thêm: ${this.formatMoney(shortfall)} • Đã chọn bán: +${this.formatMoney(selectedRefund)}`;
    }

    if (this.btnRoll) {
      if (cash + maxRefund < state.amount) {
        this.btnRoll.disabled = false;
        this.btnRoll.classList.remove('sell-mode');
        this.btnRoll.classList.add('bankrupt-mode');
        this.btnRoll.textContent = '💀 PHÁ SẢN';
      } else if (cash + selectedRefund >= state.amount) {
        this.btnRoll.disabled = false;
        this.btnRoll.classList.remove('bankrupt-mode');
        this.btnRoll.classList.add('sell-mode');
        this.btnRoll.textContent = `BÁN (+${this.formatMoney(selectedRefund)})`;
      } else {
        this.btnRoll.disabled = true;
        this.btnRoll.classList.remove('bankrupt-mode');
        this.btnRoll.classList.add('sell-mode');
        this.btnRoll.textContent = `THIẾU ${this.formatMoney(state.amount - cash - selectedRefund)}`;
      }
    }

    this.updateLiquidationOverlays();
  }

  exitLiquidationBoardMode() {
    const state = this.liquidationState;
    if (!state) return;
    this.stopTurnTimer();
    this.liquidationState = null;
    this.restoreBoardDimAndHighlight();

    state.badges.forEach(badge => badge.remove());
    if (state.bannerEl) state.bannerEl.remove();

    if (this.btnRoll) {
      this.btnRoll.classList.remove('sell-mode', 'bankrupt-mode');
      this.btnRoll.textContent = 'QUAY';
      this.btnRoll.disabled = true;
    }
  }

  confirmLiquidationSale(forceAuto = false) {
    const state = this.liquidationState;
    if (!state) return;

    const { player, amount, reason, creditor, onPaid, ownedTiles, selectedSet } = state;
    const cash = player.money || 0;
    const maxRefund = ownedTiles.reduce((sum, idx) => sum + this.getPropertySellValue(idx), 0);

    if (cash + maxRefund < amount) {
      this.exitLiquidationBoardMode();
      this.declareBankruptcy(player, { reason, creditor });
      return;
    }

    let selectedRefund = Array.from(selectedSet).reduce((sum, idx) => sum + this.getPropertySellValue(idx), 0);
    if (forceAuto && cash + selectedRefund < amount) {
      for (const idx of ownedTiles) {
        if (cash + selectedRefund >= amount) break;
        if (!selectedSet.has(idx)) {
          selectedSet.add(idx);
          selectedRefund += this.getPropertySellValue(idx);
        }
      }
    }

    if (cash + selectedRefund < amount) return;

    const tilesToSell = Array.from(selectedSet);
    this.exitLiquidationBoardMode();
    tilesToSell.forEach(idx => this.sellProperty(player, idx));
    if (onPaid) onPaid();
  }

  // Mở bảng Quản lý Bất động sản chủ động khi click vào Tài sản trên HUD
  showAssetManagerModal(playerIndex) {
    if (this.pendingLiquidation || this.liquidationState || this.tileSelectState) return; // Không cho mở đè khi đang chọn ô trên bàn cờ
    const player = this.players[playerIndex];
    if (!player) return;
    this.renderAssetsModal(playerIndex, null);
  }

  closeAssetsModal() {
    const overlay = document.getElementById('assets-modal-overlay');
    if (overlay) overlay.classList.add('hidden');
  }

  // Render Modal dùng chung cho cả "Quản lý Bất động sản" và "NGUY CƠ PHÁ SẢN"
  renderAssetsModal(playerIndex, liquidation = null) {
    const player = this.players[playerIndex];
    const overlay = document.getElementById('assets-modal-overlay');
    const modal = document.getElementById('assets-modal');
    const title = document.getElementById('assets-title');
    const closeX = document.getElementById('btn-assets-close-x');
    const debtBox = document.getElementById('assets-debt-box');
    const listEl = document.getElementById('assets-list');
    const footerEl = document.getElementById('assets-footer');
    if (!player || !overlay || !modal || !listEl || !footerEl) return;

    const isForced = !!liquidation;
    const isLocalOwner = this.canLocalHumanControl(player);
    const canSell = isForced
      ? isLocalOwner
      : (isLocalOwner && !this.isGameOver && playerIndex === this.currentPlayerIndex && !this.isRolling && !this.isMoving);

    const theme = this.getPlayerTheme(player);
    modal.classList.toggle('danger', isForced);
    modal.style.setProperty('--build-header-bg', theme.headerBg);

    if (closeX) {
      closeX.classList.toggle('hidden', isForced);
      closeX.onclick = () => this.closeAssetsModal();
    }

    if (isForced) {
      const shortfall = Math.max(0, liquidation.amount - (player.money || 0));
      if (title) title.textContent = 'NGUY CƠ PHÁ SẢN';
      if (debtBox) {
        debtBox.classList.remove('hidden');
        document.getElementById('debt-required').textContent = this.formatMoney(liquidation.amount);
        document.getElementById('debt-current').textContent = this.formatMoney(player.money);
        document.getElementById('debt-shortfall').textContent = this.formatMoney(shortfall);
      }
    } else {
      if (title) title.textContent = `TÀI SẢN • ${player.name.toUpperCase()}`;
      if (debtBox) debtBox.classList.add('hidden');
    }

    const levelLabels = ['Đất trống', 'Nhà 1', 'Nhà 2', 'Nhà 3', 'Chung cư'];
    const props = (player.properties || []).filter(id => this.tileOwnership[id]?.owner === player.index);

    if (props.length === 0) {
      listEl.innerHTML = `<div class="assets-empty">${isForced ? 'Không còn tài sản' : 'Chưa có tài sản'}</div>`;
    } else {
      listEl.innerHTML = '';
      props.forEach(tileIndex => {
        const tile = this.tiles[tileIndex] || { name: `Ô ${tileIndex}`, icon: '🏠' };
        const ownership = this.tileOwnership[tileIndex];
        const sellVal = this.getPropertySellValue(tileIndex);
        const levelText = tile.group === 'specialPurple' ? 'Danh thắng' : (levelLabels[ownership?.level || 0] || 'Đất trống');

        const row = document.createElement('div');
        row.className = 'asset-row';
        row.innerHTML = `
          <div class="asset-row-left">
            <span class="asset-row-icon">${tile.icon || '🏠'}</span>
            <div class="asset-row-info">
              <span class="asset-row-name">${tile.name}</span>
              <span class="asset-row-meta">${levelText}</span>
            </div>
          </div>
          <button type="button" class="btn-sell-asset" ${canSell ? '' : 'disabled'}>
            BÁN +${this.formatMoney(sellVal)}
          </button>
        `;
        const btnSell = row.querySelector('.btn-sell-asset');
        if (btnSell && canSell) {
          btnSell.onclick = () => {
            this.sellProperty(player, tileIndex);
            this.renderAssetsModal(playerIndex, this.pendingLiquidation);
          };
        }
        listEl.appendChild(row);
      });
    }

    if (isForced) {
      footerEl.classList.remove('hidden');
      const hasEnough = (player.money || 0) >= liquidation.amount;
      if (hasEnough) {
        footerEl.innerHTML = `<button type="button" id="btn-assets-pay" class="btn-build-buy"><span>THANH TOÁN -${this.formatMoney(liquidation.amount)}</span><span>💵</span></button>`;
        document.getElementById('btn-assets-pay').onclick = () => {
          const cb = this.pendingLiquidation?.onPaid;
          this.pendingLiquidation = null;
          this.closeAssetsModal();
          if (cb) cb();
        };
      } else if (props.length > 0) {
        const remain = liquidation.amount - (player.money || 0);
        footerEl.innerHTML = `<button type="button" class="btn-build-buy" disabled><span>CÒN THIẾU ${this.formatMoney(remain)}</span></button>`;
      } else {
        footerEl.innerHTML = `<button type="button" id="btn-assets-bankrupt" class="btn-build-buy danger"><span>💀 PHÁ SẢN</span></button>`;
        document.getElementById('btn-assets-bankrupt').onclick = () => {
          const ctx = this.pendingLiquidation;
          this.pendingLiquidation = null;
          this.closeAssetsModal();
          this.declareBankruptcy(player, { reason: ctx?.reason, creditor: ctx?.creditor });
        };
      }
    } else {
      footerEl.innerHTML = '';
      footerEl.classList.add('hidden');
    }

    overlay.classList.remove('hidden');
  }

  // Xử lý Phá sản cá nhân: Ẩn quân cờ 3D, giải phóng BĐS, loại khỏi lượt & kiểm tra Quán quân Tỷ Phú
  declareBankruptcy(player, { reason = '', creditor = null } = {}) {
    if (!player || player.isBankrupt) return;

    // Chuyển toàn bộ tiền mặt còn lại cho chủ nợ (nếu nợ người chơi khác)
    const leftover = Math.max(0, player.money || 0);
    if (creditor && creditor !== player && !creditor.isBankrupt && leftover > 0) {
      creditor.money = (creditor.money || 0) + leftover;
      this.showFloatMoney(creditor.index, `+${this.formatMoney(leftover)}`);
    }

    // Đảm bảo toàn bộ BĐS còn sót (nếu có) được trả về ngân hàng và xóa mô hình 3D
    (player.properties || []).slice().forEach(tileIndex => {
      if (this.tileOwnership[tileIndex]?.owner === player.index) {
        this.tileOwnership[tileIndex] = null;
        if (this.tileShield) this.tileShield[tileIndex] = false;
        if (this.tileBlackoutTurns) this.tileBlackoutTurns[tileIndex] = 0;
        this.removeBuildingGroup(this.tileMeshes[tileIndex]);
        this.refreshGroupTileTextures(tileIndex);
      }
    });
    player.properties = [];
    player.money = 0;
    player.isBankrupt = true;
    player.inJail = false;
    player.jailTurns = 0;
    player.consecutiveDoubles = 0;
    this.lastRollDoubles = false;

    // Ẩn quân cờ & bóng khỏi bàn cờ 3D, đồng thời nhả lún ô đang đứng nếu trống
    if (player.group) player.group.visible = false;
    if (player.shadow) player.shadow.visible = false;
    if (!this.isAnyPlayerOnTile(player.currentTileIndex, player)) {
      this.setTileSunken(player.currentTileIndex, false);
    }

    this.playRentSound();
    this.updateFinanceUI();
    this.updateStatusDisplay();
    this.showToast(`💀 ${player.name} PHÁ SẢN`, reason || 'Đã bị loại');

    // Nếu chỉ còn 1 người chơi duy nhất chưa phá sản -> Quán quân Tỷ Phú!
    const alivePlayers = this.players.filter(p => !p.isBankrupt);
    if (alivePlayers.length === 1) {
      this.scheduleTurnTask(900, () => {
        this.triggerVictory(alivePlayers[0], {
          tag: 'QUÁN QUÂN TỶ PHÚ',
          title: 'QUÁN QUÂN TỶ PHÚ!',
          subtitle: `${alivePlayers[0].name} là tỷ phú duy nhất còn trụ vững trên bàn cờ!`,
          showLandmarks: false
        });
      });
      return;
    }

    this.scheduleNextTurn(1400);
  }

  // Xử lý người chơi tự thoát giữa trận: mất tiền cọc, xóa sạch tiền và nhà đất đang sở hữu
  forfeitPlayer(playerIndex, { reason = '', silent = false, skipTurnAdvance = false } = {}) {
    const idx = Number(playerIndex);
    const player = Number.isNaN(idx) ? null : this.players[idx];
    if (!player || player.isBankrupt) return false;

    for (let tileIndex = 0; tileIndex < this.tileOwnership.length; tileIndex++) {
      if (this.tileOwnership[tileIndex]?.owner === player.index) {
        this.tileOwnership[tileIndex] = null;
        if (this.tileShield) this.tileShield[tileIndex] = false;
        if (this.tileBlackoutTurns) this.tileBlackoutTurns[tileIndex] = 0;
        this.removeBuildingGroup(this.tileMeshes[tileIndex]);
        this.refreshGroupTileTextures(tileIndex);
      }
    }

    player.properties = [];
    player.money = 0;
    player.netWorth = 0;
    player.isBankrupt = true;
    player.inJail = false;
    player.jailTurns = 0;
    player.consecutiveDoubles = 0;
    this.lastRollDoubles = false;

    if (player.group) player.group.visible = false;
    if (player.shadow) player.shadow.visible = false;
    if (!this.isAnyPlayerOnTile(player.currentTileIndex, player)) {
      this.setTileSunken(player.currentTileIndex, false);
    }

    this.updateFinanceUI();
    this.updateStatusDisplay();
    if (!silent) {
      this.showToast(`🚪 ${player.name} ĐÃ THOÁT TRẬN`, reason || 'Mất tiền cọc và toàn bộ tiền, nhà đất');
    }

    const alivePlayers = this.players.filter(p => !p.isBankrupt);
    if (alivePlayers.length === 1) {
      setTimeout(() => {
        this.triggerVictory(alivePlayers[0], {
          tag: 'QUÁN QUÂN TỶ PHÚ',
          title: 'QUÁN QUÂN TỶ PHÚ!',
          subtitle: `${alivePlayers[0].name} là tỷ phú duy nhất còn trụ vững trên bàn cờ!`,
          showLandmarks: false
        });
      }, 700);
      return true;
    }

    if (!skipTurnAdvance && player.index === this.currentPlayerIndex) {
      this.nextTurn();
    }
    return true;
  }

  // Tung xúc xắc trong tù: nếu ra đôi thì thả tự do đi tiếp; nếu không thì ở lại tù
  rollDiceForJail(player) {
    this.animateDiceThrow((d1, d2) => {
      if (d1 === d2) {
        player.inJail = false;
        player.jailTurns = 0;
        player.consecutiveDoubles = 0;
        this.playCheerSound();
        this.showToast(`🎉 ĐÔI [${d1}-${d2}] • THOÁT TÙ`, `${player.name} đi ${d1 + d2} bước`);
        this.updateFinanceUI();
        this.updateStatusDisplay();
        this.hopPlayerSteps(d1 + d2);
      } else {
        this.playRentSound();
        this.showToast(`⛓️ Ở LẠI TÙ (${player.jailTurns}/3)`, `${player.name} [${d1}-${d2}]`);
        this.updateFinanceUI();
        this.updateStatusDisplay();
        this.scheduleNextTurn(1800);
      }
    });
  }

  // ==========================================
  // 10. RENDER LOOP
  // ==========================================
  animate(time) {
    requestAnimationFrame(this.animate);
    if (document.hidden) return;

    const isBusy = this.isRolling || this.isMoving || (this.activePopAnimations > 0) || this._hasActiveSpring;
    if (!isBusy && (time - (this._lastRenderTime || 0) < 50)) {
      return;
    }
    this._lastRenderTime = time;

    // Cập nhật dao động lò xo đàn hồi (Spring physics) cho tất cả các ô
    const stiffness = 0.28;
    const damping = 0.68;
    let springActive = false;
    if (this.tileMeshes) {
      for (let i = 0; i < 40; i++) {
        const mesh = this.tileMeshes[i];
        if (!mesh) continue;
        const targetY = (mesh.userData && mesh.userData.targetY !== undefined) ? mesh.userData.targetY : 0.375;
        const diff = targetY - mesh.position.y;
        const vy = mesh.userData.vy || 0;
        if (Math.abs(diff) <= 0.0005 && Math.abs(vy) <= 0.0005) {
          if (mesh.position.y !== targetY) mesh.position.y = targetY;
          mesh.userData.vy = 0;
          continue;
        }
        springActive = true;
        mesh.userData.vy = (vy + diff * stiffness) * damping;
        mesh.position.y += mesh.userData.vy;
      }
    }
    this._hasActiveSpring = springActive;

    // Nhảy idle bob nhẹ nhàng trên mặt ô cho các nhân vật không di chuyển
    const activePlayer = this.isMoving ? (this.movingPlayer || this.players[this.currentPlayerIndex]) : null;
    if (this.players && this.players.length > 0) {
      this.players.forEach(p => {
        if (p.isBankrupt) return;
        if (p !== activePlayer && p.group) {
          const bob = Math.sin(time * 0.0035 + p.bobOffset) * 0.05;
          const basePos = this.tileCenters[p.currentTileIndex];
          const currentMesh = this.tileMeshes[p.currentTileIndex];
          if (basePos && currentMesh) {
            const tileTop = currentMesh.position.y + 0.375;
            p.group.position.set(basePos.x + p.offset.x, tileTop + bob, basePos.z + p.offset.z);
            p.shadow.position.set(basePos.x + p.offset.x, tileTop + 0.01, basePos.z + p.offset.z);
            const shadowScale = THREE.MathUtils.lerp(1.0, 0.85, Math.max(0, bob / 0.05));
            p.shadow.scale.set(shadowScale, shadowScale, 1);
          }
        }

        // Animate sprite idle luân phiên 2 frame
        if (p.spriteFrames && p.spriteFrames.length >= 2 && p.spriteMat) {
          if (time - p.spriteLastSwitch > this.spriteInterval) {
            p.spriteFrameIndex = (p.spriteFrameIndex + 1) % p.spriteFrames.length;
            p.spriteMat.map = p.spriteFrames[p.spriteFrameIndex];
            p.spriteLastSwitch = time;
          }
        }
      });
    }

    this.renderer.render(this.scene, this.camera);
    this.updateChatBubbles();
  }

  showChatBubble(playerIndex, text, durationMs = 4200) {
    const layer = document.getElementById('comic-chat-layer');
    const idx = Number(playerIndex);
    if (!layer || Number.isNaN(idx) || !this.players || !this.players[idx]) return;
    const msgText = String(text || '').trim();
    if (!msgText) return;

    const old = this.chatBubbles.get(idx);
    if (old) {
      if (old.fadeTimer) clearTimeout(old.fadeTimer);
      if (old.removeTimer) clearTimeout(old.removeTimer);
      old.el.remove();
    }

    const el = document.createElement('div');
    el.className = 'comic-chat-bubble';
    el.textContent = msgText;
    layer.appendChild(el);

    const entry = {
      el,
      fadeTimer: setTimeout(() => el.classList.add('is-fading'), Math.max(400, durationMs - 260)),
      removeTimer: setTimeout(() => {
        el.remove();
        if (this.chatBubbles.get(idx) === entry) {
          this.chatBubbles.delete(idx);
        }
      }, durationMs)
    };
    this.chatBubbles.set(idx, entry);
    this.updateChatBubbles();
  }

  updateChatBubbles() {
    if (!this.chatBubbles || this.chatBubbles.size === 0 || !this.camera || !this.renderer) return;
    const w = this.renderer.domElement.clientWidth || window.innerWidth;
    const h = this.renderer.domElement.clientHeight || window.innerHeight;
    const vec = this._bubbleProjVec;

    this.chatBubbles.forEach((entry, idx) => {
      const p = this.players[idx];
      if (!p || !p.group || !p.group.visible) {
        entry.el.style.display = 'none';
        return;
      }
      const spriteChild = p.group.children && p.group.children[0];
      const headY = (spriteChild && spriteChild.scale ? spriteChild.scale.y : 2.2) + 0.35;
      vec.set(p.group.position.x, p.group.position.y + headY, p.group.position.z);
      vec.project(this.camera);

      if (vec.z > 1) {
        entry.el.style.display = 'none';
        return;
      }

      const rawX = (vec.x * 0.5 + 0.5) * w;
      const rawY = (-vec.y * 0.5 + 0.5) * h;
      const x = Math.max(115, Math.min(w - 115, rawX));
      const y = Math.max(76, Math.min(h - 90, rawY));

      entry.el.style.display = 'block';
      entry.el.style.left = `${x.toFixed(1)}px`;
      entry.el.style.top = `${y.toFixed(1)}px`;
    });
  }
}

// =====================================================================
// TÍCH HỢP PHÒNG CHƠI TRỰC TUYẾN WEBSOCKET, MÁY AI (BOT) & KẾT QUẢ VÁN
// =====================================================================
window.addEventListener('DOMContentLoaded', async () => {
  const kn = window.KetNoiMayChu;
  if (!kn) return;
  if (!kn.batBuocDangNhap()) return;

  const params = new URLSearchParams(window.location.search);
  const maCode = (params.get('phong') || '').trim().toUpperCase();
  const exitKey = maCode ? `cotyphu_exited_${maCode}` : null;
  if (exitKey && sessionStorage.getItem(exitKey)) {
    window.location.replace('trang_chu.html');
    return;
  }

  let wsClient = null;
  let daThoatTran = false;
  function roiBanCoVe(dichDen) {
    daThoatTran = true;
    if (exitKey) {
      try { sessionStorage.setItem(exitKey, '1'); } catch (_) {}
    }
    if (wsClient) wsClient.dong();
    window.location.replace(dichDen);
  }
  window.addEventListener('pageshow', (e) => {
    if (e.persisted && (daThoatTran || (exitKey && sessionStorage.getItem(exitKey)))) {
      window.location.replace('trang_chu.html');
    }
  });

  const game = new CoTyPhu3D();
  window.game = game;

  const tkHienTai = kn.layTaiKhoanHienTai();

  const elRoomCode = document.getElementById('ban-co-room-label');
  const btnChatToggle = document.getElementById('btn-ban-co-chat');
  const btnMicToggle = document.getElementById('btn-ban-co-mic');
  const btnSpeakerToggle = document.getElementById('btn-ban-co-speaker');
  const chatForm = document.getElementById('ban-co-chat-form');
  const chatInput = document.getElementById('ban-co-chat-input');
  const btnExitMatch = document.getElementById('btn-ban-co-exit');
  const exitMatchModal = document.getElementById('exit-match-modal');
  const exitMatchDesc = document.getElementById('exit-match-desc');
  const btnCancelExit = document.getElementById('btn-cancel-exit');
  const btnConfirmExit = document.getElementById('btn-confirm-exit');
  let micPhong = null;
  let gheCuaToi = null;
  let thongTinPhong = null;

  if (btnExitMatch && exitMatchModal) {
    btnExitMatch.addEventListener('click', () => {
      if (game.isGameOver) {
        roiBanCoVe('trang_chu.html');
        return;
      }
      if (exitMatchDesc) {
        const cuoc = thongTinPhong ? Number(thongTinPhong.mucCuocXu || 0) : 0;
        const cuocText = cuoc > 0
          ? `<strong>tiền cọc (${cuoc.toLocaleString('vi-VN')} Xu)</strong>`
          : '<strong>tiền cọc phòng (nếu có)</strong>';
        exitMatchDesc.innerHTML =
          `Nếu thoát giữa trận, bạn sẽ mất ${cuocText} và <strong>mất toàn bộ tiền mặt cùng nhà đất</strong> đang có. Những người còn lại vẫn tiếp tục chơi.`;
      }
      exitMatchModal.classList.remove('hidden');
    });
  }

  btnCancelExit?.addEventListener('click', () => {
    exitMatchModal?.classList.add('hidden');
  });

  exitMatchModal?.addEventListener('click', (e) => {
    if (e.target === exitMatchModal) {
      exitMatchModal.classList.add('hidden');
    }
  });

  btnConfirmExit?.addEventListener('click', () => {
    btnConfirmExit.disabled = true;
    const seatIdx = (typeof gheCuaToi === 'number') ? gheCuaToi : game.currentPlayerIndex;
    game.forfeitPlayer(seatIdx, { silent: true, skipTurnAdvance: true });

    if (wsClient) {
      wsClient.gui({
        loai: 'NGUOI_CHOI_THOAT_TRAN',
        maTaiKhoan: tkHienTai ? tkHienTai.maTaiKhoan : null,
        viTriGhe: seatIdx,
        tenHienThi: tkHienTai ? tkHienTai.hoTen : 'Người chơi'
      });
      setTimeout(() => {
        roiBanCoVe('trang_chu.html');
      }, 250);
    } else {
      roiBanCoVe('trang_chu.html');
    }
  });

  if (btnChatToggle && chatForm) {
    btnChatToggle.addEventListener('click', () => {
      const dangAn = chatForm.classList.toggle('hidden');
      if (!dangAn && chatInput) chatInput.focus();
    });
  }

  chatInput?.addEventListener('keydown', (e) => {
    if (e.key === 'Escape' && chatForm) {
      chatForm.classList.add('hidden');
    }
  });

  if (chatForm && chatInput) {
    chatForm.addEventListener('submit', (e) => {
      e.preventDefault();
      const text = chatInput.value.trim();
      if (!text) return;
      if (wsClient) {
        wsClient.gui({
          loai: 'CHAT_PHONG',
          viTriGhe: gheCuaToi,
          nguoiGui: tkHienTai ? tkHienTai.hoTen : 'Người chơi',
          noiDung: text
        });
      } else {
        game.showChatBubble(game.currentPlayerIndex, text);
      }
      chatInput.value = '';
      chatForm.classList.add('hidden');
    });
  }

  kn.khoiTaoLoaPhong({
    nutLoa: btnSpeakerToggle,
    onThayDoi: (loaBat) => {
      game.soundEnabled = loaBat;
      if (micPhong) micPhong.datTatLoa(!loaBat);
    }
  });

  if (!maCode) {
    if (btnMicToggle) btnMicToggle.hidden = true;
    // shortcut: chế độ 2v2 dùng chung bàn cờ 4 người offline, cần bổ sung luật cộng điểm đội khi làm backend 2v2
    const cheDo = params.get('cheDo');
    if (elRoomCode) {
      elRoomCode.textContent = cheDo === 'dau_doi'
        ? '⚔️ Chế độ Đấu Đội 2v2 (1&3 vs 2&4)'
        : '🎮 Chế độ Bàn Cờ 4 Người';
    }
    return;
  }

  const cheDo = params.get('cheDo');
  if (elRoomCode) {
    elRoomCode.textContent = cheDo === 'dau_doi'
      ? `⚔️ Đấu Đội 2v2 • Phòng #${maCode}`
      : `🚪 Phòng #${maCode}`;
  }

  // Khóa ngay nút quay và bộ đếm giờ cho tới khi nhận đủ cấu hình phòng + trạng thái từ máy chủ
  game.stopTurnTimer();
  if (game.btnRoll) {
    game.btnRoll.disabled = true;
    game.btnRoll.textContent = 'ĐANG TẢI...';
  }

  let laNguoiDieuPhoiBot = false;
  let dangApDungDongBo = false;
  let dangChayHoatAnhTuXa = false;
  let pendingRemoteSnap = null;
  let remoteAnimTimer = null;
  let daGuiKetQua = false;
  let daHienThuongXu = false;
  let lastAppliedSeq = 0;
  let pendingOutgoingSync = null;
  let daApDungCauHinhPhong = false;

  function capNhatQuyenDieuPhoiBot() {
    const coord = game.players.find(pl => !pl.isBankrupt && !pl.isBot && pl.maTaiKhoan != null)
      || game.players.find(pl => !pl.isBot && pl.maTaiKhoan != null);
    laNguoiDieuPhoiBot = !!(coord && tkHienTai && Number(coord.maTaiKhoan) === Number(tkHienTai.maTaiKhoan));
  }

  function soHuuLuot(player) {
    if (!thongTinPhong || gheCuaToi === null || !player) return false;
    if (player.isBot) return laNguoiDieuPhoiBot;
    return player.index === gheCuaToi
      && (!player.maTaiKhoan || !tkHienTai || Number(player.maTaiKhoan) === Number(tkHienTai.maTaiKhoan));
  }

  function denLuotMayKhachKhac() {
    return !soHuuLuot(game.players[game.currentPlayerIndex]);
  }

  game.shouldHandleTurnLocally = (player) => soHuuLuot(player) && !player.isBankrupt;

  game.canLocalHumanControl = (player) => {
    return !!player && !player.isBot && !player.isBankrupt && game.shouldHandleTurnLocally(player);
  };

  try {
    const res = await kn.goiApi(`/api/van-choi/phong/${encodeURIComponent(maCode)}`);
    thongTinPhong = res.phong;
    if (thongTinPhong) {
      apDungCauHinhPhongVaoBanCo(thongTinPhong);
    }
    if (res.trangThaiDongBo) {
      apDungTrangThaiTuMayChu(res.trangThaiDongBo);
    }
    if ((res.phong && res.phong.trangThai === 'KET_THUC')
        || (res.vanChoi && res.vanChoi.trangThai === 'HOAN_THANH')) {
      const van = res.vanChoi || {};
      let winner = null;
      if (van.maNguoiThang != null) {
        winner = game.players.find(pl => !pl.isBot && Number(pl.maTaiKhoan) === Number(van.maNguoiThang)) || null;
      }
      if (!winner && van.tenNguoiThang) {
        winner = game.players.find(pl => pl.name === van.tenNguoiThang) || null;
      }
      if (!winner) {
        const alive = game.players.filter(pl => !pl.isBankrupt);
        const pool = alive.length > 0 ? alive : game.players;
        winner = pool.slice().sort((a, b) => game.calculateNetWorth(b) - game.calculateNetWorth(a))[0];
      }
      daGuiKetQua = true;
      game.triggerVictory(winner, {
        tag: 'TRẬN ĐẤU ĐÃ KẾT THÚC',
        title: van.lyDoThang || 'TRẬN ĐẤU ĐÃ KẾT THÚC',
        subtitle: '',
        showLandmarks: false,
        fromRemote: true
      });
    }
  } catch (_) {}

  function apDungCauHinhPhongVaoBanCo(phong) {
    const dsNguoi = phong.danhSachNguoiChoi || [];
    if (!dsNguoi.length) return;
    thongTinPhong = phong;

    if (tkHienTai) {
      const cuaToi = dsNguoi.find(n => !n.laBot && Number(n.maTaiKhoan) === Number(tkHienTai.maTaiKhoan));
      if (cuaToi) gheCuaToi = cuaToi.viTriGhe;
    }

    let localCfg = null;
    try {
      const rawCfg = phong.maCode ? localStorage.getItem(`cotyphu_cfg_${phong.maCode}`) : null;
      if (rawCfg) localCfg = JSON.parse(rawCfg);
    } catch (_) {}

    const vonKhoiDiemApDung = (localCfg && Number(localCfg.vonKhoiDiem)) || phong.vonKhoiDiem || 15000;
    const thoiGianTranPhutApDung = (localCfg && Number(localCfg.thoiGianTranPhut)) || phong.thoiGianTranPhut || 20;
    const thoiGianLuotGiayApDung = (localCfg && Number(localCfg.thoiGianLuotGiay)) || 15;

    if (!daApDungCauHinhPhong) {
      game.matchTimeLeftSec = thoiGianTranPhutApDung * 60;
      game.turnDurationSec = thoiGianLuotGiayApDung;
      game.startMatchTimer();
    }

    const daDungMau = new Set();
    for (let idx = 0; idx < 4; idx++) {
      const nc = dsNguoi.find(x => x.viTriGhe === idx);
      const p = game.players[idx];
      const hudCard = document.getElementById(`hud-player-${idx}`);
      if (!p) continue;

      if (!nc) {
        p.isBankrupt = true;
        p.money = 0;
        p.netWorth = 0;
        if (p.group) p.group.visible = false;
        if (p.shadow) p.shadow.visible = false;
        if (hudCard) hudCard.classList.add('hidden');
        continue;
      }

      const nvMeta = kn.NHAN_VAT[nc.nhanVat] || kn.NHAN_VAT[idx] || kn.NHAN_VAT[0];
      let colorSlot = (typeof nc.nhanVat === 'number' && nc.nhanVat >= 0 && nc.nhanVat < 4 && !daDungMau.has(nc.nhanVat))
        ? nc.nhanVat
        : [0, 1, 2, 3].find(s => !daDungMau.has(s));
      if (typeof colorSlot !== 'number') colorSlot = idx % 4;
      daDungMau.add(colorSlot);
      const colorMeta = kn.NHAN_VAT[colorSlot] || kn.NHAN_VAT[0];

      const doiNhanVat = p.nhanVat !== nvMeta.id;
      p.name = nc.tenHienThi;
      p.nhanVat = nvMeta.id;
      p.icon = nvMeta.bieuTuong;
      p.themeIndex = colorSlot;
      p.color = colorMeta.mau;
      p.isBot = !!nc.laBot;
      p.maTaiKhoan = nc.maTaiKhoan || null;
      if (!daApDungCauHinhPhong) {
        p.money = vonKhoiDiemApDung;
        p.netWorth = p.money;
      }

      if (!daApDungCauHinhPhong || doiNhanVat) {
        const spriteUris = game.characterSpriteUris(nvMeta.id) || [nvMeta.anh];
        if (spriteUris && p.spriteMat) {
          const oldFrames = Array.isArray(p.spriteFrames) ? p.spriteFrames : [];
          const frames = spriteUris.map(uri => {
            const tex = new THREE.TextureLoader().load(uri);
            tex.encoding = THREE.sRGBEncoding;
            return tex;
          });
          p.spriteFrames = frames;
          p.spriteMat.map = frames[0];
          p.spriteMat.needsUpdate = true;
          oldFrames.forEach(t => {
            if (t && typeof t.dispose === 'function' && !frames.includes(t)) t.dispose();
          });
        }
      }

      if (hudCard) {
        hudCard.classList.remove('hidden');
        hudCard.style.setProperty('--p-color', colorMeta.mau);
        hudCard.style.setProperty('--p-dark', colorMeta.mauDam);
        const nameSpan = hudCard.querySelector('.hud-player-name');
        if (nameSpan) {
          nameSpan.innerHTML = `${nc.tenHienThi}${nc.laBot ? '<span class="hud-bot-tag">BOT</span>' : ''}`;
        }
        const imgEl = document.getElementById(`hud-avatar-img-${idx}`);
        const spriteSrc = nc.anhDaiDien || game.characterSpriteUris(nvMeta.id)?.[0] || nvMeta.anh;
        if (imgEl && spriteSrc) {
        imgEl.src = spriteSrc;
        imgEl.alt = nc.anhDaiDien ? `Ảnh đại diện (${nvMeta.ten})` : nvMeta.ten;
      }
      }
    }

    if (!daApDungCauHinhPhong) {
      for (let i = 0; i < 40; i++) {
        const own = game.tileOwnership[i];
        if (own && typeof own.owner === 'number') {
          game.updateTileBuildingMesh(i, own.owner, own.level || 0);
        }
      }

      // Đảm bảo lượt đầu tiên thuộc về ghế đang hoạt động
      const firstAlive = game.players.findIndex(pl => !pl.isBankrupt);
      if (firstAlive >= 0) game.currentPlayerIndex = firstAlive;
      daApDungCauHinhPhong = true;
    }

    capNhatQuyenDieuPhoiBot();
    game.updateFinanceUI();
    kiemTraKhoaNutVaKichHoatBot();
  }

  function taoBanSaoTrangThai() {
    return {
      currentPlayerIndex: game.currentPlayerIndex,
      totalTurnsPlayed: game.totalTurnsPlayed,
      matchTimeLeftSec: game.matchTimeLeftSec,
      turnDurationSec: game.turnDurationSec,
      tileOwnership: game.tileOwnership,
      tileFestivalMult: game.tileFestivalMult,
      tileShield: game.tileShield,
      tileBlackoutTurns: game.tileBlackoutTurns,
      players: game.players.map(p => ({
        index: p.index,
        currentTileIndex: p.currentTileIndex,
        money: p.money,
        properties: p.properties,
        isBankrupt: p.isBankrupt,
        inJail: p.inJail,
        jailTurns: p.jailTurns,
        jailFreeCards: p.jailFreeCards,
        consecutiveDoubles: p.consecutiveDoubles || 0,
        doubleRentNext: !!p.doubleRentNext
      }))
    };
  }

  function phatDongBoTrangThai(nhanSuKien = 'CAP_NHAT', expectedSeat = game.currentPlayerIndex) {
    if (dangApDungDongBo || dangChayHoatAnhTuXa) return;
    const payload = {
      loai: 'SU_KIEN_BAN_CO',
      suKien: nhanSuKien,
      expectedSeat,
      maTaiKhoan: tkHienTai ? tkHienTai.maTaiKhoan : null,
      nguoiGuiGhe: gheCuaToi,
      trangThaiDongBo: taoBanSaoTrangThai()
    };
    if (!wsClient || !wsClient.gui(payload)) {
      pendingOutgoingSync = payload;
    }
  }

  function apDungTrangThaiTuMayChu(snap, hieuChinh = false) {
    if (!snap || game.isGameOver) return;
    if (typeof snap.seq === 'number' && snap.seq > 0
        && (snap.seq < lastAppliedSeq || (!hieuChinh && snap.seq === lastAppliedSeq))) {
      return;
    }
    if (typeof snap.seq === 'number' && snap.seq > lastAppliedSeq) {
      lastAppliedSeq = snap.seq;
    }

    dangApDungDongBo = true;
    try {
      game.turnEpoch++;
      game.clearPendingTurnTimers();
      game.resetTransientUIState();
      game.cancelActiveAnimations();
      pendingOutgoingSync = null;

      const prevOwnership = Array.isArray(game.tileOwnership) ? game.tileOwnership.slice() : [];
      const prevFestival = Array.isArray(game.tileFestivalMult) ? game.tileFestivalMult.slice() : [];
      const prevShield = Array.isArray(game.tileShield) ? game.tileShield.slice() : [];
      const prevBlackout = Array.isArray(game.tileBlackoutTurns) ? game.tileBlackoutTurns.slice() : [];

      if (typeof snap.currentPlayerIndex === 'number') game.currentPlayerIndex = snap.currentPlayerIndex;
      if (typeof snap.totalTurnsPlayed === 'number') game.totalTurnsPlayed = snap.totalTurnsPlayed;
      if (typeof snap.matchTimeLeftSec === 'number') game.matchTimeLeftSec = snap.matchTimeLeftSec;
      if (typeof snap.turnDurationSec === 'number') game.turnDurationSec = snap.turnDurationSec;
      if (Array.isArray(snap.tileFestivalMult)) game.tileFestivalMult = snap.tileFestivalMult;
      if (Array.isArray(snap.tileShield)) game.tileShield = snap.tileShield;
      if (Array.isArray(snap.tileBlackoutTurns)) game.tileBlackoutTurns = snap.tileBlackoutTurns;

      if (Array.isArray(snap.players)) {
        snap.players.forEach(sp => {
          const p = game.players[sp.index];
          if (!p) return;
          const nextTile = sp.currentTileIndex || 0;

          p.money = sp.money;
          p.properties = sp.properties || [];
          p.isBankrupt = !!sp.isBankrupt;
          const vuaVaoTu = sp.inJail && !p.inJail;
          p.inJail = !!sp.inJail;
          if (vuaVaoTu) game.showToast('🚨 VÀO TÙ CÔN ĐẢO', p.name);
          p.jailTurns = sp.jailTurns || 0;
          p.jailFreeCards = sp.jailFreeCards || 0;
          p.consecutiveDoubles = sp.consecutiveDoubles || 0;
          p.doubleRentNext = !!sp.doubleRentNext;
          p.currentTileIndex = nextTile;
        });
      }

      if (Array.isArray(snap.tileOwnership)) {
        game.tileOwnership = snap.tileOwnership;
        for (let i = 0; i < 40; i++) {
          const prevOwn = prevOwnership[i] || null;
          const own = game.tileOwnership[i] || null;
          const ownerChanged = (prevOwn ? prevOwn.owner : null) !== (own ? own.owner : null)
            || (prevOwn ? prevOwn.level || 0 : 0) !== (own ? own.level || 0 : 0);
          const valueChanged = (prevOwn ? prevOwn.totalValue : null) !== (own ? own.totalValue : null);
          const metaChanged = (prevFestival[i] || 1) !== (game.tileFestivalMult[i] || 1)
            || !!prevShield[i] !== !!game.tileShield[i]
            || (prevBlackout[i] || 0) !== (game.tileBlackoutTurns[i] || 0);

          if (ownerChanged) {
            if (own && typeof own.owner === 'number') {
              game.updateTileBuildingMesh(i, own.owner, own.level || 0);
            } else {
              game.removeBuildingGroup(game.tileMeshes[i]);
            }
            game.refreshGroupTileTextures(i);
          } else if (valueChanged || metaChanged) {
            game.refreshTileTexture(i);
          }
        }
      }

      game.snapAllPlayersToTiles();
      game.syncAllTileSunkenStates();
      capNhatQuyenDieuPhoiBot();
      game.updateStatusDisplay();
      game.updateFinanceUI();
      kiemTraKhoaNutVaKichHoatBot();
      game._lastRenderTime = 0;
    } finally {
      dangApDungDongBo = false;
    }
  }

  function kiemTraKhoaNutVaKichHoatBot() {
    if (game.isGameOver) return;
    capNhatQuyenDieuPhoiBot();
    const p = game.players[game.currentPlayerIndex];
    if (!p || p.isBankrupt) return;

    if (denLuotMayKhachKhac()) {
      if (game.btnRoll) {
        game.btnRoll.disabled = true;
        game.btnRoll.textContent = `LƯỢT: ${p.name}`;
      }
      game.resetTransientUIState();
      return;
    }

    if (p.isBot) {
      if (game.btnRoll) {
        game.btnRoll.disabled = true;
        game.btnRoll.textContent = `🤖 LƯỢT: ${p.name}`;
      }
      game.stopTurnTimer();
      if (p.inJail && !game.isRolling && !game.isMoving) {
        game.scheduleJailTurn(p);
        return;
      }
      if (laNguoiDieuPhoiBot && !game.isRolling && !game.isMoving) {
        game.scheduleBotAction(p, 750, () => game.rollDice({ byBot: true }));
      }
      return;
    }

    if (p.inJail && !game.isRolling && !game.isMoving && !game.liquidationState) {
      game.scheduleJailTurn(p);
      return;
    }

    if (game.btnRoll && !game.liquidationState && !game.tileSelectState && !game.airportSelectState && !game.isRolling && !game.isMoving && !p.inJail) {
      game.btnRoll.textContent = 'QUAY';
      game.btnRoll.disabled = false;
      if (!game.turnTimerInterval) {
        game.resetTurnTimer();
      }
    }
  }

  // Bọc các hàm chuyển trạng thái cốt lõi để đồng bộ WebSocket & kích hoạt Bot mượt mà
  const gocAnimateDiceThrow = game.animateDiceThrow.bind(game);
  game.animateDiceThrow = function (onComplete, presetDice = null) {
    if (this.isGameOver || this.isRolling || this.isMoving) return;
    const dice = presetDice || [
      Math.floor(Math.random() * 6) + 1,
      Math.floor(Math.random() * 6) + 1
    ];
    if (wsClient && !dangApDungDongBo && !dangChayHoatAnhTuXa && !denLuotMayKhachKhac()) {
      const cur = this.players[this.currentPlayerIndex];
      wsClient.gui({
        loai: 'DONG_BO_DI_CHUYEN',
        maTaiKhoan: tkHienTai ? tkHienTai.maTaiKhoan : null,
        viTriGhe: this.currentPlayerIndex,
        fromTile: cur ? cur.currentTileIndex : 0,
        inJail: !!cur?.inJail,
        d1: dice[0],
        d2: dice[1]
      });
    }
    gocAnimateDiceThrow(onComplete, dice);
  };

  function ketThucHoatAnhTuXa(forceCancel = false) {
    if (remoteAnimTimer) {
      clearTimeout(remoteAnimTimer);
      remoteAnimTimer = null;
    }
    if (forceCancel) {
      game.cancelActiveAnimations();
    }
    dangChayHoatAnhTuXa = false;
    game.isRolling = false;
    game.isMoving = false;
    game.movingPlayer = null;
    if (pendingRemoteSnap) {
      const snap = pendingRemoteSnap;
      pendingRemoteSnap = null;
      apDungTrangThaiTuMayChu(snap);
    }
  }

  const gocNextTurn = game.nextTurn.bind(game);
  game.nextTurn = function (...args) {
    const seatTruoc = game.currentPlayerIndex;
    const laLuotCuaMayNay = !denLuotMayKhachKhac();
    if (!laLuotCuaMayNay && !dangApDungDongBo) return;
    gocNextTurn(...args);
    if (laLuotCuaMayNay) {
      phatDongBoTrangThai('CHUYEN_LUOT', seatTruoc);
    }
    kiemTraKhoaNutVaKichHoatBot();
  };

  const gocOnPlayerLanded = game.onPlayerLanded.bind(game);
  game.onPlayerLanded = function (player, tileIndex) {
    const seatTruoc = game.currentPlayerIndex;
    const laLuotCuaMayNay = !denLuotMayKhachKhac();
    if (!laLuotCuaMayNay) return;
    gocOnPlayerLanded(player, tileIndex);
    phatDongBoTrangThai('DUNG_CHAN', seatTruoc);
  };

  const gocTriggerVictory = game.triggerVictory.bind(game);
  game.triggerVictory = function (winner, opts = {}) {
    if (game.isGameOver) return;

    const isFromRemote = !!opts.fromRemote;
    const tag = opts.tag || 'VÔ ĐỊCH BÀN CỜ';
    const title = opts.title || 'CHIẾN THẮNG ĐỘT TỬ!';
    const showLandmarks = opts.showLandmarks !== undefined ? !!opts.showLandmarks : true;
    const subtitle = opts.subtitle !== undefined
      ? opts.subtitle
      : (showLandmarks ? 'Người chơi đã sở hữu trọn vẹn 4 Danh thắng Đất Việt!' : '');

    gocTriggerVictory(winner, { tag, title, subtitle, showLandmarks });

    const btnRestart = document.getElementById('btn-restart-game');
    if (btnRestart) {
      btnRestart.innerHTML = '<span>🏠 VỀ SẢNH PHÒNG CHƠI</span>';
      btnRestart.onclick = () => {
        roiBanCoVe('danh_sach_phong.html');
      };
    }

    if (!isFromRemote && maCode) {
      const coQuyenBaoKetThuc = laNguoiDieuPhoiBot
        || !denLuotMayKhachKhac()
        || (winner && winner.index === gheCuaToi);

      if (coQuyenBaoKetThuc) {
        if (!denLuotMayKhachKhac()) {
          phatDongBoTrangThai('KET_THUC_VAN', game.currentPlayerIndex);
        }
        if (wsClient) {
          wsClient.gui({
            loai: 'KET_THUC_VAN',
            maTaiKhoan: tkHienTai ? tkHienTai.maTaiKhoan : null,
            viTriGheThang: winner ? winner.index : 0,
            tag,
            title,
            lyDoThang: title,
            subtitle,
            showLandmarks,
            trangThaiDongBo: taoBanSaoTrangThai()
          });
        }
        if (!daGuiKetQua) {
          daGuiKetQua = true;
          kn.goiApi('/api/van-choi/ket-thuc', {
            method: 'POST',
            body: {
              maCode,
              viTriGheThang: winner ? winner.index : 0,
              lyDoThang: title,
              tag,
              subtitle,
              showLandmarks,
              tongSoLuot: game.totalTurnsPlayed || 1,
              ketQuaNguoiChoi: game.players.map(p => ({
                index: p.index,
                netWorth: game.calculateNetWorth(p),
                isBankrupt: !!p.isBankrupt
              }))
            }
          }).then(kq => {
            if (kq && kq.quyThuongXu && !daHienThuongXu) {
              daHienThuongXu = true;
              game.showToast('🪙 THƯỞNG VÍ XU', `${kq.tenNguoiThang}: +${Number(kq.quyThuongXu).toLocaleString('vi-VN')} Xu`);
              kn.dongBoTaiKhoanTuMayChu();
            }
          }).catch(() => {});
        }
      }
    }
  };

  micPhong = kn.khoiTaoMicPhong({
    nutMic: btnMicToggle,
    guiTinHieu: (payload) => (wsClient ? wsClient.gui(payload) : false)
  });
  micPhong.datTatLoa(!game.soundEnabled);

  // Kết nối WebSocket cho bàn cờ
  wsClient = kn.ketNoiPhongWebSocket(maCode, {
    khiKetNoi: (code) => {
      micPhong.khiKetNoi(code);
      if (pendingOutgoingSync) {
        const p = pendingOutgoingSync;
        pendingOutgoingSync = null;
        wsClient.gui(p);
      }
    },
    khiNhanThongDiep: (msg) => {
      if (msg.loai === 'CHAT_PHONG') {
        let seatIdx = typeof msg.viTriGhe === 'number'
          ? msg.viTriGhe
          : game.players.findIndex((p) => p.name === msg.nguoiGui);
        if (seatIdx < 0) seatIdx = 0;
        game.showChatBubble(seatIdx, msg.noiDung);
      } else if (msg.loai === 'VOICE_SIGNAL') {
        micPhong.xuLyTinHieu(msg);
      } else if (msg.loai === 'CAP_NHAT_PHONG' && msg.phong) {
        if (!thongTinPhong) {
          apDungCauHinhPhongVaoBanCo(msg.phong);
        }
      } else if (msg.loai === 'XAC_NHAN_DONG_BO') {
        if (typeof msg.seq === 'number' && msg.seq > lastAppliedSeq) {
          lastAppliedSeq = msg.seq;
          pendingOutgoingSync = null;
        }
      } else if (msg.loai === 'NGUOI_CHOI_THOAT_TRAN') {
        const seatIdx = typeof msg.viTriGhe === 'number' ? msg.viTriGhe : null;
        const exitedPlayer = seatIdx !== null ? game.players[seatIdx] : null;
        if (exitedPlayer && !exitedPlayer.isBankrupt) {
          game.showToast(`🚪 ${exitedPlayer.name} ĐÃ THOÁT TRẬN`, 'Mất tiền cọc và toàn bộ tiền, nhà đất');
        }
        if (msg.trangThaiDongBo) {
          apDungTrangThaiTuMayChu(msg.trangThaiDongBo);
          const alivePlayers = game.players.filter(pl => !pl.isBankrupt);
          if (alivePlayers.length === 1 && !game.isGameOver) {
            setTimeout(() => {
              game.triggerVictory(alivePlayers[0], {
                tag: 'QUÁN QUÂN TỶ PHÚ',
                title: 'QUÁN QUÂN TỶ PHÚ!',
                subtitle: `${alivePlayers[0].name} là tỷ phú duy nhất còn trụ vững trên bàn cờ!`,
                showLandmarks: false
              });
            }, 700);
          }
        } else if (seatIdx !== null) {
          game.forfeitPlayer(seatIdx, { reason: 'Mất tiền cọc và toàn bộ tài sản', silent: true, skipTurnAdvance: true });
          capNhatQuyenDieuPhoiBot();
          kiemTraKhoaNutVaKichHoatBot();
        }
      } else if (msg.loai === 'DONG_BO_DI_CHUYEN') {
        if (game.isGameOver || typeof msg.viTriGhe !== 'number') return;
        const p = game.players[msg.viTriGhe];
        if (!p || p.isBankrupt) return;
        if (dangChayHoatAnhTuXa || game.isRolling || game.isMoving) {
          ketThucHoatAnhTuXa(true);
        }

        dangChayHoatAnhTuXa = true;
        if (remoteAnimTimer) clearTimeout(remoteAnimTimer);
        remoteAnimTimer = setTimeout(() => ketThucHoatAnhTuXa(true), 7500);

        if (typeof msg.fromTile === 'number' && p.currentTileIndex !== msg.fromTile) {
          p.currentTileIndex = msg.fromTile;
          const c = game.tileCenters[msg.fromTile];
          const m = game.tileMeshes[msg.fromTile];
          if (c && p.group) {
            const tileTop = m ? m.position.y + 0.375 : 0.75;
            p.group.scale.set(1, 1, 1);
            p.group.position.set(c.x + p.offset.x, tileTop, c.z + p.offset.z);
            if (p.shadow) {
              p.shadow.scale.set(1, 1, 1);
              p.shadow.position.set(c.x + p.offset.x, tileTop + 0.01, c.z + p.offset.z);
            }
          }
        }

        if (typeof msg.inJail === 'boolean') p.inJail = msg.inJail;
        const d1 = Number(msg.d1) || 1;
        const d2 = Number(msg.d2) || 1;
        gocAnimateDiceThrow(() => {
          if (p.inJail && d1 !== d2) {
            ketThucHoatAnhTuXa();
            return;
          }
          game.hopPlayerSteps(d1 + d2, {
            playerOverride: p,
            visualOnly: true,
            onDone: () => ketThucHoatAnhTuXa(false)
          });
        }, [d1, d2]);
      } else if (msg.loai === 'KET_THUC_VAN') {
        daGuiKetQua = true;
        if (msg.trangThaiDongBo) {
          pendingRemoteSnap = null;
        }
        if (dangChayHoatAnhTuXa || game.isRolling || game.isMoving) {
          ketThucHoatAnhTuXa(true);
        }
        if (msg.trangThaiDongBo && !game.isGameOver) {
          apDungTrangThaiTuMayChu(msg.trangThaiDongBo);
        }
        if (!game.isGameOver) {
          let winner = (typeof msg.viTriGheThang === 'number' && game.players[msg.viTriGheThang])
            ? game.players[msg.viTriGheThang]
            : null;
          if (!winner && msg.ketQua && msg.ketQua.tenNguoiThang) {
            winner = game.players.find(pl => pl.name === msg.ketQua.tenNguoiThang) || null;
          }
          if (!winner) {
            winner = game.players.find(pl => !pl.isBankrupt) || game.players[0];
          }
          const showLandmarks = msg.showLandmarks !== undefined ? !!msg.showLandmarks : false;
          game.triggerVictory(winner, {
            tag: msg.tag || 'VÔ ĐỊCH BÀN CỜ',
            title: msg.title || msg.lyDoThang || 'CHIẾN THẮNG!',
            subtitle: msg.subtitle || '',
            showLandmarks,
            fromRemote: true
          });
        }
        if (msg.ketQua && msg.ketQua.quyThuongXu && !daHienThuongXu) {
          daHienThuongXu = true;
          game.showToast('🪙 THƯỞNG VÍ XU', `${msg.ketQua.tenNguoiThang}: +${Number(msg.ketQua.quyThuongXu).toLocaleString('vi-VN')} Xu`);
          kn.dongBoTaiKhoanTuMayChu();
        }
      } else if ((msg.loai === 'SU_KIEN_BAN_CO' || msg.loai === 'DONG_BO_VAN_CHOI') && msg.trangThaiDongBo) {
        const snap = msg.trangThaiDongBo;
        if (msg.loai === 'DONG_BO_VAN_CHOI' && msg.hieuChinh === true) {
          if (snap.seq < lastAppliedSeq || pendingRemoteSnap?.seq > snap.seq) return;
          if (dangChayHoatAnhTuXa) {
            pendingRemoteSnap = null;
            ketThucHoatAnhTuXa(true);
          }
          apDungTrangThaiTuMayChu(snap, true);
        } else if (dangChayHoatAnhTuXa) {
          if (!pendingRemoteSnap || snap.seq > pendingRemoteSnap.seq) pendingRemoteSnap = snap;
        } else {
          apDungTrangThaiTuMayChu(snap);
        }
      }
    }
  });
});
