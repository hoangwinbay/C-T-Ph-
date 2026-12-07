package com.cotyphu.controller;

import com.cotyphu.dao.BanBeDAO;
import com.cotyphu.dao.TaiKhoanDAO;
import com.cotyphu.model.TaiKhoan;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.*;

import java.time.LocalTime;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.Collections;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;
import java.util.Optional;
import java.util.concurrent.ConcurrentHashMap;
import java.util.concurrent.atomic.AtomicLong;

@RestController
@RequestMapping("/api/ban-be")
public class BanBeController {

    private static final long NGUONG_HOAT_DONG_MS = 20_000L;
    private static final int TOI_DA_TIN_NHAN = 80;
    private static final DateTimeFormatter GIO_FMT = DateTimeFormatter.ofPattern("HH:mm");

    private final BanBeDAO banBeDAO;
    private final TaiKhoanDAO taiKhoanDAO;
    private final ConcurrentHashMap<Integer, Long> hoatDongGanNhat = new ConcurrentHashMap<>();
    // shortcut: lưu hội thoại bạn bè trong bộ nhớ (tối đa 80 tin/cặp), nâng cấp lên bảng CSDL khi cần giữ lịch sử qua restart server
    private final ConcurrentHashMap<String, List<Map<String, Object>>> hoiThoaiBanBe = new ConcurrentHashMap<>();
    private final AtomicLong seqId = new AtomicLong(1);

    public BanBeController(BanBeDAO banBeDAO, TaiKhoanDAO taiKhoanDAO) {
        this.banBeDAO = banBeDAO;
        this.taiKhoanDAO = taiKhoanDAO;
    }

    private void danhDauHoatDong(int maTaiKhoan) {
        if (maTaiKhoan > 0) {
            hoatDongGanNhat.put(maTaiKhoan, System.currentTimeMillis());
        }
    }

    private boolean dangHoatDong(int maTaiKhoan) {
        Long last = hoatDongGanNhat.get(maTaiKhoan);
        return last != null && (System.currentTimeMillis() - last) <= NGUONG_HOAT_DONG_MS;
    }

    private String khoaHoiThoai(int a, int b) {
        return Math.min(a, b) + ":" + Math.max(a, b);
    }

    @GetMapping("/{maTaiKhoan}")
    public ResponseEntity<?> layTongQuanBanBe(@PathVariable int maTaiKhoan) {
        danhDauHoatDong(maTaiKhoan);
        Map<String, Object> data = banBeDAO.layTongQuanBanBe(maTaiKhoan);
        Object rawBanBe = data.get("banBe");
        if (rawBanBe instanceof List<?> list) {
            for (Object item : list) {
                if (item instanceof Map<?, ?> rawMap) {
                    @SuppressWarnings("unchecked")
                    Map<String, Object> f = (Map<String, Object>) rawMap;
                    int id = f.get("maTaiKhoan") instanceof Number n ? n.intValue() : 0;
                    f.put("dangHoatDong", dangHoatDong(id));
                }
            }
        }
        return ResponseEntity.ok(data);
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
        danhDauHoatDong(maTaiKhoan);
        return ResponseEntity.ok(banBeDAO.layLoiMoiPhongDangCho(maTaiKhoan));
    }

    @GetMapping("/tin-nhan/{maTaiKhoan}/{maBanBe}")
    public ResponseEntity<?> layTinNhanBanBe(@PathVariable int maTaiKhoan, @PathVariable int maBanBe) {
        danhDauHoatDong(maTaiKhoan);
        if (maTaiKhoan <= 0 || maBanBe <= 0 || !banBeDAO.laBanBe(maTaiKhoan, maBanBe)) {
            return ResponseEntity.badRequest().body(Map.of("loi", "Chỉ có thể xem tin nhắn với bạn bè."));
        }
        List<Map<String, Object>> list = hoiThoaiBanBe.get(khoaHoiThoai(maTaiKhoan, maBanBe));
        if (list == null) return ResponseEntity.ok(List.of());
        synchronized (list) {
            return ResponseEntity.ok(new ArrayList<>(list));
        }
    }

    @PostMapping("/tin-nhan")
    public ResponseEntity<?> guiTinNhanBanBe(@RequestBody Map<String, Object> body) {
        int maNguoiGui = body.get("maNguoiGui") instanceof Number n ? n.intValue() : 0;
        int maNguoiNhan = body.get("maNguoiNhan") instanceof Number n ? n.intValue() : 0;
        String noiDung = String.valueOf(body.getOrDefault("noiDung", "")).trim();
        danhDauHoatDong(maNguoiGui);

        if (maNguoiGui <= 0 || maNguoiNhan <= 0 || !banBeDAO.laBanBe(maNguoiGui, maNguoiNhan)) {
            return ResponseEntity.badRequest().body(Map.of("loi", "Chỉ có thể nhắn tin với bạn bè."));
        }
        if (noiDung.isEmpty()) {
            return ResponseEntity.badRequest().body(Map.of("loi", "Nội dung tin nhắn không được để trống."));
        }
        if (noiDung.length() > 300) {
            noiDung = noiDung.substring(0, 300);
        }

        String tenNguoiGui = taiKhoanDAO.timTheoMa(maNguoiGui)
                .map(TaiKhoan::getHoTen)
                .orElse("Người chơi");

        Map<String, Object> msg = new LinkedHashMap<>();
        msg.put("id", seqId.getAndIncrement());
        msg.put("maNguoiGui", maNguoiGui);
        msg.put("tenNguoiGui", tenNguoiGui);
        msg.put("noiDung", noiDung);
        msg.put("thoiGian", LocalTime.now().format(GIO_FMT));

        List<Map<String, Object>> list = hoiThoaiBanBe.computeIfAbsent(
                khoaHoiThoai(maNguoiGui, maNguoiNhan),
                k -> Collections.synchronizedList(new ArrayList<>())
        );
        synchronized (list) {
            list.add(msg);
            if (list.size() > TOI_DA_TIN_NHAN) {
                list.remove(0);
            }
        }
        return ResponseEntity.ok(msg);
    }

    @PostMapping("/loi-moi-phong/{maLoiMoi}/xu-ly")
    public ResponseEntity<?> xuLyLoiMoiPhong(@PathVariable int maLoiMoi, @RequestBody Map<String, Object> body) {
        int maTaiKhoan = ((Number) body.getOrDefault("maTaiKhoan", 0)).intValue();
        banBeDAO.danhDauDaXuLyLoiMoi(maLoiMoi, maTaiKhoan);
        return ResponseEntity.ok(Map.of("ok", true));
    }
}
