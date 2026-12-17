package com.cotyphu;

import com.cotyphu.dao.PhongDAO;
import com.cotyphu.game.QuanLyLuotChoi;
import com.cotyphu.websocket.XuLyWebSocket;
import com.fasterxml.jackson.databind.ObjectMapper;
import org.junit.jupiter.api.Test;
import org.mockito.ArgumentCaptor;
import org.springframework.web.socket.TextMessage;
import org.springframework.web.socket.WebSocketSession;

import java.net.URI;
import java.util.Map;
import java.util.Optional;

import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.junit.jupiter.api.Assertions.assertTrue;
import static org.mockito.ArgumentMatchers.any;
import static org.mockito.ArgumentMatchers.anyMap;
import static org.mockito.ArgumentMatchers.eq;
import static org.mockito.MockMakers.PROXY;
import static org.mockito.MockMakers.SUBCLASS;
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
        var phongDao = mock(PhongDAO.class, withSettings().mockMaker(SUBCLASS));
        when(phongDao.timTheoMaCode("TEST")).thenReturn(Optional.empty());
        var handler = new XuLyWebSocket(mapper, phongDao, quanLy);
        var sender = ketNoi(handler, 7);
        var peer = ketNoi(handler, 8);
        var snap = Map.<String, Object>of("seq", 8, "currentPlayerIndex", 1);
        when(quanLy.xacThucVaCapNhatTrangThai(eq("TEST"), eq(7), eq(0), anyMap()))
                .thenReturn(new QuanLyLuotChoi.KetQuaDongBo(false, 8L, snap));

        handler.handleMessage(sender, new TextMessage("""
                {"loai":"SU_KIEN_BAN_CO","expectedSeat":0,"trangThaiDongBo":{}}
                """));
        handler.handleMessage(sender, new TextMessage("""
                {"loai":"DONG_BO_VAN_CHOI","hieuChinh":true,"trangThaiDongBo":{}}
                """));

        var sent = ArgumentCaptor.forClass(TextMessage.class);
        verify(sender).sendMessage(sent.capture());
        var message = mapper.readTree(sent.getValue().getPayload());
        assertEquals("DONG_BO_VAN_CHOI", message.path("loai").asText());
        assertTrue(message.path("hieuChinh").asBoolean());
        assertEquals(8, message.path("trangThaiDongBo").path("seq").asInt());
        verify(peer, never()).sendMessage(any());
    }

    private WebSocketSession ketNoi(XuLyWebSocket handler, int maTaiKhoan) throws Exception {
        var session = mock(WebSocketSession.class, withSettings().mockMaker(PROXY));
        when(session.getId()).thenReturn("session-" + maTaiKhoan);
        when(session.getUri()).thenReturn(URI.create("ws://localhost/ws/cotyphu?phong=TEST&maTaiKhoan=" + maTaiKhoan));
        when(session.isOpen()).thenReturn(true);
        handler.afterConnectionEstablished(session);
        return session;
    }
}
