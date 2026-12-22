// =====================================================================
// TỶ PHÚ ĐẤT VIỆT 3D - dau_doi.js (Phòng Đấu Đội 2v2 tự chiêu mộ: 0&2 vs 1&3)
// =====================================================================

document.addEventListener('DOMContentLoaded', async () => {
  const {
    NHAN_VAT,
    batBuocDangNhap,
    layTaiKhoanHienTai,
    luuTaiKhoanHienTai,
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
  const TEN_GHEP_NHANH = 'Phòng Đấu Đội';
  const teamRedGrid = document.getElementById('team-red-grid');
  const teamBlueGrid = document.getElementById('team-blue-grid');
  const roomCodeText = document.getElementById('room-code-text');
  const matchmakingText = document.getElementById('matchmaking-text');
  const roomStatusNote = document.getElementById('room-status-note');

  const navAvatarImg = document.getElementById('nav-avatar-img');
  const navHoTen = document.getElementById('nav-ho-ten');
  const navSoDuXu = document.getElementById('nav-so-du-xu');

  const btnToggleCode = document.getElementById('btn-toggle-code');
  const btnCopyCode = document.getElementById('btn-copy-code');
  const btnQuickSettings = document.getElementById('btn-quick-settings');
  const btnAddBot = document.getElementById('btn-add-bot');
  const btnReadyToggle = document.getElementById('btn-ready-toggle');
  const btnGetStart = document.getElementById('btn-get-start');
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
      if (!wsClient) return false;
      return wsClient.gui({
        loai: 'CHAT_PHONG',
        nguoiGui: tk ? tk.hoTen : 'Người chơi',
        nhanVat: hostCharIndex,
        noiDung
      });
    }
  });
  const micPhong = khoiTaoMicPhong({
    guiTinHieu: (payload) => (wsClient ? wsClient.gui(payload) : false)
  });
  khoiTaoLoaPhong({
    onThayDoi: (loaBat) => micPhong.datTatLoa(!loaBat)
  });
  let daChuyenBanCo = false;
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

  function chuyenSangBanCo(code) {
    if (daChuyenBanCo || !code) return;
    daChuyenBanCo = true;
    if (wsClient) wsClient.dong();
    window.location.replace(`ban_co.html?phong=${encodeURIComponent(code)}&cheDo=dau_doi`);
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

  function capNhatLinkMoi(code) {
    maCodeHienTai = code;
    capNhatHienThiMaPhong();
    const url = new URL(window.location.href);
    url.searchParams.set('cheDo', 'ghep');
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
          hienThongBao('⚔️ BẮT ĐẦU ĐẤU ĐỘI 2v2', 'Đang vào bàn cờ!', 'success');
          chuyenSangBanCo(msg.maCode || maCodeHienTai);
        }
      }
    });
  }

  function taoTheGhe(phong, ds, ghe) {
    const nc = ds.find((x) => x.viTriGhe === ghe);
    const card = document.createElement('div');
    const laDoiDo = ghe === 0 || ghe === 2;
    const tenDoi = laDoiDo ? 'Đội Đỏ' : 'Đội Xanh';
    const colorIdx = laDoiDo ? 0 : 1;

    if (nc) {
      const nv = NHAN_VAT[nc.nhanVat] || NHAN_VAT[0];
      const laChu = !nc.laBot && ((phong.maChuPhong && nc.maTaiKhoan === phong.maChuPhong) || ghe === 0);
      const laToi = !nc.laBot && ((tk && nc.maTaiKhoan === tk.maTaiKhoan) || (!tk && ghe === 0));

      card.className = `seat-card seat-filled${laToi ? ' is-self' : ''}`;

      const header = document.createElement('div');
      header.className = `seat-header seat-color-${colorIdx}`;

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
      roleTag.textContent = `${tenDoi} • ${nc.laBot ? 'Bot' : nv.ten}`;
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
      emptyLabel.textContent = `${tenDoi} • Đang chiêu mộ`;

      card.appendChild(mark);
      card.appendChild(emptyLabel);
    }

    return card;
  }

  function renderPhong(phong) {
    if (!phong) return;
    phongHienTai = phong;

    if (phong.trangThai === 'DANG_CHOI') {
      if (phong.maCode && sessionStorage.getItem(`cotyphu_exited_${phong.maCode}`)) {
        window.location.replace('trang_chu.html');
        return;
      }
      chuyenSangBanCo(phong.maCode);
      return;
    }

    if (phong.maCode) capNhatLinkMoi(phong.maCode);
    dongBoCauHinhTuPhong(phong);

    const ds = phong.danhSachNguoiChoi || [];
    if (teamRedGrid) {
      teamRedGrid.innerHTML = '';
      [0, 2].forEach((ghe) => teamRedGrid.appendChild(taoTheGhe(phong, ds, ghe)));
    }
    if (teamBlueGrid) {
      teamBlueGrid.innerHTML = '';
      [1, 3].forEach((ghe) => teamBlueGrid.appendChild(taoTheGhe(phong, ds, ghe)));
    }

    const requiredPlayers = MAX_PLAYERS;
    const readyCount = ds.filter((x) => x.laBot || x.sanSang).length;
    gheCuaToi = timGheCuaToi(phong);
    const laChuPhong = !!(gheCuaToi && (
      (phong.maChuPhong && gheCuaToi.maTaiKhoan === phong.maChuPhong) || gheCuaToi.viTriGhe === 0
    ));
    duDieuKienBatDau = ds.length >= requiredPlayers && readyCount >= requiredPlayers;

    if (btnQuickSettings) btnQuickSettings.hidden = !laChuPhong;
    if (btnAddBot) btnAddBot.hidden = !laChuPhong;
    if (btnGetStart) btnGetStart.hidden = !laChuPhong;

    if (phong.maCode && maCodeDaDatChuaSanSang !== phong.maCode) {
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

    if (btnGetStart) {
      btnGetStart.disabled = !duDieuKienBatDau;
      btnGetStart.textContent = duDieuKienBatDau
        ? 'BẮT ĐẦU'
        : `BẮT ĐẦU (${readyCount}/${requiredPlayers})`;
    }

    if (matchmakingText) {
      matchmakingText.textContent = duDieuKienBatDau
        ? `Đã đủ ${readyCount}/${requiredPlayers} người chơi 2v2 sẵn sàng — có thể bắt đầu!`
        : `Đang chiêu mộ người chơi 2v2 trực tuyến... (${ds.length}/${requiredPlayers}, sẵn sàng ${readyCount}/${requiredPlayers})`;
    }

    if (roomStatusNote) {
      const cuocText = cauHinhPhong.mucCuocXu > 0 ? ` • Cược ${Number(cauHinhPhong.mucCuocXu).toLocaleString('vi-VN')} Xu` : '';
      roomStatusNote.textContent =
        `Sẵn sàng: ${readyCount}/${requiredPlayers} • Vốn ${dinhDangVonNgan(cauHinhPhong.vonKhoiDiem)}${cuocText} • ${cauHinhPhong.thoiGianTranPhut}p • ${cauHinhPhong.thoiGianLuotGiay}s/lượt`;
    }
  }

  async function taoPhong2v2Moi() {
    try {
      const phong = await goiApi('/api/phong/tao', {
        method: 'POST',
        body: {
          maTaiKhoan: tk ? tk.maTaiKhoan : null,
          tenHienThi: tk ? tk.hoTen : 'Chủ Phòng',
          tenPhong: TEN_GHEP_NHANH,
          soNguoiToiDa: MAX_PLAYERS,
          mucCuocXu: 0,
          vonKhoiDiem: 15000,
          thoiGianTranPhut: 20,
          choPhepBot: true,
          congBo: true,
          cheDoChoi: 'DOI',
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

  async function ghepNhanhDauDoi() {
    // shortcut: ghép nhanh phía client qua GET /api/phong, nâng cấp lên endpoint /api/phong/ghep-nhanh đồng bộ server nếu có nhiều người bấm cùng lúc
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
    await taoPhong2v2Moi();
  }

  async function doiNhanVatCuaToi(nc, delta = 1) {
    const owned = layDanhSachSoHuu();
    const curPos = Math.max(0, owned.indexOf(nc.nhanVat || 0));
    const nextNv = owned[((curPos + delta) % owned.length + owned.length) % owned.length];
    try {
      const pMoi = await goiApi(`/api/phong/${encodeURIComponent(maCodeHienTai)}/cap-nhat`, {
        method: 'POST',
        body: { viTriGhe: nc.viTriGhe, nhanVat: nextNv }
      });
      hostCharIndex = nextNv;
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

  async function xoaKhoiGhe(nc) {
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
    if (maCodeHienTai) {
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

  const params = new URLSearchParams(window.location.search);
  const tuSanh = params.get('tu') === 'sanh';
  if (btnLeaveRoom && tuSanh) {
    btnLeaveRoom.textContent = '←';
    btnLeaveRoom.title = 'Quay lại sảnh phòng';
    btnLeaveRoom.setAttribute('aria-label', 'Quay lại sảnh phòng');
  }
  const maTuUrl = (params.get('phong') || params.get('room') || '').trim().toUpperCase();
  if (maTuUrl) {
    const ok = await thamGiaBangMa(maTuUrl);
    if (!ok) await ghepNhanhDauDoi();
  } else {
    await ghepNhanhDauDoi();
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

  btnReadyToggle?.addEventListener('click', async () => {
    if (!gheCuaToi || !maCodeHienTai) return;
    const nextSanSang = !gheCuaToi.sanSang;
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

  btnGetStart?.addEventListener('click', async () => {
    if (!maCodeHienTai) return;
    if (!duDieuKienBatDau) {
      hienThongBao('⚠️ CHƯA ĐỦ NGƯỜI SẴN SÀNG', 'Cần đủ 4 người chơi sẵn sàng mới có thể bắt đầu!', 'error');
      return;
    }
    btnGetStart.disabled = true;
    try {
      await goiApi('/api/van-choi/bat-dau', {
        method: 'POST',
        body: { maCode: maCodeHienTai, tuDongThemBot: false }
      });
      chuyenSangBanCo(maCodeHienTai);
    } catch (err) {
      btnGetStart.disabled = !duDieuKienBatDau;
      hienThongBao('⚠️ CHƯA THỂ BẮT ĐẦU 2v2', err.message, 'error');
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

    if (maCodeHienTai) {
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
    if (!maCodeHienTai) {
      hienThongBao('⚠️ PHÒNG CHƯA SẴN SÀNG', 'Đang khởi tạo phòng, vui lòng thử lại sau giây lát.', 'error');
      return;
    }
    window.KetNoiMayChu.moBangBanBe({ maCode: maCodeHienTai, loaiPhong: 'DOI' });
  });
});
