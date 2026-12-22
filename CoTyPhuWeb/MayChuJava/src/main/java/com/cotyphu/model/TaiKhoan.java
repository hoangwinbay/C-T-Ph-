package com.cotyphu.model;

import java.time.LocalDate;
import java.time.LocalDateTime;
import java.util.List;

public class TaiKhoan {
    private Integer maTaiKhoan;
    private String tenDangNhap;
    private String matKhauHash;
    private String hoTen;
    private String email;
    private int nhanVatMacDinh;
    private long soDuXu;
    private int soTranThang;
    private int soTranChoi;
    private LocalDate ngayDiemDanh;
    private String trangThai;
    private LocalDateTime ngayTao;
    private String anhDaiDien;
    private List<Integer> nhanVatSoHuu;
    private String wsToken;

    public TaiKhoan() {}

    public Integer getMaTaiKhoan() { return maTaiKhoan; }
    public void setMaTaiKhoan(Integer maTaiKhoan) { this.maTaiKhoan = maTaiKhoan; }

    public String getTenDangNhap() { return tenDangNhap; }
    public void setTenDangNhap(String tenDangNhap) { this.tenDangNhap = tenDangNhap; }

    public String getMatKhauHash() { return matKhauHash; }
    public void setMatKhauHash(String matKhauHash) { this.matKhauHash = matKhauHash; }

    public String getHoTen() { return hoTen; }
    public void setHoTen(String hoTen) { this.hoTen = hoTen; }

    public String getEmail() { return email; }
    public void setEmail(String email) { this.email = email; }

    public int getNhanVatMacDinh() { return nhanVatMacDinh; }
    public void setNhanVatMacDinh(int nhanVatMacDinh) { this.nhanVatMacDinh = nhanVatMacDinh; }

    public long getSoDuXu() { return soDuXu; }
    public void setSoDuXu(long soDuXu) { this.soDuXu = soDuXu; }

    public int getSoTranThang() { return soTranThang; }
    public void setSoTranThang(int soTranThang) { this.soTranThang = soTranThang; }

    public int getSoTranChoi() { return soTranChoi; }
    public void setSoTranChoi(int soTranChoi) { this.soTranChoi = soTranChoi; }

    public LocalDate getNgayDiemDanh() { return ngayDiemDanh; }
    public void setNgayDiemDanh(LocalDate ngayDiemDanh) { this.ngayDiemDanh = ngayDiemDanh; }

    public String getTrangThai() { return trangThai; }
    public void setTrangThai(String trangThai) { this.trangThai = trangThai; }

    public LocalDateTime getNgayTao() { return ngayTao; }
    public void setNgayTao(LocalDateTime ngayTao) { this.ngayTao = ngayTao; }

    public String getAnhDaiDien() { return anhDaiDien; }
    public void setAnhDaiDien(String anhDaiDien) { this.anhDaiDien = anhDaiDien; }

    public List<Integer> getNhanVatSoHuu() { return nhanVatSoHuu; }
    public void setNhanVatSoHuu(List<Integer> nhanVatSoHuu) { this.nhanVatSoHuu = nhanVatSoHuu; }

    public String getWsToken() { return wsToken; }
    public void setWsToken(String wsToken) { this.wsToken = wsToken; }
}
