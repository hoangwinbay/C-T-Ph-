package com.cotyphu.controller;

import com.cotyphu.dao.TaiKhoanDAO;
import com.cotyphu.model.TaiKhoan;
import com.cotyphu.websocket.XacThucWebSocket;
import com.cotyphu.websocket.XuLyWebSocket;
import jakarta.servlet.http.HttpServletRequest;
import org.springframework.http.HttpStatus;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.*;

import java.util.Map;
import java.util.Optional;

@RestController
@RequestMapping("/api/tai-khoan")
public class TaiKhoanController {

    public static final String TAI_KHOAN_PHIEN = "maTaiKhoanDaDangNhap";

    private final TaiKhoanDAO taiKhoanDAO;
    private final XacThucWebSocket xacThucWebSocket;
    private final XuLyWebSocket xuLyWebSocket;

    public TaiKhoanController(TaiKhoanDAO taiKhoanDAO,
                              XacThucWebSocket xacThucWebSocket,
                              XuLyWebSocket xuLyWebSocket) {
        this.taiKhoanDAO = taiKhoanDAO;
        this.xacThucWebSocket = xacThucWebSocket;
        this.xuLyWebSocket = xuLyWebSocket;
    }

    @PostMapping("/dang-ky")
    public ResponseEntity<?> dangKy(@RequestBody Map<String, Object> body, HttpServletRequest request) {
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
        luuPhien(request, tk.getMaTaiKhoan());
        TaiKhoan safe = anMatKhau(tk);
        safe.setWsToken(xacThucWebSocket.capToken(tk.getMaTaiKhoan()));
        return ResponseEntity.ok(safe);
    }

    @PostMapping("/dang-nhap")
    public ResponseEntity<?> dangNhap(@RequestBody Map<String, Object> body, HttpServletRequest request) {
        String tenDangNhap = String.valueOf(body.getOrDefault("tenDangNhap", "")).trim();
        String matKhau = String.valueOf(body.getOrDefault("matKhau", ""));

        if (tenDangNhap.isEmpty() || matKhau.isEmpty()) {
            return ResponseEntity.badRequest().body(Map.of("loi", "Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu."));
        }

        Optional<TaiKhoan> opt = taiKhoanDAO.xacThucDangNhap(tenDangNhap, matKhau);
        if (opt.isEmpty()) {
            return ResponseEntity.status(HttpStatus.UNAUTHORIZED).body(Map.of("loi", "Sai tên đăng nhập hoặc mật khẩu!"));
        }
        luuPhien(request, opt.get().getMaTaiKhoan());
        TaiKhoan safe = anMatKhau(opt.get());
        safe.setWsToken(xacThucWebSocket.capToken(opt.get().getMaTaiKhoan()));
        return ResponseEntity.ok(safe);
    }

    private void luuPhien(HttpServletRequest request, int maTaiKhoan) {
        var phien = request.getSession();
        request.changeSessionId();
        phien.setAttribute(TAI_KHOAN_PHIEN, maTaiKhoan);
    }

    @PostMapping("/dang-xuat")
    public ResponseEntity<Void> dangXuat(HttpServletRequest request,
                                         @RequestHeader(name = XacThucWebSocket.HEADER_WS_TOKEN, required = false) String wsToken) {
        xacThucWebSocket.thuHoiToken(wsToken);
        xuLyWebSocket.dongPhienTheoToken(wsToken);
        var phien = request.getSession(false);
        if (phien != null) phien.invalidate();
        return ResponseEntity.noContent().build();
    }

    @GetMapping("/{maTaiKhoan}")
    public ResponseEntity<?> layThongTin(@PathVariable int maTaiKhoan, HttpServletRequest request) {
        Integer maNguoiGoi = xacThucWebSocket.xacThucYeuCauHttp(request);
        String headerToken = request != null ? request.getHeader(XacThucWebSocket.HEADER_WS_TOKEN) : null;
        return taiKhoanDAO.timTheoMa(maTaiKhoan)
                .<ResponseEntity<?>>map(tk -> {
                    TaiKhoan safe = anMatKhau(tk);
                    if (Integer.valueOf(maTaiKhoan).equals(maNguoiGoi)
                            && (headerToken == null || xacThucWebSocket.xacThucToken(headerToken) == null)) {
                        safe.setWsToken(xacThucWebSocket.capToken(maTaiKhoan));
                    }
                    return ResponseEntity.ok(safe);
                })
                .orElseGet(() -> ResponseEntity.status(HttpStatus.NOT_FOUND).body(Map.of("loi", "Không tìm thấy tài khoản")));
    }

    @PutMapping("/{maTaiKhoan}/nhan-vat")
    public ResponseEntity<?> doiNhanVat(@PathVariable int maTaiKhoan,
                                        @RequestBody Map<String, Object> body,
                                        HttpServletRequest request) {
        Integer maPhien = xacThucWebSocket.xacThucYeuCauHttp(request);
        if (!(body.get("nhanVat") instanceof Integer nhanVat)) {
            return ResponseEntity.badRequest().body(Map.of("loi", "Mã nhân vật không hợp lệ."));
        }
        if (TaiKhoanDAO.nhanVatTraPhi(nhanVat) && !Integer.valueOf(maTaiKhoan).equals(maPhien)) {
            return ResponseEntity.status(HttpStatus.FORBIDDEN).body(Map.of("loi", "Hãy đăng nhập lại để chọn nhân vật đã mua."));
        }
        if (!taiKhoanDAO.daSoHuuNhanVat(maTaiKhoan, nhanVat)) {
            return ResponseEntity.status(HttpStatus.FORBIDDEN)
                    .body(Map.of("loi", "Bạn chưa sở hữu nhân vật này, hãy mua trong Cửa Hàng!"));
        }
        taiKhoanDAO.capNhatNhanVat(maTaiKhoan, nhanVat);
        return layThongTin(maTaiKhoan, request);
    }

    @PutMapping("/{maTaiKhoan}/anh-dai-dien")
    public ResponseEntity<?> doiAnhDaiDien(@PathVariable int maTaiKhoan,
                                           @RequestBody Map<String, Object> body,
                                           HttpServletRequest request) {
        Integer maPhien = xacThucWebSocket.xacThucYeuCauHttp(request);
        if (maPhien != null && !Integer.valueOf(maTaiKhoan).equals(maPhien)) {
            return ResponseEntity.status(HttpStatus.FORBIDDEN).body(Map.of("loi", "Không có quyền đổi ảnh đại diện của tài khoản khác."));
        }
        Object raw = body.get("anhDaiDien");
        String dataUrl = raw == null ? null : String.valueOf(raw).trim();
        if (dataUrl != null && !dataUrl.isEmpty()) {
            if (dataUrl.length() > 200_000 || !dataUrl.matches("^data:image/(jpeg|jpg|png|webp);base64,[A-Za-z0-9+/=]+$")) {
                return ResponseEntity.badRequest().body(Map.of("loi", "Định dạng hoặc dung lượng ảnh đại diện không hợp lệ."));
            }
        } else {
            dataUrl = null;
        }
        taiKhoanDAO.capNhatAnhDaiDien(maTaiKhoan, dataUrl);
        return layThongTin(maTaiKhoan, request);
    }

    public static TaiKhoan anMatKhau(TaiKhoan goc) {
        TaiKhoan safe = new TaiKhoan();
        safe.setMaTaiKhoan(goc.getMaTaiKhoan());
        safe.setTenDangNhap(goc.getTenDangNhap());
        safe.setMatKhauHash(null);
        safe.setHoTen(goc.getHoTen());
        safe.setEmail(goc.getEmail());
        safe.setNhanVatMacDinh(goc.getNhanVatMacDinh());
        safe.setNhanVatSoHuu(goc.getNhanVatSoHuu());
        safe.setAnhDaiDien(goc.getAnhDaiDien());
        safe.setSoDuXu(goc.getSoDuXu());
        safe.setSoTranThang(goc.getSoTranThang());
        safe.setSoTranChoi(goc.getSoTranChoi());
        safe.setNgayDiemDanh(goc.getNgayDiemDanh());
        safe.setTrangThai(goc.getTrangThai());
        safe.setNgayTao(goc.getNgayTao());
        return safe;
    }
}
