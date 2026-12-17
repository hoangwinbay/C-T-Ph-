package com.cotyphu.controller;

import com.cotyphu.dao.LichSuDAO;
import com.cotyphu.dao.PhongDAO;
import com.cotyphu.dao.TaiKhoanDAO;
import com.cotyphu.dao.VanChoiDAO;
import com.cotyphu.model.DiaDanh;
import com.cotyphu.model.PhongChoi;
import com.cotyphu.model.TaiKhoan;
import com.cotyphu.websocket.XuLyWebSocket;
import org.springframework.stereotype.Controller;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.ResponseBody;

import java.util.List;
import java.util.Map;

@Controller
public class TrangChuController {

    private final TaiKhoanDAO taiKhoanDAO;
    private final PhongDAO phongDAO;
    private final VanChoiDAO vanChoiDAO;
    private final LichSuDAO lichSuDAO;

    public TrangChuController(TaiKhoanDAO taiKhoanDAO, PhongDAO phongDAO, VanChoiDAO vanChoiDAO, LichSuDAO lichSuDAO) {
        this.taiKhoanDAO = taiKhoanDAO;
        this.phongDAO = phongDAO;
        this.vanChoiDAO = vanChoiDAO;
        this.lichSuDAO = lichSuDAO;
    }

    @GetMapping({"/", "/index.html"})
    public String hienThiTrangDangNhap() {
        return "forward:/giao_dien/dang_nhap.html";
    }

    @GetMapping("/api/trang-chu/tong-quan")
    @ResponseBody
    public Map<String, Object> layTongQuan() {
        List<TaiKhoan> top = taiKhoanDAO.layBangXepHangTyPhu(8).stream()
                .map(TaiKhoanController::anMatKhau)
                .toList();
        List<PhongChoi> phong = phongDAO.layDanhSachPhongHoatDong().stream()
                .map(XuLyWebSocket::anMatKhauPhong)
                .toList();
        return Map.of(
                "bangXepHang", top,
                "phongDangMo", phong,
                "lichSuGanDay", lichSuDAO.layLichSuToanMayChu(8),
                "tongSoDiaDanh", 40
        );
    }

    @GetMapping("/api/trang-chu/dia-danh")
    @ResponseBody
    public List<DiaDanh> layDanhSachDiaDanh() {
        return vanChoiDAO.layTatCaDiaDanh();
    }

    @GetMapping("/api/am-thanh-nhan-vat")
    @ResponseBody
    public Map<Integer, Map<String, String>> layAmThanhNhanVat() {
        return taiKhoanDAO.layTatCaAmThanhNhanVat();
    }
}
