package com.cotyphu.config;

import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Component;

import javax.crypto.Cipher;
import javax.crypto.spec.GCMParameterSpec;
import javax.crypto.spec.SecretKeySpec;
import java.nio.charset.StandardCharsets;
import java.security.GeneralSecurityException;
import java.security.MessageDigest;
import java.security.SecureRandom;
import java.util.Arrays;
import java.util.Base64;

/**
 * Dịch vụ mã hóa đối xứng dữ liệu nhạy cảm ở tầng ứng dụng bằng javax.crypto.Cipher (AES-256-GCM).
 * Dùng để bảo vệ mật khẩu phòng chơi lưu trong CSDL và mã hóa tải tin của mã thông báo phiên wsToken.
 */
@Component
public class MaHoaDuLieuAes {

    public static final String PREFIX_AES = "AES:";
    private static final String THUAT_TOAN_CIPHER = "AES/GCM/NoPadding";
    private static final int DO_DAI_IV_BYTES = 12;
    private static final int DO_DAI_TAG_BITS = 128;
    private static final String KHOA_MAC_DINH = "CoTyPhuWeb-AES256-GCM-DefaultSecret-2026";

    private final SecretKeySpec secretKey;
    private final SecureRandom secureRandom = new SecureRandom();

    public MaHoaDuLieuAes() {
        this(KHOA_MAC_DINH);
    }

    @Autowired
    public MaHoaDuLieuAes(@Value("${cotyphu.aes.secret:" + KHOA_MAC_DINH + "}") String rawSecret) {
        String effective = (rawSecret == null || rawSecret.isBlank()) ? KHOA_MAC_DINH : rawSecret.trim();
        this.secretKey = danXuatKhoaAes256(effective);
    }

    private static SecretKeySpec danXuatKhoaAes256(String secret) {
        try {
            MessageDigest sha256 = MessageDigest.getInstance("SHA-256");
            byte[] keyBytes = sha256.digest(secret.getBytes(StandardCharsets.UTF_8));
            return new SecretKeySpec(keyBytes, "AES");
        } catch (GeneralSecurityException e) {
            throw new IllegalStateException("Khong the khoi tao khoa AES-256", e);
        }
    }

    public String maHoa(String banRo) {
        if (banRo == null || banRo.isEmpty()) return banRo;
        return PREFIX_AES + maHoaKhongTienTo(banRo);
    }

    public String maHoaKhongTienTo(String banRo) {
        if (banRo == null) {
            throw new IllegalArgumentException("Du lieu can ma hoa khong duoc null");
        }
        try {
            byte[] iv = new byte[DO_DAI_IV_BYTES];
            secureRandom.nextBytes(iv);

            Cipher cipher = Cipher.getInstance(THUAT_TOAN_CIPHER);
            cipher.init(Cipher.ENCRYPT_MODE, secretKey, new GCMParameterSpec(DO_DAI_TAG_BITS, iv));
            byte[] cipherBytes = cipher.doFinal(banRo.getBytes(StandardCharsets.UTF_8));

            byte[] gop = new byte[iv.length + cipherBytes.length];
            System.arraycopy(iv, 0, gop, 0, iv.length);
            System.arraycopy(cipherBytes, 0, gop, iv.length, cipherBytes.length);
            return Base64.getUrlEncoder().withoutPadding().encodeToString(gop);
        } catch (GeneralSecurityException e) {
            throw new IllegalStateException("Loi ma hoa du lieu AES-GCM", e);
        }
    }

    public String giaiMa(String banMa) {
        if (banMa == null || banMa.isBlank()) {
            throw new IllegalArgumentException("Ban ma AES rong");
        }
        String b64 = banMa.startsWith(PREFIX_AES) ? banMa.substring(PREFIX_AES.length()) : banMa;
        try {
            byte[] raw = Base64.getUrlDecoder().decode(b64.trim());
            if (raw.length <= DO_DAI_IV_BYTES + (DO_DAI_TAG_BITS / 8)) {
                throw new IllegalArgumentException("Ban ma AES khong du do dai IV + GCM Tag");
            }
            byte[] iv = Arrays.copyOfRange(raw, 0, DO_DAI_IV_BYTES);
            byte[] cipherBytes = Arrays.copyOfRange(raw, DO_DAI_IV_BYTES, raw.length);

            Cipher cipher = Cipher.getInstance(THUAT_TOAN_CIPHER);
            cipher.init(Cipher.DECRYPT_MODE, secretKey, new GCMParameterSpec(DO_DAI_TAG_BITS, iv));
            byte[] plainBytes = cipher.doFinal(cipherBytes);
            return new String(plainBytes, StandardCharsets.UTF_8);
        } catch (IllegalArgumentException | GeneralSecurityException e) {
            throw new IllegalArgumentException("Ban ma AES khong hop le hoac da bi sua doi", e);
        }
    }

    public boolean xacMinhChuoiBaoMat(String nhapVao, String luuTrongCsdl) {
        if (nhapVao == null || luuTrongCsdl == null) return false;
        String expectedPlain;
        if (luuTrongCsdl.startsWith(PREFIX_AES)) {
            try {
                expectedPlain = giaiMa(luuTrongCsdl);
            } catch (IllegalArgumentException e) {
                return false;
            }
        } else {
            expectedPlain = luuTrongCsdl;
        }
        return MessageDigest.isEqual(
                nhapVao.getBytes(StandardCharsets.UTF_8),
                expectedPlain.getBytes(StandardCharsets.UTF_8)
        );
    }
}
