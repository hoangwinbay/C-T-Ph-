// =====================================================================
// TỶ PHÚ ĐẤT VIỆT 3D - dang_nhap.js (Xử lý cả dang_nhap.html & dang_ky.html)
// =====================================================================

document.addEventListener('DOMContentLoaded', () => {
  const { NHAN_VAT, goiApi, luuTaiKhoanHienTai, hienThongBao } = window.KetNoiMayChu;

  // Khởi tạo bộ chọn nhân vật trên trang Đăng Ký (nếu có)
  let nhanVatChon = 0;
  const charGrid = document.getElementById('char-picker-grid');
  if (charGrid) {
    charGrid.innerHTML = NHAN_VAT.map((nv, idx) => `
      <div class="char-pick-item ${idx === 0 ? 'selected' : ''}" data-nv="${idx}">
        <img src="${nv.anh}" alt="${nv.ten}">
        <span>${nv.ten}</span>
      </div>
    `).join('');

    charGrid.querySelectorAll('.char-pick-item').forEach(el => {
      el.addEventListener('click', () => {
        nhanVatChon = parseInt(el.getAttribute('data-nv'), 10) || 0;
        charGrid.querySelectorAll('.char-pick-item').forEach(x => x.classList.remove('selected'));
        el.classList.add('selected');
      });
    });
  }

  // Nút đăng nhập nhanh tài khoản mẫu để test nhiều tab
  document.querySelectorAll('[data-demo-user]').forEach(btn => {
    btn.addEventListener('click', async () => {
      const u = btn.getAttribute('data-demo-user');
      const inpUser = document.getElementById('ten-dang-nhap');
      const inpPass = document.getElementById('mat-khau');
      if (inpUser) inpUser.value = u;
      if (inpPass) inpPass.value = '123456';
      await thucHienDangNhap(u, '123456');
    });
  });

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
          body: { tenDangNhap, matKhau, hoTen, email, nhanVat: nhanVatChon }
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
