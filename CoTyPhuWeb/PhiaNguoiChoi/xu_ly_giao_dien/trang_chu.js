// =====================================================================
// TỶ PHÚ ĐẤT VIỆT 3D - trang_chu.js (Trang Chủ Home UI & Lịch Sử Chơi)
// =====================================================================

document.addEventListener('DOMContentLoaded', async () => {
  const {
    NHAN_VAT,
    batBuocDangNhap,
    layTaiKhoanHienTai,
    luuTaiKhoanHienTai,
    dungThanhDieuHuong,
    goiApi,
    dinhDangTienBanCo,
    hienThongBao
  } = window.KetNoiMayChu;

  if (!batBuocDangNhap()) return;

  const isLichSuPage = !!document.getElementById('lich-su-page-root');
  dungThanhDieuHuong(isLichSuPage ? 'lich_su_choi' : 'trang_chu');

  if (isLichSuPage) {
    await taiTrangLichSu();
    return;
  }

  const homeScreen = document.getElementById('home-screen');
  const selectScreen = document.getElementById('select-screen');
  const settingsScreen = document.getElementById('settings-screen');

  const btnIndividual = document.getElementById('btn-individual');
  const btnTeam = document.getElementById('btn-team');
  const btnOpenSelect = document.getElementById('btn-open-select');
  const btnSettings = document.getElementById('btn-settings');
  const btnConfirmChar = document.getElementById('btn-confirm-char');
  const btnExitSelect = document.getElementById('btn-exit-select');
  const btnToggleMusic = document.getElementById('btn-toggle-music');
  const btnToggleSfx = document.getElementById('btn-toggle-sfx');
  const btnCloseSettings = document.getElementById('btn-close-settings');

  const charCards = document.querySelectorAll('.char-card');
  const stageSpots = document.querySelectorAll('.char-spot');
  const selectedStatus = document.getElementById('selected-status');

  const tkHienTai = layTaiKhoanHienTai();
  const savedChar = localStorage.getItem('selectedCharacterIndex');
  const initialRaw = (tkHienTai && typeof tkHienTai.nhanVatMacDinh === 'number')
    ? tkHienTai.nhanVatMacDinh
    : (savedChar !== null ? parseInt(savedChar, 10) : 0);

  let confirmedIndex = Number.isNaN(initialRaw)
    ? 0
    : ((initialRaw % NHAN_VAT.length) + NHAN_VAT.length) % NHAN_VAT.length;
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
    [homeScreen, selectScreen, settingsScreen].forEach((screen) => {
      screen?.classList.remove('active');
    });
    targetScreen?.classList.add('active');
  }

  function updateHomeStage() {
    stageSpots.forEach((spot, idx) => {
      spot.classList.toggle('is-chosen', idx === confirmedIndex);
    });
  }

  function updateCardSelection(index) {
    tempSelectedIndex = index;
    charCards.forEach((card, idx) => {
      card.classList.toggle('active', idx === index);
    });
    if (selectedStatus && NHAN_VAT[index]) {
      selectedStatus.innerHTML = `Nhân vật đã chọn: <strong>${NHAN_VAT[index].ten}</strong>`;
    }
  }

  updateHomeStage();
  updateCardSelection(confirmedIndex);
  renderAudioButtons();

  document.addEventListener('pointerdown', () => {
    ensureAudioContext();
    updateBgmLoop();
  }, { once: true });

  btnOpenSelect?.addEventListener('click', () => {
    playClickSfx();
    updateCardSelection(confirmedIndex);
    showScreen(selectScreen);
  });

  charCards.forEach((card) => {
    card.addEventListener('click', () => {
      playClickSfx();
      const index = parseInt(card.getAttribute('data-index'), 10);
      if (!Number.isNaN(index)) {
        updateCardSelection(index);
      }
    });
  });

  btnConfirmChar?.addEventListener('click', async () => {
    playClickSfx();
    confirmedIndex = tempSelectedIndex;
    localStorage.setItem('selectedCharacterIndex', String(confirmedIndex));
    updateHomeStage();
    showScreen(homeScreen);

    const user = layTaiKhoanHienTai();
    if (user && user.maTaiKhoan) {
      try {
        const capNhat = await goiApi(`/api/tai-khoan/${user.maTaiKhoan}/nhan-vat`, {
          method: 'PUT',
          body: { nhanVat: confirmedIndex }
        });
        luuTaiKhoanHienTai(capNhat);
        hienThongBao('✅ ĐÃ LƯU NHÂN VẬT', `Nhân vật mặc định: ${NHAN_VAT[confirmedIndex].ten}`, 'success');
      } catch (err) {
        hienThongBao('⚠️ LỖI', err.message, 'error');
      }
    }
  });

  btnExitSelect?.addEventListener('click', () => {
    playClickSfx();
    tempSelectedIndex = confirmedIndex;
    showScreen(homeScreen);
  });

  btnSettings?.addEventListener('click', () => {
    playClickSfx();
    renderAudioButtons();
    showScreen(settingsScreen);
  });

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

  btnIndividual?.addEventListener('click', () => {
    playClickSfx();
    localStorage.setItem('selectedCharacterIndex', String(confirmedIndex));
    window.location.href = 'phong_cho.html';
  });

  btnTeam?.addEventListener('click', () => {
    playClickSfx();
    localStorage.setItem('selectedCharacterIndex', String(confirmedIndex));
    window.location.href = 'dau_doi.html';
  });

  async function taiTrangLichSu() {
    const user = layTaiKhoanHienTai();
    const tbodyCaNhan = document.getElementById('lich-su-ca-nhan-body');
    const tbodyMayChu = document.getElementById('lich-su-may-chu-body');

    const renderRows = (rows, targetEl) => {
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
    };

    try {
      if (user && user.maTaiKhoan) {
        const caNhan = await goiApi(`/api/lich-su/tai-khoan/${user.maTaiKhoan}`);
        renderRows(caNhan, tbodyCaNhan);
      } else if (tbodyCaNhan) {
        tbodyCaNhan.innerHTML = `<tr><td colspan="6" style="text-align:center;padding:20px"><a href="dang_nhap.html">Đăng nhập</a> để xem.</td></tr>`;
      }
      const ganDay = await goiApi('/api/lich-su/gan-day');
      renderRows(ganDay, tbodyMayChu);
    } catch (err) {
      hienThongBao('⚠️ LỖI TẢI LỊCH SỬ', err.message, 'error');
    }
  }
});
