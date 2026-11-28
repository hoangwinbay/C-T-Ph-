package com.cotyphu.game;

import com.cotyphu.model.DiaDanh;
import com.cotyphu.model.TaiSan;

import java.util.List;
import java.util.Map;

public class BanCo {
    public static final int TONG_SO_O = 40;
    public static final int[] O_DANH_THANG_TIM = {7, 15, 25, 35};

    private final List<DiaDanh> danhSachO;

    public BanCo(List<DiaDanh> danhSachO) {
        this.danhSachO = danhSachO;
    }

    public List<DiaDanh> getDanhSachO() {
        return danhSachO;
    }

    public DiaDanh layO(int maO) {
        if (maO < 0 || maO >= danhSachO.size()) return null;
        return danhSachO.get(maO);
    }

    public boolean kiemTraDocQuyenNhomMau(String nhomMau, int viTriGhe, Map<Integer, TaiSan> soHuu) {
        if (nhomMau == null || "specialPurple".equals(nhomMau)) return false;
        List<DiaDanh> cungNhom = danhSachO.stream()
                .filter(d -> "property".equals(d.getLoaiO()) && nhomMau.equals(d.getNhomMau()))
                .toList();
        return cungNhom.size() == 3 && cungNhom.stream().allMatch(d -> {
            TaiSan ts = soHuu.get(d.getMaO());
            return ts != null && ts.getViTriGheSoHuu() == viTriGhe;
        });
    }

    public int demDanhThangTimSoHuu(int viTriGhe, Map<Integer, TaiSan> soHuu) {
        int count = 0;
        for (int idx : O_DANH_THANG_TIM) {
            TaiSan ts = soHuu.get(idx);
            if (ts != null && ts.getViTriGheSoHuu() == viTriGhe) count++;
        }
        return count;
    }

    public boolean kiemTraDocQuyenCanh(String canh, int viTriGhe, Map<Integer, TaiSan> soHuu) {
        List<DiaDanh> oTrenCanh = danhSachO.stream()
                .filter(d -> canh.equals(d.getCanhBanCo()) && "property".equals(d.getLoaiO()))
                .toList();
        return !oTrenCanh.isEmpty() && oTrenCanh.stream().allMatch(d -> {
            TaiSan ts = soHuu.get(d.getMaO());
            return ts != null && ts.getViTriGheSoHuu() == viTriGhe;
        });
    }
}
