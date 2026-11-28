package com.cotyphu.model;

import java.time.LocalDateTime;

public class VanChoi {
    private Integer maVan;
    private Integer maPhong;
    private int luotHienTai;
    private int tongSoLuot;
    private int thoiGianConLaiGiay;
    private String trangThai;
    private Integer maNguoiThang;
    private String tenNguoiThang;
    private String lyDoThang;
    private LocalDateTime thoiGianBatDau;
    private LocalDateTime thoiGianKetThuc;

    public VanChoi() {}

    public Integer getMaVan() { return maVan; }
    public void setMaVan(Integer maVan) { this.maVan = maVan; }

    public Integer getMaPhong() { return maPhong; }
    public void setMaPhong(Integer maPhong) { this.maPhong = maPhong; }

    public int getLuotHienTai() { return luotHienTai; }
    public void setLuotHienTai(int luotHienTai) { this.luotHienTai = luotHienTai; }

    public int getTongSoLuot() { return tongSoLuot; }
    public void setTongSoLuot(int tongSoLuot) { this.tongSoLuot = tongSoLuot; }

    public int getThoiGianConLaiGiay() { return thoiGianConLaiGiay; }
    public void setThoiGianConLaiGiay(int thoiGianConLaiGiay) { this.thoiGianConLaiGiay = thoiGianConLaiGiay; }

    public String getTrangThai() { return trangThai; }
    public void setTrangThai(String trangThai) { this.trangThai = trangThai; }

    public Integer getMaNguoiThang() { return maNguoiThang; }
    public void setMaNguoiThang(Integer maNguoiThang) { this.maNguoiThang = maNguoiThang; }

    public String getTenNguoiThang() { return tenNguoiThang; }
    public void setTenNguoiThang(String tenNguoiThang) { this.tenNguoiThang = tenNguoiThang; }

    public String getLyDoThang() { return lyDoThang; }
    public void setLyDoThang(String lyDoThang) { this.lyDoThang = lyDoThang; }

    public LocalDateTime getThoiGianBatDau() { return thoiGianBatDau; }
    public void setThoiGianBatDau(LocalDateTime thoiGianBatDau) { this.thoiGianBatDau = thoiGianBatDau; }

    public LocalDateTime getThoiGianKetThuc() { return thoiGianKetThuc; }
    public void setThoiGianKetThuc(LocalDateTime thoiGianKetThuc) { this.thoiGianKetThuc = thoiGianKetThuc; }
}
