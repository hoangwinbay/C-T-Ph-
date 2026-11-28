package com.cotyphu.model;

public class TaiSan {
    private Integer maTaiSan;
    private Integer maVan;
    private int maO;
    private int viTriGheSoHuu;
    private int capCongTrinh;
    private int tongGiaTri;
    private int heSoLeHoi = 1;
    private boolean coKhien;
    private int soLuotCupDien;

    public TaiSan() {}

    public Integer getMaTaiSan() { return maTaiSan; }
    public void setMaTaiSan(Integer maTaiSan) { this.maTaiSan = maTaiSan; }

    public Integer getMaVan() { return maVan; }
    public void setMaVan(Integer maVan) { this.maVan = maVan; }

    public int getMaO() { return maO; }
    public void setMaO(int maO) { this.maO = maO; }

    public int getViTriGheSoHuu() { return viTriGheSoHuu; }
    public void setViTriGheSoHuu(int viTriGheSoHuu) { this.viTriGheSoHuu = viTriGheSoHuu; }

    public int getCapCongTrinh() { return capCongTrinh; }
    public void setCapCongTrinh(int capCongTrinh) { this.capCongTrinh = capCongTrinh; }

    public int getTongGiaTri() { return tongGiaTri; }
    public void setTongGiaTri(int tongGiaTri) { this.tongGiaTri = tongGiaTri; }

    public int getHeSoLeHoi() { return heSoLeHoi; }
    public void setHeSoLeHoi(int heSoLeHoi) { this.heSoLeHoi = heSoLeHoi; }

    public boolean isCoKhien() { return coKhien; }
    public void setCoKhien(boolean coKhien) { this.coKhien = coKhien; }

    public int getSoLuotCupDien() { return soLuotCupDien; }
    public void setSoLuotCupDien(int soLuotCupDien) { this.soLuotCupDien = soLuotCupDien; }
}
