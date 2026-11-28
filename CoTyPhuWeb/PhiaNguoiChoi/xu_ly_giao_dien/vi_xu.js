// =====================================================================
// TỶ PHÚ ĐẤT VIỆT 3D - vi_xu.js (Quản lý Ví Xu, Điểm Danh & Nạp Gói)
// =====================================================================

document.addEventListener('DOMContentLoaded', async () => {
  const {
    batBuocDangNhap,
    luuTaiKhoanHienTai,
    layTaiKhoanHienTai,
    dungThanhDieuHuong,
    goiApi,
    hienThongBao
  } = window.KetNoiMayChu;

  dungThanhDieuHuong('vi_xu');
  const tk = batBuocDangNhap();
  if (!tk) return;

  const elSoDu = document.getElementById('wallet-so-du');
  const btnDiemDanh = document.getElementById('btn-diem-danh');
  const tbodyGd = document.getElementById('wallet-tx-body');

  const NHAN_LOAI = {
    TANG_TAN_THU: '🎁 Quà tân thủ',
    DIEM_DANH: '📅 Điểm danh ngày',
    NAP_XU: '💎 Nạp gói Xu',
    CUOC_PHONG: '🎲 Đặt cược phòng',
    THUONG_THANG: '🏆 Thưởng chiến thắng'
  };

  async function taiViXu() {
    try {
      const data = await goiApi(`/api/xu/${tk.maTaiKhoan}`);
      if (elSoDu) elSoDu.textContent = Number(data.soDuXu || 0).toLocaleString('vi-VN') + ' Xu';

      const hienTai = layTaiKhoanHienTai();
      if (hienTai) {
        hienTai.soDuXu = data.soDuXu;
        luuTaiKhoanHienTai(hienTai);
      }

      if (btnDiemDanh) {
        btnDiemDanh.disabled = !!data.daDiemDanhHomNay;
        btnDiemDanh.textContent = data.daDiemDanhHomNay
          ? '✅ HÔM NAY ĐÃ NHẬN +5,000 XU'
          : '🎁 ĐIỂM DANH NHẬN +5,000 XU';
      }

      if (tbodyGd) {
        const list = data.giaoDich || [];
        if (!list.length) {
          tbodyGd.innerHTML = `<tr><td colspan="4" style="text-align:center;padding:20px">Chưa có giao dịch nào.</td></tr>`;
        } else {
          tbodyGd.innerHTML = list.map(gd => {
            const duong = gd.soXu >= 0;
            const tg = gd.thoiGian ? new Date(gd.thoiGian).toLocaleString('vi-VN') : '';
            return `
              <tr>
                <td>${NHAN_LOAI[gd.loaiGiaoDich] || gd.loaiGiaoDich}</td>
                <td class="${duong ? 'xu-pos' : 'xu-neg'}">${duong ? '+' : ''}${Number(gd.soXu).toLocaleString('vi-VN')} Xu</td>
                <td><strong>${Number(gd.soDuSau).toLocaleString('vi-VN')} Xu</strong></td>
                <td>${gd.ghiChu || ''} <small style="color:#6e5f50">(${tg})</small></td>
              </tr>
            `;
          }).join('');
        }
      }
    } catch (err) {
      hienThongBao('⚠️ LỖI TẢI VÍ XU', err.message, 'error');
    }
  }

  if (btnDiemDanh) {
    btnDiemDanh.addEventListener('click', async () => {
      try {
        const kq = await goiApi('/api/xu/diem-danh', {
          method: 'POST',
          body: { maTaiKhoan: tk.maTaiKhoan }
        });
        hienThongBao('🎉 ĐIỂM DANH THÀNH CÔNG', kq.thongBao, 'success');
        await taiViXu();
      } catch (err) {
        hienThongBao('⚠️ THÔNG BÁO', err.message, 'error');
      }
    });
  }

  document.querySelectorAll('[data-nap-goi]').forEach(btn => {
    btn.addEventListener('click', async () => {
      const maGoi = btn.getAttribute('data-nap-goi');
      try {
        const kq = await goiApi('/api/xu/nap-goi', {
          method: 'POST',
          body: { maTaiKhoan: tk.maTaiKhoan, maGoi }
        });
        hienThongBao('💎 NẠP XU THÀNH CÔNG', kq.thongBao, 'success');
        await taiViXu();
      } catch (err) {
        hienThongBao('⚠️ LỖI NẠP XU', err.message, 'error');
      }
    });
  });

  await taiViXu();
});
