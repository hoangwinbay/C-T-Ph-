// =====================================================================
// TỶ PHÚ ĐẤT VIỆT 3D - dau_doi.js (Phòng Đấu Đội 2v2: 1&3 vs 2&4)
// =====================================================================

document.addEventListener('DOMContentLoaded', () => {
  const {
    NHAN_VAT,
    layTaiKhoanHienTai,
    luuTaiKhoanHienTai,
    dungThanhDieuHuong,
    goiApi,
    hienThongBao
  } = window.KetNoiMayChu;

  dungThanhDieuHuong('dau_doi');

  const btnToggleAi = document.getElementById('btn-toggle-ai');
  const btnGetStart = document.getElementById('btn-get-start');
  const btnExit = document.getElementById('btn-exit');
  const playerSlots = document.querySelectorAll('.player-slot');

  const tkHienTai = layTaiKhoanHienTai();
  const savedChar = localStorage.getItem('selectedCharacterIndex');
  const initialRaw = (tkHienTai && typeof tkHienTai.nhanVatMacDinh === 'number')
    ? tkHienTai.nhanVatMacDinh
    : (savedChar !== null ? parseInt(savedChar, 10) : 0);

  let player1CharIndex = Number.isNaN(initialRaw)
    ? 0
    : ((initialRaw % NHAN_VAT.length) + NHAN_VAT.length) % NHAN_VAT.length;

  let aiEnabled = true;

  function renderTeamCharacters() {
    const remainingIndices = [0, 1, 2, 3].filter((idx) => idx !== player1CharIndex);
    const assignedMap = {
      1: player1CharIndex,
      2: remainingIndices[0],
      3: remainingIndices[1],
      4: remainingIndices[2]
    };

    [1, 2, 3, 4].forEach((slotNum) => {
      const nv = NHAN_VAT[assignedMap[slotNum]] || NHAN_VAT[0];
      const imgEl = document.getElementById(`avatar-${slotNum}`);
      const nameEl = document.getElementById(`char-name-${slotNum}`);
      if (imgEl) {
        imgEl.src = nv.chanDung || nv.anh;
        imgEl.alt = nv.ten;
      }
      if (nameEl) {
        nameEl.textContent = nv.ten;
      }
    });

    localStorage.setItem('selectedCharacterIndex', String(player1CharIndex));
  }

  function updateSlotRoles() {
    playerSlots.forEach((slot) => {
      const playerNum = slot.getAttribute('data-player');
      const label = slot.querySelector('.slot-label');
      if (label) {
        label.textContent = playerNum === '1' ? 'Player' : (aiEnabled ? 'AI' : 'Player');
      }
    });
  }

  renderTeamCharacters();
  updateSlotRoles();

  const slot1 = document.querySelector('.player-slot[data-player="1"]');
  slot1?.addEventListener('click', async () => {
    player1CharIndex = (player1CharIndex + 1) % NHAN_VAT.length;
    renderTeamCharacters();
    const tk = layTaiKhoanHienTai();
    if (tk && tk.maTaiKhoan) {
      try {
        const capNhat = await goiApi(`/api/tai-khoan/${tk.maTaiKhoan}/nhan-vat`, {
          method: 'PUT',
          body: { nhanVat: player1CharIndex }
        });
        luuTaiKhoanHienTai(capNhat);
      } catch (err) {
        hienThongBao('⚠️ LỖI', err.message, 'error');
      }
    }
  });

  btnToggleAi?.addEventListener('click', () => {
    aiEnabled = !aiEnabled;
    btnToggleAi.classList.toggle('active', aiEnabled);
    updateSlotRoles();
  });

  btnGetStart?.addEventListener('click', () => {
    window.location.href = `ban_co.html?cheDo=dau_doi&ai=${aiEnabled ? 1 : 0}&p1=${player1CharIndex}`;
  });

  btnExit?.addEventListener('click', () => {
    window.location.href = 'trang_chu.html';
  });
});
