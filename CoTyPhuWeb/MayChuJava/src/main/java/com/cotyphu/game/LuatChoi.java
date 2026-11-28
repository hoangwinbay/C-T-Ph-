package com.cotyphu.game;

import com.cotyphu.model.DiaDanh;
import com.cotyphu.model.TaiSan;

import java.util.Map;

public class LuatChoi {

    public static final int TIEN_QUA_XUAT_PHAT = 2000;
    public static final int TIEN_BAO_LANH_TU = 300;
    public static final int PHI_THAM_TU = 50;

    public int[] bangGiaTongTheoCap(int giaGocP0) {
        int c1 = Math.round(0.5f * giaGocP0);
        int c2 = Math.round(0.75f * giaGocP0);
        int c3 = Math.round(1.125f * giaGocP0);
        int c4 = Math.round(3.375f * giaGocP0);
        return new int[]{
                giaGocP0,
                giaGocP0 + c1,
                giaGocP0 + c1 + c2,
                giaGocP0 + c1 + c2 + c3,
                giaGocP0 + c1 + c2 + c3 + c4
        };
    }

    public int tinhTienThue(BanCo banCo, int maO, Map<Integer, TaiSan> soHuu) {
        DiaDanh o = banCo.layO(maO);
        TaiSan ts = soHuu.get(maO);
        if (o == null || ts == null) return 0;
        if (ts.getSoLuotCupDien() > 0) return 0;

        int chuGhe = ts.getViTriGheSoHuu();
        if ("specialPurple".equals(o.getNhomMau())) {
            int count = banCo.demDanhThangTimSoHuu(chuGhe, soHuu);
            return switch (count) {
                case 1 -> 100;
                case 2 -> 250;
                case 3 -> 500;
                case 4 -> 1000;
                default -> 100;
            };
        }

        if (!"property".equals(o.getLoaiO())) return 0;
        int cap = ts.getCapCongTrinh();
        int tongGiaTri = ts.getTongGiaTri() > 0 ? ts.getTongGiaTri() : bangGiaTongTheoCap(o.getGiaMua())[Math.max(0, Math.min(4, cap))];

        int baseRent;
        if (cap == 0) baseRent = Math.round(0.1f * o.getGiaMua());
        else if (cap <= 3) baseRent = Math.round(0.3f * tongGiaTri);
        else baseRent = Math.round(0.7f * tongGiaTri);

        boolean docQuyenMau = banCo.kiemTraDocQuyenNhomMau(o.getNhomMau(), chuGhe, soHuu);
        int heSoLeHoi = Math.max(1, ts.getHeSoLeHoi());
        return (docQuyenMau ? baseRent * 2 : baseRent) * heSoLeHoi;
    }

    public int tinhGiaThanhLy(TaiSan ts) {
        if (ts == null) return 0;
        return Math.round(ts.getTongGiaTri() * 0.7f);
    }

    public int tinhThueTaiSan(int tienMat, int tongGiaTriBatDongSan) {
        return Math.round((tienMat + tongGiaTriBatDongSan) * 0.10f);
    }

    public String kiemTraDieuKienThangDotTu(BanCo banCo, int viTriGhe, Map<Integer, TaiSan> soHuu) {
        if (banCo.demDanhThangTimSoHuu(viTriGhe, soHuu) >= 4) {
            return "ĐỘC QUYỀN 4 DANH THẮNG TÍM";
        }
        String[] groups = {"group1", "group2", "group3", "group4", "group5", "group6", "group7", "group8"};
        int soNhomDocQuyen = 0;
        for (String g : groups) {
            if (banCo.kiemTraDocQuyenNhomMau(g, viTriGhe, soHuu)) soNhomDocQuyen++;
        }
        if (soNhomDocQuyen >= 3) {
            return "ĐỘC QUYỀN 3 BỘ MÀU DI SẢN";
        }
        for (String canh : new String[]{"top", "left", "bottom", "right"}) {
            if (banCo.kiemTraDocQuyenCanh(canh, viTriGhe, soHuu)) {
                return "ĐỘC QUYỀN TOÀN TUYẾN BÀN CỜ";
            }
        }
        return null;
    }
}
