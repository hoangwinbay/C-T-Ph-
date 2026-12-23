package com.cotyphu;

import com.cotyphu.dao.PhongDAO;
import com.cotyphu.game.QuanLyLuotChoi;
import com.cotyphu.model.NguoiChoi;
import com.cotyphu.model.PhongChoi;
import com.cotyphu.websocket.XacThucWebSocket;
import com.cotyphu.websocket.XuLyWebSocket;
import com.fasterxml.jackson.databind.ObjectMapper;
import org.junit.jupiter.api.Test;
import org.mockito.ArgumentCaptor;
import org.springframework.web.socket.CloseStatus;
import org.springframework.web.socket.TextMessage;
import org.springframework.web.socket.WebSocketSession;

import java.net.URI;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.Optional;

import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.junit.jupiter.api.Assertions.assertFalse;
import static org.junit.jupiter.api.Assertions.assertTrue;
import static org.mockito.ArgumentMatchers.any;
import static org.mockito.ArgumentMatchers.anyMap;
import static org.mockito.ArgumentMatchers.eq;
import static org.mockito.MockMakers.PROXY;
import static org.mockito.MockMakers.SUBCLASS;
import static org.mockito.Mockito.atLeastOnce;
import static org.mockito.Mockito.clearInvocations;
import static org.mockito.Mockito.mock;
import static org.mockito.Mockito.never;
import static org.mockito.Mockito.verify;
import static org.mockito.Mockito.when;
import static org.mockito.Mockito.withSettings;

class DongBoWebSocketTest {
    @Test
    void chiMayChuGuiHieuChinhKhiBanSaoBiTuChoi() throws Exception {
        var mapper = new ObjectMapper();
        var quanLy = mock(QuanLyLuotChoi.class, withSettings().mockMaker(SUBCLASS));
        when(quanLy.layBanSaoTrangThai("TEST")).thenReturn(null);
        when(quanLy.laThanhVienPhong("TEST", 7)).thenReturn(true);
        when(quanLy.laThanhVienPhong("TEST", 8)).thenReturn(true);
        var phongDao = mock(PhongDAO.class, withSettings().mockMaker(SUBCLASS));
        when(phongDao.timTheoMaCode("TEST")).thenReturn(Optional.empty());
        var handler = new XuLyWebSocket(mapper, phongDao, quanLy);
        var sender = ketNoi(handler, 7, "s7", "tok7");
        var peer = ketNoi(handler, 8, "s8", "tok8");
        var snap = Map.<String, Object>of("seq", 8, "currentPlayerIndex", 1);
        when(quanLy.xacThucVaCapNhatTrangThai(eq("TEST"), eq(7), eq(0), anyMap()))
                .thenReturn(new QuanLyLuotChoi.KetQuaDongBo(false, 8L, snap));

        handler.handleMessage(sender, new TextMessage("""
                {"loai":"SU_KIEN_BAN_CO","maTaiKhoan":8,"expectedSeat":0,"trangThaiDongBo":{}}
                """));
        handler.handleMessage(sender, new TextMessage("""
                {"loai":"SU_KIEN_BAN_CO","maTaiKhoan":8,"expectedSeat":0}
                """));
        handler.handleMessage(sender, new TextMessage("""
                {"loai":"DONG_BO_VAN_CHOI","hieuChinh":true,"trangThaiDongBo":{}}
                """));
        handler.handleMessage(sender, new TextMessage("""
                {"loai":"KHONG_HOP_LE","noiDung":"spam"}
                """));
        handler.handleMessage(sender, new TextMessage("""
                {"loai":"TUNG_XUC_XAC"}
                """));

        var sent = ArgumentCaptor.forClass(TextMessage.class);
        verify(sender).sendMessage(sent.capture());
        var message = mapper.readTree(sent.getValue().getPayload());
        assertEquals("DONG_BO_VAN_CHOI", message.path("loai").asText());
        assertTrue(message.path("hieuChinh").asBoolean());
        assertEquals(8, message.path("trangThaiDongBo").path("seq").asInt());
        verify(peer, never()).sendMessage(any());
    }

    @Test
    void tuChoiPhienChuaXacThucVaKhongPhaiThanhVienPhong() throws Exception {
        var mapper = new ObjectMapper();
        var quanLy = mock(QuanLyLuotChoi.class, withSettings().mockMaker(SUBCLASS));
        when(quanLy.laThanhVienPhong("TEST", 99)).thenReturn(false);
        var phongDao = mock(PhongDAO.class, withSettings().mockMaker(SUBCLASS));
        var handler = new XuLyWebSocket(mapper, phongDao, quanLy);

        var unauth = mock(WebSocketSession.class, withSettings().mockMaker(PROXY));
        when(unauth.getId()).thenReturn("unauth");
        when(unauth.getUri()).thenReturn(URI.create("ws://localhost/ws/cotyphu?phong=TEST&maTaiKhoan=7"));
        when(unauth.getAttributes()).thenReturn(new HashMap<>());
        when(unauth.isOpen()).thenReturn(true);
        handler.afterConnectionEstablished(unauth);
        var statusUnauth = ArgumentCaptor.forClass(CloseStatus.class);
        verify(unauth).close(statusUnauth.capture());
        assertEquals(CloseStatus.POLICY_VIOLATION.getCode(), statusUnauth.getValue().getCode());

        var outsider = ketNoi(handler, 99, "s99", "tok99");
        var statusOutsider = ArgumentCaptor.forClass(CloseStatus.class);
        verify(outsider).close(statusOutsider.capture());
        assertEquals(CloseStatus.POLICY_VIOLATION.getCode(), statusOutsider.getValue().getCode());
    }

    @Test
    void chongGiaMaoDanhTinhChatVaVoicePeerVaKetThucVan() throws Exception {
        var mapper = new ObjectMapper();
        var quanLy = mock(QuanLyLuotChoi.class, withSettings().mockMaker(SUBCLASS));
        when(quanLy.layBanSaoTrangThai("TEST")).thenReturn(null);
        when(quanLy.laThanhVienPhong("TEST", 7)).thenReturn(true);
        when(quanLy.laThanhVienPhong("TEST", 8)).thenReturn(true);

        var nc7 = new NguoiChoi();
        nc7.setMaTaiKhoan(7);
        nc7.setTenHienThi("Sói Xám");
        nc7.setViTriGhe(0);
        nc7.setNhanVat(0);

        var nc8 = new NguoiChoi();
        nc8.setMaTaiKhoan(8);
        nc8.setTenHienThi("Mèo Lái Tàu");
        nc8.setViTriGhe(1);
        nc8.setNhanVat(1);

        var phong = new PhongChoi();
        phong.setMaPhong(1);
        phong.setMaCode("TEST");
        phong.setTrangThai("DANG_CHOI");
        phong.setDanhSachNguoiChoi(List.of(nc7, nc8));

        var phongDao = mock(PhongDAO.class, withSettings().mockMaker(SUBCLASS));
        when(phongDao.timTheoMaCode("TEST")).thenReturn(Optional.of(phong));

        var handler = new XuLyWebSocket(mapper, phongDao, quanLy);
        var s7 = ketNoi(handler, 7, "s7", "tok7");
        var s8 = ketNoi(handler, 8, "s8", "tok8");
        clearInvocations(s7, s8);

        // 1. s8 cố tình giả mạo tên và ghế 0 của Sói Xám trong CHAT_PHONG -> máy chủ phải ép về Mèo Lái Tàu (ghế 1)
        handler.handleMessage(s8, new TextMessage("""
                {"loai":"CHAT_PHONG","nguoiGui":"Sói Xám","viTriGhe":0,"nhanVat":0,"noiDung":"Xin chào\\u0007"}
                """));
        var chatCaptor = ArgumentCaptor.forClass(TextMessage.class);
        verify(s7).sendMessage(chatCaptor.capture());
        var chatJson = mapper.readTree(chatCaptor.getValue().getPayload());
        assertEquals("Mèo Lái Tàu", chatJson.path("nguoiGui").asText());
        assertEquals(1, chatJson.path("viTriGhe").asInt());
        assertEquals(1, chatJson.path("nhanVat").asInt());
        assertEquals("Xin chào", chatJson.path("noiDung").asText());
        clearInvocations(s7, s8);

        // 2. s7 đăng ký voicePeerId "v_peer_7"; s8 cố tình giả mạo "from":"v_peer_7" gửi LEAVE để phá mic s7 -> bị chặn
        handler.handleMessage(s7, new TextMessage("""
                {"loai":"VOICE_SIGNAL","action":"JOIN","from":"v_peer_7","hasAudio":true}
                """));
        verify(s8).sendMessage(any(TextMessage.class));
        clearInvocations(s7, s8);

        handler.handleMessage(s8, new TextMessage("""
                {"loai":"VOICE_SIGNAL","action":"LEAVE","from":"v_peer_7"}
                """));
        verify(s7, never()).sendMessage(any());

        // 3. s8 không giữ lượt cố phát KET_THUC_VAN giả -> bị chặn; s7 được quyền phát nhưng bị lọc bỏ trường ketQua giả
        when(quanLy.kiemTraQuyenKetThucVan("TEST", 8, 1)).thenReturn(false);
        when(quanLy.kiemTraQuyenKetThucVan("TEST", 7, 0)).thenReturn(true);

        handler.handleMessage(s8, new TextMessage("""
                {"loai":"KET_THUC_VAN","viTriGheThang":1,"title":"HACK"}
                """));
        verify(s7, never()).sendMessage(any());

        handler.handleMessage(s7, new TextMessage("""
                {"loai":"KET_THUC_VAN","viTriGheThang":0,"title":"THẮNG ĐỘT TỬ","ketQua":{"quyThuongXu":999999}}
                """));
        var endCaptor = ArgumentCaptor.forClass(TextMessage.class);
        verify(s8).sendMessage(endCaptor.capture());
        var endJson = mapper.readTree(endCaptor.getValue().getPayload());
        assertEquals("KET_THUC_VAN", endJson.path("loai").asText());
        assertFalse(endJson.has("ketQua"));
    }

    @Test
    void gioiHanKetNoiThuHoiPhienVaNgatFloodRateLimit() throws Exception {
        var mapper = new ObjectMapper();
        var quanLy = mock(QuanLyLuotChoi.class, withSettings().mockMaker(SUBCLASS));
        when(quanLy.layBanSaoTrangThai("TEST")).thenReturn(null);
        when(quanLy.laThanhVienPhong("TEST", 7)).thenReturn(true);
        when(quanLy.laThanhVienPhong("TEST", 8)).thenReturn(true);
        var phongDao = mock(PhongDAO.class, withSettings().mockMaker(SUBCLASS));
        when(phongDao.timTheoMaCode("TEST")).thenReturn(Optional.empty());
        var handler = new XuLyWebSocket(mapper, phongDao, quanLy);

        // 1. Kiểm tra PING -> PONG và thu hồi phiên theo wsToken khi đăng xuất / rời phòng
        var s7 = ketNoi(handler, 7, "s7-main", "tok-logout-7");
        var s8 = ketNoi(handler, 8, "s8-main", "tok-8");
        handler.handleMessage(s7, new TextMessage("{\"loai\":\"PING\"}"));
        var pongCaptor = ArgumentCaptor.forClass(TextMessage.class);
        verify(s7).sendMessage(pongCaptor.capture());
        assertEquals("PONG", mapper.readTree(pongCaptor.getValue().getPayload()).path("loai").asText());

        handler.dongPhienTheoToken("tok-logout-7");
        verify(s7).close(any(CloseStatus.class));
        verify(s8, never()).close(any(CloseStatus.class));

        handler.dongPhienTrongPhong("TEST", 8);
        verify(s8).close(any(CloseStatus.class));
        handler.afterConnectionClosed(s7, CloseStatus.NORMAL);
        handler.afterConnectionClosed(s8, CloseStatus.NORMAL);

        // 2. Giới hạn tối đa 8 kết nối đồng thời trên 1 tài khoản
        for (int i = 0; i < 8; i++) {
            assertTrue(handler.choPhepMoKetNoiMoi(7, "10.0.0.1"));
            ketNoi(handler, 7, "s7-" + i, "tok-" + i);
        }
        assertFalse(handler.choPhepMoKetNoiMoi(7, "10.0.0.1"));
        var extra = ketNoi(handler, 7, "s7-overflow", "tok-over");
        var overflowClose = ArgumentCaptor.forClass(CloseStatus.class);
        verify(extra).close(overflowClose.capture());
        assertEquals(CloseStatus.POLICY_VIOLATION.getCode(), overflowClose.getValue().getCode());

        // 3. Spam vượt ngưỡng Rate Limit liên tiếp -> tự động ngắt kết nối (1008 POLICY_VIOLATION)
        var flooder = ketNoi(handler, 8, "s8-flood", "tok-flood");
        for (int i = 0; i < 75; i++) {
            handler.handleMessage(flooder, new TextMessage("{\"loai\":\"PING\"}"));
        }
        var floodClose = ArgumentCaptor.forClass(CloseStatus.class);
        verify(flooder, atLeastOnce()).close(floodClose.capture());
        assertEquals(CloseStatus.POLICY_VIOLATION.getCode(), floodClose.getValue().getCode());
    }

    private WebSocketSession ketNoi(XuLyWebSocket handler, int maTaiKhoan, String sessionId, String wsToken) throws Exception {
        var session = mock(WebSocketSession.class, withSettings().mockMaker(PROXY));
        Map<String, Object> attrs = new HashMap<>();
        attrs.put(XacThucWebSocket.ATTR_MA_TAI_KHOAN, maTaiKhoan);
        attrs.put(XacThucWebSocket.ATTR_WS_TOKEN, wsToken);
        attrs.put(XacThucWebSocket.ATTR_CLIENT_IP, "10.0.0.1");
        when(session.getId()).thenReturn(sessionId);
        when(session.getUri()).thenReturn(URI.create("ws://localhost/ws/cotyphu?phong=TEST"));
        when(session.getAttributes()).thenReturn(attrs);
        when(session.isOpen()).thenReturn(true);
        handler.afterConnectionEstablished(session);
        return session;
    }
}
