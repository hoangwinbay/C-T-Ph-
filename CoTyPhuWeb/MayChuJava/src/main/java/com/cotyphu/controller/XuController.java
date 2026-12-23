package com.cotyphu.controller;

import com.cotyphu.dao.TaiKhoanDAO;
import com.cotyphu.dao.XuDAO;
import com.cotyphu.model.TaiKhoan;
import com.cotyphu.websocket.XacThucWebSocket;
import jakarta.servlet.http.HttpServletRequest;
import org.springframework.http.HttpStatus;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.*;

import java.time.LocalDate;
import java.util.List;
import java.util.Map;
import java.util.Optional;

@RestController
@RequestMapping("/api/xu")
public class XuController {

    private final XuDAO xuDAO;
    private final TaiKhoanDAO taiKhoanDAO;
    private final XacThucWebSocket xacThucWebSocket;

    public XuController(XuDAO xuDAO, TaiKhoanDAO taiKhoanDAO, XacThucWebSocket xacThucWebSocket) {
        this.xuDAO = xuDAO;
        this.taiKhoanDAO = taiKhoanDAO;
        this.xacThucWebSocket = xacThucWebSocket;
    }

    @GetMapping("/{maTaiKhoan}")
    public ResponseEntity<?> layViXu(@PathVariable int maTaiKhoan) {
        Optional<TaiKhoan> opt = taiKhoanDAO.timTheoMa(maTaiKhoan);
        if (opt.isEmpty()) {
            return ResponseEntity.status(HttpStatus.NOT_FOUND).body(Map.of("loi", "Không tìm thấy tài khoản"));
        }
        TaiKhoan tk = opt.get();
        boolean daDiemDanh = LocalDate.now().equals(tk.getNgayDiemDanh());
        return ResponseEntity.ok(Map.of(
                "maTaiKhoan", tk.getMaTaiKhoan(),
                "hoTen", tk.getHoTen(),
                "soDuXu", tk.getSoDuXu(),
                "daDiemDanhHomNay", daDiemDanh,
                "giaoDich", xuDAO.layLichSuGiaoDich(maTaiKhoan, 30)
        ));
    }

    @PostMapping("/diem-danh")
    public ResponseEntity<?> diemDanh(@RequestBody Map<String, Object> body) {
        int maTaiKhoan = ((Number) body.getOrDefault("maTaiKhoan", 0)).intValue();
        try {
            long soDuMoi = xuDAO.diemDanhHangNgay(maTaiKhoan);
            return ResponseEntity.ok(Map.of("soDuXu", soDuMoi, "thongBao", "Điểm danh thành công! +5,000 Xu"));
        } catch (Exception e) {
            return ResponseEntity.badRequest().body(Map.of("loi", e.getMessage()));
        }
    }

    @PostMapping("/nap-goi")
    public ResponseEntity<?> napGoiXu(@RequestBody Map<String, Object> body) {
        int maTaiKhoan = ((Number) body.getOrDefault("maTaiKhoan", 0)).intValue();
        String maGoi = String.valueOf(body.getOrDefault("maGoi", "GOI_KHOI_NGHIEP"));

        long soXu;
        String tenGoi;
        switch (maGoi) {
            case "GOI_DAI_GIA" -> {
                soXu = 50000L;
                tenGoi = "Nạp Gói Đại Gia Bất Động Sản (+50,000 Xu)";
            }
            case "GOI_TY_PHU" -> {
                soXu = 200000L;
                tenGoi = "Nạp Gói Tỷ Phú Di Sản (+200,000 Xu)";
            }
            default -> {
                soXu = 10000L;
                tenGoi = "Nạp Gói Khởi Nghiệp (+10,000 Xu)";
            }
        }

        try {
            long soDuMoi = xuDAO.thayDoiXu(maTaiKhoan, soXu, "NAP_XU", tenGoi);
            return ResponseEntity.ok(Map.of("soDuXu", soDuMoi, "thongBao", tenGoi));
        } catch (Exception e) {
            return ResponseEntity.badRequest().body(Map.of("loi", e.getMessage()));
        }
    }

    @GetMapping("/cua-hang-nhan-vat")
    public List<XuDAO.NhanVatCuaHang> layNhanVatCuaHang() {
        return xuDAO.layNhanVatCuaHang();
    }

    @PostMapping("/mua-nhan-vat")
    public ResponseEntity<?> muaNhanVat(@RequestBody Map<String, Object> body, HttpServletRequest request) {
        Integer maPhien = xacThucWebSocket.xacThucYeuCauHttp(request);
        if (maPhien == null) {
            return ResponseEntity.status(HttpStatus.UNAUTHORIZED).body(Map.of("loi", "Hãy đăng nhập lại để mua nhân vật."));
        }
        if (!(body.get("maTaiKhoan") instanceof Integer maTaiKhoan) || !maPhien.equals(maTaiKhoan)) {
            return ResponseEntity.status(HttpStatus.FORBIDDEN).body(Map.of("loi", "Phiên đăng nhập không khớp tài khoản mua."));
        }
        if (!(body.get("nhanVat") instanceof Integer nhanVat) || !TaiKhoanDAO.nhanVatTraPhi(nhanVat)) {
            return ResponseEntity.badRequest().body(Map.of("loi", "Thông tin mua nhân vật không hợp lệ."));
        }
        try {
            long soDuMoi = xuDAO.muaNhanVat(maTaiKhoan, nhanVat);
            List<Integer> nhanVatSoHuu = taiKhoanDAO.timTheoMa(maTaiKhoan)
                    .map(TaiKhoan::getNhanVatSoHuu)
                    .orElse(List.of(0, 1, 2, 3));
            return ResponseEntity.ok(Map.of(
                    "soDuXu", soDuMoi,
                    "nhanVatSoHuu", nhanVatSoHuu,
                    "thongBao", "Mua nhân vật thành công!"
            ));
        } catch (IllegalArgumentException | IllegalStateException e) {
            return ResponseEntity.badRequest().body(Map.of("loi", e.getMessage()));
        }
    }
}
