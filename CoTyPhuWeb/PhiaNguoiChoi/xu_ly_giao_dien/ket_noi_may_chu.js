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

  function capNhatHienThiXuTrenThanh() {
    const tk = layTaiKhoanHienTai();
    const elXu = document.getElementById('nav-so-du-xu');
    const elTen = document.getElementById('nav-ho-ten');
    const elAva = document.getElementById('nav-avatar-img');
    if (!tk) return;
    const nv = NHAN_VAT[tk.nhanVatMacDinh] || NHAN_VAT[0];
    if (elXu) elXu.textContent = Number(tk.soDuXu || 0).toLocaleString('vi-VN');
    if (elTen) elTen.textContent = tk.hoTen || tk.tenDangNhap;
    if (elAva) elAva.src = nv.anh;
  }

  function dungThanhDieuHuong(activePage = '') {
    const host = document.getElementById('thanh-dieu-huong');
    if (!host) return;
    const tk = layTaiKhoanHienTai();
    const nv = NHAN_VAT[(tk && tk.nhanVatMacDinh) || 0] || NHAN_VAT[0];

    const links = [
      { id: 'trang_chu', nhan: '🏠 Trang chủ', href: 'trang_chu.html' },
      { id: 'phong_cho', nhan: '🎮 Phòng đơn', href: 'phong_cho.html' },
      { id: 'dau_doi', nhan: '⚔️ Đấu đội', href: 'dau_doi.html' },
      { id: 'danh_sach_phong', nhan: '🚪 Phòng', href: 'danh_sach_phong.html' },
      { id: 'tao_phong', nhan: '➕ Tạo phòng', href: 'tao_phong.html' },
      { id: 'vi_xu', nhan: '🪙 Ví Xu', href: 'vi_xu.html' },
      { id: 'lich_su_choi', nhan: '📜 Lịch sử', href: 'lich_su_choi.html' }
    ];

    host.innerHTML = `
      <header class="ctp-topbar">
        <a href="trang_chu.html" class="ctp-brand">
          <img src="../hinh_anh/giao_dien/logo_ty_phu.svg" alt="Logo" class="ctp-brand-logo">
          <div class="ctp-brand-text">
            <span class="ctp-brand-title">CỜ TỶ PHÚ</span>
          </div>
        </a>

        <nav class="ctp-nav-links" aria-label="Điều hướng chính">
          ${links.map(l => `
            <a href="${l.href}" class="ctp-nav-pill ${activePage === l.id ? 'active' : ''}">${l.nhan}</a>
          `).join('')}
        </nav>

        <div class="ctp-user-cluster">
          ${tk ? `
            <a href="vi_xu.html" class="ctp-coin-pill" title="Mở Ví Xu & Điểm danh">
              <img src="../hinh_anh/giao_dien/dong_xu.svg" alt="Xu" class="ctp-coin-icon">
              <span id="nav-so-du-xu">${Number(tk.soDuXu || 0).toLocaleString('vi-VN')}</span>
              <span class="ctp-coin-plus">+</span>
            </a>
            <div class="ctp-user-ribbon" style="--u-color:${nv.mau}">
              <img id="nav-avatar-img" src="${nv.anh}" alt="${nv.ten}" class="ctp-user-ava">
              <span id="nav-ho-ten" class="ctp-user-name">${tk.hoTen || tk.tenDangNhap}</span>
              <button type="button" id="btn-nav-logout" class="ctp-logout-btn" title="Đổi tài khoản / Đăng xuất">⎋</button>
            </div>
          ` : `
            <a href="dang_nhap.html" class="ctp-btn ctp-btn-blue ctp-btn-sm">Đăng nhập</a>
          `}
        </div>
      </header>
    `;

    const btnLogout = document.getElementById('btn-nav-logout');
    if (btnLogout) {
      btnLogout.addEventListener('click', dangXuat);
    }
    if (tk) {
      dongBoTaiKhoanTuMayChu();
    }
  }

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
    ketNoiPhongWebSocket
  };
})();
