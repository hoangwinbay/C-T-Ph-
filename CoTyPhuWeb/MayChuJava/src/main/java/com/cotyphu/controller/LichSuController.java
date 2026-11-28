package com.cotyphu.controller;

import com.cotyphu.dao.LichSuDAO;
import com.cotyphu.model.LichSuChoi;
import org.springframework.web.bind.annotation.*;

import java.util.List;

@RestController
@RequestMapping("/api/lich-su")
public class LichSuController {

    private final LichSuDAO lichSuDAO;

    public LichSuController(LichSuDAO lichSuDAO) {
        this.lichSuDAO = lichSuDAO;
    }

    @GetMapping("/tai-khoan/{maTaiKhoan}")
    public List<LichSuChoi> lichSuCaNhan(@PathVariable int maTaiKhoan) {
        return lichSuDAO.layTheoTaiKhoan(maTaiKhoan, 50);
    }

    @GetMapping("/gan-day")
    public List<LichSuChoi> lichSuGanDay() {
        return lichSuDAO.layLichSuToanMayChu(30);
    }
}
