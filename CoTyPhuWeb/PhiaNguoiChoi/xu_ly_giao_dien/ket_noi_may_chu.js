// =====================================================================
// TỶ PHÚ ĐẤT VIỆT 3D - HÀNH TRÌNH DI SẢN
// Tệp: ket_noi_may_chu.js
// Mô tả: Quản lý phiên tài khoản (hỗ trợ đa tab độc lập), gọi REST API,
//        đồng bộ WebSocket thời gian thực và thanh điều hướng dùng chung.
// =====================================================================

(function () {
  const NHAN_VAT = Object.fromEntries([
    {
      id: 0,
      ten: 'Sói Xám',
      bieuTuong: '🐺',
      mau: '#0e8cc7',
      mauDam: '#096896',
      anh: '../hinh_anh/quan_co/p1_soi_xam_frame1.png',
      chanDung: '../hinh_anh/nhan_vat/char4.png',
      danhHieu: 'Chiến lược gia Phố Cổ'
    },
    {
      id: 1,
      ten: 'Mèo Lái Tàu',
      bieuTuong: '🐱',
      mau: '#e67e22',
      mauDam: '#b85d0f',
      anh: '../hinh_anh/quan_co/p2_meo_lai_tau_frame1.png',
      chanDung: '../hinh_anh/nhan_vat/char3.png',
      danhHieu: 'Thuyền trưởng Vịnh Hạ Long'
    },
    {
      id: 2,
      ten: 'Cún Váy Xanh',
      bieuTuong: '🐶',
      mau: '#27ae60',
      mauDam: '#1c8246',
      anh: '../hinh_anh/quan_co/p3_cun_vay_xanh_frame1.png',
      chanDung: '../hinh_anh/nhan_vat/char2.png',
      danhHieu: 'Nữ hoàng Du lịch Đảo Ngọc'
    },
    {
      id: 3,
      ten: 'Chó Becgie',
      bieuTuong: '🐕',
      mau: '#8e44ad',
      mauDam: '#682e82',
      anh: '../hinh_anh/quan_co/p4_cho_becgie_frame1.png',
      chanDung: '../hinh_anh/nhan_vat/char1.png',
      danhHieu: 'Ông trùm Bất động sản Sài Gòn'
    },
    ...[
      [6, 'Cáo Quạt', '🦊', 'p6_cao_quat', 'Vũ công quạt', '#db672d'],
      [7, 'Hươu Cao Cổ', '🦒', 'p7_huou_cao_co', 'Nhà thám hiểm cao kều', '#ac761e'],
      [8, 'Lừa Cà Rốt', '🫏', 'p8_lua_ca_rot', 'Người bạn mê cà rốt', '#7c647f'],
      [9, 'Ếch Rapper', '🐸', 'p9_ech_rapper', 'Tay rap đầm sen', '#478e44']
    ].map(([id, ten, bieuTuong, file, danhHieu, mau]) => {
      const frames = [1, 2].map((n) => `../hinh_anh/quan_co/${file}_frame${n}.png`);
      return { id, ten, bieuTuong, mau, anh: frames[0], chanDung: frames[0], frames, danhHieu, traPhi: true };
    })
  ].map((nv) => [nv.id, nv]));

  const isHttp = window.location.protocol === 'http:' || window.location.protocol === 'https:';
  const API_GOC = isHttp ? window.location.origin : 'https://localhost:8443';
  const WS_GOC = API_GOC.replace(/^http/i, 'ws') + '/ws/cotyphu';

  const SESSION_KEY = 'cotyphu_phien_tab';
  const LOCAL_FALLBACK_KEY = 'cotyphu_tai_khoan_gan_nhat';

  function layTaiKhoanHienTai() {
    try {
      const tabRaw = sessionStorage.getItem(SESSION_KEY);
      if (tabRaw) return JSON.parse(tabRaw);
      const localRaw = localStorage.getItem(LOCAL_FALLBACK_KEY);
      if (localRaw) {
        sessionStorage.setItem(SESSION_KEY, localRaw);
        return JSON.parse(localRaw);
      }
    } catch (_) {}
    return null;
  }

  let dangThoat = false;

  function luuTaiKhoanHienTai(tk) {
    if (!tk || dangThoat) return;
    const json = JSON.stringify(tk);
    sessionStorage.setItem(SESSION_KEY, json);
    localStorage.setItem(LOCAL_FALLBACK_KEY, json);
    capNhatHienThiXuTrenThanh();
  }

  async function dangXuat() {
    if (dangThoat) return;
    dangThoat = true;
    const tkHienTai = layTaiKhoanHienTai();
    const wsToken = tkHienTai && tkHienTai.wsToken ? tkHienTai.wsToken : '';
    sessionStorage.removeItem(SESSION_KEY);
    localStorage.removeItem(LOCAL_FALLBACK_KEY);
    localStorage.removeItem('selectedCharacterIndex');
    try {
      await goiApi('/api/tai-khoan/dang-xuat', {
        method: 'POST',
        credentials: 'same-origin',
        headers: wsToken ? { 'X-WS-Token': wsToken } : {},
        signal: AbortSignal.timeout?.(5000)
      });
    } catch (_) {
      // Vẫn thoát khỏi giao diện khi không kết nối được máy chủ.
    } finally {
      window.location.href = 'dang_nhap.html';
    }
  }

  function layDanhSachSoHuu() {
    const tk = layTaiKhoanHienTai();
    const ids = tk && tk.maTaiKhoan && Array.isArray(tk.nhanVatSoHuu) ? tk.nhanVatSoHuu : [];
    return [...new Set([0, 1, 2, 3, ...ids.filter((id) => Number.isInteger(id) && NHAN_VAT[id])])];
  }

  function layNhanVatDaChon(id = layTaiKhoanHienTai()?.nhanVatMacDinh) {
    return layDanhSachSoHuu().includes(id) ? id : 0;
  }

  function batBuocDangNhap() {
    const tk = layTaiKhoanHienTai();
    if (!tk) {
      const page = (window.location.pathname.split('/').pop() || '') + window.location.search;
      const target = (page && !page.startsWith('dang_nhap.html') && !page.startsWith('dang_ky.html'))
        ? `dang_nhap.html?next=${encodeURIComponent(page)}`
        : 'dang_nhap.html';
      window.location.href = target;
      return null;
    }
    return tk;
  }

  async function goiApi(duongDan, tuyChon = {}) {
    const url = duongDan.startsWith('http') ? duongDan : `${API_GOC}${duongDan}`;
    const tk = layTaiKhoanHienTai();
    const baseHeaders = { 'Content-Type': 'application/json' };
    if (tk && tk.wsToken) {
      baseHeaders['X-WS-Token'] = String(tk.wsToken);
    }
    const headers = Object.assign(baseHeaders, tuyChon.headers || {});
    const cauHinh = Object.assign({ credentials: 'same-origin' }, tuyChon, { headers });
    if (cauHinh.body && typeof cauHinh.body !== 'string') {
      cauHinh.body = JSON.stringify(cauHinh.body);
    }

    const res = await fetch(url, cauHinh);
    let data = null;
    try {
      data = await res.json();
    } catch (_) {}

    if (!res.ok) {
      const msg = (data && (data.loi || data.message)) || `Lỗi kết nối máy chủ (${res.status})`;
      throw new Error(msg);
    }
    return data;
  }

  const migratedAvatarIds = new Set();

  async function dongBoTaiKhoanTuMayChu() {
    const tk = layTaiKhoanHienTai();
    if (!tk || !tk.maTaiKhoan) return tk;
    const snapshot = JSON.stringify(tk);
    try {
      let moi = await goiApi(`/api/tai-khoan/${tk.maTaiKhoan}`);
      if (JSON.stringify(layTaiKhoanHienTai()) !== snapshot) return layTaiKhoanHienTai();
      if (moi && !moi.anhDaiDien && !migratedAvatarIds.has(moi.maTaiKhoan)) {
        migratedAvatarIds.add(moi.maTaiKhoan);
        let localAva = null;
        try { localAva = localStorage.getItem(layKhoaAvatar(moi)); } catch (_) {}
        if (localAva && /^data:image\/(jpeg|jpg|png|webp);base64,/i.test(localAva)) {
          try {
            moi = await goiApi(`/api/tai-khoan/${moi.maTaiKhoan}/anh-dai-dien`, {
              method: 'PUT',
              body: { anhDaiDien: localAva }
            });
          } catch (_) {}
        }
      }
      if (JSON.stringify(layTaiKhoanHienTai()) !== snapshot) return layTaiKhoanHienTai();
      if (tk.wsToken && moi && !moi.wsToken) moi.wsToken = tk.wsToken;
      luuTaiKhoanHienTai(moi);
      return moi;
    } catch (_) {
      return layTaiKhoanHienTai();
    }
  }

  function dinhDangXu(soXu) {
    return Number(soXu || 0).toLocaleString('vi-VN') + ' Xu';
  }

  function dinhDangTienBanCo(soTrieu) {
    const num = Number(soTrieu || 0);
    const sign = num < 0 ? '-' : '';
    const abs = Math.abs(num);
    if (abs >= 1000) {
      const ty = +(abs / 1000).toFixed(2);
      return `${sign}${ty.toLocaleString('vi-VN')} Tỷ`;
    }
    return `${sign}${abs.toLocaleString('vi-VN')} Triệu`;
  }

  function hienThongBao(tieuDe, noiDung = '', loai = 'info') {
    let container = document.getElementById('ctp-toast-container');
    if (!container) {
      container = document.createElement('div');
      container.id = 'ctp-toast-container';
      container.className = 'ctp-toast-container';
      document.body.appendChild(container);
    }
    const toast = document.createElement('div');
    toast.className = `ctp-toast ctp-toast-${loai}`;
    toast.innerHTML = `
      <div class="ctp-toast-head">${tieuDe}</div>
      ${noiDung ? `<div class="ctp-toast-body">${noiDung}</div>` : ''}
    `;
    container.appendChild(toast);
    setTimeout(() => {
      toast.classList.add('fade-out');
      setTimeout(() => toast.remove(), 320);
    }, 2800);
  }

  function layKhoaAvatar(tk) {
    return `cotyphu_avatar_${(tk && (tk.maTaiKhoan || tk.tenDangNhap)) || 'default'}`;
  }

  function layAvatarHienTai(tk, nv) {
    if (tk && tk.anhDaiDien) return tk.anhDaiDien;
    try {
      const saved = tk ? localStorage.getItem(layKhoaAvatar(tk)) : null;
      if (saved) return saved;
    } catch (_) {}
    return nv.anh;
  }

  function capNhatHienThiXuTrenThanh() {
    const tk = layTaiKhoanHienTai();
    const elXu = document.getElementById('nav-so-du-xu');
    const elTen = document.getElementById('nav-ho-ten');
    const elAva = document.getElementById('nav-avatar-img');
    if (!tk) return;
    const nv = NHAN_VAT[tk.nhanVatMacDinh] || NHAN_VAT[0];
    if (elXu) elXu.textContent = Number(tk.soDuXu || 0).toLocaleString('vi-VN');
    if (elTen) elTen.textContent = tk.hoTen || tk.tenDangNhap;
    if (elAva) elAva.src = layAvatarHienTai(tk, nv);
  }

  function xuLyChonAvatar(file, tk) {
    if (!file || !tk) return;
    if (!file.type || !file.type.startsWith('image/')) {
      hienThongBao('⚠️ KHÔNG HỢP LỆ', 'Vui lòng chọn tệp hình ảnh (PNG, JPG, WebP...).', 'error');
      return;
    }
    if (file.size > 5 * 1024 * 1024) {
      hienThongBao('⚠️ ẢNH QUÁ LỚN', 'Dung lượng ảnh tối đa là 5MB.', 'error');
      return;
    }

    const reader = new FileReader();
    reader.onload = () => {
      const img = new Image();
      img.onload = async () => {
        const size = 160;
        const canvas = document.createElement('canvas');
        canvas.width = size;
        canvas.height = size;
        const ctx = canvas.getContext('2d');
        const minSide = Math.min(img.width, img.height);
        const sx = (img.width - minSide) / 2;
        const sy = (img.height - minSide) / 2;
        ctx.drawImage(img, sx, sy, minSide, minSide, 0, 0, size, size);

        const dataUrl = canvas.toDataURL('image/jpeg', 0.85);
        try { localStorage.setItem(layKhoaAvatar(tk), dataUrl); } catch (_) {}

        if (tk.maTaiKhoan) {
          try {
            const capNhat = await goiApi(`/api/tai-khoan/${tk.maTaiKhoan}/anh-dai-dien`, {
              method: 'PUT',
              body: { anhDaiDien: dataUrl }
            });
            luuTaiKhoanHienTai(capNhat);
            hienThongBao('✅ ĐÃ ĐỔI ẢNH ĐẠI DIỆN', 'Ảnh đại diện đã được lưu vào tài khoản.', 'success');
            return;
          } catch (err) {
            hienThongBao('⚠️ CHƯA LƯU ĐƯỢC LÊN MÁY CHỦ', err.message || 'Ảnh tạm lưu trên máy này.', 'error');
            capNhatHienThiXuTrenThanh();
            return;
          }
        }
        capNhatHienThiXuTrenThanh();
        hienThongBao('✅ ĐÃ ĐỔI ẢNH ĐẠI DIỆN', 'Ảnh đại diện mới đã được lưu.', 'success');
      };
      img.onerror = () => {
        hienThongBao('⚠️ LỖI ĐỌC ẢNH', 'Không thể đọc tệp ảnh đã chọn.', 'error');
      };
      img.src = reader.result;
    };
    reader.onerror = () => {
      hienThongBao('⚠️ LỖI ĐỌC TỆP', 'Không thể mở tệp đã chọn.', 'error');
    };
    reader.readAsDataURL(file);
  }

  function dungThanhDieuHuong(activePage = '') {
    const host = document.getElementById('thanh-dieu-huong');
    if (!host) return;
    const tk = layTaiKhoanHienTai();
    const nv = NHAN_VAT[(tk && tk.nhanVatMacDinh) || 0] || NHAN_VAT[0];
    const avatarSrc = layAvatarHienTai(tk, nv);

    const links = [
      { id: 'trang_chu', nhan: '🏠 Trang chủ', href: 'trang_chu.html' },
      { id: 'phong_cho', nhan: '🎮 Phòng đơn', href: 'phong_cho.html' },
      { id: 'dau_doi', nhan: '⚔️ Đấu đội', href: 'dau_doi.html' },
      { id: 'danh_sach_phong', nhan: '🚪 Phòng', href: 'danh_sach_phong.html' },
      { id: 'tao_phong', nhan: '➕ Tạo phòng', href: 'tao_phong.html' },
      { id: 'vi_xu', nhan: '🪙 Ví Xu', href: 'vi_xu.html' },
      { id: 'lich_su_choi', nhan: '📜 Lịch sử', href: 'lich_su_choi.html' }
    ];

    const brandHtml = `
      <a href="trang_chu.html" class="ctp-brand">
        <img src="../hinh_anh/giao_dien/logo_ty_phu.svg" alt="Logo" class="ctp-brand-logo">
        <div class="ctp-brand-text">
          <span class="ctp-brand-title">CỜ TỶ PHÚ</span>
        </div>
      </a>
    `;

    const coinPillHtml = tk ? `
      <a href="vi_xu.html" class="ctp-coin-pill" title="Mở Ví Xu & Điểm danh">
        <img src="../hinh_anh/giao_dien/dong_xu.svg" alt="Xu" class="ctp-coin-icon">
        <span id="nav-so-du-xu">${Number(tk.soDuXu || 0).toLocaleString('vi-VN')}</span>
        <span class="ctp-coin-plus">+</span>
      </a>
    ` : '';

    const userRibbonHtml = tk ? `
      <div class="ctp-user-ribbon" style="--u-color:${nv.mau}">
        <img id="nav-avatar-img" src="${avatarSrc}" alt="${nv.ten}" class="ctp-user-ava">
        <span id="nav-ho-ten" class="ctp-user-name">${tk.hoTen || tk.tenDangNhap}</span>
        <button type="button" id="btn-nav-logout" class="ctp-logout-btn" title="Đổi tài khoản / Đăng xuất">⎋</button>
      </div>
    ` : `<a href="dang_nhap.html" class="ctp-btn ctp-btn-blue ctp-btn-sm">Đăng nhập</a>`;

    if (activePage === 'trang_chu') {
      host.innerHTML = `
        <header class="ctp-lobby-hud">
          <div class="ctp-hud-left">
            ${tk ? `
              <div class="ctp-profile-card">
                <button type="button" id="btn-change-avatar" class="ctp-profile-ava-btn" title="Bấm để đổi ảnh đại diện">
                  <img id="nav-avatar-img" src="${avatarSrc}" alt="${nv.ten}" class="ctp-profile-ava-img">
                  <span class="ctp-ava-edit-badge" aria-hidden="true">📷</span>
                </button>
                <input type="file" id="nav-avatar-input" accept="image/*" hidden>
                <div class="ctp-profile-info">
                  <div class="ctp-profile-head">
                    <span id="nav-ho-ten" class="ctp-profile-name">${tk.hoTen || tk.tenDangNhap}</span>
                    <button type="button" id="btn-nav-logout" class="ctp-logout-btn" title="Đổi tài khoản / Đăng xuất">⎋</button>
                  </div>
                  <div class="ctp-profile-body">
                    <a href="vi_xu.html" class="ctp-profile-coin-row" title="Mở Ví Xu & Điểm danh">
                      <span id="nav-so-du-xu" class="ctp-profile-coin-num">${Number(tk.soDuXu || 0).toLocaleString('vi-VN')}</span>
                      <img src="../hinh_anh/giao_dien/dong_xu.svg" alt="Xu" class="ctp-coin-icon">
                      <span class="ctp-coin-plus">+</span>
                    </a>
                  </div>
                </div>
              </div>
            ` : `<a href="dang_nhap.html" class="ctp-btn ctp-btn-blue ctp-btn-sm">Đăng nhập</a>`}
          </div>

          <div class="ctp-lobby-utils">
            <button type="button" id="btn-top-friends" class="ctp-lobby-util-btn">👥 Bạn bè <span id="friends-badge" class="ctp-nav-badge" hidden>0</span></button>
            <button type="button" id="btn-top-history" class="ctp-lobby-util-btn">📜 Lịch sử</button>
            <button type="button" id="btn-top-settings" class="ctp-lobby-util-btn">⚙️ Cài đặt</button>
          </div>
        </header>
      `;
    } else {
      host.innerHTML = `
        <header class="ctp-header-zones">
          <div class="ctp-zone-identity">
            ${brandHtml}
            <div class="ctp-user-cluster">
              ${coinPillHtml}
              ${userRibbonHtml}
            </div>
          </div>

          <div class="ctp-zone-nav">
            <nav class="ctp-nav-links" aria-label="Điều hướng chính">
              ${links.map(l => `
                <a href="${l.href}" class="ctp-nav-pill ${activePage === l.id ? 'active' : ''}">${l.nhan}</a>
              `).join('')}
            </nav>
          </div>
        </header>
      `;
    }

    const btnLogout = document.getElementById('btn-nav-logout');
    if (btnLogout) {
      btnLogout.addEventListener('click', dangXuat);
    }

    const btnChangeAva = document.getElementById('btn-change-avatar');
    const inpAvatar = document.getElementById('nav-avatar-input');
    if (btnChangeAva && inpAvatar) {
      btnChangeAva.addEventListener('click', () => inpAvatar.click());
      inpAvatar.addEventListener('change', (e) => {
        const file = e.target.files && e.target.files[0];
        if (file) xuLyChonAvatar(file, tk);
        inpAvatar.value = '';
      });
    }

    const btnTopFriends = document.getElementById('btn-top-friends');
    if (btnTopFriends) {
      btnTopFriends.addEventListener('click', () => moBangBanBe());
    }

    if (tk) {
      dongBoTaiKhoanTuMayChu();
    }
  }

  function escapeHtml(str) {
    return String(str == null ? '' : str)
      .replace(/&/g, '&amp;')
      .replace(/</g, '&lt;')
      .replace(/>/g, '&gt;')
      .replace(/"/g, '&quot;');
  }

  let currentInviteCtx = { maCode: '', loaiPhong: 'DON' };
  let friendsModalWired = false;
  let activeFriendsTab = 'list';

  function capNhatBadgeBanBe(soLuong) {
    const badge = document.getElementById('friends-badge');
    if (badge) {
      badge.textContent = String(soLuong);
      badge.hidden = !soLuong;
    }
    const tabBadge = document.getElementById('ctp-req-count');
    if (tabBadge) {
      tabBadge.textContent = String(soLuong);
      tabBadge.hidden = !soLuong;
    }
  }

  function ensureFriendsModal() {
    let modal = document.getElementById('ctp-friends-modal');
    if (!modal) {
      modal = document.createElement('div');
      modal.id = 'ctp-friends-modal';
      modal.className = 'friends-overlay';
      modal.hidden = true;
      modal.innerHTML = `
        <div class="wooden-board friends-board" role="dialog" aria-modal="true" aria-label="Bạn bè">
          <div id="ctp-friends-title" class="ribbon-header">Bạn Bè</div>

          <form id="ctp-friends-search-form" class="friends-search-bar">
            <input id="ctp-friends-search-inp" class="friends-search-input" type="text" placeholder="Nhập tên đăng nhập hoặc tên...">
            <button type="submit" class="ctp-btn ctp-btn-blue ctp-btn-sm">Tìm / Kết bạn</button>
          </form>

          <div id="ctp-friends-search-results" class="friends-search-results" hidden></div>

          <div class="friends-tabs">
            <button type="button" class="friends-tab active" data-friends-tab="list">Danh sách bạn bè</button>
            <button type="button" class="friends-tab" data-friends-tab="requests">
              Lời mời kết bạn <span id="ctp-req-count" class="ctp-tab-badge" hidden>0</span>
            </button>
          </div>

          <div id="ctp-friends-tab-list" class="friends-list"></div>
          <div id="ctp-friends-tab-requests" class="friends-list" hidden></div>

          <div class="bottom-actions">
            <button id="btn-friends-close" class="pill-btn btn-brown" type="button">Đóng</button>
          </div>
        </div>
      `;
      document.body.appendChild(modal);
    }

    if (!friendsModalWired) {
      friendsModalWired = true;
      const btnClose = document.getElementById('btn-friends-close');
      const searchForm = document.getElementById('ctp-friends-search-form');
      const searchInp = document.getElementById('ctp-friends-search-inp');
      const tabs = modal.querySelectorAll('[data-friends-tab]');

      btnClose?.addEventListener('click', () => {
        modal.hidden = true;
      });
      modal.addEventListener('click', (e) => {
        if (e.target === modal) modal.hidden = true;
      });
      tabs.forEach((t) => {
        t.addEventListener('click', () => {
          activeFriendsTab = t.getAttribute('data-friends-tab') || 'list';
          tabs.forEach((x) => x.classList.toggle('active', x === t));
          const listEl = document.getElementById('ctp-friends-tab-list');
          const reqEl = document.getElementById('ctp-friends-tab-requests');
          if (listEl) listEl.hidden = activeFriendsTab !== 'list';
          if (reqEl) reqEl.hidden = activeFriendsTab !== 'requests';
        });
      });
      searchForm?.addEventListener('submit', async (e) => {
        e.preventDefault();
        await thucHienTimBanBe((searchInp?.value || '').trim());
      });
    }
    return modal;
  }

  async function thucHienTimBanBe(tuKhoa) {
    const tk = layTaiKhoanHienTai();
    const box = document.getElementById('ctp-friends-search-results');
    if (!box || !tk || !tk.maTaiKhoan) return;
    if (!tuKhoa) {
      box.hidden = true;
      box.innerHTML = '';
      return;
    }

    box.hidden = false;
    box.innerHTML = `<div class="friends-empty">Đang tìm...</div>`;
    try {
      const ds = await goiApi(`/api/ban-be/tim?q=${encodeURIComponent(tuKhoa)}&maTaiKhoan=${tk.maTaiKhoan}`);
      if (!ds || !ds.length) {
        box.innerHTML = `<div class="friends-empty">Không tìm thấy người chơi phù hợp.</div>`;
        return;
      }
      box.innerHTML = ds.map((u) => {
        const nv = NHAN_VAT[u.nhanVatMacDinh] || NHAN_VAT[0];
        let btnHtml = `<button type="button" class="ctp-btn ctp-btn-green ctp-btn-sm btn-send-fr" data-uid="${u.maTaiKhoan}">+ Kết bạn</button>`;
        if (u.quanHe === 'BAN_BE') {
          btnHtml = `<button type="button" class="ctp-btn ctp-btn-cream ctp-btn-sm" disabled>Bạn bè</button>`;
        } else if (u.quanHe === 'DA_GUI') {
          btnHtml = `<button type="button" class="ctp-btn ctp-btn-cream ctp-btn-sm" disabled>Đã gửi</button>`;
        } else if (u.quanHe === 'CHO_DUYET') {
          btnHtml = `<button type="button" class="ctp-btn ctp-btn-gold ctp-btn-sm" disabled>Chờ duyệt</button>`;
        }
        return `
          <div class="friend-row">
            <img src="${nv.anh}" alt="${escapeHtml(u.hoTen)}" class="friend-ava">
            <div class="friend-meta">
              <div class="friend-name">${escapeHtml(u.hoTen)}</div>
              <div class="friend-sub">@${escapeHtml(u.tenDangNhap)}</div>
            </div>
            <div class="friend-actions">${btnHtml}</div>
          </div>
        `;
      }).join('');

      box.querySelectorAll('.btn-send-fr').forEach((btn) => {
        btn.addEventListener('click', async () => {
          const maNguoiNhan = parseInt(btn.getAttribute('data-uid'), 10);
          btn.disabled = true;
          try {
            const res = await goiApi('/api/ban-be/gui-loi-moi', {
              method: 'POST',
              body: { maNguoiGui: tk.maTaiKhoan, maNguoiNhan }
            });
            hienThongBao('👥 KẾT BẠN', res.thongBao || 'Đã gửi lời mời!', 'success');
            await thucHienTimBanBe(tuKhoa);
            await taiDanhSachBanBe();
          } catch (err) {
            hienThongBao('⚠️ LỖI', err.message, 'error');
            btn.disabled = false;
          }
        });
      });
    } catch (err) {
      box.innerHTML = `<div class="friends-empty">${escapeHtml(err.message)}</div>`;
    }
  }

  async function taiDanhSachBanBe() {
    const tk = layTaiKhoanHienTai();
    const listEl = document.getElementById('ctp-friends-tab-list');
    const reqEl = document.getElementById('ctp-friends-tab-requests');
    if (!tk || !tk.maTaiKhoan || !listEl || !reqEl) return;

    try {
      const data = await goiApi(`/api/ban-be/${tk.maTaiKhoan}`);
      const banBe = data.banBe || [];
      const loiMoi = data.loiMoiKetBan || [];
      capNhatBadgeBanBe(loiMoi.length);

      if (!banBe.length) {
        listEl.innerHTML = `<div class="friends-empty">Chưa có bạn bè nào. Tìm tên bạn bè ở ô phía trên để kết bạn nhé!</div>`;
      } else {
        listEl.innerHTML = banBe.map((f) => {
          const nv = NHAN_VAT[f.nhanVatMacDinh] || NHAN_VAT[0];
          const online = !!f.dangHoatDong;
          const inviteBtn = currentInviteCtx.maCode
            ? `<button type="button" class="ctp-btn ctp-btn-green ctp-btn-sm btn-invite-room" data-uid="${f.maTaiKhoan}">📨 Mời</button>`
            : '';
          return `
            <div class="friend-row">
              <div class="friend-ava-wrap">
                <img src="${nv.anh}" alt="${escapeHtml(f.hoTen)}" class="friend-ava">
                <span class="friend-status-dot ${online ? 'is-online' : 'is-offline'}" title="${online ? 'Đang hoạt động' : 'Ngoại tuyến'}"></span>
              </div>
              <div class="friend-meta">
                <div class="friend-name">${escapeHtml(f.hoTen)}</div>
                <div class="friend-sub">@${escapeHtml(f.tenDangNhap)} • <span class="friend-online-text ${online ? 'is-online' : 'is-offline'}">${online ? 'Đang hoạt động' : 'Ngoại tuyến'}</span></div>
              </div>
              <div class="friend-actions">
                ${inviteBtn}
                <button type="button" class="ctp-btn ctp-btn-blue ctp-btn-sm btn-chat-friend" data-uid="${f.maTaiKhoan}" data-name="${escapeHtml(f.hoTen)}" data-online="${online ? '1' : '0'}">💬 Chat</button>
                <button type="button" class="friend-remove-btn" data-remove-id="${f.maTaiKhoan}" title="Xóa bạn">✕</button>
              </div>
            </div>
          `;
        }).join('');

        listEl.querySelectorAll('.btn-chat-friend').forEach((btn) => {
          btn.addEventListener('click', () => {
            const uid = parseInt(btn.getAttribute('data-uid'), 10);
            const name = btn.getAttribute('data-name') || 'Bạn bè';
            const isOnline = btn.getAttribute('data-online') === '1';
            moChatBanBe(uid, name, isOnline);
          });
        });

        listEl.querySelectorAll('.btn-invite-room').forEach((btn) => {
          btn.addEventListener('click', async () => {
            const maNguoiNhan = parseInt(btn.getAttribute('data-uid'), 10);
            btn.disabled = true;
            try {
              const res = await goiApi('/api/ban-be/moi-phong', {
                method: 'POST',
                body: {
                  maNguoiMoi: tk.maTaiKhoan,
                  maNguoiNhan,
                  maCode: currentInviteCtx.maCode,
                  loaiPhong: currentInviteCtx.loaiPhong || 'DON'
                }
              });
              btn.textContent = 'Đã mời ✓';
              hienThongBao('📨 ĐÃ MỜI', res.thongBao || 'Đã gửi lời mời vào phòng!', 'success');
              setTimeout(() => {
                btn.disabled = false;
                btn.textContent = '📨 Mời';
              }, 4000);
            } catch (err) {
              hienThongBao('⚠️ LỖI MỜI PHÒNG', err.message, 'error');
              btn.disabled = false;
            }
          });
        });

        listEl.querySelectorAll('.friend-remove-btn').forEach((btn) => {
          btn.addEventListener('click', async () => {
            const maBanBe = parseInt(btn.getAttribute('data-remove-id'), 10);
            btn.disabled = true;
            try {
              await goiApi(`/api/ban-be/${tk.maTaiKhoan}/${maBanBe}`, { method: 'DELETE' });
              hienThongBao('👥 BẠN BÈ', 'Đã xóa khỏi danh sách bạn bè.', 'info');
              await taiDanhSachBanBe();
            } catch (err) {
              hienThongBao('⚠️ LỖI', err.message, 'error');
              btn.disabled = false;
            }
          });
        });
      }

      if (!loiMoi.length) {
        reqEl.innerHTML = `<div class="friends-empty">Không có lời mời kết bạn nào đang chờ.</div>`;
      } else {
        reqEl.innerHTML = loiMoi.map((r) => {
          const nv = NHAN_VAT[r.nhanVatMacDinh] || NHAN_VAT[0];
          return `
            <div class="friend-row">
              <img src="${nv.anh}" alt="${escapeHtml(r.hoTen)}" class="friend-ava">
              <div class="friend-meta">
                <div class="friend-name">${escapeHtml(r.hoTen)}</div>
                <div class="friend-sub">@${escapeHtml(r.tenDangNhap)}</div>
              </div>
              <div class="friend-actions">
                <button type="button" class="ctp-btn ctp-btn-green ctp-btn-sm btn-fr-reply" data-kb="${r.maKetBan}" data-ok="1">Chấp nhận</button>
                <button type="button" class="ctp-btn ctp-btn-red ctp-btn-sm btn-fr-reply" data-kb="${r.maKetBan}" data-ok="0">Từ chối</button>
              </div>
            </div>
          `;
        }).join('');

        reqEl.querySelectorAll('.btn-fr-reply').forEach((btn) => {
          btn.addEventListener('click', async () => {
            const maKetBan = parseInt(btn.getAttribute('data-kb'), 10);
            const chapNhan = btn.getAttribute('data-ok') === '1';
            btn.disabled = true;
            try {
              const res = await goiApi('/api/ban-be/phan-hoi', {
                method: 'POST',
                body: { maKetBan, maTaiKhoan: tk.maTaiKhoan, chapNhan }
              });
              hienThongBao('👥 BẠN BÈ', res.thongBao, chapNhan ? 'success' : 'info');
              await taiDanhSachBanBe();
            } catch (err) {
              hienThongBao('⚠️ LỖI', err.message, 'error');
              btn.disabled = false;
            }
          });
        });
      }
    } catch (err) {
      listEl.innerHTML = `<div class="friends-empty">${escapeHtml(err.message)}</div>`;
    }
  }

  async function moBangBanBe(tuyChon = {}) {
    const tk = layTaiKhoanHienTai();
    if (!tk || !tk.maTaiKhoan) {
      hienThongBao('⚠️ CHƯA ĐĂNG NHẬP', 'Vui lòng đăng nhập để dùng tính năng bạn bè.', 'error');
      return;
    }
    currentInviteCtx = {
      maCode: tuyChon && tuyChon.maCode ? String(tuyChon.maCode).trim().toUpperCase() : '',
      loaiPhong: tuyChon && tuyChon.loaiPhong ? tuyChon.loaiPhong : 'DON'
    };

    const modal = ensureFriendsModal();
    const titleEl = document.getElementById('ctp-friends-title');
    if (titleEl) {
      titleEl.textContent = currentInviteCtx.maCode ? `Mời Bạn (${currentInviteCtx.maCode})` : 'Bạn Bè';
    }
    const searchBox = document.getElementById('ctp-friends-search-results');
    const searchInp = document.getElementById('ctp-friends-search-inp');
    if (searchBox) {
      searchBox.hidden = true;
      searchBox.innerHTML = '';
    }
    if (searchInp) searchInp.value = '';

    modal.hidden = false;
    await taiDanhSachBanBe();
  }

  let friendChatTarget = null;
  let friendChatTimer = null;

  function ensureFriendChatBox() {
    let box = document.getElementById('ctp-friend-chat-box');
    if (!box) {
      box = document.createElement('div');
      box.id = 'ctp-friend-chat-box';
      box.className = 'friend-chat-box';
      box.hidden = true;
      box.innerHTML = `
        <div class="friend-chat-head">
          <span id="ctp-fc-title" class="friend-chat-title">💬 Chat</span>
          <button type="button" id="ctp-fc-close" class="friend-chat-close" title="Đóng">✕</button>
        </div>
        <div id="ctp-fc-msgs" class="friend-chat-msgs"></div>
        <form id="ctp-fc-form" class="friend-chat-form">
          <input id="ctp-fc-input" class="friend-chat-input" type="text" maxlength="300" placeholder="Nhắn tin với bạn..." autocomplete="off">
          <button type="submit" class="ctp-btn ctp-btn-blue ctp-btn-sm">Gửi</button>
        </form>
      `;
      document.body.appendChild(box);

      document.getElementById('ctp-fc-close')?.addEventListener('click', () => {
        box.hidden = true;
        friendChatTarget = null;
        if (friendChatTimer) {
          clearInterval(friendChatTimer);
          friendChatTimer = null;
        }
      });

      document.getElementById('ctp-fc-form')?.addEventListener('submit', async (e) => {
        e.preventDefault();
        const tk = layTaiKhoanHienTai();
        const inp = document.getElementById('ctp-fc-input');
        const text = (inp?.value || '').trim();
        if (!text || !tk || !tk.maTaiKhoan || !friendChatTarget) return;
        inp.value = '';
        try {
          await goiApi('/api/ban-be/tin-nhan', {
            method: 'POST',
            body: {
              maNguoiGui: tk.maTaiKhoan,
              maNguoiNhan: friendChatTarget.id,
              noiDung: text
            }
          });
          await taiTinNhanBanBe();
        } catch (err) {
          hienThongBao('⚠️ KHÔNG THỂ GỬI TIN', err.message, 'error');
        }
      });
    }
    return box;
  }

  async function taiTinNhanBanBe() {
    const tk = layTaiKhoanHienTai();
    const msgsEl = document.getElementById('ctp-fc-msgs');
    if (!tk || !tk.maTaiKhoan || !friendChatTarget || !msgsEl) return;
    try {
      const ds = await goiApi(`/api/ban-be/tin-nhan/${tk.maTaiKhoan}/${friendChatTarget.id}`);
      if (!ds || !ds.length) {
        msgsEl.innerHTML = `<div class="friends-empty">Chưa có tin nhắn nào. Hãy gửi lời chào nhé!</div>`;
        return;
      }
      const ganCuoi = msgsEl.scrollHeight - msgsEl.scrollTop - msgsEl.clientHeight < 40;
      msgsEl.innerHTML = ds.map((m) => {
        const laToi = m.maNguoiGui === tk.maTaiKhoan;
        return `
          <div class="fc-msg ${laToi ? 'is-mine' : 'is-theirs'}">
            <span>${escapeHtml(m.noiDung)}</span>
            <span class="fc-time">${escapeHtml(m.thoiGian || '')}</span>
          </div>
        `;
      }).join('');
      if (ganCuoi || msgsEl.dataset.initScroll !== '1') {
        msgsEl.scrollTop = msgsEl.scrollHeight;
        msgsEl.dataset.initScroll = '1';
      }
    } catch (err) {
      msgsEl.innerHTML = `<div class="friends-empty">${escapeHtml(err.message)}</div>`;
    }
  }

  async function moChatBanBe(friendId, friendName, isOnline) {
    if (!friendId) return;
    const box = ensureFriendChatBox();
    friendChatTarget = { id: friendId, name: friendName, online: isOnline };
    const titleEl = document.getElementById('ctp-fc-title');
    if (titleEl) {
      titleEl.textContent = `💬 ${friendName} • ${isOnline ? 'Đang hoạt động' : 'Ngoại tuyến'}`;
    }
    const msgsEl = document.getElementById('ctp-fc-msgs');
    if (msgsEl) {
      msgsEl.dataset.initScroll = '0';
      msgsEl.innerHTML = `<div class="friends-empty">Đang tải tin nhắn...</div>`;
    }
    box.hidden = false;
    await taiTinNhanBanBe();
    document.getElementById('ctp-fc-input')?.focus();

    if (friendChatTimer) clearInterval(friendChatTimer);
    friendChatTimer = setInterval(() => {
      if (!box.hidden && friendChatTarget) {
        taiTinNhanBanBe();
      }
    }, 2500);
  }

  let invitePollStarted = false;
  const seenInviteIds = new Set();

  function hienThiLoiMoiPhong(invite, tk) {
    if (!invite || seenInviteIds.has(invite.maLoiMoi)) return;
    seenInviteIds.add(invite.maLoiMoi);

    let stack = document.getElementById('ctp-invite-toast-wrap');
    if (!stack) {
      stack = document.createElement('div');
      stack.id = 'ctp-invite-toast-wrap';
      stack.className = 'ctp-invite-stack';
      document.body.appendChild(stack);
    }

    const card = document.createElement('div');
    card.className = 'ctp-invite-card';
    card.innerHTML = `
      <div class="ctp-invite-text">
        📨 <strong>${escapeHtml(invite.tenNguoiMoi)}</strong> mời bạn vào phòng <strong>${escapeHtml(invite.maCode)}</strong>
      </div>
      <div class="ctp-invite-actions">
        <button type="button" class="ctp-btn ctp-btn-green ctp-btn-sm btn-inv-join">Vào phòng</button>
        <button type="button" class="ctp-btn ctp-btn-cream ctp-btn-sm btn-inv-skip">Bỏ qua</button>
      </div>
    `;

    const xuLy = async (vaoPhong) => {
      try {
        await goiApi(`/api/ban-be/loi-moi-phong/${invite.maLoiMoi}/xu-ly`, {
          method: 'POST',
          body: { maTaiKhoan: tk.maTaiKhoan }
        });
      } catch (_) {}
      card.remove();
      if (vaoPhong) {
        const target = invite.loaiPhong === 'DOI' ? 'dau_doi.html' : 'phong_cho.html';
        window.location.href = `${target}?phong=${encodeURIComponent(invite.maCode)}`;
      }
    };

    card.querySelector('.btn-inv-join')?.addEventListener('click', () => xuLy(true));
    card.querySelector('.btn-inv-skip')?.addEventListener('click', () => xuLy(false));
    stack.appendChild(card);
  }

  function batDauTheoDoiLoiMoi() {
    if (invitePollStarted) return;
    const tk = layTaiKhoanHienTai();
    if (!tk || !tk.maTaiKhoan) return;
    const page = window.location.pathname.split('/').pop() || '';
    if (page === 'dang_nhap.html' || page === 'dang_ky.html' || page === 'ban_co.html') return;

    invitePollStarted = true;
    const poll = async () => {
      const cur = layTaiKhoanHienTai();
      if (!cur || !cur.maTaiKhoan) return;
      try {
        if (document.getElementById('friends-badge')) {
          const ov = await goiApi(`/api/ban-be/${cur.maTaiKhoan}`);
          capNhatBadgeBanBe((ov.loiMoiKetBan || []).length);
        }
        const invites = await goiApi(`/api/ban-be/loi-moi-phong/${cur.maTaiKhoan}`);
        if (Array.isArray(invites)) {
          invites.forEach((inv) => hienThiLoiMoiPhong(inv, cur));
        }
      } catch (_) {}
    };

    poll();
    setInterval(poll, 4000);
  }

  document.addEventListener('DOMContentLoaded', batDauTheoDoiLoiMoi);

  function ketNoiPhongWebSocket(maCode, xuLySuKien = {}) {
    if (!maCode) return null;
    const code = maCode.trim().toUpperCase();
    const layMaTk = () => {
      const tk = layTaiKhoanHienTai();
      return tk && tk.maTaiKhoan ? Number(tk.maTaiKhoan) : null;
    };
    const layWsToken = () => {
      const tk = layTaiKhoanHienTai();
      return tk && tk.wsToken ? String(tk.wsToken) : '';
    };
    let ws = null;
    let daDongChuDong = false;
    let timerKetNoiLai = null;
    let timerHeartbeat = null;
    let soLanLoiLienTiep = 0;

    const dungHeartbeat = () => {
      if (timerHeartbeat) {
        clearInterval(timerHeartbeat);
        timerHeartbeat = null;
      }
    };

    const moKetNoi = () => {
      if (daDongChuDong) return;
      dungHeartbeat();
      const params = new URLSearchParams({ phong: code });
      const wsToken = layWsToken();
      if (wsToken) params.set('wsToken', wsToken);
      const qs = `?${params.toString()}`;
      try {
        ws = new WebSocket(`${WS_GOC}${qs}`);
      } catch (_) {
        return;
      }

      ws.onopen = () => {
        soLanLoiLienTiep = 0;
        gui({ loai: 'DANG_KY_PHONG', maCode: code });
        dungHeartbeat();
        timerHeartbeat = setInterval(() => {
          gui({ loai: 'PING' });
        }, 25000);
        if (xuLySuKien.khiKetNoi) xuLySuKien.khiKetNoi(code);
      };

      ws.onmessage = (ev) => {
        try {
          const data = JSON.parse(ev.data);
          if (data && data.loai === 'PONG') return;
          if (xuLySuKien.khiNhanThongDiep) xuLySuKien.khiNhanThongDiep(data);
        } catch (_) {}
      };

      ws.onclose = (ev) => {
        dungHeartbeat();
        if (xuLySuKien.khiMatKetNoi) xuLySuKien.khiMatKetNoi();
        if (ev && ev.code === 1008) {
          daDongChuDong = true;
          return;
        }
        soLanLoiLienTiep++;
        if (!daDongChuDong && soLanLoiLienTiep <= 8) {
          timerKetNoiLai = setTimeout(moKetNoi, 2000);
        }
      };
    };

    const gui = (obj) => {
      if (ws && ws.readyState === WebSocket.OPEN) {
        ws.send(JSON.stringify(Object.assign({ maCode: code }, obj)));
        return true;
      }
      return false;
    };

    const dong = () => {
      daDongChuDong = true;
      dungHeartbeat();
      if (timerKetNoiLai) clearTimeout(timerKetNoiLai);
      if (ws) {
        try { ws.close(); } catch (_) {}
      }
    };

    moKetNoi();
    return { gui, dong, layTrangThai: () => (ws ? ws.readyState : WebSocket.CLOSED) };
  }

  const ICONS_COMMS = {
    chat: '<svg class="ctp-ico-svg" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.1" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="M5.3 16A8.5 8.5 0 1 1 7.2 18.2L3.5 20.5Z"/></svg>',
    micOn: '<svg class="ctp-ico-svg" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.1" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><rect x="9" y="3" width="6" height="11" rx="3"/><path d="M5.5 11a6.5 6.5 0 0 0 13 0M12 17.5V21M8.5 21h7"/></svg>',
    micOff: '<svg class="ctp-ico-svg" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.1" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="M9 5.5V6a3 3 0 0 1 6 0v5.5M9 10.5V11a3 3 0 0 0 4.5 2.6M5.5 11a6.5 6.5 0 0 0 10.6 5M18.4 12.2c.1-.4.1-.8.1-1.2M12 17.5V21M8.5 21h7M3.5 3.5l17 17"/></svg>',
    speakerOn: '<svg class="ctp-ico-svg" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.1" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="M11 5L6 9H3v6h3l5 4V5z"/><path d="M15.5 8.5a5 5 0 0 1 0 7"/><path d="M18.5 5.5a9 9 0 0 1 0 13"/></svg>',
    speakerOff: '<svg class="ctp-ico-svg" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.1" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="M11 5L6 9H3v6h3l5 4V5z"/><line x1="22" y1="9" x2="16" y2="15"/><line x1="16" y1="9" x2="22" y2="15"/></svg>'
  };

  function ensureCommsBar() {
    let bar = document.getElementById('room-comms-bar');
    if (!bar) {
      bar = document.createElement('div');
      bar.id = 'room-comms-bar';
      bar.className = 'room-comms-bar';
      document.body.appendChild(bar);
    }
    return bar;
  }

  function khoiTaoChatSanh(tuyChon = {}) {
    const bar = ensureCommsBar();
    let fab = document.getElementById('btn-room-chat-fab');
    let panel = document.getElementById('room-chat-panel');
    let feed = document.getElementById('room-chat-feed');

    if (!fab) {
      fab = document.createElement('button');
      fab.id = 'btn-room-chat-fab';
      fab.type = 'button';
      fab.className = 'room-chat-fab';
      fab.title = 'Trò chuyện trong phòng';
      fab.setAttribute('aria-label', 'Chat phòng');
      fab.innerHTML = `${ICONS_COMMS.chat}<span id="room-chat-badge" class="room-chat-badge" hidden>0</span>`;
      bar.appendChild(fab);
    }

    if (!panel) {
      panel = document.createElement('section');
      panel.id = 'room-chat-panel';
      panel.className = 'room-chat-panel';
      panel.hidden = true;
      panel.setAttribute('role', 'dialog');
      panel.setAttribute('aria-label', 'Chat phòng');
      panel.innerHTML = `
        <div class="room-chat-head">
          <span class="room-chat-head-title">${ICONS_COMMS.chat}<span>Chat phòng</span></span>
          <button id="btn-room-chat-close" class="room-chat-close" type="button" title="Đóng">✕</button>
        </div>
        <div id="room-chat-list" class="room-chat-list">
          <div class="room-chat-empty">Chưa có tin nhắn. Gửi lời chào nhé!</div>
        </div>
        <form id="room-chat-form" class="room-chat-form">
          <input id="room-chat-input" class="room-chat-input" type="text" maxlength="200" placeholder="Nhập tin nhắn..." autocomplete="off">
          <button type="submit" class="room-chat-send">Gửi</button>
        </form>
      `;
      document.body.appendChild(panel);
    }

    if (!feed) {
      feed = document.createElement('div');
      feed.id = 'room-chat-feed';
      feed.className = 'room-chat-feed';
      feed.setAttribute('aria-live', 'polite');
      document.body.appendChild(feed);
    }

    const badge = document.getElementById('room-chat-badge');
    const closeBtn = document.getElementById('btn-room-chat-close');
    const list = document.getElementById('room-chat-list');
    const form = document.getElementById('room-chat-form');
    const input = document.getElementById('room-chat-input');
    let unreadCount = 0;

    const capNhatBadge = () => {
      if (!badge) return;
      badge.textContent = unreadCount > 99 ? '99+' : String(unreadCount);
      badge.hidden = unreadCount <= 0;
    };

    const layTenCuaToi = () => {
      if (typeof tuyChon.layTenHienTai === 'function') return String(tuyChon.layTenHienTai() || '').trim();
      const tk = layTaiKhoanHienTai();
      return String((tk && (tk.hoTen || tk.tenDangNhap)) || '').trim();
    };

    const themTinNhan = (msg) => {
      if (!msg || !msg.noiDung || !list) return;
      const emptyEl = list.querySelector('.room-chat-empty');
      if (emptyEl) emptyEl.remove();

      const nguoiGui = String(msg.nguoiGui || 'Người chơi');
      const laToi = layTenCuaToi() && nguoiGui === layTenCuaToi();
      const nvIdx = typeof msg.nhanVat === 'number' ? msg.nhanVat : parseInt(msg.nhanVat, 10);
      const mau = (NHAN_VAT[nvIdx] && NHAN_VAT[nvIdx].mau) || '#0e8cc7';

      const item = document.createElement('div');
      item.className = `room-chat-item${laToi ? ' is-self' : ''}`;

      const meta = document.createElement('div');
      meta.className = 'room-chat-meta';

      const sender = document.createElement('strong');
      sender.style.color = mau;
      sender.textContent = nguoiGui;
      meta.appendChild(sender);

      if (msg.thoiGian) {
        const time = document.createElement('span');
        time.className = 'room-chat-time';
        time.textContent = `[${msg.thoiGian}]`;
        meta.appendChild(time);
      }

      const body = document.createElement('div');
      body.className = 'room-chat-text';
      body.textContent = String(msg.noiDung);

      item.appendChild(meta);
      item.appendChild(body);
      list.appendChild(item);

      while (list.children.length > 80) {
        list.removeChild(list.firstElementChild);
      }
      list.scrollTop = list.scrollHeight;

      if (feed) {
        const line = document.createElement('div');
        line.className = 'room-chat-feed-line';
        const nameEl = document.createElement('span');
        nameEl.className = 'room-chat-feed-name';
        nameEl.style.color = mau;
        nameEl.textContent = nguoiGui + ': ';
        const textEl = document.createElement('span');
        textEl.textContent = String(msg.noiDung);
        line.appendChild(nameEl);
        line.appendChild(textEl);
        feed.appendChild(line);
        while (feed.children.length > 14) {
          feed.removeChild(feed.firstElementChild);
        }
      }

      if (panel.hidden && !laToi) {
        unreadCount += 1;
        capNhatBadge();
      }
    };

    const xoaLichSu = () => {
      unreadCount = 0;
      capNhatBadge();
      if (list) {
        list.innerHTML = '<div class="room-chat-empty">Chưa có tin nhắn. Gửi lời chào nhé!</div>';
      }
      if (feed) {
        feed.innerHTML = '';
      }
    };

    const moPanel = (hien) => {
      panel.hidden = !hien;
      if (feed) feed.hidden = hien;
      if (hien) {
        unreadCount = 0;
        capNhatBadge();
        if (list) list.scrollTop = list.scrollHeight;
        if (input) input.focus();
      }
    };

    fab.addEventListener('click', () => moPanel(panel.hidden));
    if (closeBtn) closeBtn.addEventListener('click', () => moPanel(false));

    if (form && input) {
      form.addEventListener('submit', (e) => {
        e.preventDefault();
        const text = input.value.trim().slice(0, 200);
        if (!text) return;
        const ok = typeof tuyChon.guiTinNhan === 'function' ? tuyChon.guiTinNhan(text) : false;
        if (!ok) {
          hienThongBao('⚠️ CHƯA KẾT NỐI', 'Chưa kết nối tới phòng chat, thử lại sau giây lát!', 'error');
          return;
        }
        input.value = '';
        input.focus();
      });
    }

    return { themTinNhan, xoaLichSu };
  }

  function khoiTaoMicPhong(tuyChon = {}) {
    let nutMic = tuyChon.nutMic || document.getElementById('btn-room-mic-fab');
    if (!nutMic) {
      const bar = ensureCommsBar();
      nutMic = document.createElement('button');
      nutMic.id = 'btn-room-mic-fab';
      nutMic.type = 'button';
      nutMic.className = 'room-mic-fab';
      bar.appendChild(nutMic);
    }

    const peerId = 'v_' + Date.now().toString(36) + '_' + Math.random().toString(36).slice(2, 7);
    const rtcCfg = {
      iceServers: [
        { urls: 'stun:stun.l.google.com:19302' },
        { urls: 'stun:stun1.l.google.com:19302' }
      ]
    };
    let turnReady;
    const peers = new Map();
    const pendingIce = new Map();
    const remoteAudios = new Map();
    const retryCounts = new Map();
    const retryTimers = new Map();
    const relayPlayTime = new Map();
    const RELAY_SR = 16000;
    const MULAW_BIAS = 0x84;
    let audioCtx = null;
    let relaySource = null;
    let relayProc = null;
    let relayZero = null;
    let relayHangover = 0;
    let localStream = null;
    let micOn = false;
    let daDong = false;
    let loaTat = localStorage.getItem('soundSfxEnabled') === 'false';

    const peerHong = (pc) => !pc
      || ['failed', 'closed', 'disconnected'].includes(pc.connectionState)
      || ['failed', 'closed', 'disconnected'].includes(pc.iceConnectionState);

    const isPeerConnected = (id) => {
      const pc = peers.get(id);
      return !!pc && (
        pc.connectionState === 'connected'
        || pc.iceConnectionState === 'connected'
        || pc.iceConnectionState === 'completed'
      );
    };

    const encodeMuLaw = (sample) => {
      let v = Math.max(-1, Math.min(1, sample)) * 32767 | 0;
      const sign = v < 0 ? 0x80 : 0;
      if (v < 0) v = -v;
      if (v > 32635) v = 32635;
      v += MULAW_BIAS;
      let exp = 7;
      for (let mask = 0x4000; (v & mask) === 0 && exp > 0; exp--, mask >>= 1) {}
      return (~(sign | (exp << 4) | ((v >> (exp + 3)) & 0x0f))) & 0xff;
    };

    const decodeMuLaw = (u) => {
      u = (~u) & 0xff;
      const sign = u & 0x80;
      const exp = (u >> 4) & 0x07;
      const val = (((u & 0x0f) << 3) + MULAW_BIAS << exp) - MULAW_BIAS;
      return (sign ? -val : val) / 32768;
    };

    const u8ToB64 = (u8) => {
      let str = '';
      for (let i = 0; i < u8.length; i++) str += String.fromCharCode(u8[i]);
      return btoa(str);
    };

    const b64ToU8 = (b64) => {
      const str = atob(b64);
      const out = new Uint8Array(str.length);
      for (let i = 0; i < str.length; i++) out[i] = str.charCodeAt(i);
      return out;
    };

    const datAudioSession = (dangThuMic) => {
      try {
        if (navigator.audioSession) {
          navigator.audioSession.type = dangThuMic ? 'play-and-record' : 'playback';
        }
      } catch (_) {}
    };

    const moAudioCtx = (dangThuMic = micOn) => {
      datAudioSession(dangThuMic);
      const Ctx = window.AudioContext || window.webkitAudioContext;
      if (!Ctx) return null;
      if (!audioCtx) audioCtx = new Ctx();
      if (audioCtx.state !== 'running') audioCtx.resume().catch(() => {});
      return audioCtx;
    };

    const dungRelayThuAm = () => {
      relayHangover = 0;
      if (relayProc) {
        relayProc.onaudioprocess = null;
        try { relayProc.disconnect(); } catch (_) {}
        relayProc = null;
      }
      if (relaySource) {
        try { relaySource.disconnect(); } catch (_) {}
        relaySource = null;
      }
      if (relayZero) {
        try { relayZero.disconnect(); } catch (_) {}
        relayZero = null;
      }
    };

    const batRelayThuAm = (stream) => {
      dungRelayThuAm();
      const ctx = moAudioCtx();
      if (!ctx || typeof ctx.createScriptProcessor !== 'function') return;
      try {
        relaySource = ctx.createMediaStreamSource(stream);
        relayProc = ctx.createScriptProcessor(4096, 1, 1);
        relayZero = ctx.createGain();
        relayZero.gain.value = 0;
        const ratio = ctx.sampleRate / RELAY_SR;
        relayProc.onaudioprocess = (ev) => {
          if (!micOn || daDong) return;
          const inp = ev.inputBuffer.getChannelData(0);
          const outLen = Math.max(1, Math.floor(inp.length / ratio));
          const ulaw = new Uint8Array(outLen);
          let sumSq = 0;
          for (let i = 0; i < outLen; i++) {
            const pos = i * ratio;
            const i0 = Math.floor(pos);
            const i1 = Math.min(inp.length - 1, i0 + 1);
            const sample = inp[i0] + (inp[i1] - inp[i0]) * (pos - i0);
            sumSq += sample * sample;
            ulaw[i] = encodeMuLaw(sample);
          }
          const rms = Math.sqrt(sumSq / outLen);
          if (rms >= 0.0015) relayHangover = 6;
          else if (relayHangover > 0) relayHangover--;
          else return;
          const d = u8ToB64(ulaw);
          if (d.length <= 5500) guiTinHieu({ action: 'AUDIO', sr: RELAY_SR, d });
        };
        relaySource.connect(relayProc);
        relayProc.connect(relayZero);
        relayZero.connect(ctx.destination);
      } catch (_) {
        dungRelayThuAm();
      }
    };

    // Fallback qua WebSocket cho cac may khac mang khi WebRTC chua connected.
    const phatRelayAudio = (msg) => {
      if (loaTat || daDong || !msg.d || isPeerConnected(msg.from)) return;
      const ctx = moAudioCtx();
      if (!ctx) return;
      if (ctx.state !== 'running') {
        ctx.resume().catch(() => {});
        return;
      }
      try {
        const u8 = b64ToU8(msg.d);
        if (!u8.length) return;
        const sr = Math.max(8000, Math.min(48000, Number(msg.sr) || RELAY_SR));
        const buf = ctx.createBuffer(1, u8.length, sr);
        const ch = buf.getChannelData(0);
        for (let i = 0; i < u8.length; i++) ch[i] = decodeMuLaw(u8[i]);
        const src = ctx.createBufferSource();
        src.buffer = buf;
        src.connect(ctx.destination);
        const now = ctx.currentTime;
        const prev = relayPlayTime.get(msg.from) || 0;
        const startAt = (prev > now && prev - now <= 0.35) ? prev : now + 0.06;
        src.start(startAt);
        relayPlayTime.set(msg.from, startAt + buf.duration);
      } catch (_) {}
    };

    const guiTinHieu = (payload) => {
      if (typeof tuyChon.guiTinHieu !== 'function') return false;
      return tuyChon.guiTinHieu(Object.assign({ loai: 'VOICE_SIGNAL', from: peerId }, payload));
    };

    const capNhatNut = () => {
      if (!nutMic) return;
      nutMic.innerHTML = micOn ? ICONS_COMMS.micOn : ICONS_COMMS.micOff;
      nutMic.classList.toggle('is-mic-on', micOn);
      nutMic.setAttribute('aria-pressed', micOn ? 'true' : 'false');
      nutMic.setAttribute('aria-label', micOn ? 'Tắt Mic' : 'Bật Mic');
      nutMic.title = micOn ? 'Tắt Mic' : 'Bật Mic';
    };
    capNhatNut();

    const thuPhatLaiTatCa = () => {
      if (!loaTat) moAudioCtx();
      remoteAudios.forEach((audio) => {
        if (audio && audio.paused) {
          audio.play().catch(() => {});
        }
      });
    };
    document.addEventListener('pointerdown', thuPhatLaiTatCa, { passive: true });
    document.addEventListener('touchend', thuPhatLaiTatCa, { passive: true });
    document.addEventListener('click', thuPhatLaiTatCa, { passive: true });

    const xoaPeer = (remoteId) => {
      const timer = retryTimers.get(remoteId);
      if (timer) {
        clearTimeout(timer);
        retryTimers.delete(remoteId);
      }
      const pc = peers.get(remoteId);
      if (pc) {
        try { pc.close(); } catch (_) {}
        peers.delete(remoteId);
      }
      pendingIce.delete(remoteId);
      relayPlayTime.delete(remoteId);
      const audio = remoteAudios.get(remoteId);
      if (audio) {
        try {
          audio.pause();
          audio.srcObject = null;
          audio.remove();
        } catch (_) {}
        remoteAudios.delete(remoteId);
      }
    };

    const capNhatMic = async (pc) => {
      const audio = pc.getTransceivers()[0];
      if (audio) await audio.sender.replaceTrack(localStream?.getAudioTracks()[0] ?? null);
    };

    const taoHoacLayPeer = (remoteId) => {
      if (peers.has(remoteId)) return peers.get(remoteId);
      if (typeof RTCPeerConnection !== 'function') return null;

      const pc = new RTCPeerConnection(rtcCfg);
      peers.set(remoteId, pc);

      pc.onicecandidate = (ev) => {
        if (ev.candidate) {
          guiTinHieu({ action: 'ICE', to: remoteId, candidate: ev.candidate });
        }
      };

      pc.ontrack = (ev) => {
        const stream = (ev.streams && ev.streams[0]) || new MediaStream([ev.track]);
        let audio = remoteAudios.get(remoteId);
        if (!audio) {
          audio = document.createElement('audio');
          audio.autoplay = true;
          audio.playsInline = true;
          audio.hidden = true;
          audio.muted = loaTat;
          document.body.appendChild(audio);
          remoteAudios.set(remoteId, audio);
        }
        audio.muted = loaTat;
        audio.srcObject = stream;
        audio.play().catch(() => {});
        ev.track.onunmute = () => {
          if (!loaTat && audio.paused) audio.play().catch(() => {});
        };
      };

      const xuLyTrangThai = () => {
        if (pc.connectionState === 'connected' || pc.iceConnectionState === 'connected') {
          retryCounts.delete(remoteId);
          return;
        }
        if (pc.connectionState === 'failed' || pc.iceConnectionState === 'failed' || pc.connectionState === 'closed') {
          if (peers.get(remoteId) === pc) xoaPeer(remoteId);
          const count = retryCounts.get(remoteId) || 0;
          if (!daDong && count < 3 && !retryTimers.has(remoteId)) {
            retryCounts.set(remoteId, count + 1);
            const timer = setTimeout(() => {
              retryTimers.delete(remoteId);
              if (!daDong && !peers.has(remoteId)) {
                guiTinHieu({ action: 'JOIN', to: remoteId, hasAudio: micOn });
              }
            }, 2000);
            retryTimers.set(remoteId, timer);
          }
        }
      };
      pc.onconnectionstatechange = xuLyTrangThai;
      pc.oniceconnectionstatechange = xuLyTrangThai;

      return pc;
    };

    const guiOfferToi = async (remoteId) => {
      if (peers.has(remoteId) && peerHong(peers.get(remoteId))) {
        xoaPeer(remoteId);
      }
      const pc = taoHoacLayPeer(remoteId);
      if (!pc) return;
      try {
        if (pc.getTransceivers().length) return;
        pc.addTransceiver('audio', { direction: 'sendrecv' });
        await capNhatMic(pc);
        const offer = await pc.createOffer();
        await pc.setLocalDescription(offer);
        guiTinHieu({ action: 'OFFER', to: remoteId, sdp: pc.localDescription });
      } catch (_) {}
    };

    const batTatMic = async () => {
      thuPhatLaiTatCa();
      if (!micOn) {
        // Phai mo/resume AudioContext dong bo trong click handler cho iOS Safari.
        moAudioCtx(true);
        if (!navigator.mediaDevices || !navigator.mediaDevices.getUserMedia) {
          hienThongBao('⚠️ KHÔNG HỖ TRỢ MIC', 'Cần truy cập qua HTTPS hoặc localhost để bật Mic.', 'error');
          return;
        }
        try {
          localStream = await navigator.mediaDevices.getUserMedia({
            audio: { echoCancellation: true, noiseSuppression: true, autoGainControl: true },
            video: false
          });
        } catch (err) {
          const msg = (err && (err.name === 'NotAllowedError' || err.name === 'PermissionDeniedError'))
            ? 'Bạn chưa cấp quyền sử dụng Micro cho trình duyệt.'
            : 'Không tìm thấy thiết bị Micro hoặc thiết bị đang bận.';
          hienThongBao('🎙️ KHÔNG THỂ BẬT MIC', msg, 'error');
          return;
        }

        micOn = true;
        capNhatNut();

        batRelayThuAm(localStream);
        await Promise.allSettled(Array.from(peers.values(), capNhatMic));
        guiTinHieu({ action: 'JOIN', hasAudio: true });
      } else {
        dungRelayThuAm();
        if (localStream) {
          localStream.getTracks().forEach((t) => {
            try { t.stop(); } catch (_) {}
          });
          localStream = null;
        }
        await Promise.allSettled(Array.from(peers.values(), capNhatMic));
        micOn = false;
        capNhatNut();
        guiTinHieu({ action: 'MUTE' });
      }
    };

    const xuLyTinHieu = async (msg) => {
      if (!msg || msg.loai !== 'VOICE_SIGNAL' || !msg.from || msg.from === peerId) return;
      if (msg.to && msg.to !== peerId) return;

      if (msg.action === 'AUDIO') {
        phatRelayAudio(msg);
        return;
      }
      if (turnReady) await turnReady;
      const remoteId = msg.from;
      if (msg.action === 'JOIN') {
        if (peers.has(remoteId) && peerHong(peers.get(remoteId))) {
          xoaPeer(remoteId);
        }
        // Only one side offers, even for simultaneous joins.
        if (peerId < remoteId) {
          await guiOfferToi(remoteId);
        } else if (!msg.to) {
          guiTinHieu({ action: 'JOIN', to: remoteId, hasAudio: micOn });
        }
      } else if (msg.action === 'OFFER' && msg.sdp) {
        if (peers.has(remoteId) && (peerHong(peers.get(remoteId)) || peers.get(remoteId).signalingState !== 'stable')) {
          xoaPeer(remoteId);
        }
        const pc = taoHoacLayPeer(remoteId);
        if (!pc) return;
        try {
          await pc.setRemoteDescription(new RTCSessionDescription(msg.sdp));
          const queued = pendingIce.get(remoteId) || [];
          pendingIce.delete(remoteId);
          for (const cand of queued) {
            await pc.addIceCandidate(new RTCIceCandidate(cand)).catch(() => {});
          }
          const t = pc.getTransceivers()[0];
          if (t) t.direction = 'sendrecv';
          await capNhatMic(pc);
          const answer = await pc.createAnswer();
          await pc.setLocalDescription(answer);
          guiTinHieu({ action: 'ANSWER', to: remoteId, sdp: pc.localDescription });
        } catch (_) {}
      } else if (msg.action === 'ANSWER' && msg.sdp) {
        const pc = peers.get(remoteId);
        if (!pc) return;
        try {
          await pc.setRemoteDescription(new RTCSessionDescription(msg.sdp));
          const queued = pendingIce.get(remoteId) || [];
          pendingIce.delete(remoteId);
          for (const cand of queued) {
            await pc.addIceCandidate(new RTCIceCandidate(cand)).catch(() => {});
          }
        } catch (_) {}
      } else if (msg.action === 'ICE' && msg.candidate) {
        const pc = taoHoacLayPeer(remoteId);
        if (!pc) return;
        if (pc.remoteDescription && pc.remoteDescription.type) {
          await pc.addIceCandidate(new RTCIceCandidate(msg.candidate)).catch(() => {});
        } else {
          const q = pendingIce.get(remoteId) || [];
          q.push(msg.candidate);
          pendingIce.set(remoteId, q);
        }
      } else if (msg.action === 'MUTE') {
        relayPlayTime.delete(remoteId);
      } else if (msg.action === 'LEAVE') {
        retryCounts.delete(remoteId);
        xoaPeer(remoteId);
      }
    };

    const khiKetNoi = async (code) => {
      daDong = false;
      if (code) {
        const ready = goiApi('/api/phong/' + encodeURIComponent(code) + '/turn', {
          cache: 'no-store', signal: AbortSignal.timeout?.(5000)
        }).then(server => {
          if (turnReady !== ready) return;
          if (server?.urls?.length && server.username && server.credential) {
            rtcCfg.iceServers.push(server);
          }
        }).catch(err => console.warn('TURN unavailable', err.message));
        rtcCfg.iceServers = rtcCfg.iceServers.filter(s => !s.credential);
        turnReady = ready;
        await ready;
        if (turnReady !== ready) return;
      }
      guiTinHieu({ action: 'JOIN', hasAudio: micOn });
    };

    const dong = () => {
      daDong = true;
      turnReady = null;
      dungRelayThuAm();
      relayPlayTime.clear();
      retryCounts.clear();
      retryTimers.forEach((t) => clearTimeout(t));
      retryTimers.clear();
      guiTinHieu({ action: 'LEAVE' });
      if (localStream) {
        localStream.getTracks().forEach((t) => {
          try { t.stop(); } catch (_) {}
        });
        localStream = null;
      }
      micOn = false;
      capNhatNut();
      Array.from(peers.keys()).forEach(xoaPeer);
    };

    if (nutMic) {
      nutMic.addEventListener('click', batTatMic);
    }
    window.addEventListener('beforeunload', () => {
      guiTinHieu({ action: 'LEAVE' });
      if (localStream) {
        localStream.getTracks().forEach((t) => {
          try { t.stop(); } catch (_) {}
        });
      }
    });

    const datTatLoa = (tat) => {
      loaTat = !!tat;
      if (loaTat) relayPlayTime.clear();
      remoteAudios.forEach((audio) => {
        if (audio) audio.muted = loaTat;
      });
      if (!loaTat) thuPhatLaiTatCa();
    };

    return { xuLyTinHieu, khiKetNoi, dong, batTatMic, datTatLoa };
  }

  function khoiTaoLoaPhong(tuyChon = {}) {
    let nutLoa = tuyChon.nutLoa || document.getElementById('btn-room-speaker-fab');
    if (!nutLoa) {
      const bar = ensureCommsBar();
      nutLoa = document.createElement('button');
      nutLoa.id = 'btn-room-speaker-fab';
      nutLoa.type = 'button';
      nutLoa.className = 'room-speaker-fab';
      bar.appendChild(nutLoa);
    }

    let loaBat = localStorage.getItem('soundSfxEnabled') !== 'false';

    const capNhatNut = () => {
      nutLoa.innerHTML = loaBat ? ICONS_COMMS.speakerOn : ICONS_COMMS.speakerOff;
      nutLoa.classList.toggle('is-muted', !loaBat);
      nutLoa.setAttribute('aria-pressed', loaBat ? 'true' : 'false');
      nutLoa.setAttribute('aria-label', loaBat ? 'Tắt loa' : 'Bật loa');
      nutLoa.title = loaBat ? 'Tắt loa' : 'Bật loa';
    };

    capNhatNut();
    if (typeof tuyChon.onThayDoi === 'function') {
      tuyChon.onThayDoi(loaBat);
    }

    nutLoa.addEventListener('click', () => {
      loaBat = !loaBat;
      try {
        localStorage.setItem('soundSfxEnabled', String(loaBat));
      } catch (_) {}
      capNhatNut();
      if (typeof tuyChon.onThayDoi === 'function') {
        tuyChon.onThayDoi(loaBat);
      }
    });

    return { dangBat: () => loaBat };
  }

  window.KetNoiMayChu = {
    API_GOC,
    WS_GOC,
    NHAN_VAT,
    ICONS_COMMS,
    layTaiKhoanHienTai,
    luuTaiKhoanHienTai,
    dangXuat,
    layDanhSachSoHuu,
    layNhanVatDaChon,
    batBuocDangNhap,
    goiApi,
    dongBoTaiKhoanTuMayChu,
    dinhDangXu,
    dinhDangTienBanCo,
    hienThongBao,
    dungThanhDieuHuong,
    ketNoiPhongWebSocket,
    moBangBanBe,
    khoiTaoChatSanh,
    khoiTaoMicPhong,
    khoiTaoLoaPhong
  };
})();
