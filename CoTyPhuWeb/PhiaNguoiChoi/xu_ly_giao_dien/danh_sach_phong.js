// =====================================================================
// TỶ PHÚ ĐẤT VIỆT 3D - danh_sach_phong.js (Sảnh phòng: Đấu đơn / Đấu đội)
// =====================================================================

document.addEventListener('DOMContentLoaded', () => {
  const {
    NHAN_VAT,
    batBuocDangNhap,
    layTaiKhoanHienTai,
    layNhanVatDaChon,
    goiApi,
    dinhDangXu,
    dinhDangTienBanCo,
    hienThongBao
  } = window.KetNoiMayChu;

  if (!batBuocDangNhap()) return;

  const gridEl = document.getElementById('rooms-grid');
  const countBadge = document.getElementById('room-count-badge');
  const filterChips = document.querySelectorAll('[data-filter-mode]');

  let allRooms = [];
  let filterMode = 'DON';

  const esc = (s) => String(s ?? '').replace(/[&<>"']/g, (c) => (
    { '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c]
  ));

  function layCheDo(p) {
    return p.cheDoChoi === 'DOI' ? 'DOI' : 'DON';
  }

  function trangPhong(cheDoChoi) {
    return cheDoChoi === 'DOI' ? 'dau_doi.html' : 'phong_cho.html';
  }

  function renderDanhSach() {
    if (!gridEl) return;
    const ds = allRooms.filter((p) => p.trangThai === 'CHO' && layCheDo(p) === filterMode);

    if (countBadge) countBadge.textContent = String(ds.length);

    if (!ds.length) {
      gridEl.innerHTML = `<div class="empty-box">Chưa có phòng ${filterMode === 'DOI' ? 'đấu đội' : 'đấu đơn'} nào đang chờ.</div>`;
      return;
    }

    gridEl.innerHTML = ds.map((p) => {
      const cheDo = layCheDo(p);
      const maxP = Math.max(2, Math.min(4, Number(p.soNguoiToiDa) || 4));
      const dsNguoi = p.danhSachNguoiChoi || [];
      const seatsHtml = [0, 1, 2, 3].slice(0, maxP).map((idx) => {
        const nc = dsNguoi.find((x) => x.viTriGhe === idx);
        if (!nc) return `<span class="seat-dot" title="Ghế trống">+</span>`;
        const nv = NHAN_VAT[nc.nhanVat] || NHAN_VAT[0];
        return `<span class="seat-dot filled" title="${esc(nc.tenHienThi)}"><img src="${nv.anh}" alt=""></span>`;
      }).join('');

      const ten = cheDo === 'DOI' ? 'Đấu đội' : 'Đấu đơn';
      return `
        <article class="room-row">
          <div class="room-row-main">
            <div class="room-row-head">
              <span class="room-code-tag">#${esc(p.maCode)}</span>
              <span class="room-mode-tag ${cheDo === 'DOI' ? 'doi' : 'don'}">${ten}</span>
              ${p.coMatKhau ? '<span title="Có mật khẩu">🔒</span>' : ''}
            </div>
            <div class="room-row-meta">
              <div class="room-seats">${seatsHtml}</div>
              <span>${dsNguoi.length}/${maxP} · ${dinhDangXu(p.mucCuocXu)} · ${dinhDangTienBanCo(p.vonKhoiDiem)} · ${Number(p.thoiGianTranPhut || 20)}p</span>
            </div>
          </div>
          <div class="room-row-side">
            <button type="button" class="lobby-btn lobby-btn-blue"
              data-tham-gia="${esc(p.maCode)}" data-co-mk="${!!p.coMatKhau}" data-che-do="${cheDo}">
              Vào
            </button>
          </div>
        </article>
      `;
    }).join('');

    gridEl.querySelectorAll('[data-tham-gia]').forEach((btn) => {
      btn.addEventListener('click', () => {
        const code = btn.getAttribute('data-tham-gia');
        const coMk = btn.getAttribute('data-co-mk') === 'true';
        const cheDo = btn.getAttribute('data-che-do');
        xuLyThamGiaPhong(code, coMk, cheDo);
      });
    });
  }

  async function taiDanhSachPhong() {
    try {
      const ds = await goiApi('/api/phong');
      allRooms = Array.isArray(ds) ? ds : [];
      renderDanhSach();
    } catch (err) {
      hienThongBao('⚠️ LỖI TẢI PHÒNG', err.message, 'error');
    }
  }

  async function xuLyThamGiaPhong(maCode, yeuCauMatKhau = false, cheDoChoi = 'DON') {
    const tk = layTaiKhoanHienTai();
    let matKhauPhong = '';
    if (yeuCauMatKhau) {
      const nhap = window.prompt(`Nhập mật khẩu của phòng #${maCode}:`, '');
      if (nhap === null) return;
      matKhauPhong = nhap;
    }
    try {
      const phong = await goiApi(`/api/phong/${encodeURIComponent(maCode)}/tham-gia`, {
        method: 'POST',
        body: {
          maTaiKhoan: tk ? tk.maTaiKhoan : null,
          tenHienThi: tk ? tk.hoTen : 'Du Khách Di Sản',
          nhanVat: layNhanVatDaChon(),
          matKhauPhong
        }
      });
      window.location.href = `${trangPhong((phong && phong.cheDoChoi) || cheDoChoi)}?phong=${encodeURIComponent(maCode)}&tu=sanh`;
    } catch (err) {
      hienThongBao('⚠️ KHÔNG THỂ VÀO PHÒNG', err.message, 'error');
    }
  }

  filterChips.forEach((chip) => {
    chip.addEventListener('click', () => {
      filterMode = chip.getAttribute('data-filter-mode') === 'DOI' ? 'DOI' : 'DON';
      filterChips.forEach((c) => c.classList.toggle('active', c === chip));
      renderDanhSach();
    });
  });

  taiDanhSachPhong();
  setInterval(taiDanhSachPhong, 6000);
});
