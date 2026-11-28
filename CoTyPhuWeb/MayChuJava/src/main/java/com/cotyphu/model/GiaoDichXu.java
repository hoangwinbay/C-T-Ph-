package com.cotyphu.model;

import java.time.LocalDateTime;

public class GiaoDichXu {
    private Integer maGiaoDich;
    private Integer maTaiKhoan;
    private String loaiGiaoDich;
    private long soXu;
    private long soDuSau;
    private String ghiChu;
    private LocalDateTime thoiGian;

    public GiaoDichXu() {}

    public Integer getMaGiaoDich() { return maGiaoDich; }
    public void setMaGiaoDich(Integer maGiaoDich) { this.maGiaoDich = maGiaoDich; }

    public Integer getMaTaiKhoan() { return maTaiKhoan; }
    public void setMaTaiKhoan(Integer maTaiKhoan) { this.maTaiKhoan = maTaiKhoan; }

    public String getLoaiGiaoDich() { return loaiGiaoDich; }
    public void setLoaiGiaoDich(String loaiGiaoDich) { this.loaiGiaoDich = loaiGiaoDich; }

    public long getSoXu() { return soXu; }
    public void setSoXu(long soXu) { this.soXu = soXu; }

    public long getSoDuSau() { return soDuSau; }
    public void setSoDuSau(long soDuSau) { this.soDuSau = soDuSau; }

    public String getGhiChu() { return ghiChu; }
    public void setGhiChu(String ghiChu) { this.ghiChu = ghiChu; }

    public LocalDateTime getThoiGian() { return thoiGian; }
    public void setThoiGian(LocalDateTime thoiGian) { this.thoiGian = thoiGian; }
}
