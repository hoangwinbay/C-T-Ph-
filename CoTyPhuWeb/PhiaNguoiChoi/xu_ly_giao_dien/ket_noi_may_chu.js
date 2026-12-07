// =====================================================================
// TỶ PHÚ ĐẤT VIỆT 3D - HÀNH TRÌNH DI SẢN
// Tệp: ket_noi_may_chu.js
// Mô tả: Quản lý phiên tài khoản (hỗ trợ đa tab độc lập), gọi REST API,
//        đồng bộ WebSocket thời gian thực và thanh điều hướng dùng chung.
// =====================================================================

(function () {
  const NHAN_VAT = [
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
    }
  ];

  const isHttp = window.location.protocol === 'http:' || window.location.protocol === 'https:';
  const API_GOC = isHttp ? window.location.origin : 'http://localhost:8080';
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

  function luuTaiKhoanHienTai(tk) {
    if (!tk) return;
    const json = JSON.stringify(tk);
    sessionStorage.setItem(SESSION_KEY, json);
    localStorage.setItem(LOCAL_FALLBACK_KEY, json);
    capNhatHienThiXuTrenThanh();
  }

  function dangXuat() {
    sessionStorage.removeItem(SESSION_KEY);
    localStorage.removeItem(LOCAL_FALLBACK_KEY);
    window.location.href = 'dang_nhap.html';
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
    const headers = Object.assign({ 'Content-Type': 'application/json' }, tuyChon.headers || {});
    const cauHinh = Object.assign({}, tuyChon, { headers });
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

  async function dongBoTaiKhoanTuMayChu() {
    const tk = layTaiKhoanHienTai();
    if (!tk || !tk.maTaiKhoan) return tk;
    try {
      const moi = await goiApi(`/api/tai-khoan/${tk.maTaiKhoan}`);
      luuTaiKhoanHienTai(moi);
      return moi;
    } catch (_) {
      return tk;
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
      img.onload = () => {
        const size = 160;
        const canvas = document.createElement('canvas');
        canvas.width = size;
        canvas.height = size;
        const ctx = canvas.getContext('2d');
        const minSide = Math.min(img.width, img.height);
        const sx = (img.width - minSide) / 2;
        const sy = (img.height - minSide) / 2;
        ctx.drawImage(img, sx, sy, minSide, minSide, 0, 0, size, size);

        try {
          const dataUrl = canvas.toDataURL('image/jpeg', 0.85);
          localStorage.setItem(layKhoaAvatar(tk), dataUrl);
          capNhatHienThiXuTrenThanh();
          hienThongBao('✅ ĐÃ ĐỔI ẢNH ĐẠI DIỆN', 'Ảnh đại diện mới đã được lưu.', 'success');
        } catch (_) {
          hienThongBao('⚠️ LỖI LƯU ẢNH', 'Bộ nhớ trình duyệt đã đầy, không thể lưu ảnh.', 'error');
        }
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
    let ws = null;
    let daDongChuDong = false;
    let timerKetNoiLai = null;

    const moKetNoi = () => {
      if (daDongChuDong) return;
      try {
        ws = new WebSocket(`${WS_GOC}?phong=${encodeURIComponent(code)}`);
      } catch (_) {
        return;
      }

      ws.onopen = () => {
        gui({ loai: 'DANG_KY_PHONG', maCode: code });
        if (xuLySuKien.khiKetNoi) xuLySuKien.khiKetNoi();
      };

      ws.onmessage = (ev) => {
        try {
          const data = JSON.parse(ev.data);
          if (xuLySuKien.khiNhanThongDiep) xuLySuKien.khiNhanThongDiep(data);
        } catch (_) {}
      };

      ws.onclose = () => {
        if (xuLySuKien.khiMatKetNoi) xuLySuKien.khiMatKetNoi();
        if (!daDongChuDong) {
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
      if (timerKetNoiLai) clearTimeout(timerKetNoiLai);
      if (ws) {
        try { ws.close(); } catch (_) {}
      }
    };

    moKetNoi();
    return { gui, dong, layTrangThai: () => (ws ? ws.readyState : WebSocket.CLOSED) };
  }

  window.KetNoiMayChu = {
    API_GOC,
    WS_GOC,
    NHAN_VAT,
    layTaiKhoanHienTai,
    luuTaiKhoanHienTai,
    dangXuat,
    batBuocDangNhap,
    goiApi,
    dongBoTaiKhoanTuMayChu,
    dinhDangXu,
    dinhDangTienBanCo,
    hienThongBao,
    dungThanhDieuHuong,
    ketNoiPhongWebSocket,
    moBangBanBe
  };
})();
