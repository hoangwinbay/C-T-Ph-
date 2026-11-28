package com.cotyphu.controller;

import com.cotyphu.dao.TaiKhoanDAO;
import com.cotyphu.model.TaiKhoan;
import org.springframework.http.HttpStatus;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.*;

import java.util.Map;
import java.util.Optional;

@RestController
@RequestMapping("/api/tai-khoan")
public class TaiKhoanController {

    private final TaiKhoanDAO taiKhoanDAO;

    public TaiKhoanController(TaiKhoanDAO taiKhoanDAO) {
        this.taiKhoanDAO = taiKhoanDAO;
    }

    @PostMapping("/dang-ky")
    public ResponseEntity<?> dangKy(@RequestBody Map<String, Object> body) {
        String tenDangNhap = String.valueOf(body.getOrDefault("tenDangNhap", "")).trim();
        String matKhau = String.valueOf(body.getOrDefault("matKhau", ""));
        String hoTen = String.valueOf(body.getOrDefault("hoTen", "")).trim();
        String email = String.valueOf(body.getOrDefault("email", "")).trim();
        int nhanVat = ((Number) body.getOrDefault("nhanVat", 0)).intValue();

        if (!tenDangNhap.matches("^[a-zA-Z0-9_]{3,30}$")) {
            return ResponseEntity.badRequest().body(Map.of("loi", "Tên đăng nhập phải từ 3–30 ký tự (chữ cái, số hoặc dấu gạch dưới)."));
        }
        if (matKhau.length() < 4 || matKhau.length() > 64) {
            return ResponseEntity.badRequest().body(Map.of("loi", "Mật khẩu phải từ 4 đến 64 ký tự."));
        }
        if (taiKhoanDAO.timTheoTenDangNhap(tenDangNhap).isPresent()) {
            return ResponseEntity.status(HttpStatus.CONFLICT).body(Map.of("loi", "Tên đăng nhập đã tồn tại, vui lòng chọn tên khác."));
        }

        TaiKhoan tk = taiKhoanDAO.dangKy(tenDangNhap, matKhau, hoTen, email, nhanVat);
        return ResponseEntity.ok(anMatKhau(tk));
    }

    @PostMapping("/dang-nhap")
    public ResponseEntity<?> dangNhap(@RequestBody Map<String, Object> body) {
        String tenDangNhap = String.valueOf(body.getOrDefault("tenDangNhap", "")).trim();
        String matKhau = String.valueOf(body.getOrDefault("matKhau", ""));

        if (tenDangNhap.isEmpty() || matKhau.isEmpty()) {
            return ResponseEntity.badRequest().body(Map.of("loi", "Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu."));
        }

        Optional<TaiKhoan> opt = taiKhoanDAO.xacThucDangNhap(tenDangNhap, matKhau);
        if (opt.isEmpty()) {
            return ResponseEntity.status(HttpStatus.UNAUTHORIZED).body(Map.of("loi", "Sai tên đăng nhập hoặc mật khẩu!"));
        }
        return ResponseEntity.ok(anMatKhau(opt.get()));
    }

    @GetMapping("/{maTaiKhoan}")
    public ResponseEntity<?> layThongTin(@PathVariable int maTaiKhoan) {
        return taiKhoanDAO.timTheoMa(maTaiKhoan)
                .<ResponseEntity<?>>map(tk -> ResponseEntity.ok(anMatKhau(tk)))
                .orElseGet(() -> ResponseEntity.status(HttpStatus.NOT_FOUND).body(Map.of("loi", "Không tìm thấy tài khoản")));
    }

    @PutMapping("/{maTaiKhoan}/nhan-vat")
    public ResponseEntity<?> doiNhanVat(@PathVariable int maTaiKhoan, @RequestBody Map<String, Object> body) {
        int nhanVat = ((Number) body.getOrDefault("nhanVat", 0)).intValue();
        taiKhoanDAO.capNhatNhanVat(maTaiKhoan, nhanVat);
        return layThongTin(maTaiKhoan);
    }

    public static TaiKhoan anMatKhau(TaiKhoan goc) {
        TaiKhoan safe = new TaiKhoan();
        safe.setMaTaiKhoan(goc.getMaTaiKhoan());
        safe.setTenDangNhap(goc.getTenDangNhap());
        safe.setMatKhauHash(null);
        safe.setHoTen(goc.getHoTen());
        safe.setEmail(goc.getEmail());
        safe.setNhanVatMacDinh(goc.getNhanVatMacDinh());
        safe.setSoDuXu(goc.getSoDuXu());
        safe.setSoTranThang(goc.getSoTranThang());
        safe.setSoTranChoi(goc.getSoTranChoi());
        safe.setNgayDiemDanh(goc.getNgayDiemDanh());
        safe.setTrangThai(goc.getTrangThai());
        safe.setNgayTao(goc.getNgayTao());
        return safe;
    }
}
