package com.cotyphu.controller;

import com.cotyphu.dao.BanBeDAO;
import com.cotyphu.dao.TaiKhoanDAO;
import com.cotyphu.model.TaiKhoan;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.*;

import java.util.List;
import java.util.Map;
import java.util.Optional;

@RestController
@RequestMapping("/api/ban-be")
public class BanBeController {

    private final BanBeDAO banBeDAO;
    private final TaiKhoanDAO taiKhoanDAO;

    public BanBeController(BanBeDAO banBeDAO, TaiKhoanDAO taiKhoanDAO) {
        this.banBeDAO = banBeDAO;
        this.taiKhoanDAO = taiKhoanDAO;
    }

    @GetMapping("/{maTaiKhoan}")
    public ResponseEntity<?> layTongQuanBanBe(@PathVariable int maTaiKhoan) {
        return ResponseEntity.ok(banBeDAO.layTongQuanBanBe(maTaiKhoan));
    }

    @GetMapping("/tim")
    public ResponseEntity<List<Map<String, Object>>> timNguoiChoi(
            @RequestParam(defaultValue = "") String q,
            @RequestParam int maTaiKhoan) {
        return ResponseEntity.ok(banBeDAO.timNguoiChoi(q, maTaiKhoan));
    }

    @PostMapping("/gui-loi-moi")
    public ResponseEntity<?> guiLoiMoiKetBan(@RequestBody Map<String, Object> body) {
        int maNguoiGui = ((Number) body.getOrDefault("maNguoiGui", 0)).intValue();
        int maNguoiNhan = body.get("maNguoiNhan") instanceof Number n ? n.intValue() : 0;

        if (maNguoiNhan <= 0 && body.get("tenDangNhap") != null) {
            String tenDangNhap = String.valueOf(body.get("tenDangNhap")).trim();
            Optional<TaiKhoan> target = taiKhoanDAO.timTheoTenDangNhap(tenDangNhap);
            if (target.isEmpty()) {
                return ResponseEntity.badRequest().body(Map.of("loi", "Không tìm thấy người chơi có tên đăng nhập này."));
            }
            maNguoiNhan = target.get().getMaTaiKhoan();
        }

        try {
            String thongBao = banBeDAO.guiLoiMoiKetBan(maNguoiGui, maNguoiNhan);
            return ResponseEntity.ok(Map.of("thongBao", thongBao));
        } catch (Exception e) {
            return ResponseEntity.badRequest().body(Map.of("loi", e.getMessage()));
        }
    }

    @PostMapping("/phan-hoi")
    public ResponseEntity<?> phanHoiLoiMoi(@RequestBody Map<String, Object> body) {
        int maKetBan = ((Number) body.getOrDefault("maKetBan", 0)).intValue();
        int maTaiKhoan = ((Number) body.getOrDefault("maTaiKhoan", 0)).intValue();
        boolean chapNhan = Boolean.TRUE.equals(body.get("chapNhan"));

        try {
            banBeDAO.phanHoiLoiMoi(maKetBan, maTaiKhoan, chapNhan);
            String msg = chapNhan ? "Đã đồng ý kết bạn!" : "Đã từ chối lời mời.";
            return ResponseEntity.ok(Map.of("thongBao", msg));
        } catch (Exception e) {
            return ResponseEntity.badRequest().body(Map.of("loi", e.getMessage()));
        }
    }

    @DeleteMapping("/{maTaiKhoan}/{maBanBe}")
    public ResponseEntity<?> huyKetBan(@PathVariable int maTaiKhoan, @PathVariable int maBanBe) {
        banBeDAO.huyKetBan(maTaiKhoan, maBanBe);
        return ResponseEntity.ok(Map.of("thongBao", "Đã xóa khỏi danh sách bạn bè."));
    }

    @PostMapping("/moi-phong")
    public ResponseEntity<?> moiVaoPhong(@RequestBody Map<String, Object> body) {
        int maNguoiMoi = ((Number) body.getOrDefault("maNguoiMoi", 0)).intValue();
        int maNguoiNhan = ((Number) body.getOrDefault("maNguoiNhan", 0)).intValue();
        String maCode = String.valueOf(body.getOrDefault("maCode", "")).trim().toUpperCase();
        String loaiPhong = String.valueOf(body.getOrDefault("loaiPhong", "DON")).trim().toUpperCase();

        if (maNguoiMoi <= 0 || maNguoiNhan <= 0 || maCode.isEmpty()) {
            return ResponseEntity.badRequest().body(Map.of("loi", "Thiếu thông tin phòng hoặc người nhận."));
        }
        if (!banBeDAO.laBanBe(maNguoiMoi, maNguoiNhan)) {
            return ResponseEntity.badRequest().body(Map.of("loi", "Chỉ có thể mời người đã kết bạn."));
        }

        Optional<TaiKhoan> nguoiMoiOpt = taiKhoanDAO.timTheoMa(maNguoiMoi);
        if (nguoiMoiOpt.isEmpty()) {
            return ResponseEntity.badRequest().body(Map.of("loi", "Không tìm thấy tài khoản người mời."));
        }

        String tenNguoiMoi = nguoiMoiOpt.get().getHoTen();
        banBeDAO.guiLoiMoiPhong(maNguoiMoi, tenNguoiMoi, maNguoiNhan, maCode, loaiPhong);
        return ResponseEntity.ok(Map.of("thongBao", "Đã gửi lời mời vào phòng " + maCode + "!"));
    }

    @GetMapping("/loi-moi-phong/{maTaiKhoan}")
    public ResponseEntity<List<Map<String, Object>>> layLoiMoiPhong(@PathVariable int maTaiKhoan) {
        return ResponseEntity.ok(banBeDAO.layLoiMoiPhongDangCho(maTaiKhoan));
    }

    @PostMapping("/loi-moi-phong/{maLoiMoi}/xu-ly")
    public ResponseEntity<?> xuLyLoiMoiPhong(@PathVariable int maLoiMoi, @RequestBody Map<String, Object> body) {
        int maTaiKhoan = ((Number) body.getOrDefault("maTaiKhoan", 0)).intValue();
        banBeDAO.danhDauDaXuLyLoiMoi(maLoiMoi, maTaiKhoan);
        return ResponseEntity.ok(Map.of("ok", true));
    }
}
