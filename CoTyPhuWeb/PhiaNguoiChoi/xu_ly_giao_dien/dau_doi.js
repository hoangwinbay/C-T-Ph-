// =====================================================================
// TỶ PHÚ ĐẤT VIỆT 3D - dau_doi.js (Phòng Đấu Đội 2v2: 1&3 vs 2&4)
// =====================================================================

document.addEventListener('DOMContentLoaded', async () => {
  const {
    API_GOC,
    NHAN_VAT,
    batBuocDangNhap,
    layTaiKhoanHienTai,
    luuTaiKhoanHienTai,
    dungThanhDieuHuong,
    goiApi,
    hienThongBao,
    ketNoiPhongWebSocket
  } = window.KetNoiMayChu;

  if (!batBuocDangNhap()) return;
  dungThanhDieuHuong('dau_doi');

  const MAX_PLAYERS = 4;
  const roomCodeText = document.getElementById('room-code-text');
  const roomLinkInput = document.getElementById('room-link-input');
  const joinCodeInput = document.getElementById('join-code-input');
  const roomStatusNote = document.getElementById('room-status-note');

  const btnNewCode = document.getElementById('btn-new-code');
  const btnCopyLink = document.getElementById('btn-copy-link');
  const btnJoinRoom = document.getElementById('btn-join-room');
  const btnAddBot = document.getElementById('btn-add-bot');
  const btnToggleAi = document.getElementById('btn-toggle-ai');
  const btnGetStart = document.getElementById('btn-get-start');
  const btnExit = document.getElementById('btn-exit');

  const tk = layTaiKhoanHienTai();
  const savedChar = localStorage.getItem('selectedCharacterIndex');
  const initialRaw = (tk && typeof tk.nhanVatMacDinh === 'number')
    ? tk.nhanVatMacDinh
    : (savedChar !== null ? parseInt(savedChar, 10) : 0);

  let hostCharIndex = Number.isNaN(initialRaw)
    ? 0
    : ((initialRaw % NHAN_VAT.length) + NHAN_VAT.length) % NHAN_VAT.length;

  let aiEnabled = true;
  let maCodeHienTai = '';
  let phongHienTai = null;
  let wsClient = null;
  let daChuyenBanCo = false;

  function chuyenSangBanCo(code) {
    if (daChuyenBanCo || !code) return;
    daChuyenBanCo = true;
    if (wsClient) wsClient.dong();
    window.location.href = `ban_co.html?phong=${encodeURIComponent(code)}&cheDo=dau_doi`;
  }

  function capNhatLinkMoi(code) {
    maCodeHienTai = code;
    if (roomCodeText) roomCodeText.textContent = code;
    if (roomLinkInput) {
      roomLinkInput.value = `${API_GOC}/giao_dien/dau_doi.html?phong=${encodeURIComponent(code)}`;
    }
    const url = new URL(window.location.href);
    url.searchParams.set('phong', code);
    url.searchParams.delete('room');
    window.history.replaceState({}, '', url.toString());
  }

  function moWebSocket(code) {
    if (wsClient) {
      wsClient.dong();
      wsClient = null;
    }
    if (!code) return;
    wsClient = ketNoiPhongWebSocket(code, {
      khiNhanThongDiep: (msg) => {
        if (msg.loai === 'CAP_NHAT_PHONG' && msg.phong) {
          renderPhong(msg.phong);
        } else if (msg.loai === 'BAT_DAU_VAN') {
          hienThongBao('⚔️ BẮT ĐẦU ĐẤU ĐỘI 2v2', 'Đang vào bàn cờ!', 'success');
          chuyenSangBanCo(msg.maCode || maCodeHienTai);
        }
      }
    });
  }

  function renderPhong(phong) {
    if (!phong) return;
    phongHienTai = phong;

    if (phong.trangThai === 'DANG_CHOI') {
      chuyenSangBanCo(phong.maCode);
      return;
    }

    if (phong.maCode) capNhatLinkMoi(phong.maCode);

    const ds = phong.danhSachNguoiChoi || [];
    for (let ghe = 0; ghe < MAX_PLAYERS; ghe++) {
      const slotNum = ghe + 1;
      const slotEl = document.querySelector(`.player-slot[data-player="${slotNum}"]`);
      const imgEl = document.getElementById(`avatar-${slotNum}`);
      const nameEl = document.getElementById(`char-name-${slotNum}`);
      const labelEl = slotEl?.querySelector('.slot-label');
      const nc = ds.find((x) => x.viTriGhe === ghe);

      if (!slotEl) continue;

      if (nc) {
        const nv = NHAN_VAT[nc.nhanVat] || NHAN_VAT[0];
        const laChu = !nc.laBot && ((phong.maChuPhong && nc.maTaiKhoan === phong.maChuPhong) || ghe === 0);
        const laToi = !nc.laBot && tk && nc.maTaiKhoan === tk.maTaiKhoan;

        slotEl.classList.remove('slot-empty');
        slotEl.classList.toggle('is-self', !!laToi);
        slotEl.title = laToi ? 'Bấm để đổi nhân vật của bạn' : nc.tenHienThi;
        slotEl.onclick = laToi ? () => doiNhanVatCuaToi(nc) : null;

        if (imgEl) {
          imgEl.src = nv.chanDung || nv.anh;
          imgEl.alt = nv.ten;
        }
        if (nameEl) nameEl.textContent = `${nc.tenHienThi} (${nv.ten})`;
        if (labelEl) labelEl.textContent = laChu ? 'HOST' : (nc.laBot ? 'AI' : 'Online');
      } else {
        const nvTrong = NHAN_VAT[ghe % NHAN_VAT.length];
        slotEl.classList.add('slot-empty');
        slotEl.classList.remove('is-self');
        slotEl.title = 'Ghế trống — gửi link mời bạn bè vào đội';
        slotEl.onclick = null;

        if (imgEl) {
          imgEl.src = nvTrong.chanDung || nvTrong.anh;
          imgEl.alt = 'Chờ tham gia';
        }
        if (nameEl) nameEl.textContent = 'Chờ tham gia';
        if (labelEl) labelEl.textContent = 'TRỐNG';
      }
    }

    if (roomStatusNote) {
      roomStatusNote.textContent =
        `Mã phòng: ${maCodeHienTai} • Đang có ${ds.length}/${MAX_PLAYERS} người chơi • Đội Đỏ (1&3) vs Đội Xanh (2&4)`;
    }
  }

  async function taoPhong2v2Moi() {
    try {
      const phong = await goiApi('/api/phong/tao', {
        method: 'POST',
        body: {
          maTaiKhoan: tk ? tk.maTaiKhoan : null,
          tenHienThi: tk ? tk.hoTen : 'Chủ Phòng',
          tenPhong: tk ? `Đấu Đội 2v2 • ${tk.hoTen}` : 'Đấu Đội 2v2',
          soNguoiToiDa: MAX_PLAYERS,
          mucCuocXu: 0,
          vonKhoiDiem: 15000,
          thoiGianTranPhut: 20,
          choPhepBot: true,
          nhanVat: hostCharIndex
        }
      });
      renderPhong(phong);
      moWebSocket(phong.maCode);
    } catch (err) {
      hienThongBao('⚠️ KHÔNG THỂ TẠO PHÒNG 2v2', err.message, 'error');
    }
  }

  async function thamGiaBangMa(code) {
    try {
      const joined = await goiApi(`/api/phong/${encodeURIComponent(code)}/tham-gia`, {
        method: 'POST',
        body: {
          maTaiKhoan: tk ? tk.maTaiKhoan : null,
          tenHienThi: tk ? tk.hoTen : 'Người chơi',
          nhanVat: hostCharIndex
        }
      });
      renderPhong(joined);
      moWebSocket(joined.maCode);
      return true;
    } catch (err) {
      try {
        const info = await goiApi(`/api/phong/${encodeURIComponent(code)}`);
        renderPhong(info);
        moWebSocket(info.maCode);
        return true;
      } catch (err2) {
        hienThongBao('⚠️ KHÔNG THỂ VÀO PHÒNG 2v2', err2.message || err.message, 'error');
        return false;
      }
    }
  }

  async function doiNhanVatCuaToi(nc) {
    const nextNv = ((nc.nhanVat || 0) + 1) % NHAN_VAT.length;
    hostCharIndex = nextNv;
    localStorage.setItem('selectedCharacterIndex', String(nextNv));
    try {
      const pMoi = await goiApi(`/api/phong/${encodeURIComponent(maCodeHienTai)}/cap-nhat`, {
        method: 'POST',
        body: { viTriGhe: nc.viTriGhe, nhanVat: nextNv }
      });
      renderPhong(pMoi);
      if (tk && tk.maTaiKhoan) {
        const capNhat = await goiApi(`/api/tai-khoan/${tk.maTaiKhoan}/nhan-vat`, {
          method: 'PUT',
          body: { nhanVat: nextNv }
        });
        luuTaiKhoanHienTai(capNhat);
      }
    } catch (err) {
      hienThongBao('⚠️ LỖI ĐỔI NHÂN VẬT', err.message, 'error');
    }
  }

  const params = new URLSearchParams(window.location.search);
  const maTuUrl = (params.get('phong') || params.get('room') || '').trim().toUpperCase();
  if (maTuUrl) {
    const ok = await thamGiaBangMa(maTuUrl);
    if (!ok) await taoPhong2v2Moi();
  } else {
    await taoPhong2v2Moi();
  }

  btnNewCode?.addEventListener('click', async () => {
    if (maCodeHienTai) {
      try {
        await goiApi(`/api/phong/${encodeURIComponent(maCodeHienTai)}/roi-phong`, {
          method: 'POST',
          body: { maTaiKhoan: tk ? tk.maTaiKhoan : null }
        });
      } catch (_) {}
    }
    await taoPhong2v2Moi();
  });

  btnCopyLink?.addEventListener('click', async () => {
    if (!roomLinkInput) return;
    roomLinkInput.select();
    try {
      await navigator.clipboard.writeText(roomLinkInput.value);
    } catch {
      document.execCommand('copy');
    }
    hienThongBao('📋 ĐÃ SAO CHÉP LINK 2v2', roomLinkInput.value, 'success');
  });

  btnJoinRoom?.addEventListener('click', async () => {
    const code = (joinCodeInput?.value || '').trim().toUpperCase();
    if (!code) {
      hienThongBao('⚠️ THIẾU MÃ PHÒNG', 'Vui lòng nhập mã phòng trước khi tham gia!', 'error');
      return;
    }
    await thamGiaBangMa(code);
  });

  btnAddBot?.addEventListener('click', async () => {
    if (!maCodeHienTai) return;
    try {
      const capNhat = await goiApi(`/api/phong/${encodeURIComponent(maCodeHienTai)}/them-bot`, {
        method: 'POST'
      });
      renderPhong(capNhat);
    } catch (err) {
      hienThongBao('⚠️ KHÔNG THỂ THÊM BOT', err.message, 'error');
    }
  });

  btnToggleAi?.addEventListener('click', () => {
    aiEnabled = !aiEnabled;
    btnToggleAi.classList.toggle('active', aiEnabled);
    hienThongBao(
      aiEnabled ? '🤖 TỰ ĐỘNG BÙ BOT: BẬT' : '🤖 TỰ ĐỘNG BÙ BOT: TẮT',
      aiEnabled ? 'Ghế trống sẽ được bù Bot khi bắt đầu.' : 'Chỉ đấu với người chơi/Bot đã có trong phòng.',
      'info'
    );
  });

  btnGetStart?.addEventListener('click', async () => {
    if (!maCodeHienTai) return;
    btnGetStart.disabled = true;
    try {
      if (aiEnabled) {
        let count = phongHienTai ? (phongHienTai.danhSachNguoiChoi || []).length : 1;
        while (count < MAX_PLAYERS) {
          const capNhat = await goiApi(`/api/phong/${encodeURIComponent(maCodeHienTai)}/them-bot`, {
            method: 'POST'
          });
          renderPhong(capNhat);
          count = (capNhat.danhSachNguoiChoi || []).length;
        }
      }
      await goiApi('/api/van-choi/bat-dau', {
        method: 'POST',
        body: { maCode: maCodeHienTai, tuDongThemBot: true }
      });
      chuyenSangBanCo(maCodeHienTai);
    } catch (err) {
      btnGetStart.disabled = false;
      hienThongBao('⚠️ CHƯA THỂ BẮT ĐẦU 2v2', err.message, 'error');
    }
  });

  btnExit?.addEventListener('click', async () => {
    if (maCodeHienTai) {
      try {
        await goiApi(`/api/phong/${encodeURIComponent(maCodeHienTai)}/roi-phong`, {
          method: 'POST',
          body: { maTaiKhoan: tk ? tk.maTaiKhoan : null }
        });
      } catch (_) {}
    }
    if (wsClient) wsClient.dong();
    window.location.href = 'trang_chu.html';
  });
});
