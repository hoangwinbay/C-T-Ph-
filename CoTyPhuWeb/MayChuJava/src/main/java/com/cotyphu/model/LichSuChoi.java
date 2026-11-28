package com.cotyphu.model;

import java.time.LocalDateTime;

public class LichSuChoi {
    private Integer maLichSu;
    private Integer maVan;
    private Integer maPhong;
    private Integer maTaiKhoan;
    private String tenPhong;
    private String tenNguoiChoi;
    private int nhanVat;
    private int hangChungCuoc;
    private int taiSanCuoiTran;
    private long xuThayDoi;
    private String ketQua;
    private String lyDo;
    private LocalDateTime thoiGianGhi;

    public LichSuChoi() {}

    public Integer getMaLichSu() { return maLichSu; }
    public void setMaLichSu(Integer maLichSu) { this.maLichSu = maLichSu; }

    public Integer getMaVan() { return maVan; }
    public void setMaVan(Integer maVan) { this.maVan = maVan; }

    public Integer getMaPhong() { return maPhong; }
    public void setMaPhong(Integer maPhong) { this.maPhong = maPhong; }

    public Integer getMaTaiKhoan() { return maTaiKhoan; }
    public void setMaTaiKhoan(Integer maTaiKhoan) { this.maTaiKhoan = maTaiKhoan; }

    public String getTenPhong() { return tenPhong; }
    public void setTenPhong(String tenPhong) { this.tenPhong = tenPhong; }

    public String getTenNguoiChoi() { return tenNguoiChoi; }
    public void setTenNguoiChoi(String tenNguoiChoi) { this.tenNguoiChoi = tenNguoiChoi; }

    public int getNhanVat() { return nhanVat; }
    public void setNhanVat(int nhanVat) { this.nhanVat = nhanVat; }

    public int getHangChungCuoc() { return hangChungCuoc; }
    public void setHangChungCuoc(int hangChungCuoc) { this.hangChungCuoc = hangChungCuoc; }

    public int getTaiSanCuoiTran() { return taiSanCuoiTran; }
    public void setTaiSanCuoiTran(int taiSanCuoiTran) { this.taiSanCuoiTran = taiSanCuoiTran; }

    public long getXuThayDoi() { return xuThayDoi; }
    public void setXuThayDoi(long xuThayDoi) { this.xuThayDoi = xuThayDoi; }

    public String getKetQua() { return ketQua; }
    public void setKetQua(String ketQua) { this.ketQua = ketQua; }

    public String getLyDo() { return lyDo; }
    public void setLyDo(String lyDo) { this.lyDo = lyDo; }

    public LocalDateTime getThoiGianGhi() { return thoiGianGhi; }
    public void setThoiGianGhi(LocalDateTime thoiGianGhi) { this.thoiGianGhi = thoiGianGhi; }
}
