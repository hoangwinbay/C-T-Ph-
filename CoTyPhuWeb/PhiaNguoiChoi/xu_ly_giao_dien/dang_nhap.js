// =====================================================================
// TỶ PHÚ ĐẤT VIỆT 3D - dang_nhap.js (Xử lý cả dang_nhap.html & dang_ky.html)
// =====================================================================

document.addEventListener('DOMContentLoaded', () => {
  const { goiApi, luuTaiKhoanHienTai, hienThongBao } = window.KetNoiMayChu;

  function layDichSauDangNhap() {
    const next = new URLSearchParams(window.location.search).get('next') || '';
    if (/^[a-z0-9_]+\.html(\?[^#]*)?$/i.test(next)
        && !next.startsWith('dang_nhap.html')
        && !next.startsWith('dang_ky.html')) {
      return next;
    }
    return 'trang_chu.html';
  }

  async function thucHienDangNhap(tenDangNhap, matKhau) {
    try {
      const tk = await goiApi('/api/tai-khoan/dang-nhap', {
        method: 'POST',
        body: { tenDangNhap, matKhau }
      });
      luuTaiKhoanHienTai(tk);
      hienThongBao('🎉 ĐĂNG NHẬP THÀNH CÔNG', `Chào mừng ${tk.hoTen}!`, 'success');
      setTimeout(() => {
        window.location.href = layDichSauDangNhap();
      }, 450);
    } catch (err) {
      hienThongBao('⚠️ ĐĂNG NHẬP THẤT BẠI', err.message, 'error');
    }
  }

  // Form Đăng Nhập
  const formLogin = document.getElementById('form-dang-nhap');
  if (formLogin) {
    formLogin.addEventListener('submit', async (e) => {
      e.preventDefault();
      const tenDangNhap = document.getElementById('ten-dang-nhap').value.trim();
      const matKhau = document.getElementById('mat-khau').value;
      await thucHienDangNhap(tenDangNhap, matKhau);
    });
  }

  // Form Đăng Ký
  const formReg = document.getElementById('form-dang-ky');
  if (formReg) {
    formReg.addEventListener('submit', async (e) => {
      e.preventDefault();
      const hoTen = document.getElementById('ho-ten').value.trim();
      const tenDangNhap = document.getElementById('ten-dang-nhap').value.trim();
      const email = document.getElementById('email').value.trim();
      const matKhau = document.getElementById('mat-khau').value;
      const nhapLai = document.getElementById('nhap-lai-mat-khau').value;

      if (matKhau !== nhapLai) {
        hienThongBao('⚠️ MẬT KHẨU KHÔNG KHỚP', 'Vui lòng kiểm tra lại mật khẩu xác nhận.', 'error');
        return;
      }

      try {
        const tk = await goiApi('/api/tai-khoan/dang-ky', {
          method: 'POST',
          body: { tenDangNhap, matKhau, hoTen, email, nhanVat: 0 }
        });
        luuTaiKhoanHienTai(tk);
        hienThongBao('🎁 ĐĂNG KÝ THÀNH CÔNG', 'Bạn nhận được +25,000 Xu quà tân thủ!', 'success');
        setTimeout(() => {
          window.location.href = layDichSauDangNhap();
        }, 650);
      } catch (err) {
        hienThongBao('⚠️ KHÔNG THỂ ĐĂNG KÝ', err.message, 'error');
      }
    });
  }
});
