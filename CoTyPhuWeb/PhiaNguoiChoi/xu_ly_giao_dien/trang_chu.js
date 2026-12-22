// =====================================================================
// TỶ PHÚ ĐẤT VIỆT 3D - trang_chu.js (Trang Chủ Home UI & Lịch Sử Chơi)
// =====================================================================

document.addEventListener('DOMContentLoaded', async () => {
  const {
    NHAN_VAT,
    batBuocDangNhap,
    layTaiKhoanHienTai,
    luuTaiKhoanHienTai,
    dongBoTaiKhoanTuMayChu,
    layDanhSachSoHuu,
    layNhanVatDaChon,
    dungThanhDieuHuong,
    goiApi,
    dinhDangTienBanCo,
    hienThongBao,
    dangXuat
  } = window.KetNoiMayChu;

  if (!batBuocDangNhap()) return;

  const isLichSuPage = !!document.getElementById('lich-su-page-root');
  dungThanhDieuHuong(isLichSuPage ? 'lich_su_choi' : 'trang_chu');

  function renderHistoryRows(rows, targetEl) {
    if (!targetEl) return;
    if (!rows || !rows.length) {
      targetEl.innerHTML = `<tr><td colspan="6" style="text-align:center;padding:24px;color:#6e5f50">Chưa có dữ liệu.</td></tr>`;
      return;
    }
    targetEl.innerHTML = rows.map(r => {
      const nv = NHAN_VAT[r.nhanVat] || NHAN_VAT[0];
      const kqCls = (r.ketQua || '').toLowerCase();
      const kqNhan = r.ketQua === 'THANG' ? 'Thắng' : (r.ketQua === 'PHA_SAN' ? 'Phá sản' : 'Thua');
      const xuStr = r.xuThayDoi >= 0 ? `+${Number(r.xuThayDoi).toLocaleString('vi-VN')} Xu` : `${Number(r.xuThayDoi).toLocaleString('vi-VN')} Xu`;
      const tg = r.thoiGianGhi ? new Date(r.thoiGianGhi).toLocaleString('vi-VN') : '';
      return `
        <tr>
          <td><strong>#${r.hangChungCuoc}</strong></td>
          <td>${nv.bieuTuong} ${r.tenNguoiChoi}</td>
          <td>${r.tenPhong || '-'}</td>
          <td>${dinhDangTienBanCo(r.taiSanCuoiTran)}</td>
          <td class="${r.xuThayDoi >= 0 ? 'xu-pos' : 'xu-neg'}">${xuStr}</td>
          <td><span class="badge-kq ${kqCls}">${kqNhan}</span> <small style="color:#6e5f50">${tg}</small></td>
        </tr>
      `;
    }).join('');
  }

  async function taiLichSuCaNhan(targetEl) {
    const user = layTaiKhoanHienTai();
    if (user && user.maTaiKhoan) {
      const caNhan = await goiApi(`/api/lich-su/tai-khoan/${user.maTaiKhoan}`);
      renderHistoryRows(caNhan, targetEl);
    } else if (targetEl) {
      targetEl.innerHTML = `<tr><td colspan="6" style="text-align:center;padding:20px"><a href="dang_nhap.html">Đăng nhập</a> để xem.</td></tr>`;
    }
  }

  if (isLichSuPage) {
    await taiTrangLichSu();
    return;
  }

  const homeScreen = document.getElementById('home-screen');
  const selectScreen = document.getElementById('select-screen');
  const settingsScreen = document.getElementById('settings-screen');
  const historyScreen = document.getElementById('history-screen');
  const shopScreen = document.getElementById('shop-screen');

  const btnIndividual = document.getElementById('btn-individual');
  const btnTeam = document.getElementById('btn-team');
  const playNowCard = document.getElementById('play-now-card');
  const playModePanel = document.getElementById('play-mode-panel');
  const btnPlaySolo = document.getElementById('btn-play-solo');
  const btnPlayTeam = document.getElementById('btn-play-team');
  const btnRooms = document.getElementById('btn-rooms');
  const btnOpenShop = document.getElementById('btn-open-shop');
  const btnCloseShop = document.getElementById('btn-close-shop');
  const shopSoDuXu = document.getElementById('shop-so-du-xu');
  const shopCharGrid = document.getElementById('shop-char-grid');
  const btnPrivateCreate = document.getElementById('btn-private-create');
  const privateRoomCard = document.getElementById('private-room-card');
  const privateRoomPanel = document.getElementById('private-room-panel');
  const privateJoinForm = document.getElementById('private-join-form');
  const privateCreateForm = document.getElementById('private-create-form');
  const homeJoinCode = document.getElementById('home-join-code');
  const homeCreatePass = document.getElementById('home-create-pass');
  const btnHomeJoinOk = document.getElementById('btn-home-join-ok');
  const btnHomeCreateOk = document.getElementById('btn-home-create-ok');
  const homeModeChips = document.querySelectorAll('[data-home-mode]');
  const homePublicChips = document.querySelectorAll('[data-home-public]');
  const homePlayerChips = document.querySelectorAll('[data-home-players]');
  const homeBetChips = document.querySelectorAll('[data-home-bet]');
  const btnOpenSelect = document.getElementById('btn-open-select');
  const btnSettings = document.getElementById('btn-settings');
  const btnTopSettings = document.getElementById('btn-top-settings');
  const btnTopHistory = document.getElementById('btn-top-history');
  const btnConfirmChar = document.getElementById('btn-confirm-char');
  const btnExitSelect = document.getElementById('btn-exit-select');
  const btnToggleMusic = document.getElementById('btn-toggle-music');
  const btnToggleSfx = document.getElementById('btn-toggle-sfx');
  const btnCloseSettings = document.getElementById('btn-close-settings');
  const btnSettingsLogout = document.getElementById('btn-settings-logout');
  const btnCloseHistory = document.getElementById('btn-close-history');
  const historyBody = document.getElementById('lich-su-ca-nhan-body');

  const characterGrid = document.querySelector('.character-grid');
  Object.values(NHAN_VAT).filter((nv) => nv.traPhi).forEach((nv) => {
    const card = document.createElement('button');
    card.type = 'button';
    card.className = 'char-card';
    card.dataset.index = nv.id;
    card.innerHTML = `<div class="card-img-box"><img src="${nv.chanDung}" alt=""></div><span class="char-name">${nv.ten}</span>`;
    characterGrid?.appendChild(card);
  });
  const charCards = document.querySelectorAll('.char-card');
  const selectedStatus = document.getElementById('selected-status');
  const heroCharImg = document.getElementById('hero-char-img');
  const heroCharName = document.getElementById('hero-char-name');
  const heroCharTitle = document.getElementById('hero-char-title');

  const tkHienTai = layTaiKhoanHienTai();
  let confirmedIndex = layNhanVatDaChon();
  let tempSelectedIndex = confirmedIndex;

  let musicEnabled = localStorage.getItem('soundMusicEnabled') !== 'false';
  let sfxEnabled = localStorage.getItem('soundSfxEnabled') !== 'false';
  let audioCtx = null;
  let bgmTimer = null;
  const melodyNotes = [523.25, 659.25, 783.99, 659.25, 587.33, 698.46, 880.0, 698.46];
  let noteStep = 0;

  function ensureAudioContext() {
    if (!audioCtx) {
      const AudioContextClass = window.AudioContext || window.webkitAudioContext;
      if (AudioContextClass) audioCtx = new AudioContextClass();
    }
    if (audioCtx && audioCtx.state === 'suspended') {
      audioCtx.resume().catch(() => {});
    }
  }

  function playClickSfx() {
    if (!sfxEnabled) return;
    ensureAudioContext();
    if (!audioCtx) return;
    const osc = audioCtx.createOscillator();
    const gain = audioCtx.createGain();
    osc.type = 'triangle';
    osc.frequency.setValueAtTime(640, audioCtx.currentTime);
    osc.frequency.exponentialRampToValueAtTime(320, audioCtx.currentTime + 0.06);
    gain.gain.setValueAtTime(0.12, audioCtx.currentTime);
    gain.gain.exponentialRampToValueAtTime(0.001, audioCtx.currentTime + 0.06);
    osc.connect(gain);
    gain.connect(audioCtx.destination);
    osc.start();
    osc.stop(audioCtx.currentTime + 0.06);
  }

  function updateBgmLoop() {
    if (bgmTimer) {
      clearInterval(bgmTimer);
      bgmTimer = null;
    }
    if (!musicEnabled) return;
    bgmTimer = setInterval(() => {
      if (!musicEnabled || !audioCtx || audioCtx.state !== 'running') return;
      const osc = audioCtx.createOscillator();
      const gain = audioCtx.createGain();
      osc.type = 'sine';
      osc.frequency.setValueAtTime(melodyNotes[noteStep % melodyNotes.length], audioCtx.currentTime);
      gain.gain.setValueAtTime(0.025, audioCtx.currentTime);
      gain.gain.exponentialRampToValueAtTime(0.0008, audioCtx.currentTime + 0.28);
      osc.connect(gain);
      gain.connect(audioCtx.destination);
      osc.start();
      osc.stop(audioCtx.currentTime + 0.28);
      noteStep++;
    }, 420);
  }

  function renderAudioButtons() {
    if (btnToggleMusic) {
      btnToggleMusic.textContent = musicEnabled ? 'BẬT' : 'TẮT';
      btnToggleMusic.classList.toggle('is-on', musicEnabled);
    }
    if (btnToggleSfx) {
      btnToggleSfx.textContent = sfxEnabled ? 'BẬT' : 'TẮT';
      btnToggleSfx.classList.toggle('is-on', sfxEnabled);
    }
    localStorage.setItem('soundMusicEnabled', String(musicEnabled));
    localStorage.setItem('soundSfxEnabled', String(sfxEnabled));
    updateBgmLoop();
  }

  function showScreen(targetScreen) {
    [homeScreen, selectScreen, settingsScreen, historyScreen, shopScreen].forEach((screen) => {
      screen?.classList.remove('active');
    });
    targetScreen?.classList.add('active');
  }

  const giaNhanVat = new Map();
  let dangTaiGia = false;
  let dangMua = false;

  async function taiGiaNhanVat() {
    if (dangTaiGia) return;
    dangTaiGia = true;
    giaNhanVat.clear();
    renderShop();
    try {
      const danhMuc = await goiApi('/api/xu/cua-hang-nhan-vat');
      for (const item of Array.isArray(danhMuc) ? danhMuc : []) {
        if (Number.isInteger(item?.id) && NHAN_VAT[item.id]?.traPhi && Number.isSafeInteger(item.giaXu) && item.giaXu > 0) {
          giaNhanVat.set(item.id, item.giaXu);
        }
      }
    } catch (_) {
      // Không có giá từ máy chủ thì không cho mua.
    } finally {
      dangTaiGia = false;
      renderShop();
    }
  }

  async function muaHoacDungNhanVat(item) {
    if (dangMua) return;
    if (layDanhSachSoHuu().includes(item.id)) {
      await luuNhanVatDaChon(item.id, true);
      renderShop();
      return;
    }
    const user = layTaiKhoanHienTai();
    if (!item.traPhi || !giaNhanVat.has(item.id) || !Number.isSafeInteger(user?.maTaiKhoan) || user.maTaiKhoan <= 0) return;

    dangMua = true;
    renderShop();
    try {
      const res = await goiApi('/api/xu/mua-nhan-vat', {
        method: 'POST', credentials: 'same-origin',
        body: { maTaiKhoan: user.maTaiKhoan, nhanVat: item.id }
      });
      const hienTai = layTaiKhoanHienTai();
      if (hienTai?.maTaiKhoan !== user.maTaiKhoan) return;
      if (!Number.isSafeInteger(res?.soDuXu) || res.soDuXu < 0 || !Array.isArray(res.nhanVatSoHuu) || !res.nhanVatSoHuu.includes(item.id)) {
        throw new Error('Máy chủ chưa xác nhận giao dịch.');
      }
      luuTaiKhoanHienTai({ ...hienTai, soDuXu: res.soDuXu, nhanVatSoHuu: res.nhanVatSoHuu });
      capNhatTrangThaiKhoaTheNhanVat();
      hienThongBao('🎉 MUA THÀNH CÔNG', `Đã mở khóa ${item.ten}!`, 'success');
    } catch (err) {
      hienThongBao('⚠️ KHÔNG THỂ MUA', err.message, 'error');
    } finally {
      dangMua = false;
      renderShop();
    }
  }

  function renderShop() {
    if (!shopCharGrid) return;
    const user = layTaiKhoanHienTai();
    const soDu = Number((user && user.soDuXu) || 0);
    if (shopSoDuXu) shopSoDuXu.textContent = `${soDu.toLocaleString('vi-VN')} Xu`;

    const owned = layDanhSachSoHuu();
    shopCharGrid.innerHTML = '';

    Object.values(NHAN_VAT).forEach((item) => {
      const isOwned = owned.includes(item.id);
      const isEquipped = isOwned && item.id === confirmedIndex;
      const card = document.createElement('div');
      card.className = `shop-item-card${isEquipped ? ' is-equipped' : ''}`;

      const gia = giaNhanVat.get(item.id);
      const priceText = !item.traPhi ? 'Miễn phí' : (gia ? `${gia.toLocaleString('vi-VN')} Xu` : (dangTaiGia ? 'Đang tải giá…' : 'Chưa tải được giá'));
      const khongCoGia = !isOwned && !gia;
      const disabled = isEquipped || dangMua || khongCoGia;
      const btnClass = isEquipped ? 'is-equipped' : (isOwned ? 'is-use' : (khongCoGia ? 'is-soon' : 'is-buy'));
      const btnText = isEquipped ? 'Đang dùng' : (isOwned ? 'Dùng ngay' : (khongCoGia ? 'Không thể mua' : `Mua · ${priceText}`));

      card.innerHTML = `
        <div class="shop-item-img-box">
          <img src="${item.chanDung}" alt="">
        </div>
        <div class="shop-item-name">${item.ten}</div>
        <div class="shop-item-price">${priceText}</div>
        <button type="button" class="shop-action-btn ${btnClass}" ${disabled ? 'disabled' : ''}>${btnText}</button>
      `;

      const actionBtn = card.querySelector('.shop-action-btn');
      if (actionBtn && !disabled) {
        actionBtn.addEventListener('click', () => {
          playClickSfx();
          muaHoacDungNhanVat(item);
        });
      }
      shopCharGrid.appendChild(card);
    });
  }

  function updateHomeStage() {
    const nv = NHAN_VAT[confirmedIndex] || NHAN_VAT[0];
    if (nv) {
      if (heroCharImg) {
        heroCharImg.src = nv.chanDung;
        heroCharImg.alt = nv.ten;
      }
      if (heroCharName) heroCharName.textContent = nv.ten;
      if (heroCharTitle) heroCharTitle.textContent = nv.danhHieu || '';
    }
  }

  async function luuNhanVatDaChon(index, showToast = true) {
    if (!layDanhSachSoHuu().includes(index)) return;
    const user = layTaiKhoanHienTai();
    if (user && user.maTaiKhoan) {
      try {
        const capNhat = await goiApi(`/api/tai-khoan/${user.maTaiKhoan}/nhan-vat`, {
          method: 'PUT',
          body: { nhanVat: index }
        });
        if (layTaiKhoanHienTai()?.maTaiKhoan !== user.maTaiKhoan) return;
        luuTaiKhoanHienTai(capNhat);
        if (showToast) {
          hienThongBao('✅ ĐÃ LƯU NHÂN VẬT', `Nhân vật mặc định: ${NHAN_VAT[index].ten}`, 'success');
        }
      } catch (err) {
        hienThongBao('⚠️ LỖI', err.message, 'error');
        if (NHAN_VAT[index].traPhi) return;
      }
    } else if (NHAN_VAT[index].traPhi) {
      return;
    }
    confirmedIndex = index;
    localStorage.setItem('selectedCharacterIndex', String(index));
    updateHomeStage();
  }

  function capNhatTrangThaiKhoaTheNhanVat() {
    const owned = layDanhSachSoHuu();
    charCards.forEach((card) => {
      const index = parseInt(card.getAttribute('data-index'), 10);
      const daMo = owned.includes(index);
      card.style.opacity = daMo ? '' : '0.45';
      card.title = daMo ? '' : 'Mua trong Cửa Hàng để mở khóa';
    });
  }

  function updateCardSelection(index) {
    tempSelectedIndex = index;
    charCards.forEach((card) => {
      const active = Number(card.dataset.index) === index;
      card.classList.toggle('active', active);
      if (card.tagName === 'BUTTON') card.setAttribute('aria-pressed', String(active));
    });
    if (selectedStatus && NHAN_VAT[index]) {
      selectedStatus.innerHTML = `Nhân vật đã chọn: <strong>${NHAN_VAT[index].ten}</strong>`;
    }
  }

  updateHomeStage();
  capNhatTrangThaiKhoaTheNhanVat();
  updateCardSelection(confirmedIndex);
  renderAudioButtons();

  if (typeof dongBoTaiKhoanTuMayChu === 'function') {
    dongBoTaiKhoanTuMayChu().then((moi) => {
      if (moi && typeof moi.nhanVatMacDinh === 'number' && layDanhSachSoHuu().includes(moi.nhanVatMacDinh)) {
        confirmedIndex = moi.nhanVatMacDinh;
      }
      if (!layDanhSachSoHuu().includes(confirmedIndex)) confirmedIndex = 0;
      capNhatTrangThaiKhoaTheNhanVat();
      updateHomeStage();
      updateCardSelection(confirmedIndex);
    }).catch(() => {});
  }

  document.addEventListener('pointerdown', () => {
    ensureAudioContext();
    updateBgmLoop();
  }, { once: true });

  btnOpenSelect?.addEventListener('click', () => {
    playClickSfx();
    capNhatTrangThaiKhoaTheNhanVat();
    updateCardSelection(confirmedIndex);
    showScreen(selectScreen);
  });

  charCards.forEach((card) => {
    card.addEventListener('click', () => {
      playClickSfx();
      const index = parseInt(card.getAttribute('data-index'), 10);
      if (!Number.isNaN(index)) {
        if (!layDanhSachSoHuu().includes(index)) {
          const ten = (NHAN_VAT[index] && NHAN_VAT[index].ten) || 'nhân vật này';
          hienThongBao('🔒 CHƯA SỞ HỮU', `Hãy mua ${ten} trong Cửa Hàng!`, 'error');
          return;
        }
        updateCardSelection(index);
      }
    });
  });

  btnConfirmChar?.addEventListener('click', async () => {
    playClickSfx();
    if (!layDanhSachSoHuu().includes(tempSelectedIndex)) {
      const ten = (NHAN_VAT[tempSelectedIndex] && NHAN_VAT[tempSelectedIndex].ten) || 'nhân vật này';
      hienThongBao('🔒 CHƯA SỞ HỮU', `Hãy mua ${ten} trong Cửa Hàng!`, 'error');
      return;
    }
    showScreen(homeScreen);
    await luuNhanVatDaChon(tempSelectedIndex, true);
  });

  btnExitSelect?.addEventListener('click', () => {
    playClickSfx();
    tempSelectedIndex = confirmedIndex;
    showScreen(homeScreen);
  });

  const moManHinhCaiDat = () => {
    playClickSfx();
    renderAudioButtons();
    showScreen(settingsScreen);
  };

  btnSettings?.addEventListener('click', moManHinhCaiDat);
  btnTopSettings?.addEventListener('click', moManHinhCaiDat);

  btnToggleMusic?.addEventListener('click', () => {
    musicEnabled = !musicEnabled;
    renderAudioButtons();
    playClickSfx();
  });

  btnToggleSfx?.addEventListener('click', () => {
    sfxEnabled = !sfxEnabled;
    renderAudioButtons();
    if (sfxEnabled) playClickSfx();
  });

  btnCloseSettings?.addEventListener('click', () => {
    playClickSfx();
    showScreen(homeScreen);
  });

  btnSettingsLogout?.addEventListener('click', () => {
    playClickSfx();
    dangXuat();
  });

  btnTopHistory?.addEventListener('click', async () => {
    playClickSfx();
    if (historyBody) {
      historyBody.innerHTML = `<tr><td colspan="6" style="text-align:center;padding:24px;color:#6e5f50">Đang tải...</td></tr>`;
    }
    showScreen(historyScreen);
    try {
      await taiLichSuCaNhan(historyBody);
    } catch (err) {
      hienThongBao('⚠️ LỖI TẢI LỊCH SỬ', err.message, 'error');
    }
  });

  btnCloseHistory?.addEventListener('click', () => {
    playClickSfx();
    showScreen(homeScreen);
  });

  btnOpenShop?.addEventListener('click', () => {
    playClickSfx();
    showScreen(shopScreen);
    taiGiaNhanVat();
  });

  btnCloseShop?.addEventListener('click', () => {
    playClickSfx();
    showScreen(homeScreen);
  });

  let playModeOpen = false;
  function setPlayModeOpen(open) {
    playModeOpen = !!open;
    playNowCard?.classList.toggle('is-panel-open', playModeOpen);
    if (playModePanel) playModePanel.hidden = !playModeOpen;
  }

  btnIndividual?.addEventListener('click', () => {
    playClickSfx();
    const next = !playModeOpen;
    if (next) setPrivateMode(null);
    setPlayModeOpen(next);
  });

  btnPlaySolo?.addEventListener('click', () => {
    playClickSfx();
    localStorage.setItem('selectedCharacterIndex', String(confirmedIndex));
    window.location.href = 'phong_cho.html?cheDo=don';
  });

  btnPlayTeam?.addEventListener('click', () => {
    playClickSfx();
    localStorage.setItem('selectedCharacterIndex', String(confirmedIndex));
    window.location.href = 'dau_doi.html?cheDo=ghep';
  });

  btnTeam?.addEventListener('click', () => {
    playClickSfx();
    localStorage.setItem('selectedCharacterIndex', String(confirmedIndex));
    window.location.href = 'danh_sach_phong.html';
  });

  btnRooms?.addEventListener('click', () => {
    playClickSfx();
    setPlayModeOpen(false);
    togglePrivateMode('join');
  });

  btnPrivateCreate?.addEventListener('click', () => {
    playClickSfx();
    setPlayModeOpen(false);
    togglePrivateMode('create');
  });

  let privateMode = null;
  let createMode = 'DON';
  let createPublic = false;
  let createPlayers = 4;
  let createBet = (tkHienTai && Number(tkHienTai.soDuXu || 0) >= 1000) ? 1000 : 0;

  function syncCreateChipState() {
    if (createMode === 'DOI') createPlayers = 4;
    homeModeChips.forEach((chip) => {
      chip.classList.toggle('active', chip.getAttribute('data-home-mode') === createMode);
    });
    homePublicChips.forEach((chip) => {
      chip.classList.toggle('active', (chip.getAttribute('data-home-public') === 'true') === createPublic);
    });
    homePlayerChips.forEach((chip) => {
      const val = parseInt(chip.getAttribute('data-home-players'), 10);
      chip.disabled = createMode === 'DOI' && val !== 4;
      chip.classList.toggle('active', val === createPlayers);
    });
    homeBetChips.forEach((chip) => {
      const val = parseInt(chip.getAttribute('data-home-bet'), 10);
      chip.classList.toggle('active', val === createBet);
    });
  }

  function setPrivateMode(mode) {
    privateMode = mode;
    const isOpen = mode === 'create' || mode === 'join';
    privateRoomCard?.classList.toggle('is-panel-open', isOpen);
    if (privateRoomCard) {
      if (isOpen) {
        privateRoomCard.setAttribute('data-mode', mode);
      } else {
        privateRoomCard.removeAttribute('data-mode');
      }
    }
    if (privateRoomPanel) privateRoomPanel.hidden = !isOpen;
    if (privateJoinForm) privateJoinForm.hidden = mode !== 'join';
    if (privateCreateForm) privateCreateForm.hidden = mode !== 'create';

    if (mode === 'join') {
      setTimeout(() => homeJoinCode?.focus(), 0);
    } else if (mode === 'create') {
      syncCreateChipState();
    }
  }

  function togglePrivateMode(targetMode) {
    setPrivateMode(privateMode === targetMode ? null : targetMode);
  }

  syncCreateChipState();

  homeModeChips.forEach((chip) => {
    chip.addEventListener('click', () => {
      playClickSfx();
      createMode = chip.getAttribute('data-home-mode') === 'DOI' ? 'DOI' : 'DON';
      syncCreateChipState();
    });
  });

  homePublicChips.forEach((chip) => {
    chip.addEventListener('click', () => {
      playClickSfx();
      createPublic = chip.getAttribute('data-home-public') === 'true';
      syncCreateChipState();
    });
  });

  homePlayerChips.forEach((chip) => {
    chip.addEventListener('click', () => {
      if (chip.disabled) return;
      playClickSfx();
      const val = parseInt(chip.getAttribute('data-home-players'), 10);
      if (!Number.isNaN(val)) {
        createPlayers = val;
        syncCreateChipState();
      }
    });
  });

  homeBetChips.forEach((chip) => {
    chip.addEventListener('click', () => {
      playClickSfx();
      const val = parseInt(chip.getAttribute('data-home-bet'), 10);
      if (!Number.isNaN(val)) {
        createBet = val;
        syncCreateChipState();
      }
    });
  });

  privateJoinForm?.addEventListener('submit', async (e) => {
    e.preventDefault();
    playClickSfx();
    const code = (homeJoinCode?.value || '').trim().toUpperCase();
    if (!code) {
      hienThongBao('⚠️ THIẾU MÃ PHÒNG', 'Vui lòng nhập mã phòng cần vào.', 'error');
      homeJoinCode?.focus();
      return;
    }

    if (btnHomeJoinOk) btnHomeJoinOk.disabled = true;
    try {
      const p = await goiApi(`/api/phong/${encodeURIComponent(code)}`);
      if (p.trangThai !== 'CHO') {
        localStorage.setItem('selectedCharacterIndex', String(confirmedIndex));
        window.location.href = `ban_co.html?phong=${encodeURIComponent(p.maCode)}`;
        return;
      }

      let matKhauPhong = '';
      if (p.coMatKhau) {
        const nhap = window.prompt(`Nhập mật khẩu của phòng #${p.maCode}:`, '');
        if (nhap === null) return;
        matKhauPhong = nhap;
      }

      const user = layTaiKhoanHienTai();
      await goiApi(`/api/phong/${encodeURIComponent(p.maCode)}/tham-gia`, {
        method: 'POST',
        body: {
          maTaiKhoan: user ? user.maTaiKhoan : null,
          tenHienThi: user ? user.hoTen : 'Du Khách Di Sản',
          nhanVat: confirmedIndex,
          matKhauPhong
        }
      });

      localStorage.setItem('selectedCharacterIndex', String(confirmedIndex));
      const roomPage = p.cheDoChoi === 'DOI' ? 'dau_doi.html' : 'phong_cho.html';
      window.location.href = `${roomPage}?phong=${encodeURIComponent(p.maCode)}`;
    } catch (err) {
      hienThongBao('⚠️ KHÔNG THỂ VÀO PHÒNG', err.message, 'error');
    } finally {
      if (btnHomeJoinOk) btnHomeJoinOk.disabled = false;
    }
  });

  privateCreateForm?.addEventListener('submit', async (e) => {
    e.preventDefault();
    playClickSfx();
    const user = layTaiKhoanHienTai();
    const matKhauPhong = (homeCreatePass?.value || '').trim();

    if (btnHomeCreateOk) btnHomeCreateOk.disabled = true;
    try {
      const phong = await goiApi('/api/phong/tao', {
        method: 'POST',
        body: {
          maTaiKhoan: user ? user.maTaiKhoan : null,
          tenHienThi: user ? user.hoTen : 'Chủ Phòng Khách',
          tenPhong: createMode === 'DOI' ? 'Phòng Đấu Đội' : 'Phòng Đấu Đơn',
          matKhauPhong: matKhauPhong || null,
          soNguoiToiDa: createMode === 'DOI' ? 4 : createPlayers,
          mucCuocXu: createBet,
          vonKhoiDiem: 15000,
          thoiGianTranPhut: 20,
          choPhepBot: true,
          congBo: createPublic,
          cheDoChoi: createMode,
          nhanVat: confirmedIndex
        }
      });

      localStorage.setItem('selectedCharacterIndex', String(confirmedIndex));
      const nhan = createPublic ? 'Sảnh phòng' : 'Phòng riêng';
      hienThongBao(`🎉 ĐÃ TẠO (${nhan})`, `Mã phòng của bạn: #${phong.maCode}`, 'success');
      const targetPage = createMode === 'DOI' ? 'dau_doi.html' : 'phong_cho.html';
      setTimeout(() => {
        window.location.href = `${targetPage}?phong=${encodeURIComponent(phong.maCode)}`;
      }, 300);
    } catch (err) {
      hienThongBao('⚠️ KHÔNG THỂ TẠO PHÒNG', err.message, 'error');
    } finally {
      if (btnHomeCreateOk) btnHomeCreateOk.disabled = false;
    }
  });

  async function taiTrangLichSu() {
    const tbodyCaNhan = document.getElementById('lich-su-ca-nhan-body');
    const tbodyMayChu = document.getElementById('lich-su-may-chu-body');

    try {
      await taiLichSuCaNhan(tbodyCaNhan);
      const ganDay = await goiApi('/api/lich-su/gan-day');
      renderHistoryRows(ganDay, tbodyMayChu);
    } catch (err) {
      hienThongBao('⚠️ LỖI TẢI LỊCH SỬ', err.message, 'error');
    }
  }
});
