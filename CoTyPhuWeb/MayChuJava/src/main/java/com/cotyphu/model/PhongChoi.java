package com.cotyphu.model;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

public class PhongChoi {
    private Integer maPhong;
    private String maCode;
    private String tenPhong;
    private String matKhauPhong;
    private boolean coMatKhau;
    private Integer maChuPhong;
    private String tenChuPhong;
    private int soNguoiHienTai;
    private int soNguoiToiDa;
    private long mucCuocXu;
    private int vonKhoiDiem;
    private int thoiGianTranPhut;
    private boolean choPhepBot;
    private boolean congBo = true;
    private String cheDoChoi = "DON";
    private String trangThai;
    private LocalDateTime ngayTao;
    private List<NguoiChoi> danhSachNguoiChoi = new ArrayList<>();

    public PhongChoi() {}

    public Integer getMaPhong() { return maPhong; }
    public void setMaPhong(Integer maPhong) { this.maPhong = maPhong; }

    public String getMaCode() { return maCode; }
    public void setMaCode(String maCode) { this.maCode = maCode; }

    public String getTenPhong() { return tenPhong; }
    public void setTenPhong(String tenPhong) { this.tenPhong = tenPhong; }

    public String getMatKhauPhong() { return matKhauPhong; }
    public void setMatKhauPhong(String matKhauPhong) {
        this.matKhauPhong = matKhauPhong;
        this.coMatKhau = matKhauPhong != null && !matKhauPhong.isBlank();
    }

    public boolean isCoMatKhau() { return coMatKhau; }
    public void setCoMatKhau(boolean coMatKhau) { this.coMatKhau = coMatKhau; }

    public Integer getMaChuPhong() { return maChuPhong; }
    public void setMaChuPhong(Integer maChuPhong) { this.maChuPhong = maChuPhong; }

    public String getTenChuPhong() { return tenChuPhong; }
    public void setTenChuPhong(String tenChuPhong) { this.tenChuPhong = tenChuPhong; }

    public int getSoNguoiHienTai() { return soNguoiHienTai; }
    public void setSoNguoiHienTai(int soNguoiHienTai) { this.soNguoiHienTai = soNguoiHienTai; }

    public int getSoNguoiToiDa() { return soNguoiToiDa; }
    public void setSoNguoiToiDa(int soNguoiToiDa) { this.soNguoiToiDa = soNguoiToiDa; }

    public long getMucCuocXu() { return mucCuocXu; }
    public void setMucCuocXu(long mucCuocXu) { this.mucCuocXu = mucCuocXu; }

    public int getVonKhoiDiem() { return vonKhoiDiem; }
    public void setVonKhoiDiem(int vonKhoiDiem) { this.vonKhoiDiem = vonKhoiDiem; }

    public int getThoiGianTranPhut() { return thoiGianTranPhut; }
    public void setThoiGianTranPhut(int thoiGianTranPhut) { this.thoiGianTranPhut = thoiGianTranPhut; }

    public boolean isChoPhepBot() { return choPhepBot; }
    public void setChoPhepBot(boolean choPhepBot) { this.choPhepBot = choPhepBot; }

    public boolean isCongBo() { return congBo; }
    public void setCongBo(boolean congBo) { this.congBo = congBo; }

    public String getCheDoChoi() { return cheDoChoi; }
    public void setCheDoChoi(String cheDoChoi) {
        this.cheDoChoi = "DOI".equalsIgnoreCase(cheDoChoi) ? "DOI" : "DON";
    }

    public String getTrangThai() { return trangThai; }
    public void setTrangThai(String trangThai) { this.trangThai = trangThai; }

    public LocalDateTime getNgayTao() { return ngayTao; }
    public void setNgayTao(LocalDateTime ngayTao) { this.ngayTao = ngayTao; }

    public List<NguoiChoi> getDanhSachNguoiChoi() { return danhSachNguoiChoi; }
    public void setDanhSachNguoiChoi(List<NguoiChoi> danhSachNguoiChoi) {
        this.danhSachNguoiChoi = danhSachNguoiChoi;
        this.soNguoiHienTai = danhSachNguoiChoi == null ? 0 : danhSachNguoiChoi.size();
    }
}
