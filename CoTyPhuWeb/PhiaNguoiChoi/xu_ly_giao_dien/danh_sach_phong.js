// =====================================================================
// TỶ PHÚ ĐẤT VIỆT 3D - danh_sach_phong.js
// =====================================================================

document.addEventListener('DOMContentLoaded', () => {
  const {
    NHAN_VAT,
    layTaiKhoanHienTai,
    dungThanhDieuHuong,
    goiApi,
    dinhDangXu,
    dinhDangTienBanCo,
    hienThongBao
  } = window.KetNoiMayChu;

  dungThanhDieuHuong('danh_sach_phong');

  const gridEl = document.getElementById('rooms-grid');
  const btnRefresh = document.getElementById('btn-lam-moi-phong');
  const formMaCode = document.getElementById('form-vao-ma-phong');

  async function taiDanhSachPhong() {
    if (!gridEl) return;
    try {
      const ds = await goiApi('/api/phong');
      if (!ds.length) {
        gridEl.innerHTML = `
          <div class="empty-box" style="grid-column:1/-1">
            Hiện chưa có phòng nào đang mở. Hãy nhấn <strong>➕ Tạo phòng mới</strong> để khai cuộc!
          </div>`;
        return;
      }

      gridEl.innerHTML = ds.map(p => {
        const seatsHtml = [0, 1, 2, 3].slice(0, p.soNguoiToiDa).map(idx => {
          const nc = (p.danhSachNguoiChoi || []).find(x => x.viTriGhe === idx);
          if (!nc) return `<span class="seat-dot" title="Ghế trống">+</span>`;
          const nv = NHAN_VAT[nc.nhanVat] || NHAN_VAT[0];
          return `<span class="seat-dot filled" title="${nc.tenHienThi}"><img src="${nv.anh}" alt="${nc.tenHienThi}"></span>`;
        }).join('');

        const dangCho = p.trangThai === 'CHO';
        return `
          <div class="room-card">
            <div class="room-card-top">
              <span class="room-code-tag">#${p.maCode}</span>
              <span class="room-status-tag ${dangCho ? 'cho' : 'dang-choi'}">
                ${dangCho ? '🟢 Đang chờ' : '🎲 Đang đấu'}
              </span>
            </div>
            <div class="room-title">${p.coMatKhau ? '🔒 ' : ''}${p.tenPhong}</div>
            <div class="room-meta-grid">
              <div class="room-meta-item"><span>Mức cược</span><strong>${dinhDangXu(p.mucCuocXu)}</strong></div>
              <div class="room-meta-item"><span>Vốn đầu</span><strong>${dinhDangTienBanCo(p.vonKhoiDiem)}</strong></div>
              <div class="room-meta-item"><span>Thời gian</span><strong>${p.thoiGianTranPhut} phút</strong></div>
            </div>
            <div class="room-avatars-row">
              <div class="room-seats">${seatsHtml}</div>
              <button type="button" class="ctp-btn ${dangCho ? 'ctp-btn-blue' : 'ctp-btn-gold'} ctp-btn-sm"
                data-tham-gia="${p.maCode}" data-co-mk="${p.coMatKhau}" data-trang-thai="${p.trangThai}">
                ${dangCho ? 'THAM GIA' : 'THEO DÕI'}
              </button>
            </div>
          </div>
        `;
      }).join('');

      gridEl.querySelectorAll('[data-tham-gia]').forEach(btn => {
        btn.addEventListener('click', () => {
          const code = btn.getAttribute('data-tham-gia');
          const coMk = btn.getAttribute('data-co-mk') === 'true';
          const trangThai = btn.getAttribute('data-trang-thai');
          if (trangThai !== 'CHO') {
            window.location.href = `ban_co.html?phong=${encodeURIComponent(code)}`;
            return;
          }
          xuLyThamGiaPhong(code, coMk);
        });
      });
    } catch (err) {
      hienThongBao('⚠️ LỖI TẢI PHÒNG', err.message, 'error');
    }
  }

  async function xuLyThamGiaPhong(maCode, yeuCauMatKhau = false) {
    const tk = layTaiKhoanHienTai();
    let matKhauPhong = '';
    if (yeuCauMatKhau) {
      matKhauPhong = window.prompt(`Nhập mật khẩu của phòng #${maCode}:`, '') || '';
    }
    try {
      await goiApi(`/api/phong/${encodeURIComponent(maCode)}/tham-gia`, {
        method: 'POST',
        body: {
          maTaiKhoan: tk ? tk.maTaiKhoan : null,
          tenHienThi: tk ? tk.hoTen : 'Du Khách Di Sản',
          nhanVat: tk ? tk.nhanVatMacDinh : 0,
          matKhauPhong
        }
      });
      window.location.href = `phong_cho.html?phong=${encodeURIComponent(maCode)}`;
    } catch (err) {
      hienThongBao('⚠️ KHÔNG THỂ VÀO PHÒNG', err.message, 'error');
    }
  }

  if (btnRefresh) btnRefresh.addEventListener('click', taiDanhSachPhong);

  if (formMaCode) {
    formMaCode.addEventListener('submit', async (e) => {
      e.preventDefault();
      const code = document.getElementById('inp-ma-code').value.trim().toUpperCase();
      if (!code) return;
      try {
        const p = await goiApi(`/api/phong/${encodeURIComponent(code)}`);
        await xuLyThamGiaPhong(p.maCode, p.coMatKhau);
      } catch (err) {
        hienThongBao('⚠️ KHÔNG TÌM THẤY PHÒNG', err.message, 'error');
      }
    });
  }

  taiDanhSachPhong();
  setInterval(taiDanhSachPhong, 6000);
});
