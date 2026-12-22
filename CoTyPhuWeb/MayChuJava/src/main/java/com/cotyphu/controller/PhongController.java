package com.cotyphu.controller;

import com.cotyphu.dao.PhongDAO;
import com.cotyphu.dao.TaiKhoanDAO;
import com.cotyphu.model.PhongChoi;
import com.cotyphu.model.TaiKhoan;
import com.cotyphu.websocket.XuLyWebSocket;
import org.springframework.http.HttpStatus;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.*;

import java.util.List;
import java.util.Map;
import java.util.Optional;

@RestController
@RequestMapping("/api/phong")
public class PhongController {

    private final PhongDAO phongDAO;
    private final TaiKhoanDAO taiKhoanDAO;
    private final XuLyWebSocket xuLyWebSocket;

    public PhongController(PhongDAO phongDAO, TaiKhoanDAO taiKhoanDAO, XuLyWebSocket xuLyWebSocket) {
        this.phongDAO = phongDAO;
        this.taiKhoanDAO = taiKhoanDAO;
        this.xuLyWebSocket = xuLyWebSocket;
    }

    private boolean duocDungNhanVat(Integer maPhien, Integer maTaiKhoan, int nhanVat) {
        return maPhien != null && maPhien.equals(maTaiKhoan) && taiKhoanDAO.daSoHuuNhanVat(maTaiKhoan, nhanVat);
    }

    private ResponseEntity<?> tuChoiNhanVat() {
        return ResponseEntity.status(HttpStatus.FORBIDDEN)
                .body(Map.of("loi", "Hãy đăng nhập đúng tài khoản đã mua nhân vật này."));
    }

    @GetMapping
    public List<PhongChoi> danhSachPhong() {
        return phongDAO.layDanhSachPhongHoatDong().stream()
                .map(XuLyWebSocket::anMatKhauPhong)
                .toList();
    }

    @GetMapping("/{maCode}")
    public ResponseEntity<?> chiTietPhong(@PathVariable String maCode) {
        return phongDAO.timTheoMaCode(maCode)
                .<ResponseEntity<?>>map(p -> ResponseEntity.ok(XuLyWebSocket.anMatKhauPhong(p)))
                .orElseGet(() -> ResponseEntity.status(HttpStatus.NOT_FOUND).body(Map.of("loi", "Không tìm thấy phòng " + maCode)));
    }

    @PostMapping("/tao")
    public ResponseEntity<?> taoPhong(@RequestBody Map<String, Object> body,
                                          @SessionAttribute(name = TaiKhoanController.TAI_KHOAN_PHIEN, required = false) Integer maPhien) {
        Integer maChuPhong = body.get("maTaiKhoan") instanceof Number n ? n.intValue() : null;
        String tenChuPhong = String.valueOf(body.getOrDefault("tenHienThi", "Tỷ Phú Khách")).trim();
        String tenPhong = String.valueOf(body.getOrDefault("tenPhong", "")).trim();
        String matKhau = body.get("matKhauPhong") != null ? String.valueOf(body.get("matKhauPhong")).trim() : null;
        int soNguoiToiDa = ((Number) body.getOrDefault("soNguoiToiDa", 4)).intValue();
        long mucCuocXu = ((Number) body.getOrDefault("mucCuocXu", 1000)).longValue();
        int vonKhoiDiem = ((Number) body.getOrDefault("vonKhoiDiem", 15000)).intValue();
        int thoiGianPhut = ((Number) body.getOrDefault("thoiGianTranPhut", 20)).intValue();
        boolean choPhepBot = !Boolean.FALSE.equals(body.get("choPhepBot"));
        boolean congBo = !Boolean.FALSE.equals(body.get("congBo"));
        String cheDoChoi = "DOI".equalsIgnoreCase(String.valueOf(body.getOrDefault("cheDoChoi", "DON"))) ? "DOI" : "DON";
        int nhanVat = ((Number) body.getOrDefault("nhanVat", 0)).intValue();

        if (mucCuocXu < 0) {
            return ResponseEntity.badRequest().body(Map.of("loi", "Mức cược Xu không hợp lệ."));
        }
        if (maChuPhong != null) {
            Optional<TaiKhoan> tkOpt = taiKhoanDAO.timTheoMa(maChuPhong);
            if (tkOpt.isPresent()) {
                TaiKhoan tk = tkOpt.get();
                if (tk.getSoDuXu() < mucCuocXu) {
                    return ResponseEntity.badRequest().body(Map.of("loi", "Số dư Ví Xu không đủ để tạo phòng với mức cược này!"));
                }
                tenChuPhong = tk.getHoTen();
            }
        }

        if (TaiKhoanDAO.nhanVatTraPhi(nhanVat) && !duocDungNhanVat(maPhien, maChuPhong, nhanVat)) {
            return tuChoiNhanVat();
        }
        PhongChoi moi = phongDAO.taoPhong(maChuPhong, tenChuPhong, tenPhong, matKhau,
                soNguoiToiDa, mucCuocXu, vonKhoiDiem, thoiGianPhut, choPhepBot, nhanVat, congBo, cheDoChoi);
        return ResponseEntity.ok(XuLyWebSocket.anMatKhauPhong(moi));
    }

    @PostMapping("/{maCode}/tham-gia")
    public ResponseEntity<?> thamGiaPhong(@PathVariable String maCode, @RequestBody Map<String, Object> body,
                                          @SessionAttribute(name = TaiKhoanController.TAI_KHOAN_PHIEN, required = false) Integer maPhien) {
        Optional<PhongChoi> opt = phongDAO.timTheoMaCode(maCode);
        if (opt.isEmpty()) {
            return ResponseEntity.status(HttpStatus.NOT_FOUND).body(Map.of("loi", "Mã phòng không tồn tại!"));
        }
        PhongChoi phong = opt.get();

        Integer maTaiKhoan = body.get("maTaiKhoan") instanceof Number n ? n.intValue() : null;
        boolean daTrongPhong = maTaiKhoan != null && phong.getDanhSachNguoiChoi().stream()
                .anyMatch(nc -> !nc.isLaBot() && maTaiKhoan.equals(nc.getMaTaiKhoan()));

        if (!daTrongPhong) {
            if (!"CHO".equalsIgnoreCase(phong.getTrangThai())) {
                return ResponseEntity.badRequest().body(Map.of("loi", "Phòng này đang trong trận đấu hoặc đã kết thúc!"));
            }
            if (phong.isCoMatKhau()) {
                String nhapMk = String.valueOf(body.getOrDefault("matKhauPhong", "")).trim();
                if (!nhapMk.equals(phong.getMatKhauPhong())) {
                    return ResponseEntity.status(HttpStatus.FORBIDDEN).body(Map.of("loi", "Mật khẩu phòng không chính xác!"));
                }
            }
            if (phong.getSoNguoiHienTai() >= phong.getSoNguoiToiDa()) {
                return ResponseEntity.badRequest().body(Map.of("loi", "Phòng đã đầy!"));
            }
            if (maTaiKhoan != null && phong.getMucCuocXu() > 0) {
                Optional<TaiKhoan> tkOpt = taiKhoanDAO.timTheoMa(maTaiKhoan);
                if (tkOpt.isPresent() && tkOpt.get().getSoDuXu() < phong.getMucCuocXu()) {
                    return ResponseEntity.badRequest().body(Map.of("loi", "Số dư Xu của bạn không đủ mức cược của phòng!"));
                }
            }
        }

        String tenHienThi = String.valueOf(body.getOrDefault("tenHienThi", "Người chơi")).trim();
        int nhanVat = ((Number) body.getOrDefault("nhanVat", 0)).intValue();
        if (maTaiKhoan != null) {
            Optional<TaiKhoan> tkOpt = taiKhoanDAO.timTheoMa(maTaiKhoan);
            if (tkOpt.isPresent()) {
                tenHienThi = tkOpt.get().getHoTen();
                nhanVat = tkOpt.get().getNhanVatMacDinh();
            }
        }

        if (TaiKhoanDAO.nhanVatTraPhi(nhanVat) && !duocDungNhanVat(maPhien, maTaiKhoan, nhanVat)) {
            return tuChoiNhanVat();
        }
        try {
            phongDAO.themNguoiChoiVaoPhong(phong.getMaPhong(), maTaiKhoan, tenHienThi, false, nhanVat, phong.getVonKhoiDiem());
            PhongChoi capNhat = phongDAO.timTheoMaCode(maCode).orElseThrow();
            xuLyWebSocket.phatCapNhatPhong(capNhat);
            return ResponseEntity.ok(XuLyWebSocket.anMatKhauPhong(capNhat));
        } catch (Exception e) {
            return ResponseEntity.badRequest().body(Map.of("loi", e.getMessage()));
        }
    }

    @PostMapping("/{maCode}/cap-nhat")
    public ResponseEntity<?> capNhatNguoiChoi(@PathVariable String maCode, @RequestBody Map<String, Object> body,
                                          @SessionAttribute(name = TaiKhoanController.TAI_KHOAN_PHIEN, required = false) Integer maPhien) {
        Optional<PhongChoi> opt = phongDAO.timTheoMaCode(maCode);
        if (opt.isEmpty()) return ResponseEntity.status(HttpStatus.NOT_FOUND).body(Map.of("loi", "Không tìm thấy phòng"));

        PhongChoi phong = opt.get();
        int viTriGhe = ((Number) body.getOrDefault("viTriGhe", 0)).intValue();
        Integer nhanVat = body.get("nhanVat") instanceof Number n ? n.intValue() : null;
        Boolean sanSang = body.get("sanSang") instanceof Boolean b ? b : null;

        if (nhanVat != null && TaiKhoanDAO.nhanVatTraPhi(nhanVat)) {
            boolean hopLe = phong.getDanhSachNguoiChoi().stream()
                    .anyMatch(nc -> nc.getViTriGhe() == viTriGhe && !nc.isLaBot() && duocDungNhanVat(maPhien, nc.getMaTaiKhoan(), nhanVat));
            if (!hopLe) return tuChoiNhanVat();
        }
        phongDAO.capNhatLuaChonNguoiChoi(phong.getMaPhong(), viTriGhe, nhanVat, sanSang);
        PhongChoi capNhat = phongDAO.timTheoMaCode(maCode).orElseThrow();
        xuLyWebSocket.phatCapNhatPhong(capNhat);
        return ResponseEntity.ok(XuLyWebSocket.anMatKhauPhong(capNhat));
    }

    @PostMapping("/{maCode}/them-bot")
    public ResponseEntity<?> themBot(@PathVariable String maCode) {
        Optional<PhongChoi> opt = phongDAO.timTheoMaCode(maCode);
        if (opt.isEmpty()) return ResponseEntity.status(HttpStatus.NOT_FOUND).body(Map.of("loi", "Không tìm thấy phòng"));
        PhongChoi phong = opt.get();
        if (phong.getSoNguoiHienTai() >= phong.getSoNguoiToiDa()) {
            return ResponseEntity.badRequest().body(Map.of("loi", "Phòng đã đủ chỗ!"));
        }
        phongDAO.themNguoiChoiVaoPhong(phong.getMaPhong(), null, null, true, -1, phong.getVonKhoiDiem());
        PhongChoi capNhat = phongDAO.timTheoMaCode(maCode).orElseThrow();
        xuLyWebSocket.phatCapNhatPhong(capNhat);
        return ResponseEntity.ok(XuLyWebSocket.anMatKhauPhong(capNhat));
    }

    @PostMapping("/{maCode}/xoa-bot")
    public ResponseEntity<?> xoaBot(@PathVariable String maCode) {
        Optional<PhongChoi> opt = phongDAO.timTheoMaCode(maCode);
        if (opt.isEmpty()) return ResponseEntity.status(HttpStatus.NOT_FOUND).body(Map.of("loi", "Không tìm thấy phòng"));
        PhongChoi phong = opt.get();
        phongDAO.xoaBotCuoiCung(phong.getMaPhong());
        PhongChoi capNhat = phongDAO.timTheoMaCode(maCode).orElseThrow();
        xuLyWebSocket.phatCapNhatPhong(capNhat);
        return ResponseEntity.ok(XuLyWebSocket.anMatKhauPhong(capNhat));
    }

    @PostMapping("/{maCode}/roi-phong")
    public ResponseEntity<?> roiPhong(@PathVariable String maCode, @RequestBody Map<String, Object> body) {
        Optional<PhongChoi> opt = phongDAO.timTheoMaCode(maCode);
        if (opt.isEmpty()) return ResponseEntity.ok(Map.of("thanhCong", true));

        PhongChoi phong = opt.get();
        Integer maTaiKhoan = body.get("maTaiKhoan") instanceof Number n ? n.intValue() : null;
        Integer viTriGhe = body.get("viTriGhe") instanceof Number n ? n.intValue() : null;
        phongDAO.roiPhong(phong.getMaPhong(), maTaiKhoan, viTriGhe);

        phongDAO.timTheoMaCode(maCode).ifPresent(xuLyWebSocket::phatCapNhatPhong);
        return ResponseEntity.ok(Map.of("thanhCong", true));
    }

    @PostMapping("/{maCode}/cau-hinh")
    public ResponseEntity<?> capNhatCauHinh(@PathVariable String maCode, @RequestBody Map<String, Object> body) {
        Optional<PhongChoi> opt = phongDAO.timTheoMaCode(maCode);
        if (opt.isEmpty()) {
            return ResponseEntity.status(HttpStatus.NOT_FOUND).body(Map.of("loi", "Không tìm thấy phòng"));
        }
        PhongChoi phong = opt.get();
        if (!"CHO".equalsIgnoreCase(phong.getTrangThai())) {
            return ResponseEntity.badRequest().body(Map.of("loi", "Chỉ có thể chỉnh thiết lập khi phòng đang chờ!"));
        }

        Integer maTaiKhoan = body.get("maTaiKhoan") instanceof Number n ? n.intValue() : null;
        if (phong.getMaChuPhong() != null && !phong.getMaChuPhong().equals(maTaiKhoan)) {
            return ResponseEntity.status(HttpStatus.FORBIDDEN).body(Map.of("loi", "Chỉ chủ phòng mới có thể chỉnh thiết lập!"));
        }

        long mucCuocXu = body.get("mucCuocXu") instanceof Number n ? n.longValue() : phong.getMucCuocXu();
        int vonKhoiDiem = body.get("vonKhoiDiem") instanceof Number n ? n.intValue() : phong.getVonKhoiDiem();
        int thoiGianPhut = body.get("thoiGianTranPhut") instanceof Number n ? n.intValue() : phong.getThoiGianTranPhut();

        phongDAO.capNhatCauHinhPhong(phong.getMaPhong(), mucCuocXu, vonKhoiDiem, thoiGianPhut);
        PhongChoi capNhat = phongDAO.timTheoMaCode(maCode).orElseThrow();
        xuLyWebSocket.phatCapNhatPhong(capNhat);
        return ResponseEntity.ok(XuLyWebSocket.anMatKhauPhong(capNhat));
    }
}
