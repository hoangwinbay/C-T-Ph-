// =====================================================================
// TỶ PHÚ ĐẤT VIỆT 3D - phong_cho.js (Phòng Đơn tối đa 4 người)
// =====================================================================

document.addEventListener('DOMContentLoaded', async () => {
  const {
    NHAN_VAT,
    batBuocDangNhap,
    layTaiKhoanHienTai,
    layDanhSachSoHuu,
    layNhanVatDaChon,
    dongBoTaiKhoanTuMayChu,
    goiApi,
    hienThongBao,
    ketNoiPhongWebSocket,
    khoiTaoChatSanh,
    khoiTaoMicPhong,
    khoiTaoLoaPhong
  } = window.KetNoiMayChu;

  if (!batBuocDangNhap()) return;

  const MAX_PLAYERS = 4;
  const roomCodeText = document.getElementById('room-code-text');
  const roomCodeBar = document.getElementById('room-code-bar');
  const matchmakingBar = document.getElementById('matchmaking-bar');
  const matchmakingText = document.getElementById('matchmaking-text');
  const lobbyTitleRibbon = document.getElementById('lobby-title-ribbon');
  const playersGrid = document.getElementById('players-grid');
  const roomStatusNote = document.getElementById('room-status-note');

  const navAvatarImg = document.getElementById('nav-avatar-img');
  const navHoTen = document.getElementById('nav-ho-ten');
  const navSoDuXu = document.getElementById('nav-so-du-xu');

  const btnToggleCode = document.getElementById('btn-toggle-code');
  const btnCopyCode = document.getElementById('btn-copy-code');
  const btnQuickSettings = document.getElementById('btn-quick-settings');
  const btnAddBot = document.getElementById('btn-add-bot');
  const btnReadyToggle = document.getElementById('btn-ready-toggle');
  const btnStartMatch = document.getElementById('btn-start-match');
  const btnBackHome = document.getElementById('btn-back-home');
  const btnLeaveRoom = document.getElementById('btn-leave-room');
  const btnInviteFriend = document.getElementById('btn-invite-friend');

  const qsModal = document.getElementById('quick-settings-modal');
  const btnQsClose = document.getElementById('btn-qs-close');
  const btnQsSave = document.getElementById('btn-qs-save');

  const tk = layTaiKhoanHienTai();
  let hostCharIndex = layNhanVatDaChon();

  let maCodeHienTai = '';
  let anMaPhong = false;
  let phongHienTai = null;
  let wsClient = null;
  let lastChatRoomCode = '';
  const chatSanh = khoiTaoChatSanh({
    layTenHienTai: () => (tk ? tk.hoTen : 'Người chơi'),
    guiTinNhan: (noiDung) => {
      if (!wsClient || cheDoOffline) return false;
      return wsClient.gui({
        loai: 'CHAT_PHONG',
        nguoiGui: tk ? tk.hoTen : 'Người chơi',
        nhanVat: hostCharIndex,
        noiDung
      });
    }
  });
  const micPhong = khoiTaoMicPhong({
    guiTinHieu: (payload) => (!wsClient || cheDoOffline ? false : wsClient.gui(payload))
  });
  khoiTaoLoaPhong({
    onThayDoi: (loaBat) => micPhong.datTatLoa(!loaBat)
  });
  let cheDoOffline = false;
  let guestCounter = 2;
  let maCodeDaDatChuaSanSang = '';
  let duDieuKienBatDau = false;
  let gheCuaToi = null;
  let cauHinhPhong = { vonKhoiDiem: 15000, mucCuocXu: 0, thoiGianTranPhut: 20, thoiGianLuotGiay: 15 };
  let qsDraft = { ...cauHinhPhong };

  function docCauHinhLocal(code) {
    if (!code) return null;
    try {
      const raw = localStorage.getItem(`cotyphu_cfg_${code}`);
      return raw ? JSON.parse(raw) : null;
    } catch (_) {
      return null;
    }
  }

  function luuCauHinhLocal(code, cfg) {
    if (!code || !cfg) return;
    try {
      localStorage.setItem(`cotyphu_cfg_${code}`, JSON.stringify(cfg));
    } catch (_) {}
  }

  function dongBoCauHinhTuPhong(phong) {
    const local = docCauHinhLocal(phong.maCode);
    cauHinhPhong = {
      vonKhoiDiem: (local && Number(local.vonKhoiDiem)) || phong.vonKhoiDiem || 15000,
      mucCuocXu: (local && typeof local.mucCuocXu === 'number') ? local.mucCuocXu : (phong.mucCuocXu || 0),
      thoiGianTranPhut: (local && Number(local.thoiGianTranPhut)) || phong.thoiGianTranPhut || 20,
      thoiGianLuotGiay: (local && Number(local.thoiGianLuotGiay)) || 15
    };
  }

  function dinhDangVonNgan(von) {
    return `${Math.round(Number(von || 15000) / 1000)} Tỷ`;
  }

  function timGheCuaToi(phong) {
    return (phong?.danhSachNguoiChoi || []).find((nc) => !nc.laBot && (
      (tk && nc.maTaiKhoan === tk.maTaiKhoan) || (!tk && nc.viTriGhe === 0)
    )) || null;
  }

  function layAvatarCaNhan(tkObj, nv) {
    if (tkObj && tkObj.anhDaiDien) return tkObj.anhDaiDien;
    try {
      const key = `cotyphu_avatar_${(tkObj && (tkObj.maTaiKhoan || tkObj.tenDangNhap)) || 'default'}`;
      const saved = tkObj ? localStorage.getItem(key) : null;
      if (saved) return saved;
    } catch (_) {}
    return nv.anh;
  }

  function capNhatHoSoTopBar() {
    if (!tk) return;
    const nv = NHAN_VAT[hostCharIndex] || NHAN_VAT[0];
    if (navHoTen) navHoTen.textContent = tk.hoTen || tk.tenDangNhap || 'Người chơi';
    if (navSoDuXu) navSoDuXu.textContent = Number(tk.soDuXu || 0).toLocaleString('vi-VN');
    if (navAvatarImg) navAvatarImg.src = layAvatarCaNhan(tk, nv);
  }

  capNhatHoSoTopBar();
  dongBoTaiKhoanTuMayChu();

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
          sanSang: false,
          nhanVat: hostCharIndex
        }
      ]
    };
  }

  function capNhatHienThiMaPhong() {
    if (!roomCodeText) return;
    if (!maCodeHienTai) {
      roomCodeText.textContent = '...';
      return;
    }
    roomCodeText.textContent = anMaPhong
      ? '•'.repeat(Math.max(6, maCodeHienTai.length))
      : maCodeHienTai;
  }

  const params = new URLSearchParams(window.location.search);
  const maTuUrl = (params.get('phong') || params.get('room') || '').trim().toUpperCase();
  const isQuickMatch = params.get('cheDo') === 'don' || !maTuUrl;
  const tuSanh = params.get('tu') === 'sanh';
  if (btnLeaveRoom && tuSanh) {
    btnLeaveRoom.textContent = '←';
    btnLeaveRoom.title = 'Quay lại sảnh phòng';
    btnLeaveRoom.setAttribute('aria-label', 'Quay lại sảnh phòng');
  }

  if (isQuickMatch) {
    if (lobbyTitleRibbon) lobbyTitleRibbon.textContent = 'CHƠI ĐƠN';
    document.title = 'Chơi Đơn - Cờ Tỷ Phú';
    if (matchmakingBar) matchmakingBar.hidden = false;
  }

  function capNhatLinkMoi(code) {
    maCodeHienTai = code;
    capNhatHienThiMaPhong();
    const url = new URL(window.location.href);
    if (isQuickMatch) url.searchParams.set('cheDo', 'don');
    url.searchParams.set('phong', code);
    url.searchParams.delete('room');
    window.history.replaceState({}, '', url.toString());
  }

  function chonNhanVatTrongOffline() {
    const daDung = new Set((phongHienTai?.danhSachNguoiChoi || []).map((x) => x.nhanVat));
    return [0, 1, 2, 3].find((id) => !daDung.has(id)) ?? 0;
  }

  function moWebSocket(code) {
    if (wsClient) {
      wsClient.dong();
      wsClient = null;
    }
    if (cheDoOffline || !code) return;
    if (lastChatRoomCode !== code) {
      lastChatRoomCode = code;
      chatSanh.xoaLichSu();
      micPhong.dong();
    }
    wsClient = ketNoiPhongWebSocket(code, {
      khiKetNoi: (code) => micPhong.khiKetNoi(code),
      khiNhanThongDiep: (msg) => {
        if (msg.loai === 'CAP_NHAT_PHONG' && msg.phong) {
          renderPhong(msg.phong);
        } else if (msg.loai === 'CAP_NHAT_THIET_LAP' && msg.cauHinh) {
          cauHinhPhong = Object.assign({}, cauHinhPhong, msg.cauHinh);
          luuCauHinhLocal(maCodeHienTai, cauHinhPhong);
          if (phongHienTai) renderPhong(phongHienTai);
        } else if (msg.loai === 'CHAT_PHONG') {
          chatSanh.themTinNhan(msg);
        } else if (msg.loai === 'VOICE_SIGNAL') {
          micPhong.xuLyTinHieu(msg);
        } else if (msg.loai === 'BAT_DAU_VAN') {
          hienThongBao('🎲 BẮT ĐẦU TRẬN ĐẤU', 'Đang vào bàn cờ!', 'success');
          setTimeout(() => {
            window.location.replace(`ban_co.html?phong=${encodeURIComponent(maCodeHienTai)}`);
          }, 250);
        }
      }
    });
  }

  function renderPhong(phong) {
    if (!phong) return;
    phongHienTai = phong;

    if (!cheDoOffline && phong.trangThai === 'DANG_CHOI') {
      if (phong.maCode && sessionStorage.getItem(`cotyphu_exited_${phong.maCode}`)) {
        window.location.replace('trang_chu.html');
        return;
      }
      window.location.replace(`ban_co.html?phong=${encodeURIComponent(phong.maCode)}`);
      return;
    }

    if (phong.maCode) capNhatLinkMoi(phong.maCode);
    dongBoCauHinhTuPhong(phong);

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

          const header = document.createElement('div');
          header.className = `seat-header seat-color-${ghe % 4}`;

          const avatarImg = document.createElement('img');
          avatarImg.className = 'seat-avatar';
          avatarImg.src = nc.anhDaiDien || (laToi ? layAvatarCaNhan(tk, nv) : nv.anh);
          avatarImg.alt = nc.tenHienThi;

          const nameLabel = document.createElement('span');
          nameLabel.className = 'seat-name';
          nameLabel.textContent = nc.tenHienThi;

          header.appendChild(avatarImg);
          header.appendChild(nameLabel);

          if (!laChu) {
            const kickBtn = document.createElement('button');
            kickBtn.type = 'button';
            kickBtn.className = 'kick-btn';
            kickBtn.title = 'Rời ghế';
            kickBtn.textContent = '✕';
            kickBtn.addEventListener('click', (e) => {
              e.stopPropagation();
              xoaKhoiGhe(nc);
            });
            header.appendChild(kickBtn);
          }

          const body = document.createElement('div');
          body.className = 'seat-body';

          const charImg = document.createElement('img');
          charImg.className = 'seat-char-img';
          charImg.src = nv.chanDung || nv.anh;
          charImg.alt = nv.ten;
          body.appendChild(charImg);

          if (laToi) {
            const prevBtn = document.createElement('button');
            prevBtn.type = 'button';
            prevBtn.className = 'char-nav-btn char-nav-prev';
            prevBtn.title = 'Nhân vật trước';
            prevBtn.textContent = '‹';
            prevBtn.addEventListener('click', (e) => {
              e.stopPropagation();
              doiNhanVatCuaToi(nc, -1);
            });

            const nextBtn = document.createElement('button');
            nextBtn.type = 'button';
            nextBtn.className = 'char-nav-btn char-nav-next';
            nextBtn.title = 'Nhân vật tiếp';
            nextBtn.textContent = '›';
            nextBtn.addEventListener('click', (e) => {
              e.stopPropagation();
              doiNhanVatCuaToi(nc, 1);
            });

            body.appendChild(prevBtn);
            body.appendChild(nextBtn);
          }

          const roleTag = document.createElement('span');
          roleTag.className = 'seat-role-tag';
          roleTag.textContent = laChu
            ? `${nv.ten} • Chủ phòng`
            : (nc.laBot ? `${nv.ten} • Bot` : nv.ten);
          body.appendChild(roleTag);

          const readyBadge = document.createElement('span');
          const daSanSang = !!(nc.laBot || nc.sanSang);
          readyBadge.className = `seat-ready-badge ${daSanSang ? 'is-ready' : 'is-waiting'}`;
          readyBadge.textContent = daSanSang ? '✓ Sẵn sàng' : 'Chưa sẵn sàng';
          body.appendChild(readyBadge);

          card.appendChild(header);
          card.appendChild(body);
        } else {
          card.className = 'seat-card seat-empty';

          const mark = document.createElement('div');
          mark.className = 'empty-slot-mark';
          mark.textContent = '+';

          const emptyLabel = document.createElement('span');
          emptyLabel.className = 'empty-slot-text';
          emptyLabel.textContent = 'Chờ người chơi';

          card.appendChild(mark);
          card.appendChild(emptyLabel);
        }

        playersGrid.appendChild(card);
      }
    }

    const requiredPlayers = maxSeats;
    const readyCount = ds.filter((x) => x.laBot || x.sanSang).length;
    gheCuaToi = timGheCuaToi(phong);
    const laChuPhong = !!(gheCuaToi && (
      (phong.maChuPhong && gheCuaToi.maTaiKhoan === phong.maChuPhong) || gheCuaToi.viTriGhe === 0
    ));
    duDieuKienBatDau = activeCount >= requiredPlayers && readyCount >= requiredPlayers;

    if (btnQuickSettings) btnQuickSettings.hidden = !laChuPhong;
    if (btnAddBot) btnAddBot.hidden = !laChuPhong;
    if (btnStartMatch) btnStartMatch.hidden = !laChuPhong;

    if (!cheDoOffline && phong.maCode && maCodeDaDatChuaSanSang !== phong.maCode) {
      maCodeDaDatChuaSanSang = phong.maCode;
      if (gheCuaToi && gheCuaToi.sanSang) {
        goiApi(`/api/phong/${encodeURIComponent(phong.maCode)}/cap-nhat`, {
          method: 'POST',
          body: { viTriGhe: gheCuaToi.viTriGhe, sanSang: false }
        }).then(renderPhong).catch(() => {});
      }
    }

    if (btnReadyToggle) {
      btnReadyToggle.disabled = !gheCuaToi;
      const toiSanSang = !!(gheCuaToi && gheCuaToi.sanSang);
      btnReadyToggle.classList.toggle('is-ready', toiSanSang);
      btnReadyToggle.textContent = toiSanSang ? 'HỦY SẴN SÀNG' : 'SẴN SÀNG';
    }

    if (btnStartMatch) {
      btnStartMatch.disabled = !duDieuKienBatDau;
      btnStartMatch.textContent = duDieuKienBatDau
        ? 'BẮT ĐẦU'
        : `BẮT ĐẦU (${readyCount}/${requiredPlayers})`;
    }

    if (isQuickMatch && matchmakingText) {
      matchmakingText.textContent = duDieuKienBatDau
        ? `Đã đủ ${readyCount}/${requiredPlayers} người chơi sẵn sàng — có thể bắt đầu!`
        : `Đang chiêu mộ người chơi trực tuyến... (${activeCount}/${requiredPlayers}, sẵn sàng ${readyCount}/${requiredPlayers})`;
    }

    if (roomStatusNote) {
      const cheDoText = cheDoOffline ? ' • Chế độ cục bộ' : '';
      const cuocText = cauHinhPhong.mucCuocXu > 0 ? ` • Cược ${Number(cauHinhPhong.mucCuocXu).toLocaleString('vi-VN')} Xu` : '';
      roomStatusNote.textContent =
        `Sẵn sàng: ${readyCount}/${requiredPlayers} • Vốn ${dinhDangVonNgan(cauHinhPhong.vonKhoiDiem)}${cuocText} • ${cauHinhPhong.thoiGianTranPhut}p • ${cauHinhPhong.thoiGianLuotGiay}s/lượt${cheDoText}`;
    }
  }

  async function taoPhongMoi(tenPhongTuyChon) {
    try {
      const phong = await goiApi('/api/phong/tao', {
        method: 'POST',
        body: {
          maTaiKhoan: tk ? tk.maTaiKhoan : null,
          tenHienThi: tk ? tk.hoTen : 'Bạn (Chủ phòng)',
          tenPhong: tenPhongTuyChon || 'Phòng Đấu Đơn',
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

  async function ghepNhanhChoiDon() {
    // shortcut: ghép nhanh phía client qua GET /api/phong, nâng cấp lên endpoint /api/phong/ghep-nhanh đồng bộ server nếu có nhiều người bấm cùng lúc
    const TEN_GHEP_NHANH = 'Phòng Đấu Đơn';
    try {
      const dsPhong = await goiApi('/api/phong');
      const phongPhuHop = (dsPhong || []).find((p) => {
        if (p.trangThai !== 'CHO' || p.coMatKhau) return false;
        if (p.tenPhong !== TEN_GHEP_NHANH) return false;
        const nguoi = p.danhSachNguoiChoi || [];
        const daTrongPhong = tk && tk.maTaiKhoan && nguoi.some((n) => !n.laBot && n.maTaiKhoan === tk.maTaiKhoan);
        return daTrongPhong || nguoi.length < (p.soNguoiToiDa || MAX_PLAYERS);
      });
      if (phongPhuHop) {
        const ok = await thamGiaBangMa(phongPhuHop.maCode);
        if (ok) return;
      }
    } catch (_) {}
    await taoPhongMoi(TEN_GHEP_NHANH);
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
            sanSang: false,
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

  async function doiNhanVatCuaToi(nc, delta = 1) {
    const owned = layDanhSachSoHuu();
    const curPos = Math.max(0, owned.indexOf(nc.nhanVat || 0));
    const nextNv = owned[((curPos + delta) % owned.length + owned.length) % owned.length];
    if (cheDoOffline && phongHienTai) {
      hostCharIndex = nextNv;
      nc.nhanVat = nextNv;
      renderPhong(phongHienTai);
      return;
    }
    try {
      const pMoi = await goiApi(`/api/phong/${encodeURIComponent(maCodeHienTai)}/cap-nhat`, {
        method: 'POST',
        body: { viTriGhe: nc.viTriGhe, nhanVat: nextNv }
      });
      hostCharIndex = nextNv;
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

  async function roiPhongVaVe(dichDen = 'trang_chu.html') {
    if (!cheDoOffline && maCodeHienTai) {
      try {
        await goiApi(`/api/phong/${encodeURIComponent(maCodeHienTai)}/roi-phong`, {
          method: 'POST',
          body: { maTaiKhoan: tk ? tk.maTaiKhoan : null }
        });
      } catch (_) {}
    }
    if (wsClient) wsClient.dong();
    window.location.href = dichDen;
  }

  if (maTuUrl) {
    const ok = await thamGiaBangMa(maTuUrl);
    if (!ok && !phongHienTai) {
      cheDoOffline = true;
      renderPhong(taoPhongOffline(maTuUrl));
    }
  } else if (isQuickMatch) {
    await ghepNhanhChoiDon();
  } else {
    await taoPhongMoi();
  }

  btnToggleCode?.addEventListener('click', () => {
    anMaPhong = !anMaPhong;
    capNhatHienThiMaPhong();
  });

  btnCopyCode?.addEventListener('click', async () => {
    if (!maCodeHienTai) return;
    try {
      await navigator.clipboard.writeText(maCodeHienTai);
    } catch {
      const tmp = document.createElement('textarea');
      tmp.value = maCodeHienTai;
      document.body.appendChild(tmp);
      tmp.select();
      document.execCommand('copy');
      tmp.remove();
    }
    hienThongBao('📋 ĐÃ SAO CHÉP MÃ PHÒNG', maCodeHienTai, 'success');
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
        sanSang: true,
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

  btnReadyToggle?.addEventListener('click', async () => {
    if (!gheCuaToi) return;
    const nextSanSang = !gheCuaToi.sanSang;
    if (cheDoOffline && phongHienTai) {
      gheCuaToi.sanSang = nextSanSang;
      renderPhong(phongHienTai);
      return;
    }
    btnReadyToggle.disabled = true;
    try {
      const pMoi = await goiApi(`/api/phong/${encodeURIComponent(maCodeHienTai)}/cap-nhat`, {
        method: 'POST',
        body: { viTriGhe: gheCuaToi.viTriGhe, sanSang: nextSanSang }
      });
      renderPhong(pMoi);
    } catch (err) {
      hienThongBao('⚠️ LỖI SẴN SÀNG', err.message, 'error');
    } finally {
      btnReadyToggle.disabled = !gheCuaToi;
    }
  });

  btnStartMatch?.addEventListener('click', async () => {
    if (!duDieuKienBatDau) {
      hienThongBao('⚠️ CHƯA ĐỦ NGƯỜI SẴN SÀNG', 'Cần tất cả người chơi sẵn sàng mới có thể bắt đầu!', 'error');
      return;
    }
    if (cheDoOffline) {
      localStorage.setItem('selectedCharacterIndex', String(hostCharIndex));
      window.location.replace('ban_co.html?cheDo=offline');
      return;
    }
    btnStartMatch.disabled = true;
    try {
      await goiApi('/api/van-choi/bat-dau', {
        method: 'POST',
        body: { maCode: maCodeHienTai, tuDongThemBot: false }
      });
      window.location.replace(`ban_co.html?phong=${encodeURIComponent(maCodeHienTai)}`);
    } catch (err) {
      btnStartMatch.disabled = !duDieuKienBatDau;
      hienThongBao('⚠️ CHƯA THỂ BẮT ĐẦU', err.message, 'error');
    }
  });

  function syncQuickSettingsChips() {
    document.querySelectorAll('[data-qs-von]').forEach((el) => {
      el.classList.toggle('active', parseInt(el.getAttribute('data-qs-von'), 10) === qsDraft.vonKhoiDiem);
    });
    document.querySelectorAll('[data-qs-cuoc]').forEach((el) => {
      el.classList.toggle('active', parseInt(el.getAttribute('data-qs-cuoc'), 10) === qsDraft.mucCuocXu);
    });
    document.querySelectorAll('[data-qs-match]').forEach((el) => {
      el.classList.toggle('active', parseInt(el.getAttribute('data-qs-match'), 10) === qsDraft.thoiGianTranPhut);
    });
    document.querySelectorAll('[data-qs-turn]').forEach((el) => {
      el.classList.toggle('active', parseInt(el.getAttribute('data-qs-turn'), 10) === qsDraft.thoiGianLuotGiay);
    });
  }

  function bindQuickChipGroup(attr, key) {
    document.querySelectorAll(`[${attr}]`).forEach((el) => {
      el.addEventListener('click', () => {
        const val = parseInt(el.getAttribute(attr), 10);
        if (!Number.isNaN(val)) {
          qsDraft[key] = val;
          syncQuickSettingsChips();
        }
      });
    });
  }

  bindQuickChipGroup('data-qs-von', 'vonKhoiDiem');
  bindQuickChipGroup('data-qs-cuoc', 'mucCuocXu');
  bindQuickChipGroup('data-qs-match', 'thoiGianTranPhut');
  bindQuickChipGroup('data-qs-turn', 'thoiGianLuotGiay');

  btnQuickSettings?.addEventListener('click', () => {
    qsDraft = { ...cauHinhPhong };
    syncQuickSettingsChips();
    if (qsModal) qsModal.hidden = false;
  });

  btnQsClose?.addEventListener('click', () => {
    if (qsModal) qsModal.hidden = true;
  });

  qsModal?.addEventListener('click', (e) => {
    if (e.target === qsModal) qsModal.hidden = true;
  });

  btnQsSave?.addEventListener('click', async () => {
    cauHinhPhong = { ...qsDraft };
    luuCauHinhLocal(maCodeHienTai, cauHinhPhong);
    if (phongHienTai) {
      phongHienTai.vonKhoiDiem = cauHinhPhong.vonKhoiDiem;
      phongHienTai.mucCuocXu = cauHinhPhong.mucCuocXu;
      phongHienTai.thoiGianTranPhut = cauHinhPhong.thoiGianTranPhut;
    }

    if (!cheDoOffline && maCodeHienTai) {
      btnQsSave.disabled = true;
      try {
        const pMoi = await goiApi(`/api/phong/${encodeURIComponent(maCodeHienTai)}/cau-hinh`, {
          method: 'POST',
          body: {
            maTaiKhoan: tk ? tk.maTaiKhoan : null,
            vonKhoiDiem: cauHinhPhong.vonKhoiDiem,
            mucCuocXu: cauHinhPhong.mucCuocXu,
            thoiGianTranPhut: cauHinhPhong.thoiGianTranPhut
          }
        });
        if (pMoi) phongHienTai = pMoi;
      } catch (_) {} finally {
        btnQsSave.disabled = false;
      }
      wsClient?.gui({ loai: 'CAP_NHAT_THIET_LAP', cauHinh: cauHinhPhong });
    }

    if (qsModal) qsModal.hidden = true;
    if (phongHienTai) renderPhong(phongHienTai);
    hienThongBao(
      '⚙️ ĐÃ LƯU THIẾT LẬP',
      `Vốn ${dinhDangVonNgan(cauHinhPhong.vonKhoiDiem)} • ${cauHinhPhong.thoiGianTranPhut} phút • ${cauHinhPhong.thoiGianLuotGiay}s/lượt`,
      'success'
    );
  });

  btnBackHome?.addEventListener('click', () => roiPhongVaVe('trang_chu.html'));
  btnLeaveRoom?.addEventListener('click', () => roiPhongVaVe(tuSanh ? 'danh_sach_phong.html' : 'trang_chu.html'));
  btnInviteFriend?.addEventListener('click', () => {
    if (cheDoOffline || !maCodeHienTai) {
      hienThongBao('⚠️ PHÒNG CHƯA SẴN SÀNG', 'Cần kết nối máy chủ để mời bạn bè vào phòng.', 'error');
      return;
    }
    window.KetNoiMayChu.moBangBanBe({ maCode: maCodeHienTai, loaiPhong: 'DON' });
  });
});
