// =====================================================================
// TỶ PHÚ ĐẤT VIỆT 3D - phong_cho.js (Phòng Chờ Thời Gian Thực qua WebSocket)
// =====================================================================

document.addEventListener('DOMContentLoaded', async () => {
  const {
    NHAN_VAT,
    layTaiKhoanHienTai,
    dungThanhDieuHuong,
    goiApi,
    dinhDangXu,
    dinhDangTienBanCo,
    hienThongBao,
    ketNoiPhongWebSocket
  } = window.KetNoiMayChu;

  dungThanhDieuHuong('danh_sach_phong');

  const params = new URLSearchParams(window.location.search);
  const maCode = (params.get('phong') || '').trim().toUpperCase();
  if (!maCode) {
    window.location.href = 'danh_sach_phong.html';
    return;
  }

  const tk = layTaiKhoanHienTai();
  let phongHienTai = null;
  let wsClient = null;

  const elTenPhong = document.getElementById('wait-ten-phong');
  const elMaCode = document.getElementById('wait-ma-code');
  const elThongSo = document.getElementById('wait-thong-so');
  const elSeatsGrid = document.getElementById('wait-seats-grid');
  const btnThemBot = document.getElementById('btn-them-bot');
  const btnXoaBot = document.getElementById('btn-xoa-bot');
  const btnBatDau = document.getElementById('btn-bat-dau-van');
  const btnRoiPhong = document.getElementById('btn-roi-phong');
  const chatList = document.getElementById('wait-chat-list');
  const chatForm = document.getElementById('wait-chat-form');
  const chatInput = document.getElementById('wait-chat-input');

  function renderPhong(phong) {
    if (!phong) return;
    phongHienTai = phong;

    if (phong.trangThai === 'DANG_CHOI') {
      window.location.href = `ban_co.html?phong=${encodeURIComponent(phong.maCode)}`;
      return;
    }

    if (elTenPhong) elTenPhong.textContent = phong.tenPhong;
    if (elMaCode) elMaCode.textContent = `#${phong.maCode}`;
    if (elThongSo) {
      elThongSo.textContent = `Cược: ${dinhDangXu(phong.mucCuocXu)} • Vốn đầu: ${dinhDangTienBanCo(phong.vonKhoiDiem)} • Thời gian: ${phong.thoiGianTranPhut} phút`;
    }

    const ds = phong.danhSachNguoiChoi || [];
    if (elSeatsGrid) {
      const slots = [0, 1, 2, 3].slice(0, phong.soNguoiToiDa);
      elSeatsGrid.innerHTML = slots.map(ghe => {
        const nc = ds.find(x => x.viTriGhe === ghe);
        if (!nc) {
          return `
            <div class="seat-slot-card empty">
              <div style="font-size:32px;opacity:0.45">🪑</div>
              <strong style="color:#6e5f50">Ghế số ${ghe + 1} trống</strong>
              <span style="font-size:12px;color:#8c7b6b">Đang chờ người vào hoặc thêm Máy</span>
            </div>
          `;
        }
        const nv = NHAN_VAT[nc.nhanVat] || NHAN_VAT[0];
        const laToi = tk && !nc.laBot && nc.maTaiKhoan === tk.maTaiKhoan;
        const laChu = phong.maChuPhong && nc.maTaiKhoan === phong.maChuPhong && !nc.laBot;

        return `
          <div class="seat-slot-card occupied" style="--slot-color:${nv.mau}">
            <div class="seat-ava-wrap" style="--slot-color:${nv.mau}">
              <img src="${nv.anh}" alt="${nv.ten}">
            </div>
            <div class="seat-player-name">${nc.tenHienThi} ${laToi ? '(Bạn)' : ''}</div>
            <span class="seat-role-badge ${nc.laBot ? 'bot' : ''}">
              ${nc.laBot ? '🤖 Máy AI Tự Động' : (laChu ? '👑 Chủ phòng' : '✅ Đã sẵn sàng')}
            </span>
            ${laToi ? `
              <div class="char-switch-mini" title="Đổi linh vật đại diện">
                ${NHAN_VAT.map((item, idx) => `
                  <button type="button" class="char-dot-btn ${idx === nc.nhanVat ? 'active' : ''}"
                    data-doi-ghe="${nc.viTriGhe}" data-doi-nv="${idx}">${item.bieuTuong}</button>
                `).join('')}
              </div>
            ` : `<span style="font-size:12px;font-weight:700;color:#6e5f50">${nv.bieuTuong} ${nv.ten}</span>`}
          </div>
        `;
      }).join('');

      elSeatsGrid.querySelectorAll('[data-doi-nv]').forEach(btn => {
        btn.addEventListener('click', async () => {
          const viTriGhe = parseInt(btn.getAttribute('data-doi-ghe'), 10);
          const nhanVat = parseInt(btn.getAttribute('data-doi-nv'), 10);
          try {
            const pMoi = await goiApi(`/api/phong/${encodeURIComponent(maCode)}/cap-nhat`, {
              method: 'POST',
              body: { viTriGhe, nhanVat }
            });
            renderPhong(pMoi);
          } catch (err) {
            hienThongBao('⚠️ LỖI', err.message, 'error');
          }
        });
      });
    }
  }

  function themTinNhanChat(nguoiGui, noiDung, thoiGian = '') {
    if (!chatList) return;
    const div = document.createElement('div');
    div.className = 'chat-msg-item';
    div.innerHTML = `<strong>${nguoiGui}:</strong> <span>${noiDung}</span> <span class="chat-msg-time">${thoiGian}</span>`;
    chatList.appendChild(div);
    chatList.scrollTop = chatList.scrollHeight;
  }

  // Đảm bảo người dùng hiện tại đã được ghi danh vào phòng
  try {
    const joined = await goiApi(`/api/phong/${encodeURIComponent(maCode)}/tham-gia`, {
      method: 'POST',
      body: {
        maTaiKhoan: tk ? tk.maTaiKhoan : null,
        tenHienThi: tk ? tk.hoTen : 'Tỷ Phú Khách',
        nhanVat: tk ? tk.nhanVatMacDinh : 0
      }
    });
    renderPhong(joined);
  } catch (_) {
    try {
      const info = await goiApi(`/api/phong/${encodeURIComponent(maCode)}`);
      renderPhong(info);
    } catch (err) {
      hienThongBao('⚠️ LỖI PHÒNG CHỜ', err.message, 'error');
    }
  }

  // Mở kết nối WebSocket phòng chờ
  wsClient = ketNoiPhongWebSocket(maCode, {
    khiKetNoi: () => {
      themTinNhanChat('Hệ thống', `Đã kết nối trực tuyến phòng #${maCode}. Mở thêm tab trình duyệt khác và nhập mã ${maCode} để test nhiều người chơi!`);
    },
    khiNhanThongDiep: (msg) => {
      if (msg.loai === 'CAP_NHAT_PHONG' && msg.phong) {
        renderPhong(msg.phong);
      } else if (msg.loai === 'CHAT_PHONG') {
        themTinNhanChat(msg.nguoiGui, msg.noiDung, msg.thoiGian);
      } else if (msg.loai === 'BAT_DAU_VAN') {
        hienThongBao('🎲 BẮT ĐẦU TRẬN ĐẤU', 'Đang tiến vào bàn cờ Tỷ Phú Đất Việt 3D!', 'success');
        setTimeout(() => {
          window.location.href = `ban_co.html?phong=${encodeURIComponent(maCode)}`;
        }, 300);
      }
    }
  });

  if (elMaCode) {
    elMaCode.addEventListener('click', () => {
      navigator.clipboard?.writeText(maCode);
      hienThongBao('📋 ĐÃ SAO CHÉP MÃ PHÒNG', `Mã phòng: ${maCode}`, 'success');
    });
  }

  if (btnThemBot) {
    btnThemBot.addEventListener('click', async () => {
      try {
        const capNhat = await goiApi(`/api/phong/${encodeURIComponent(maCode)}/them-bot`, { method: 'POST' });
        renderPhong(capNhat);
      } catch (err) {
        hienThongBao('⚠️ KHÔNG THỂ THÊM MÁY', err.message, 'error');
      }
    });
  }

  if (btnXoaBot) {
    btnXoaBot.addEventListener('click', async () => {
      try {
        const capNhat = await goiApi(`/api/phong/${encodeURIComponent(maCode)}/xoa-bot`, { method: 'POST' });
        renderPhong(capNhat);
      } catch (err) {
        hienThongBao('⚠️ LỖI', err.message, 'error');
      }
    });
  }

  if (btnBatDau) {
    btnBatDau.addEventListener('click', async () => {
      btnBatDau.disabled = true;
      try {
        const canAutoBot = !phongHienTai || phongHienTai.soNguoiHienTai < 2;
        await goiApi('/api/van-choi/bat-dau', {
          method: 'POST',
          body: { maCode, tuDongThemBot: canAutoBot }
        });
        window.location.href = `ban_co.html?phong=${encodeURIComponent(maCode)}`;
      } catch (err) {
        btnBatDau.disabled = false;
        hienThongBao('⚠️ CHƯA THỂ BẮT ĐẦU', err.message, 'error');
      }
    });
  }

  if (btnRoiPhong) {
    btnRoiPhong.addEventListener('click', async () => {
      try {
        await goiApi(`/api/phong/${encodeURIComponent(maCode)}/roi-phong`, {
          method: 'POST',
          body: { maTaiKhoan: tk ? tk.maTaiKhoan : null }
        });
      } catch (_) {}
      if (wsClient) wsClient.dong();
      window.location.href = 'danh_sach_phong.html';
    });
  }

  if (chatForm) {
    chatForm.addEventListener('submit', (e) => {
      e.preventDefault();
      const text = chatInput.value.trim();
      if (!text || !wsClient) return;
      wsClient.gui({
        loai: 'CHAT_PHONG',
        nguoiGui: tk ? tk.hoTen : 'Khách',
        nhanVat: tk ? tk.nhanVatMacDinh : 0,
        noiDung: text
      });
      chatInput.value = '';
    });
  }
});
