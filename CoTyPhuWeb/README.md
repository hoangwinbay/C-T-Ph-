# 🎲 Tỷ Phú Đất Việt 3D - Hành Trình Di Sản (`CoTyPhuWeb`)

Hệ thống trò chơi **Cờ Tỷ Phú Việt Nam 3D** trực tuyến được xây dựng theo kiến trúc **Client – Server (Spring Boot + HTTPS/WSS TLS 1.3 + WebRTC/TURN + PostgreSQL / SQL Server / H2)** kết hợp đồ họa **Three.js 3D Isometric**.

---

## 1. Cấu trúc thư mục dự án

```text
.
├── Dockerfile                         # Đóng gói container Docker (Maven + Temurin JRE 21)
├── tests/                             # Kiểm thử voice chat nhóm (voice.cjs, voice-web.cjs)
└── CoTyPhuWeb/
    ├── PhiaNguoiChoi/                 # Phân hệ Giao diện & Đồ họa 3D phía trình duyệt
    │   ├── giao_dien/                 # 10 màn hình HTML (Đăng nhập, Đăng ký, Trang chủ, Sảnh, Tạo phòng, Phòng Đấu Đơn, Phòng Đấu Đội 2v2, Bàn cờ 3D, Ví Xu, Lịch sử)
    │   ├── giao_dien_trang_tri/       # 8 tệp CSS trang trí đồng bộ tông màu Kem Di Sản & Nút 3D
    │   ├── xu_ly_giao_dien/           # 9 tệp JavaScript xử lý REST API, WebSocket, Voice/WebRTC, AI Bot & Bàn cờ Three.js
    │   ├── hinh_anh/                  # Nền sân cỏ, 8 linh vật (16 sprite frame1/frame2), chân dung & biểu tượng giao diện
    │   └── tests/                     # Kiểm thử đồng bộ bàn cờ, voice và cửa hàng nhân vật (*.test.cjs)
    ├── MayChuJava/                    # Phân hệ Máy chủ Java 21 / Spring Boot 3.4.4
    │   ├── src/main/java/com/cotyphu/
    │   │   ├── config/                # CauHinhCoSoDuLieu & CauHinhTls (mã hóa HTTPS/WSS TLS 1.3, HSTS, tự chuyển hướng 8080 -> 8443)
    │   │   ├── controller/            # 8 REST Controller (Tài khoản, Trang chủ, Phòng, Bạn bè, Ván chơi, Ví Xu, Lịch sử, TURN)
    │   │   ├── dao/                   # 7 lớp DAO truy xuất dữ liệu qua Spring JDBC
    │   │   ├── game/                  # 5 lớp lõi luật chơi, bàn cờ 40 ô, xúc xắc & quản lý lượt
    │   │   ├── model/                 # 8 thực thể dữ liệu cốt lõi
    │   │   ├── websocket/             # CauHinhWebSocket & XuLyWebSocket đồng bộ thời gian thực, chat, tín hiệu voice & tự rời phòng sau 5s khi mất kết nối
    │   │   └── CoTyPhuApplication.java
    │   ├── src/main/resources/        # application.properties, keystore PKCS#12 TLS & thư viện tĩnh 3D (/static/libs)
    │   ├── src/test/                  # 4 bộ kiểm thử JUnit 5 (Mã hóa TLS/WSS, Đăng nhập, Luật chơi & Ví Xu, Bảo mật WebSocket)
    │   └── pom.xml
    ├── CoSoDuLieu/                    # 4 kịch bản SQL khởi tạo CSDL (12 bảng, 40 địa danh, 4 linh vật shop & 4 tài khoản mẫu)
    ├── TURN.md                        # Hướng dẫn dựng máy chủ coturn cho voice chat nhóm
    └── README.md
```

---

## 2. Hướng dẫn khởi chạy

### Bước 1: Cơ sở dữ liệu (Tùy chọn)
Thứ tự ưu tiên kết nối trong `CauHinhCoSoDuLieu`:
1. **PostgreSQL (ưu tiên cao nhất khi deploy):** đặt biến môi trường `DATABASE_URL` (kèm `DATABASE_USERNAME`, `DATABASE_PASSWORD` nếu cần tách riêng).
2. **Microsoft SQL Server (`localhost:1433`):** thực thi lần lượt 4 tệp trong `CoSoDuLieu/` (`TaoCoSoDuLieu.sql`, `TaoBang.sql`, `DuLieuDiaDanh.sql`, `DuLieuXuBanDau.sql`), sau đó cập nhật cấu hình trong `MayChuJava/src/main/resources/application.properties`.
3. **H2 tự động (mặc định khi chạy local):** lưu bền vững tại `${user.home}/.cotyphu-web/data/cotyphu_db` và tự nạp sẵn 40 ô địa danh cùng 4 tài khoản mẫu.

### Bước 2: Chạy Máy Chủ Java Mã Hóa TLS 1.3 (HTTPS/WSS Cổng `8443`, Tự chuyển hướng từ `8080`)
Đóng gói JAR rồi chạy bằng `java -jar` (khuyến nghị trên Windows, tránh lỗi nạp class khi đường dẫn có dấu tiếng Việt/khoảng trắng):
```powershell
cd CoTyPhuWeb\MayChuJava
.\mvnw.cmd -B -DskipTests package
$env:COTYPHU_FRONTEND_DIR = "$PWD\..\PhiaNguoiChoi"
java -XX:+UseSerialGC -Xms64m -Xmx320m -jar target\cotyphu-web-1.0.0.jar
```
*(Nếu muốn chạy chế độ HTTP thường không bật SSL cục bộ, đặt `$env:SSL_ENABLED="false"` và `$env:PORT="8080"`).*

Hoặc chạy trực tiếp bằng Maven (khi đường dẫn không có ký tự đặc biệt):
```powershell
cd CoTyPhuWeb\MayChuJava
.\mvnw.cmd spring-boot:run
```

> **Voice chat qua mạng (tùy chọn):** Đặt `TURN_URLS` và `TURN_SECRET` theo hướng dẫn trong `TURN.md`. Nếu không đặt, voice chat chỉ dùng STUN.

### Bước 3: Mở Trình Duyệt & Trải Nghiệm
* Truy cập trực tiếp qua TLS: **https://localhost:8443** (hoặc **http://localhost:8080** sẽ tự động chuyển hướng `307` sang `https://localhost:8443`; lần đầu mở chứng chỉ nội bộ có thể cài tệp `MayChuJava/src/main/resources/keystore/cotyphu-tls.cer` hoặc chọn *Advanced -> Proceed to localhost*).
* **Tài khoản mẫu có sẵn (Mật khẩu chung: `123456`):**
  * `soixam` (50,000 Xu)
  * `meolaitau` (35,000 Xu)
  * `cunvayxanh` (28,000 Xu)
  * `chobecgie` (42,000 Xu)
* **Test nhiều người chơi trên cùng 1 máy:** Nhờ cơ chế phiên độc lập theo từng tab (`sessionStorage`), bạn có thể mở 2–4 tab trình duyệt, đăng nhập các tài khoản mẫu khác nhau, cùng vào 1 mã phòng chờ (Đấu Đơn hoặc Đấu Đội 2v2) để trò chuyện và thi đấu trực tuyến qua WebSocket.

---

## 3. Triển khai (Deploy)
* **Docker:** Sử dụng `Dockerfile` ở thư mục gốc (`healthCheck`: `/api/trang-chu/tong-quan`). Đặt biến môi trường `DATABASE_URL` để dùng PostgreSQL bền vững.
* **Tunnel nhanh khi chạy local:** Có thể mở public bằng Cloudflare Quick Tunnel (`cloudflared tunnel --url http://localhost:8080`).
