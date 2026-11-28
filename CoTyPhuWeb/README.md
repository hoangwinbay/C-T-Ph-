# 🎲 Tỷ Phú Đất Việt 3D - Hành Trình Di Sản (`CoTyPhuWeb`)

Hệ thống trò chơi **Cờ Tỷ Phú Việt Nam 3D** trực tuyến được xây dựng theo kiến trúc **Client – Server (Spring Boot + WebSocket + SQL Server/H2)** kết hợp đồ họa **Three.js 3D Isometric** sinh động.

---

## 1. Cấu trúc thư mục dự án

```text
CoTyPhuWeb/
├── PhiaNguoiChoi/                 # Phân hệ Giao diện & Đồ họa 3D phía trình duyệt
│   ├── giao_dien/                 # 9 màn hình HTML (Đăng nhập, Đăng ký, Trang chủ, Phòng, Bàn cờ 3D, Ví Xu, Lịch sử)
│   ├── giao_dien_trang_tri/       # 7 tệp CSS trang trí đồng bộ tông màu Kem Di Sản & Nút 3D
│   ├── xu_ly_giao_dien/           # 8 tệp JavaScript xử lý REST API, WebSocket, AI Bot & Bàn cờ Three.js
│   └── hinh_anh/                  # Tài nguyên nền sân cỏ, 4 linh vật, địa danh & biểu tượng giao diện
├── MayChuJava/                    # Phân hệ Máy chủ Java Spring Boot 3.4
│   ├── src/main/java/com/cotyphu/
│   │   ├── config/                # CauHinhCoSoDuLieu (ưu tiên SQL Server :1433, tự động dự phòng H2)
│   │   ├── controller/            # 6 REST Controller phục vụ toàn bộ nghiệp vụ
│   │   ├── dao/                   # 6 lớp DAO truy xuất dữ liệu qua Spring JDBC
│   │   ├── game/                  # 5 lớp lõi luật chơi, bàn cờ 40 ô, xúc xắc & quản lý lượt
│   │   ├── model/                 # 8 thực thể dữ liệu cốt lõi
│   │   ├── websocket/             # CauHinhWebSocket & XuLyWebSocket đồng bộ thời gian thực
│   │   └── CoTyPhuApplication.java
│   ├── src/main/resources/        # application.properties & thư viện tĩnh 3D (/static/libs)
│   ├── src/test/                  # Kiểm thử tự động JUnit 5 cho Luật chơi & Ví Xu
│   └── pom.xml
├── CoSoDuLieu/                    # Bộ kịch bản SQL khởi tạo CSDL, 8 bảng, 40 địa danh & tài khoản mẫu
├── TaiLieu/                       # BaoCao.docx & SoDoKienTruc.drawio
└── README.md
```

---

## 2. Hướng dẫn khởi chạy nhanh

### Bước 1: Cơ sở dữ liệu (Tùy chọn)
* **Tự động chạy ngay:** Nếu chưa cấu hình SQL Server, `CauHinhCoSoDuLieu` sẽ tự động chuyển sang cơ sở dữ liệu nhúng **H2 bền vững** tại `MayChuJava/data/cotyphu_db` và tự động nạp sẵn 40 ô địa danh Việt Nam cùng 4 tài khoản mẫu.
* **Chạy với Microsoft SQL Server (`localhost:1433`):** Thực thi lần lượt 4 tệp trong `CoSoDuLieu/`:
  1. `TaoCoSoDuLieu.sql`
  2. `TaoBang.sql`
  3. `DuLieuDiaDanh.sql`
  4. `DuLieuXuBanDau.sql`
  Sau đó cập nhật tài khoản/mật khẩu SQL Server trong `MayChuJava/src/main/resources/application.properties`.

### Bước 2: Chạy Máy Chủ Java (Cổng `8080`)
```powershell
cd CoTyPhuWeb\MayChuJava
.\mvnw.cmd spring-boot:run
```

### Bước 3: Mở Trình Duyệt & Trải Nghiệm
* Truy cập: **http://localhost:8080**
* **Tài khoản mẫu có sẵn (Mật khẩu chung: `123456`):**
  * `soixam` (50,000 Xu)
  * `meolaitau` (35,000 Xu)
  * `cunvayxanh` (28,000 Xu)
  * `chobecgie` (42,000 Xu)
* **Test nhiều người chơi trên cùng 1 máy:** Nhờ cơ chế phiên độc lập theo từng tab (`sessionStorage`), bạn có thể mở 2–4 tab trình duyệt, đăng nhập các tài khoản mẫu khác nhau, cùng vào 1 mã phòng chờ để trò chuyện và thi đấu trực tuyến qua WebSocket.
