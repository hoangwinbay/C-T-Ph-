package com.cotyphu.game;

import java.util.ArrayList;
import java.util.List;

public class QuanCo {
    private int viTriGhe;
    private Integer maTaiKhoan;
    private String tenHienThi;
    private boolean laBot;
    private int nhanVat;
    private int viTriO;
    private int tienMat;
    private boolean trongTu;
    private int soLuotTu;
    private int soLanDoDoi;
    private int theRaTu;
    private boolean daPhaSan;
    private List<Integer> danhSachO = new ArrayList<>();

    public QuanCo() {}

    public int getViTriGhe() { return viTriGhe; }
    public void setViTriGhe(int viTriGhe) { this.viTriGhe = viTriGhe; }

    public Integer getMaTaiKhoan() { return maTaiKhoan; }
    public void setMaTaiKhoan(Integer maTaiKhoan) { this.maTaiKhoan = maTaiKhoan; }

    public String getTenHienThi() { return tenHienThi; }
    public void setTenHienThi(String tenHienThi) { this.tenHienThi = tenHienThi; }

    public boolean isLaBot() { return laBot; }
    public void setLaBot(boolean laBot) { this.laBot = laBot; }

    public int getNhanVat() { return nhanVat; }
    public void setNhanVat(int nhanVat) { this.nhanVat = nhanVat; }

    public int getViTriO() { return viTriO; }
    public void setViTriO(int viTriO) { this.viTriO = viTriO; }

    public int getTienMat() { return tienMat; }
    public void setTienMat(int tienMat) { this.tienMat = tienMat; }

    public boolean isTrongTu() { return trongTu; }
    public void setTrongTu(boolean trongTu) { this.trongTu = trongTu; }

    public int getSoLuotTu() { return soLuotTu; }
    public void setSoLuotTu(int soLuotTu) { this.soLuotTu = soLuotTu; }

    public int getSoLanDoDoi() { return soLanDoDoi; }
    public void setSoLanDoDoi(int soLanDoDoi) { this.soLanDoDoi = soLanDoDoi; }

    public int getTheRaTu() { return theRaTu; }
    public void setTheRaTu(int theRaTu) { this.theRaTu = theRaTu; }

    public boolean isDaPhaSan() { return daPhaSan; }
    public void setDaPhaSan(boolean daPhaSan) { this.daPhaSan = daPhaSan; }

    public List<Integer> getDanhSachO() { return danhSachO; }
    public void setDanhSachO(List<Integer> danhSachO) { this.danhSachO = danhSachO; }
}
