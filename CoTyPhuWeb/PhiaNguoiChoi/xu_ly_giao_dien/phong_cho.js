// =====================================================================
// TỶ PHÚ ĐẤT VIỆT 3D - phong_cho.js (Phòng Đơn tối đa 4 người)
// =====================================================================

document.addEventListener('DOMContentLoaded', async () => {
  const {
    API_GOC,
    NHAN_VAT,
    batBuocDangNhap,
    layTaiKhoanHienTai,
    dungThanhDieuHuong,
    goiApi,
    hienThongBao,
    ketNoiPhongWebSocket
  } = window.KetNoiMayChu;

  if (!batBuocDangNhap()) return;

  dungThanhDieuHuong('phong_cho');

  const MAX_PLAYERS = 4;
  const roomCodeText = document.getElementById('room-code-text');
  const roomLinkInput = document.getElementById('room-link-input');
  const joinCodeInput = document.getElementById('join-code-input');
  const playersGrid = document.getElementById('players-grid');
  const roomStatusNote = document.getElementById('room-status-note');

  const btnNewCode = document.getElementById('btn-new-code');
  const btnCopyLink = document.getElementById('btn-copy-link');
  const btnJoinRoom = document.getElementById('btn-join-room');
  const btnAddBot = document.getElementById('btn-add-bot');
  const btnStartMatch = document.getElementById('btn-start-match');
  const btnBackHome = document.getElementById('btn-back-home');

  const tk = layTaiKhoanHienTai();
  const savedChar = localStorage.getItem('selectedCharacterIndex');
  const parsedChar = (tk && typeof tk.nhanVatMacDinh === 'number')
    ? tk.nhanVatMacDinh
    : (savedChar !== null ? parseInt(savedChar, 10) : 0);

  let hostCharIndex = Number.isNaN(parsedChar)
    ? 0
    : ((parsedChar % NHAN_VAT.length) + NHAN_VAT.length) % NHAN_VAT.length;

  let maCodeHienTai = '';
  let phongHienTai = null;
  let wsClient = null;
  let cheDoOffline = false;
  let guestCounter = 2;

  function taoMaOffline() {
    return `MARBLE-${Math.floor(1000 + Math.random() * 9000)}`;
  }

  function taoPhongOffline(code) {
    return {
      maCode: code || taoMaOffline(),
      soNguoiToiDa: MAX_PLAYERS,
      trangThai: 'CHO',
      maChuPhong: tk ? tk.maTaiKhoan : null,
      danhSachNguoiChoi: [
        {
          viTriGhe: 0,
          maTaiKhoan: tk ? tk.maTaiKhoan : null,
          tenHienThi: tk ? tk.hoTen : 'Bạn (Chủ phòng)',
          laBot: false,
          nhanVat: hostCharIndex
        }
      ]
    };
  }

  function capNhatLinkMoi(code) {
    maCodeHienTai = code;
    if (roomCodeText) roomCodeText.textContent = code;
    if (roomLinkInput) {
      roomLinkInput.value = `${API_GOC}/giao_dien/phong_cho.html?phong=${encodeURIComponent(code)}`;
    }
    const url = new URL(window.location.href);
    url.searchParams.set('phong', code);
    url.searchParams.delete('room');
    window.history.replaceState({}, '', url.toString());
  }

  function chonNhanVatTrongOffline() {
    const daDung = new Set((phongHienTai?.danhSachNguoiChoi || []).map((x) => x.nhanVat));
    for (let i = 0; i < NHAN_VAT.length; i++) {
      if (!daDung.has(i)) return i;
    }
    return 0;
  }

  function moWebSocket(code) {
    if (wsClient) {
      wsClient.dong();
      wsClient = null;
    }
    if (cheDoOffline || !code) return;
    wsClient = ketNoiPhongWebSocket(code, {
      khiNhanThongDiep: (msg) => {
        if (msg.loai === 'CAP_NHAT_PHONG' && msg.phong) {
          renderPhong(msg.phong);
        } else if (msg.loai === 'BAT_DAU_VAN') {
          hienThongBao('🎲 BẮT ĐẦU TRẬN ĐẤU', 'Đang vào bàn cờ!', 'success');
          setTimeout(() => {
            window.location.href = `ban_co.html?phong=${encodeURIComponent(maCodeHienTai)}`;
          }, 250);
        }
      }
    });
  }

  function renderPhong(phong) {
    if (!phong) return;
    phongHienTai = phong;

    if (!cheDoOffline && phong.trangThai === 'DANG_CHOI') {
      window.location.href = `ban_co.html?phong=${encodeURIComponent(phong.maCode)}`;
      return;
    }

    if (phong.maCode) capNhatLinkMoi(phong.maCode);

    const ds = phong.danhSachNguoiChoi || [];
    const maxSeats = Math.min(MAX_PLAYERS, phong.soNguoiToiDa || MAX_PLAYERS);
    const activeCount = ds.length;

    if (playersGrid) {
      playersGrid.innerHTML = '';
      for (let ghe = 0; ghe < maxSeats; ghe++) {
        const nc = ds.find((x) => x.viTriGhe === ghe);
        const card = document.createElement('div');

        if (nc) {
          const nv = NHAN_VAT[nc.nhanVat] || NHAN_VAT[0];
          const laChu = !nc.laBot && (
            (phong.maChuPhong && nc.maTaiKhoan === phong.maChuPhong) || ghe === 0
          );
          const laToi = !nc.laBot && (
            (tk && nc.maTaiKhoan === tk.maTaiKhoan) || (!tk && ghe === 0)
          );

          card.className = `seat-card seat-filled${laToi ? ' is-self' : ''}`;
          if (laToi) card.title = 'Bấm để đổi nhân vật';

          const topBadge = document.createElement('span');
          topBadge.className = 'seat-top';
          topBadge.textContent = laChu
            ? `P${ghe + 1} • HOST`
            : `P${ghe + 1} • ${nc.laBot ? 'AI' : 'Online'}`;

          const frame = document.createElement('div');
          frame.className = 'avatar-frame';
          const img = document.createElement('img');
          img.src = nv.chanDung || nv.anh;
          img.alt = nv.ten;
          frame.appendChild(img);

          const nameLabel = document.createElement('span');
          nameLabel.className = 'seat-name';
          nameLabel.textContent = `${nc.tenHienThi} (${nv.ten})`;

          card.appendChild(topBadge);
          card.appendChild(frame);
          card.appendChild(nameLabel);

          if (laToi) {
            card.addEventListener('click', () => doiNhanVatCuaToi(nc));
          }

          if (!laChu) {
            const kickBtn = document.createElement('button');
            kickBtn.type = 'button';
            kickBtn.className = 'kick-btn';
            kickBtn.textContent = 'Rời ghế';
            kickBtn.addEventListener('click', (e) => {
              e.stopPropagation();
              xoaKhoiGhe(nc);
            });
            card.appendChild(kickBtn);
          }
        } else {
          card.className = 'seat-card seat-empty';

          const topBadge = document.createElement('span');
          topBadge.className = 'seat-top';
          topBadge.textContent = `P${ghe + 1} • TRỐNG`;

          const mark = document.createElement('div');
          mark.className = 'empty-slot-mark';
          mark.textContent = '+';

          const nameLabel = document.createElement('span');
          nameLabel.className = 'seat-name';
          nameLabel.textContent = 'Chờ tham gia';

          card.appendChild(topBadge);
          card.appendChild(mark);
          card.appendChild(nameLabel);
        }

        playersGrid.appendChild(card);
      }
    }

    if (roomStatusNote) {
      const cheDoText = cheDoOffline ? ' • Chế độ cục bộ' : '';
      roomStatusNote.textContent =
        `Mã phòng: ${maCodeHienTai} • Đang có ${activeCount}/${maxSeats} người chơi trong phòng${cheDoText}`;
    }
  }

  async function taoPhongMoi() {
    try {
      const phong = await goiApi('/api/phong/tao', {
        method: 'POST',
        body: {
          maTaiKhoan: tk ? tk.maTaiKhoan : null,
          tenHienThi: tk ? tk.hoTen : 'Bạn (Chủ phòng)',
          tenPhong: tk ? `Phòng của ${tk.hoTen}` : 'Phòng đơn',
          soNguoiToiDa: MAX_PLAYERS,
          mucCuocXu: 0,
          vonKhoiDiem: 15000,
          thoiGianTranPhut: 20,
          choPhepBot: true,
          nhanVat: hostCharIndex
        }
      });
      cheDoOffline = false;
      renderPhong(phong);
      moWebSocket(phong.maCode);
    } catch (_) {
      // shortcut: fallback cục bộ khi chưa bật máy chủ Java, giữ đầy đủ trải nghiệm giao diện
      cheDoOffline = true;
      const offline = taoPhongOffline();
      renderPhong(offline);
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
      cheDoOffline = false;
      renderPhong(joined);
      moWebSocket(joined.maCode);
      return true;
    } catch (err) {
      try {
        const info = await goiApi(`/api/phong/${encodeURIComponent(code)}`);
        cheDoOffline = false;
        renderPhong(info);
        moWebSocket(info.maCode);
        return true;
      } catch (err2) {
        if (cheDoOffline && phongHienTai) {
          const ds = phongHienTai.danhSachNguoiChoi;
          const gheTrong = [0, 1, 2, 3].find((g) => !ds.some((x) => x.viTriGhe === g));
          if (gheTrong === undefined) {
            hienThongBao('⚠️ PHÒNG ĐẦY', 'Phòng đã đủ tối đa 4 người chơi!', 'error');
            return false;
          }
          ds.push({
            viTriGhe: gheTrong,
            maTaiKhoan: null,
            tenHienThi: `Người chơi (${code})`,
            laBot: false,
            nhanVat: chonNhanVatTrongOffline()
          });
          renderPhong(phongHienTai);
          return true;
        }
        hienThongBao('⚠️ KHÔNG THỂ VÀO PHÒNG', err2.message || err.message, 'error');
        return false;
      }
    }
  }

  async function doiNhanVatCuaToi(nc) {
    const nextNv = ((nc.nhanVat || 0) + 1) % NHAN_VAT.length;
    hostCharIndex = nextNv;
    localStorage.setItem('selectedCharacterIndex', String(nextNv));

    if (cheDoOffline && phongHienTai) {
      nc.nhanVat = nextNv;
      renderPhong(phongHienTai);
      return;
    }
    try {
      const pMoi = await goiApi(`/api/phong/${encodeURIComponent(maCodeHienTai)}/cap-nhat`, {
        method: 'POST',
        body: { viTriGhe: nc.viTriGhe, nhanVat: nextNv }
      });
      renderPhong(pMoi);
    } catch (err) {
      hienThongBao('⚠️ LỖI', err.message, 'error');
    }
  }

  async function xoaKhoiGhe(nc) {
    if (cheDoOffline && phongHienTai) {
      phongHienTai.danhSachNguoiChoi = phongHienTai.danhSachNguoiChoi.filter(
        (x) => x.viTriGhe !== nc.viTriGhe
      );
      renderPhong(phongHienTai);
      return;
    }
    try {
      if (nc.laBot) {
        const capNhat = await goiApi(`/api/phong/${encodeURIComponent(maCodeHienTai)}/xoa-bot`, {
          method: 'POST'
        });
        renderPhong(capNhat);
      } else {
        await goiApi(`/api/phong/${encodeURIComponent(maCodeHienTai)}/roi-phong`, {
          method: 'POST',
          body: { viTriGhe: nc.viTriGhe, maTaiKhoan: nc.maTaiKhoan || null }
        });
        const pMoi = await goiApi(`/api/phong/${encodeURIComponent(maCodeHienTai)}`);
        renderPhong(pMoi);
      }
    } catch (err) {
      hienThongBao('⚠️ LỖI', err.message, 'error');
    }
  }

  const params = new URLSearchParams(window.location.search);
  const maTuUrl = (params.get('phong') || params.get('room') || '').trim().toUpperCase();

  if (maTuUrl) {
    const ok = await thamGiaBangMa(maTuUrl);
    if (!ok && !phongHienTai) {
      cheDoOffline = true;
      renderPhong(taoPhongOffline(maTuUrl));
    }
  } else {
    await taoPhongMoi();
  }

  btnNewCode?.addEventListener('click', async () => {
    if (!cheDoOffline && maCodeHienTai) {
      try {
        await goiApi(`/api/phong/${encodeURIComponent(maCodeHienTai)}/roi-phong`, {
          method: 'POST',
          body: { maTaiKhoan: tk ? tk.maTaiKhoan : null }
        });
      } catch (_) {}
    }
    if (cheDoOffline) {
      phongHienTai.maCode = taoMaOffline();
      renderPhong(phongHienTai);
      return;
    }
    await taoPhongMoi();
  });

  btnCopyLink?.addEventListener('click', async () => {
    if (!roomLinkInput) return;
    roomLinkInput.select();
    try {
      await navigator.clipboard.writeText(roomLinkInput.value);
    } catch {
      document.execCommand('copy');
    }
    hienThongBao('📋 ĐÃ SAO CHÉP LINK', roomLinkInput.value, 'success');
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
    if (cheDoOffline && phongHienTai) {
      const ds = phongHienTai.danhSachNguoiChoi;
      const gheTrong = [0, 1, 2, 3].find((g) => !ds.some((x) => x.viTriGhe === g));
      if (gheTrong === undefined) {
        hienThongBao('⚠️ PHÒNG ĐẦY', 'Phòng đã đủ tối đa 4 người chơi!', 'error');
        return;
      }
      ds.push({
        viTriGhe: gheTrong,
        maTaiKhoan: null,
        tenHienThi: `Bot AI ${guestCounter++}`,
        laBot: true,
        nhanVat: chonNhanVatTrongOffline()
      });
      renderPhong(phongHienTai);
      return;
    }
    try {
      const capNhat = await goiApi(`/api/phong/${encodeURIComponent(maCodeHienTai)}/them-bot`, {
        method: 'POST'
      });
      renderPhong(capNhat);
    } catch (err) {
      hienThongBao('⚠️ KHÔNG THỂ THÊM BOT', err.message, 'error');
    }
  });

  btnStartMatch?.addEventListener('click', async () => {
    if (cheDoOffline) {
      window.location.href = 'ban_co.html?cheDo=offline';
      return;
    }
    btnStartMatch.disabled = true;
    try {
      const soNguoi = phongHienTai ? (phongHienTai.danhSachNguoiChoi || []).length : 1;
      await goiApi('/api/van-choi/bat-dau', {
        method: 'POST',
        body: { maCode: maCodeHienTai, tuDongThemBot: soNguoi < 2 }
      });
      window.location.href = `ban_co.html?phong=${encodeURIComponent(maCodeHienTai)}`;
    } catch (err) {
      btnStartMatch.disabled = false;
      hienThongBao('⚠️ CHƯA THỂ BẮT ĐẦU', err.message, 'error');
    }
  });

  btnBackHome?.addEventListener('click', async () => {
    if (!cheDoOffline && maCodeHienTai) {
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
