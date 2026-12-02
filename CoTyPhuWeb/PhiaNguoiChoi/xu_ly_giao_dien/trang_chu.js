// =====================================================================
// TỶ PHÚ ĐẤT VIỆT 3D - trang_chu.js (Xử lý Sảnh Trang Chủ & Lịch Sử Chơi)
// =====================================================================

document.addEventListener('DOMContentLoaded', async () => {
  const {
    NHAN_VAT,
    layTaiKhoanHienTai,
    luuTaiKhoanHienTai,
    dungThanhDieuHuong,
    goiApi,
    dinhDangXu,
    dinhDangTienBanCo,
    hienThongBao
  } = window.KetNoiMayChu;

  const isLichSuPage = !!document.getElementById('lich-su-page-root');
  dungThanhDieuHuong(isLichSuPage ? 'lich_su_choi' : 'trang_chu');

  if (isLichSuPage) {
    await taiTrangLichSu();
    return;
  }

  // Render 4 nhân vật đại diện trên Trang Chủ
  const deckEl = document.getElementById('hero-mascot-deck');
  const tk = layTaiKhoanHienTai();
  if (deckEl) {
    const curNv = tk ? tk.nhanVatMacDinh : 0;
    deckEl.innerHTML = NHAN_VAT.map((nv, idx) => `
      <div class="mascot-mini-card ${idx === curNv ? 'selected' : ''}" data-chon-nv="${idx}">
        <img src="${nv.anh}" alt="${nv.ten}" class="mascot-mini-img">
        <div class="mascot-mini-info">
          <strong>${nv.bieuTuong} ${nv.ten}</strong>
          <span>${nv.danhHieu}</span>
        </div>
      </div>
    `).join('');

    deckEl.querySelectorAll('[data-chon-nv]').forEach(card => {
      card.addEventListener('click', async () => {
        const nvIdx = parseInt(card.getAttribute('data-chon-nv'), 10) || 0;
        localStorage.setItem('selectedCharacterIndex', String(nvIdx));
        const hienTai = layTaiKhoanHienTai();
        if (!hienTai) {
          deckEl.querySelectorAll('[data-chon-nv]').forEach(c => c.classList.remove('selected'));
          card.classList.add('selected');
          hienThongBao('🎭 ĐÃ CHỌN TẠM THỜI', `${NHAN_VAT[nvIdx].ten} (Đăng nhập để lưu vào tài khoản)`, 'info');
          return;
        }
        try {
          const capNhat = await goiApi(`/api/tai-khoan/${hienTai.maTaiKhoan}/nhan-vat`, {
            method: 'PUT',
            body: { nhanVat: nvIdx }
          });
          luuTaiKhoanHienTai(capNhat);
          deckEl.querySelectorAll('[data-chon-nv]').forEach(c => c.classList.remove('selected'));
          card.classList.add('selected');
          hienThongBao('✅ ĐÃ CHỌN NHÂN VẬT', `Nhân vật mặc định: ${NHAN_VAT[nvIdx].ten}`, 'success');
        } catch (err) {
          hienThongBao('⚠️ LỖI', err.message, 'error');
        }
      });
    });
  }

  // Cài đặt âm thanh BGM & SFX (Web Audio API)
  const modalCaiDat = document.getElementById('modal-cai-dat-am-thanh');
  const btnMoCaiDat = document.getElementById('btn-mo-cai-dat');
  const btnDongCaiDat = document.getElementById('btn-dong-cai-dat');
  const btnToggleMusic = document.getElementById('btn-toggle-music');
  const btnToggleSfx = document.getElementById('btn-toggle-sfx');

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

  renderAudioButtons();
  document.addEventListener('pointerdown', () => {
    ensureAudioContext();
    updateBgmLoop();
  }, { once: true });

  btnMoCaiDat?.addEventListener('click', () => {
    playClickSfx();
    renderAudioButtons();
    modalCaiDat?.classList.add('active');
  });

  btnDongCaiDat?.addEventListener('click', () => {
    playClickSfx();
    modalCaiDat?.classList.remove('active');
  });

  modalCaiDat?.addEventListener('click', (e) => {
    if (e.target === modalCaiDat) {
      modalCaiDat.classList.remove('active');
    }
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

  // Nút Chơi Nhanh 1 Chạm với Máy (tự động tạo phòng + 3 Bot và vào thẳng bàn cờ 3D)
  const btnChoiNhanh = document.getElementById('btn-choi-nhanh-bot');
  if (btnChoiNhanh) {
    btnChoiNhanh.addEventListener('click', async () => {
      const user = layTaiKhoanHienTai();
      if (!user) {
        window.location.href = 'ban_co.html?cheDo=offline';
        return;
      }
      btnChoiNhanh.disabled = true;
      try {
        const phong = await goiApi('/api/phong/tao', {
          method: 'POST',
          body: {
            maTaiKhoan: user.maTaiKhoan,
            tenHienThi: user.hoTen,
            tenPhong: `Hành Trình Di Sản • ${user.hoTen}`,
            soNguoiToiDa: 4,
            mucCuocXu: 500,
            vonKhoiDiem: 15000,
            thoiGianTranPhut: 20,
            choPhepBot: true,
            nhanVat: user.nhanVatMacDinh
          }
        });
        await goiApi('/api/van-choi/bat-dau', {
          method: 'POST',
          body: { maCode: phong.maCode, tuDongThemBot: true }
        });
        window.location.href = `ban_co.html?phong=${encodeURIComponent(phong.maCode)}`;
      } catch (err) {
        btnChoiNhanh.disabled = false;
        hienThongBao('⚠️ LỖI KHỞI TẠO', err.message, 'error');
      }
    });
  }

  // Tải Bảng Xếp Hạng Tỷ Phú & Phòng Đang Mở
  try {
    const data = await goiApi('/api/trang-chu/tong-quan');
    renderPhongDangMo(data.phongDangMo || []);
    renderBangXepHang(data.bangXepHang || []);
  } catch (_) {}

  function renderPhongDangMo(dsPhong) {
    const el = document.getElementById('home-rooms-list');
    if (!el) return;
    if (!dsPhong.length) {
      el.innerHTML = `<div class="empty-box">Chưa có phòng chờ nào. Hãy bấm <strong>Tạo Phòng Mới</strong> hoặc <strong>Chơi Ngay Với Máy</strong>!</div>`;
      return;
    }
    el.innerHTML = dsPhong.slice(0, 5).map(p => `
      <div class="quick-room-row">
        <div>
          <strong style="font-size:15px">${p.coMatKhau ? '🔒 ' : '🚪 '}${p.tenPhong}</strong>
          <div style="font-size:12px;color:#6e5f50;font-weight:700;margin-top:2px">
            Mã: <b>${p.maCode}</b> • Chủ phòng: ${p.tenChuPhong} • Cược: ${dinhDangXu(p.mucCuocXu)}
          </div>
        </div>
        <div style="display:flex;align-items:center;gap:10px">
          <span style="font-weight:900;font-size:13px;color:#0369a1">${p.soNguoiHienTai}/${p.soNguoiToiDa} 👤</span>
          <a href="${p.trangThai === 'CHO' ? `phong_cho.html?phong=${p.maCode}` : `ban_co.html?phong=${p.maCode}`}" class="ctp-btn ctp-btn-blue ctp-btn-sm">
            ${p.trangThai === 'CHO' ? 'VÀO' : 'XEM'}
          </a>
        </div>
      </div>
    `).join('');
  }

  function renderBangXepHang(dsTop) {
    const el = document.getElementById('home-leaderboard-list');
    if (!el) return;
    if (!dsTop.length) {
      el.innerHTML = `<div class="empty-box">Chưa có dữ liệu xếp hạng.</div>`;
      return;
    }
    el.innerHTML = dsTop.map((u, idx) => {
      const nv = NHAN_VAT[u.nhanVatMacDinh] || NHAN_VAT[0];
      const rankCls = idx === 0 ? 'top-1' : (idx === 1 ? 'top-2' : (idx === 2 ? 'top-3' : ''));
      return `
        <div class="leader-row">
          <div style="display:flex;align-items:center;gap:10px">
            <span class="leader-rank ${rankCls}">${idx + 1}</span>
            <img src="${nv.anh}" alt="${nv.ten}" style="width:36px;height:36px;border-radius:50%;object-fit:cover;object-position:50% 15%">
            <div>
              <strong style="font-size:14px">${u.hoTen}</strong>
              <div style="font-size:11.5px;color:#6e5f50;font-weight:700">Thắng ${u.soTranThang}/${u.soTranChoi} trận</div>
            </div>
          </div>
          <span style="font-weight:900;color:#b45309;font-size:14px">🪙 ${Number(u.soDuXu || 0).toLocaleString('vi-VN')}</span>
        </div>
      `;
    }).join('');
  }

  async function taiTrangLichSu() {
    const user = layTaiKhoanHienTai();
    const tbodyCaNhan = document.getElementById('lich-su-ca-nhan-body');
    const tbodyMayChu = document.getElementById('lich-su-may-chu-body');

    const renderRows = (rows, targetEl) => {
      if (!targetEl) return;
      if (!rows || !rows.length) {
        targetEl.innerHTML = `<tr><td colspan="6" style="text-align:center;padding:24px;color:#6e5f50">Chưa có ván đấu nào được ghi nhận.</td></tr>`;
        return;
      }
      targetEl.innerHTML = rows.map(r => {
        const nv = NHAN_VAT[r.nhanVat] || NHAN_VAT[0];
        const kqCls = (r.ketQua || '').toLowerCase();
        const kqNhan = r.ketQua === 'THANG' ? '🏆 Chiến thắng' : (r.ketQua === 'PHA_SAN' ? '💀 Phá sản' : '🏳️ Về sau');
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
        tbodyCaNhan.innerHTML = `<tr><td colspan="6" style="text-align:center;padding:20px">Vui lòng <a href="dang_nhap.html">đăng nhập</a> để xem lịch sử cá nhân.</td></tr>`;
      }
      const ganDay = await goiApi('/api/lich-su/gan-day');
      renderRows(ganDay, tbodyMayChu);
    } catch (err) {
      hienThongBao('⚠️ LỖI TẢI LỊCH SỬ', err.message, 'error');
    }
  }
});
