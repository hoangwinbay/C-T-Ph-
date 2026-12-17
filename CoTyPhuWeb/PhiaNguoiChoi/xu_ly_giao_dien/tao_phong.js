// =====================================================================
// TỶ PHÚ ĐẤT VIỆT 3D - tao_phong.js
// =====================================================================

document.addEventListener('DOMContentLoaded', () => {
  const { batBuocDangNhap, layTaiKhoanHienTai, layNhanVatDaChon, dungThanhDieuHuong, goiApi, hienThongBao } = window.KetNoiMayChu;

  if (!batBuocDangNhap()) return;

  dungThanhDieuHuong('tao_phong');
  const tk = layTaiKhoanHienTai();

  const inpTenPhong = document.getElementById('ten-phong');
  if (inpTenPhong && tk && !inpTenPhong.value) {
    inpTenPhong.value = `Phòng Đại Gia ${tk.hoTen}`;
  }

  function ganSuKienChonNhom(selector, onChange) {
    const items = document.querySelectorAll(selector);
    items.forEach(el => {
      el.addEventListener('click', () => {
        items.forEach(x => x.classList.remove('active'));
        el.classList.add('active');
        onChange(el.getAttribute('data-val'));
      });
    });
  }

  let soNguoiToiDa = 4;
  let mucCuocXu = 1000;
  let vonKhoiDiem = 15000;
  let thoiGianTranPhut = 20;

  ganSuKienChonNhom('[data-group="soNguoi"]', v => { soNguoiToiDa = parseInt(v, 10); });
  ganSuKienChonNhom('[data-group="mucCuoc"]', v => { mucCuocXu = parseInt(v, 10); });
  ganSuKienChonNhom('[data-group="vonDau"]', v => { vonKhoiDiem = parseInt(v, 10); });
  ganSuKienChonNhom('[data-group="thoiGian"]', v => { thoiGianTranPhut = parseInt(v, 10); });

  const form = document.getElementById('form-tao-phong');
  if (form) {
    form.addEventListener('submit', async (e) => {
      e.preventDefault();
      const tenPhong = document.getElementById('ten-phong').value.trim();
      const matKhauPhong = document.getElementById('mat-khau-phong').value.trim();
      const choPhepBot = document.getElementById('cho-phep-bot').checked;

      try {
        const phong = await goiApi('/api/phong/tao', {
          method: 'POST',
          body: {
            maTaiKhoan: tk ? tk.maTaiKhoan : null,
            tenHienThi: tk ? tk.hoTen : 'Chủ Phòng Khách',
            tenPhong,
            matKhauPhong: matKhauPhong || null,
            soNguoiToiDa,
            mucCuocXu,
            vonKhoiDiem,
            thoiGianTranPhut,
            choPhepBot,
            nhanVat: layNhanVatDaChon()
          }
        });
        hienThongBao('🎉 ĐÃ TẠO PHÒNG', `Mã phòng của bạn: #${phong.maCode}`, 'success');
        setTimeout(() => {
          window.location.href = `phong_cho.html?phong=${encodeURIComponent(phong.maCode)}`;
        }, 350);
      } catch (err) {
        hienThongBao('⚠️ KHÔNG THỂ TẠO PHÒNG', err.message, 'error');
      }
    });
  }
});
