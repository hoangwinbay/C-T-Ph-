# Tài Liệu Cấu Trúc Thư Mục & Chức Năng Từng Tệp Tin (`CoTyPhuWeb`)

> [!NOTE]
> Tài liệu được tổng hợp trực tiếp từ mã nguồn mới nhất trên nhánh `main` (commit `414298d`) của kho lưu trữ `https://github.com/hoangwinbay/C-T-Ph-.git` tại thư mục làm việc `d:/CoTyPhu`.

---

## 1. Sơ Đồ Tổng Quan Cây Thư Mục

```text
d:/CoTyPhu/
├── Dockerfile                              # Kịch bản đóng gói Docker đa giai đoạn (Maven JDK 21 -> JRE 21 Alpine)
├── .dockerignore                           # Danh sách loại trừ tệp thừa khi build Docker image
├── .gitignore                              # Danh sách loại trừ thư mục biên dịch, CSDL cục bộ & cấu hình IDE
├── tests/                                  # Bộ kiểm thử tự động tích hợp trình duyệt (Playwright Voice/TURN)
│   ├── voice.cjs
│   └── voice-web.cjs
└── CoTyPhuWeb/                             # Thư mục gốc của hệ thống Tỷ Phú Đất Việt 3D
    ├── README.md                           # Hướng dẫn cài đặt, khởi chạy & triển khai dự án
    ├── TURN.md                             # Hướng dẫn triển khai máy chủ coturn cho Voice Chat nhóm qua NAT
    ├── TaiLieu/                            # Thư mục lưu trữ tài liệu kỹ thuật & báo cáo học phần
    │   ├── CauTrucThuMucVaTepTin.md
    │   ├── BaoCaoLapTrinhMang.md
    │   └── BaoCaoLapTrinhMang.docx
    ├── CoSoDuLieu/                         # Bộ kịch bản SQL khởi tạo lược đồ CSDL & dữ liệu mẫu
    │   ├── TaoCoSoDuLieu.sql
    │   ├── TaoBang.sql
    │   ├── DuLieuDiaDanh.sql
    │   └── DuLieuXuBanDau.sql
    ├── MayChuJava/                         # Phân hệ Backend (Java 21 + Spring Boot 3.4.4 + WebSocket + JDBC)
    │   ├── pom.xml
    │   ├── mvnw.cmd
    │   ├── .mvn/wrapper/maven-wrapper.properties
    │   ├── src/main/java/com/cotyphu/
    │   │   ├── CoTyPhuApplication.java
    │   │   ├── config/                     # (3 tệp) Cấu hình CSDL, TLS 1.3 HTTPS/WSS & Mã hóa dữ liệu AES-256-GCM
    │   │   ├── websocket/                  # (3 tệp) Bắt tay xác thực, token phiên & định tuyến WebSocket
    │   │   ├── controller/                 # (8 tệp) Các RESTful API Controller phục vụ Client
    │   │   ├── dao/                        # (7 tệp) Tầng truy xuất cơ sở dữ liệu qua Spring JdbcTemplate
    │   │   ├── game/                       # (5 tệp) Lõi luật chơi, bàn cờ 40 ô, xúc xắc & đồng bộ lượt
    │   │   └── model/                      # (8 tệp) Các thực thể dữ liệu (POJO) ánh xạ bảng CSDL
    │   ├── src/main/resources/
    │   │   ├── application.properties
    │   │   └── static/libs/                # (5 tệp) Thư viện đồ họa Three.js, dữ liệu bàn cờ & sprite gốc
    │   └── src/test/java/com/cotyphu/      # (4 tệp) Bộ kiểm thử tự động JUnit 5 & Mockito phía Server
    └── PhiaNguoiChoi/                      # Phân hệ Frontend (HTML5 / CSS3 / Vanilla JS / Three.js / WebRTC)
        ├── giao_dien/                      # (10 tệp) Các màn hình giao diện người dùng (.html)
        ├── giao_dien_trang_tri/            # (8 tệp) Hệ thống định dạng thẩm mỹ tông Kem Di Sản & Nút 3D (.css)
        ├── xu_ly_giao_dien/                # (9 tệp) Mô-đun kết nối mạng, logic sảnh, voice & bàn cờ 3D (.js)
        ├── hinh_anh/                       # Tài nguyên ảnh nền, biểu tượng, chân dung & 16 frame linh vật
        │   ├── ban_co/
        │   ├── giao_dien/
        │   ├── nhan_vat/
        │   └── quan_co/
        └── tests/                          # (3 tệp) Bộ kiểm thử đơn vị Node.js cho đồng bộ mạng, voice & shop
```

---

## 2. Tác Dụng Của Từng Thư Mục (Folder)

| Thư mục | Vai trò & Chức năng trong kiến trúc hệ thống |
| :--- | :--- |
| `d:/CoTyPhu/` | Thư mục gốc của kho mã Git, chứa cấu hình đóng gói container Docker và bộ kiểm thử đầu-cuối (E2E) cấp hệ thống. |
| `tests/` | Chứa kịch bản kiểm thử tự động bằng Playwright trên trình duyệt Chrome thật nhằm xác minh luồng âm thanh WebRTC/TURN đa người chơi (4 kết nối đồng thời, 12 luồng RTP). |
| `CoTyPhuWeb/` | Thư mục trung tâm gom nhóm toàn bộ 3 tầng của ứng dụng: Giao diện người chơi (`PhiaNguoiChoi`), Máy chủ ứng dụng (`MayChuJava`) và Cơ sở dữ liệu (`CoSoDuLieu`). |
| `CoTyPhuWeb/TaiLieu/` | Lưu trữ tài liệu đặc tả cấu trúc mã nguồn và báo cáo chuyên đề Lập trình mạng của dự án. |
| `CoTyPhuWeb/CoSoDuLieu/` | Chứa các kịch bản T-SQL chuẩn hóa để khởi tạo cơ sở dữ liệu `CoTyPhuDB`, tạo bảng quan hệ, nạp 40 địa danh Việt Nam và 4 tài khoản mẫu ban đầu. |
| `CoTyPhuWeb/MayChuJava/` | Dự án Maven Spring Boot 3.4.4 đóng vai trò máy chủ HTTP, cổng REST API, máy chủ WebSocket thời gian thực và bộ điều phối dữ liệu bền vững. |
| `.../com/cotyphu/config/` | Quản lý kết nối cơ sở dữ liệu đa môi trường (tự động chọn theo thứ tự ưu tiên: PostgreSQL `DATABASE_URL` -> Microsoft SQL Server `:1433` -> H2 nhúng bền vững) và tự động di trú/khởi tạo dữ liệu khi khởi động. |
| `.../com/cotyphu/websocket/` | Thành phần cốt lõi của lập trình mạng thời gian thực: kiểm tra bảo mật bắt tay (Origin, `wsToken`, `HttpSession`), giới hạn tốc độ gói tin (rate-limit), quản lý kênh phòng (`kenhPhong`), phát quảng bá (broadcast) sự kiện bàn cờ, chat phòng, chuyển tiếp tín hiệu WebRTC/Audio và tự động dọn người chơi mất kết nối sau 5 giây. |
| `.../com/cotyphu/controller/` | Tiếp nhận các yêu cầu HTTP RESTful (`/api/**`) từ trình duyệt, kiểm tra quyền phiên đăng nhập và trả về dữ liệu JSON hoặc chuyển tiếp trang chủ. |
| `.../com/cotyphu/dao/` | Tầng Data Access Object sử dụng `JdbcTemplate` và giao dịch `@Transactional` để đọc/ghi an toàn vào 12 bảng dữ liệu, chống âm số dư Ví Xu khi có truy cập đồng thời. |
| `.../com/cotyphu/game/` | Tầng nghiệp vụ trò chơi (Domain & Turn Authority): mô hình hóa bàn cờ 40 ô, công thức giá xây dựng/tiền thuê/thanh lý, điều kiện thắng đột tử, tung xúc xắc từ máy chủ và kiểm soát thẩm quyền lượt đi (`seq`, quyền điều phối Bot). |
| `.../com/cotyphu/model/` | Định nghĩa các lớp đối tượng thực thể (Entity/DTO) truyền tải giữa CSDL, tầng xử lý Java và bộ tuần tự hóa JSON Jackson. |
| `.../src/main/resources/static/libs/` | Phục vụ các thư viện tĩnh qua đường dẫn `/libs/**` gồm engine đồ họa 3D `three.min.js`, dữ liệu 40 ô bàn cờ, texture tiền giấy và pháo giấy chiến thắng. |
| `.../MayChuJava/src/test/` | Chứa các lớp kiểm thử tự động JUnit 5 & Mockito kiểm chứng bảo mật WebSocket, hiệu chỉnh đồng bộ, luật chơi, chống trừ Xu kép đa luồng và phân quyền cửa hàng. |
| `CoTyPhuWeb/PhiaNguoiChoi/` | Phân hệ máy khách Web chạy trực tiếp trên trình duyệt mà không cần bước biên dịch bundler phức tạp, được máy chủ Spring Boot ánh xạ tĩnh trực tiếp. |
| `.../PhiaNguoiChoi/giao_dien/` | Chứa 10 trang HTML5 tương ứng với từng màn hình chức năng của trò chơi (đăng nhập, đăng ký, sảnh trang chủ, danh sách phòng, tạo phòng, phòng chờ Đấu Đơn, phòng chờ Đấu Đội 2v2, bàn cờ 3D, ví xu, lịch sử). |
| `.../PhiaNguoiChoi/giao_dien_trang_tri/` | Chứa các tệp CSS thiết kế giao diện đồng bộ theo phong cách "Kem Di Sản", nút bấm nổi 3D, thẻ nhân vật, bảng điều khiển HUD trong trận và bong bóng thoại truyện tranh. |
| `.../PhiaNguoiChoi/xu_ly_giao_dien/` | Chứa toàn bộ mã JavaScript phía trình duyệt: thư viện lõi kết nối mạng (`ket_noi_may_chu.js`), xử lý từng màn hình sảnh và engine bàn cờ 3D Isometric (`ban_co.js`). |
| `.../PhiaNguoiChoi/hinh_anh/` | Tổ chức tài nguyên hình ảnh theo 4 nhóm con: `ban_co/` (nền sân cỏ), `giao_dien/` (logo, đồng xu SVG), `nhan_vat/` (4 ảnh chân dung đại diện) và `quan_co/` (16 khung hình động `frame1`/`frame2` của 8 linh vật). |
| `.../PhiaNguoiChoi/tests/` | Bộ kiểm thử đơn vị chạy bằng `node:test` và `node:vm` để kiểm chứng độc lập logic hiệu chỉnh trạng thái mạng của bàn cờ, âm thanh bước nhảy và bảo mật cửa hàng nhân vật phía Client. |

---

## 3. Tác Dụng Chi Tiết Của Từng Tệp Tin (File)

### 3.1. Nhóm Tệp Cấu Hình Gốc, Triển Khai & Kiểm Thử E2E

| Tệp tin | Chức năng chi tiết |
| :--- | :--- |
| [Dockerfile](file:///d:/CoTyPhu/Dockerfile) | Định nghĩa quy trình build Docker 2 giai đoạn: giai đoạn 1 dùng `maven:3.9.9-eclipse-temurin-21-alpine` đóng gói fat-JAR; giai đoạn 2 chạy trên `eclipse-temurin:21-jre-alpine` tối ưu bộ nhớ (`-XX:+UseSerialGC -Xms64m -Xmx320m`), mở cổng `8080`. |
| [.dockerignore](file:///d:/CoTyPhu/.dockerignore) | Loại bỏ thư mục `.git`, `target`, `data` và tệp tạm khi đẩy ngữ cảnh build sang Docker daemon. |
| [.gitignore](file:///d:/CoTyPhu/.gitignore) | Ngăn Git theo dõi các tệp biên dịch (`target/`, `*.class`), dữ liệu H2 cục bộ (`data/`, `*.mv.db`) và thư mục cấu hình máy cá nhân. |
| [README.md](file:///d:/CoTyPhu/CoTyPhuWeb/README.md) | Tài liệu tổng quan dự án, thứ tự ưu tiên kết nối CSDL (PostgreSQL / SQL Server / H2), lệnh đóng gói chạy máy chủ, danh sách tài khoản mẫu và hướng dẫn deploy. |
| [TURN.md](file:///d:/CoTyPhu/CoTyPhuWeb/TURN.md) | Hướng dẫn cài đặt container `coturn/coturn` trên VPS Linux (cổng `3478` TCP/UDP và dải relay `49160–49259` UDP) kèm sinh khóa bí mật `TURN_SECRET` để hỗ trợ Voice Chat xuyên NAT khác mạng. |
| [voice.cjs](file:///d:/CoTyPhu/tests/voice.cjs) | Kịch bản Playwright khởi tạo 4 client WebRTC giả lập luồng micro trong cùng trang, xác minh đủ 12 kết nối âm thanh (`inbound-rtp` `totalAudioEnergy` tăng đều) và kiểm tra nút bật/tắt loa. |
| [voice-web.cjs](file:///d:/CoTyPhu/tests/voice-web.cjs) | Kịch bản Playwright kiểm thử tích hợp toàn luồng trên máy chủ thật: đăng ký 4 tài khoản, tạo phòng, kiểm tra Voice Chat tại phòng chờ (hỗ trợ ép relay TURN qua `TEST_TURN=1`), sau đó bấm bắt đầu trận và xác minh lại 12 luồng âm thanh trên màn bàn cờ 3D. |

---

### 3.2. Nhóm Kịch Bản Cơ Sở Dữ Liệu (`CoTyPhuWeb/CoSoDuLieu/`)

| Tệp tin | Chức năng chi tiết |
| :--- | :--- |
| [TaoCoSoDuLieu.sql](file:///d:/CoTyPhu/CoTyPhuWeb/CoSoDuLieu/TaoCoSoDuLieu.sql) | Khởi tạo cơ sở dữ liệu `CoTyPhuDB` trên SQL Server với bảng mã tiếng Việt `Vietnamese_CI_AS` và bật chế độ cô lập giao dịch `READ_COMMITTED_SNAPSHOT ON` giảm khóa đọc/ghi. |
| [TaoBang.sql](file:///d:/CoTyPhu/CoTyPhuWeb/CoSoDuLieu/TaoBang.sql) | Định nghĩa cấu trúc trọn bộ 12 bảng dữ liệu chuẩn hóa (`TaiKhoan`, `DiaDanh`, `PhongChoi`, `NguoiChoi`, `VanChoi`, `TaiSan`, `GiaoDichXu`, `LichSuChoi`, `BanBe`, `LoiMoiPhong`, `AmThanhNhanVat`, `NhanVatCuaHang`) kèm ràng buộc toàn vẹn và 6 chỉ mục tối ưu truy vấn. |
| [DuLieuDiaDanh.sql](file:///d:/CoTyPhu/CoTyPhuWeb/CoSoDuLieu/DuLieuDiaDanh.sql) | Nạp dữ liệu chuẩn cho 40 ô trên bàn cờ Việt Nam (từ Ô Xuất Phát, các nhóm tỉnh/thành phố theo 8 bộ màu, 4 Danh thắng Tím đến Ô Thuế, Khí Vận, Cơ Hội, Nhà Tù, Lễ Hội, Du Lịch). |
| [DuLieuXuBanDau.sql](file:///d:/CoTyPhu/CoTyPhuWeb/CoSoDuLieu/DuLieuXuBanDau.sql) | Khởi tạo 4 tài khoản mẫu (`soixam`, `meolaitau`, `cunvayxanh`, `chobecgie` với mật khẩu băm SHA-256 của `123456`), lịch sử Ví Xu tân thủ, danh mục 4 linh vật cửa hàng (`ID 6..9`) và 2 phòng chờ Bot mặc định (`VNBOT1`, `VNBOT2`). |

---

### 3.3. Nhóm Tệp Phân Hệ Máy Chủ Java (`CoTyPhuWeb/MayChuJava/`)

#### A. Cấu hình Build, Khởi động & Hạ tầng CSDL
| Tệp tin | Chức năng chi tiết |
| :--- | :--- |
| [pom.xml](file:///d:/CoTyPhu/CoTyPhuWeb/MayChuJava/pom.xml) | Khai báo cấu hình Maven kế thừa `spring-boot-starter-parent:3.4.4`, biên dịch Java 21, tích hợp các thư viện `spring-boot-starter-web`, `spring-boot-starter-websocket`, `spring-boot-starter-jdbc`, driver `postgresql`, `mssql-jdbc`, `h2` và `spring-boot-starter-test`. |
| [mvnw.cmd](file:///d:/CoTyPhu/CoTyPhuWeb/MayChuJava/mvnw.cmd) & [maven-wrapper.properties](file:///d:/CoTyPhu/CoTyPhuWeb/MayChuJava/.mvn/wrapper/maven-wrapper.properties) | Trình bao Maven Wrapper trên Windows giúp tự động tải và chạy đúng phiên bản Apache Maven `3.9.9` mà không cần cài Maven toàn cục trên máy. |
| [application.properties](file:///d:/CoTyPhu/CoTyPhuWeb/MayChuJava/src/main/resources/application.properties) | Thiết lập cổng HTTPS/WSS mặc định (`${PORT:8443}`), cấu hình mã hóa **TLS 1.3 / TLS 1.2** với bộ mật mã AEAD (`AES-256-GCM`, `CHACHA20-POLY1305`), keystore `PKCS#12`, cổng HTTP tự động chuyển hướng (`8080 -> 8443`), cookie phiên an toàn (`http-only=true`, `secure=true`, `same-site=lax`) và chuỗi kết nối PostgreSQL / SQL Server / H2. |
| `resources/keystore/cotyphu-tls.p12` & `cotyphu-tls.cer` | Kho khóa mật mã `PKCS#12` (RSA 2048-bit, `SHA256withRSA`, mở rộng `SAN=dns:localhost,ip:127.0.0.1,ip:::1`) và chứng chỉ công khai X.509 phục vụ mã hóa đường truyền HTTPS & `wss://`. |
| [CauHinhTls.java](file:///d:/CoTyPhu/CoTyPhuWeb/MayChuJava/src/main/java/com/cotyphu/config/CauHinhTls.java) | Cấu hình đầu nối phụ Tomcat tự động chuyển hướng mọi truy cập `http://...:8080` sang `https://...:8443` (`307 Temporary Redirect`) và gắn bộ tiêu đề bảo mật trình duyệt (`Strict-Transport-Security` HSTS, `X-Content-Type-Options: nosniff`, `X-Frame-Options: SAMEORIGIN`). |
| [MaHoaDuLieuAes.java](file:///d:/CoTyPhu/CoTyPhuWeb/MayChuJava/src/main/java/com/cotyphu/config/MaHoaDuLieuAes.java) | Dịch vụ mã hóa dữ liệu đối xứng tầng ứng dụng bằng **`javax.crypto.Cipher` (`AES/GCM/NoPadding`, khóa 256-bit, IV ngẫu nhiên 12 byte, Tag xác thực 128-bit)**: dùng để mã hóa mật khẩu phòng chơi (`mat_khau_phong`) lưu trong CSDL và mã hóa tải tin của mã thông báo phiên `wsToken`. |
| [CoTyPhuApplication.java](file:///d:/CoTyPhu/CoTyPhuWeb/MayChuJava/src/main/java/com/cotyphu/CoTyPhuApplication.java) | Điểm vào `main()` khởi chạy ứng dụng Spring Boot; cấu hình `ResourceHandlerRegistry` ánh xạ trực tiếp 4 thư mục tĩnh của `PhiaNguoiChoi` lên HTTP (`/giao_dien/**` tắt cache `no-store`, `/giao_dien_trang_tri/**`, `/xu_ly_giao_dien/**`, `/hinh_anh/**`) và cấu hình CORS. |
| [CauHinhCoSoDuLieu.java](file:///d:/CoTyPhu/CoTyPhuWeb/MayChuJava/src/main/java/com/cotyphu/config/CauHinhCoSoDuLieu.java) | Khởi tạo `HikariDataSource` (pool tối đa 10 kết nối) với cơ chế tự động chuyển đổi dự phòng 3 tầng: PostgreSQL -> SQL Server -> H2; tự động di chuyển file H2 cũ, tạo đủ 12 bảng, nạp 40 địa danh, 4 tài khoản mẫu, âm thanh nhân vật, 2 phòng chờ Bot mặc định (`VNBOT1` Đấu Đơn, `VNBOT2` Đấu Đội) và danh mục 4 linh vật cửa hàng. |

#### B. Phân hệ Lập trình Mạng Thời gian thực (`websocket/`)
| Tệp tin | Chức năng chi tiết |
| :--- | :--- |
| [CauHinhWebSocket.java](file:///d:/CoTyPhu/CoTyPhuWeb/MayChuJava/src/main/java/com/cotyphu/websocket/CauHinhWebSocket.java) | Đăng ký endpoint `/ws/cotyphu`, giới hạn bộ đệm tin nhắn WebSocket ở mức `64 KB`, cài đặt `XacThucHandshakeInterceptor` kiểm tra chặt chẽ header `Origin` (chống tấn công Cross-Site WebSocket Hijacking) và xác thực danh tính qua `wsToken` hoặc `HttpSession` trước khi cho phép nâng cấp kết nối. |
| [XacThucWebSocket.java](file:///d:/CoTyPhu/CoTyPhuWeb/MayChuJava/src/main/java/com/cotyphu/websocket/XacThucWebSocket.java) | Quản lý cấp phát, xác thực và thu hồi mã thông báo `wsToken` ngẫu nhiên mật mã học 256-bit (`SecureRandom` + Base64URL, thời hạn 24 giờ) lưu trên `ConcurrentHashMap`, cho phép nhiều tab trình duyệt đăng nhập các tài khoản khác nhau trên cùng một máy mà không bị ghi đè Cookie phiên. |
| [XuLyWebSocket.java](file:///d:/CoTyPhu/CoTyPhuWeb/MayChuJava/src/main/java/com/cotyphu/websocket/XuLyWebSocket.java) | Bộ xử lý trung tâm `TextWebSocketHandler`: quản lý ánh xạ phiên – phòng – tài khoản đa luồng; kiểm soát tần suất gói tin (tối đa 30 tin điều khiển/giây và 80 gói âm thanh/giây mỗi phiên); kiểm tra tư cách thành viên phòng; xử lý 10 loại thông điệp (`DANG_KY_PHONG`, `CHAT_PHONG`, `CAP_NHAT_THIET_LAP`, `TUNG_XUC_XAC`, `DONG_BO_DI_CHUYEN`, `SU_KIEN_BAN_CO`, `NGUOI_CHOI_THOAT_TRAN`, `KET_THUC_VAN`, `VOICE_SIGNAL`); đồng bộ gửi `synchronized(session)` và hẹn giờ 5 giây tự động xóa người chơi khỏi phòng chờ nếu rớt mạng thật sự. |

#### C. Phân hệ Giao tiếp RESTful API (`controller/`)
| Tệp tin | Chức năng chi tiết |
| :--- | :--- |
| [TrangChuController.java](file:///d:/CoTyPhu/CoTyPhuWeb/MayChuJava/src/main/java/com/cotyphu/controller/TrangChuController.java) | Điều hướng đường dẫn gốc `/` và `/index.html` thẳng tới màn hình đăng nhập; cung cấp API tổng quan sảnh (`/api/trang-chu/tong-quan` gồm Top 8 Tỷ phú, phòng đang mở, lịch sử gần đây), danh sách 40 địa danh và dữ liệu âm thanh nhân vật. |
| [TaiKhoanController.java](file:///d:/CoTyPhu/CoTyPhuWeb/MayChuJava/src/main/java/com/cotyphu/controller/TaiKhoanController.java) | Cung cấp API `/api/tai-khoan/**` cho đăng ký, đăng nhập (chống Session Fixation bằng `changeSessionId()` và cấp `wsToken`), đăng xuất (thu hồi `wsToken` & hủy `HttpSession`), xem hồ sơ, đổi nhân vật mặc định (kiểm tra quyền sở hữu) và cập nhật ảnh đại diện Base64 (giới hạn 200 KB). |
| [PhongController.java](file:///d:/CoTyPhu/CoTyPhuWeb/MayChuJava/src/main/java/com/cotyphu/controller/PhongController.java) | Cung cấp API `/api/phong/**` để liệt kê phòng công khai, tạo phòng mới (Đấu Đơn `DON` hoặc Đấu Đội `DOI`, có/không mật khẩu, kiểm tra số dư cược), tham gia phòng, chọn nhân vật/trạng thái sẵn sàng, thêm/xóa Bot, chỉnh thiết lập chủ phòng và rời phòng — đồng thời kích hoạt `XuLyWebSocket.phatCapNhatPhong()` để cập nhật tức thì cho mọi thành viên đang chờ. |
| [BanBeController.java](file:///d:/CoTyPhu/CoTyPhuWeb/MayChuJava/src/main/java/com/cotyphu/controller/BanBeController.java) | Cung cấp API `/api/ban-be/**` cho tìm kiếm người chơi, gửi/phản hồi/hủy kết bạn, theo dõi trạng thái trực tuyến (`dangHoatDong` với ngưỡng heartbeat 20 giây), gửi/nhận lời mời vào phòng chơi và nhắn tin riêng 1-1 giữa bạn bè. |
| [VanChoiController.java](file:///d:/CoTyPhu/CoTyPhuWeb/MayChuJava/src/main/java/com/cotyphu/controller/VanChoiController.java) | Cung cấp API `/api/van-choi/**` để bắt đầu trận đấu (phát thông điệp WebSocket `BAT_DAU_VAN` chuyển đồng loạt cả phòng vào bàn cờ), truy vấn trạng thái ván kèm snapshot đồng bộ mới nhất, tung xúc xắc và kết thúc ván chơi trao thưởng. |
| [XuController.java](file:///d:/CoTyPhu/CoTyPhuWeb/MayChuJava/src/main/java/com/cotyphu/controller/XuController.java) | Cung cấp API `/api/xu/**` xem số dư & lịch sử biến động Ví Xu, điểm danh hằng ngày (`+5,000 Xu`), nạp gói Xu mô phỏng, xem danh mục cửa hàng nhân vật và mua linh vật trả phí có xác thực phiên. |
| [LichSuController.java](file:///d:/CoTyPhu/CoTyPhuWeb/MayChuJava/src/main/java/com/cotyphu/controller/LichSuController.java) | Cung cấp API `/api/lich-su/**` truy xuất 50 trận đấu gần nhất của cá nhân hoặc 30 trận gần nhất trên toàn máy chủ. |
| [TurnController.java](file:///d:/CoTyPhu/CoTyPhuWeb/MayChuJava/src/main/java/com/cotyphu/controller/TurnController.java) | Cung cấp API bảo mật `GET /api/phong/{code}/turn`: xác minh người gọi đang đăng nhập và là thành viên thật trong phòng, sau đó sinh thông tin xác thực TURN REST tạm thời theo chuẩn `coturn` dùng thuật toán `HmacSHA1` có thời hạn 2 giờ. |

#### D. Tầng Truy Xuất Dữ Liệu (`dao/`)
| Tệp tin | Chức năng chi tiết |
| :--- | :--- |
| [TaiKhoanDAO.java](file:///d:/CoTyPhu/CoTyPhuWeb/MayChuJava/src/main/java/com/cotyphu/dao/TaiKhoanDAO.java) | Băm mật khẩu `SHA-256`, đăng ký/xác thực đăng nhập, quản lý danh sách mã nhân vật sở hữu (`nhan_vat_so_huu`), cập nhật ảnh đại diện, thống kê thắng/thua, bảng xếp hạng Tỷ phú và nạp âm thanh nhân vật. |
| [PhongDAO.java](file:///d:/CoTyPhu/CoTyPhuWeb/MayChuJava/src/main/java/com/cotyphu/dao/PhongDAO.java) | Sinh mã phòng duy nhất (`VNxxxx`), tạo phòng, xếp ghế trống nhỏ nhất (`0..3`), tự động chọn nhân vật không trùng, lấp đầy hoặc xóa Bot, chuyển quyền chủ phòng khi chủ cũ rời đi và tự đóng phòng khi không còn người chơi thật. |
| [BanBeDAO.java](file:///d:/CoTyPhu/CoTyPhuWeb/MayChuJava/src/main/java/com/cotyphu/dao/BanBeDAO.java) | Truy vấn quan hệ bạn bè hai chiều, lời mời kết bạn đang chờ/đã gửi, tìm kiếm người chơi kèm trạng thái quan hệ (`BAN_BE`, `DA_GUI`, `CHO_DUYET`) và quản lý bảng `LoiMoiPhong`. |
| [VanChoiDAO.java](file:///d:/CoTyPhu/CoTyPhuWeb/MayChuJava/src/main/java/com/cotyphu/dao/VanChoiDAO.java) | Đọc danh sách 40 ô địa danh từ CSDL, tạo bản ghi ván chơi mới, cập nhật tiến độ lượt và ghi nhận người chiến thắng khi hoàn thành trận. |
| [TaiSanDAO.java](file:///d:/CoTyPhu/CoTyPhuWeb/MayChuJava/src/main/java/com/cotyphu/dao/TaiSanDAO.java) | Lưu trữ, cập nhật hoặc xóa trạng thái sở hữu ô đất, cấp công trình, hệ số lễ hội, khiên bảo vệ và số lượt cúp điện của từng ván chơi. |
| [XuDAO.java](file:///d:/CoTyPhu/CoTyPhuWeb/MayChuJava/src/main/java/com/cotyphu/dao/XuDAO.java) | Thực thi giao dịch cộng/trừ Xu nguyên tử có điều kiện chống âm (`WHERE so_du_xu + ? >= 0`), ghi sổ cái `GiaoDichXu`, xử lý điểm danh ngày và khóa dòng tài khoản khi mua nhân vật cửa hàng để chống trừ tiền hai lần khi gọi song song. |
| [LichSuDAO.java](file:///d:/CoTyPhu/CoTyPhuWeb/MayChuJava/src/main/java/com/cotyphu/dao/LichSuDAO.java) | Ghi nhận và truy vấn bảng xếp hạng kết quả từng người chơi sau mỗi ván kết thúc (`THANG`, `THUA`, `PHA_SAN`). |

#### E. Tầng Nghiệp Vụ Trò Chơi (`game/`) & Thực Thể (`model/`)
| Tệp tin | Chức năng chi tiết |
| :--- | :--- |
| [BanCo.java](file:///d:/CoTyPhu/CoTyPhuWeb/MayChuJava/src/main/java/com/cotyphu/game/BanCo.java) | Quản lý cấu trúc 40 ô bàn cờ, tra cứu ô theo chỉ số và kiểm tra điều kiện độc quyền nhóm màu (3 ô cùng màu), số lượng Danh thắng Tím (`7, 15, 25, 35`) hoặc độc quyền toàn bộ một cạnh bàn cờ. |
| [LuatChoi.java](file:///d:/CoTyPhu/CoTyPhuWeb/MayChuJava/src/main/java/com/cotyphu/game/LuatChoi.java) | Chứa các hằng số và công thức toán học chuẩn của trò chơi: bảng giá tích lũy 5 cấp công trình, tính tiền thuê theo cấp/độc quyền màu/lễ hội/cúp điện, giá thanh lý tài sản (`70%`), thuế tài sản (`10%`) và kiểm tra 3 điều kiện Thắng Đột Tử. |
| [QuanCo.java](file:///d:/CoTyPhu/CoTyPhuWeb/MayChuJava/src/main/java/com/cotyphu/game/QuanCo.java) | Xử lý trạng thái di chuyển quân cờ vòng quanh 40 ô (nhận lương `+2,000` khi qua Xuất Phát), giam/giải phóng khỏi Nhà Tù và trừ tiền mặt. |
| [XucXac.java](file:///d:/CoTyPhu/CoTyPhuWeb/MayChuJava/src/main/java/com/cotyphu/game/XucXac.java) | Bộ sinh hai viên xúc xắc ngẫu nhiên an toàn đa luồng bằng `ThreadLocalRandom` (`1..6`) phía máy chủ. |
| [QuanLyLuotChoi.java](file:///d:/CoTyPhu/CoTyPhuWeb/MayChuJava/src/main/java/com/cotyphu/game/QuanLyLuotChoi.java) | Dịch vụ điều phối trung tâm (`@Service`): khởi tạo ván & trừ Xu cược; lưu bộ nhớ đệm `trangThaiPhongCache` kèm bộ đếm phiên bản tuần tự `seq` và khóa đồng bộ theo từng phòng (`khoaPhongCache`); kiểm tra quyền hành động theo ghế hiện tại và chỉ định duy nhất 1 người chơi thật còn sống làm người điều phối AI Bot; xử lý phá sản/thu hồi đất ngay lập tức khi có người thoát trận giữa chừng; tổng kết trao thưởng Xu chống trùng lặp (`vanDaKetThucSet`). |
| [TaiKhoan.java](file:///d:/CoTyPhu/CoTyPhuWeb/MayChuJava/src/main/java/com/cotyphu/model/TaiKhoan.java) | Thực thể tài khoản người dùng (gồm thông tin định danh, `soDuXu`, danh sách `nhanVatSoHuu`, `anhDaiDien` và trường tạm `wsToken` trả về khi đăng nhập). |
| [DiaDanh.java](file:///d:/CoTyPhu/CoTyPhuWeb/MayChuJava/src/main/java/com/cotyphu/model/DiaDanh.java) | Thực thể thông tin tĩnh của 1 trong 40 ô địa danh trên bàn cờ (tên, loại ô, nhóm màu, cạnh bàn cờ, giá mua, mức thuê). |
| [PhongChoi.java](file:///d:/CoTyPhu/CoTyPhuWeb/MayChuJava/src/main/java/com/cotyphu/model/PhongChoi.java) | Thực thể cấu hình phòng chơi (mã code, chủ phòng, mức cược, vốn đầu, thời gian, chế độ `DON`/`DOI`, công khai/riêng tư và danh sách `NguoiChoi`). |
| [NguoiChoi.java](file:///d:/CoTyPhu/CoTyPhuWeb/MayChuJava/src/main/java/com/cotyphu/model/NguoiChoi.java) | Thực thể một ghế người chơi hoặc Bot trong phòng/trận đấu (vị trí ghế `0..3`, linh vật, sẵn sàng, tiền mặt, vị trí ô, trạng thái tù/phá sản). |
| [VanChoi.java](file:///d:/CoTyPhu/CoTyPhuWeb/MayChuJava/src/main/java/com/cotyphu/model/VanChoi.java) | Thực thể phiên trận đấu gắn với một phòng (lượt hiện tại, tổng số lượt, thời gian còn lại, người thắng, lý do thắng). |
| [TaiSan.java](file:///d:/CoTyPhu/CoTyPhuWeb/MayChuJava/src/main/java/com/cotyphu/model/TaiSan.java) | Thực thể quyền sở hữu và trạng thái hiệu ứng của một ô đất trong ván chơi. |
| [GiaoDichXu.java](file:///d:/CoTyPhu/CoTyPhuWeb/MayChuJava/src/main/java/com/cotyphu/model/GiaoDichXu.java) | Thực thể bản ghi biến động số dư Ví Xu (loại giao dịch, số Xu cộng/trừ, số dư sau giao dịch, thời gian). |
| [LichSuChoi.java](file:///d:/CoTyPhu/CoTyPhuWeb/MayChuJava/src/main/java/com/cotyphu/model/LichSuChoi.java) | Thực thể lưu kết quả xếp hạng, tài sản cuối trận và biến động Xu của từng người chơi sau ván đấu. |

#### F. Thư Viện Tĩnh (`resources/static/libs/`) & Kiểm Thử Máy Chủ (`src/test/`)
| Tệp tin | Chức năng chi tiết |
| :--- | :--- |
| [three.min.js](file:///d:/CoTyPhu/CoTyPhuWeb/MayChuJava/src/main/resources/static/libs/three.min.js) | Thư viện đồ họa WebGL Three.js phục vụ dựng cảnh bàn cờ 3D góc nhìn Isometric, ánh sáng, đổ bóng và hoạt ảnh quân cờ. |
| [board_data.js](file:///d:/CoTyPhu/CoTyPhuWeb/MayChuJava/src/main/resources/static/libs/board_data.js) | Dữ liệu cấu hình chi tiết 40 ô bàn cờ, thẻ Cơ Hội / Khí Vận và tọa độ hiển thị dự phòng phía Client. |
| [player_sprites.js](file:///d:/CoTyPhu/CoTyPhuWeb/MayChuJava/src/main/resources/static/libs/player_sprites.js) | Dữ liệu sprite Base64 nhúng sẵn cho 4 nhân vật mặc định đảm bảo hiển thị mượt không trễ mạng. |
| [banknote_texture.js](file:///d:/CoTyPhu/CoTyPhuWeb/MayChuJava/src/main/resources/static/libs/banknote_texture.js) | Texture tờ tiền hiệu ứng bay 3D khi giao dịch/thu thưởng trên bàn cờ. |
| [confetti.min.js](file:///d:/CoTyPhu/CoTyPhuWeb/MayChuJava/src/main/resources/static/libs/confetti.min.js) | Thư viện hiệu ứng pháo giấy ăn mừng khi người chơi giành chiến thắng chung cuộc. |
| [BaoMatTlsTest.java](file:///d:/CoTyPhu/CoTyPhuWeb/MayChuJava/src/test/java/com/cotyphu/BaoMatTlsTest.java) | Bộ 2 bài kiểm thử tích hợp mã hóa: (1) Đàm phán `TLSv1.3`, tiêu đề `HSTS`, cờ Cookie `Secure + HttpOnly`, truyền khung tin qua **`wss://`** và chặn hạ cấp `http://` Origin (`403`); (2) Mã hóa `Cipher` `AES-256-GCM` cho `mat_khau_phong` trong CSDL và `wsToken` kèm kiểm tra phát hiện sửa đổi thẻ GCM. |
| [DongBoWebSocketTest.java](file:///d:/CoTyPhu/CoTyPhuWeb/MayChuJava/src/test/java/com/cotyphu/DongBoWebSocketTest.java) | Bộ 4 bài kiểm thử bảo mật & đồng bộ `XuLyWebSocket`: từ chối phiên chưa xác thực/ngoài phòng (`1008`), gửi gói hiệu chỉnh `hieuChinh: true`, chống mạo danh `CHAT_PHONG` / `voicePeerId` / `KET_THUC_VAN`, nhịp tim `PING/PONG`, thu hồi socket khi đăng xuất/rời phòng, hạn ngạch 8 kết nối/tài khoản và tự ngắt flood Rate Limit. |
| [LuatChoiVaXuTest.java](file:///d:/CoTyPhu/CoTyPhuWeb/MayChuJava/src/test/java/com/cotyphu/LuatChoiVaXuTest.java) | Bộ 7 bài kiểm thử tích hợp `@SpringBootTest`: kiểm tra 40 địa danh, tính tiền thuê độc quyền, thắng đột tử, băm mật khẩu, chống âm Ví Xu, phân tích `DATABASE_URL` PostgreSQL, khóa đồng thời chống trừ Xu hai lần (`CyclicBarrier` 2 luồng) và phân quyền lượt người/Bot/thoát trận. |
| [TrangDangNhapTest.java](file:///d:/CoTyPhu/CoTyPhuWeb/MayChuJava/src/test/java/com/cotyphu/TrangDangNhapTest.java) | Kiểm thử tích hợp HTTP thật trên cổng ngẫu nhiên (`RANDOM_PORT`): xác minh `/` và `/index.html` trả trực tiếp biểu mẫu đăng nhập `200 OK` và chỉ phiên Cookie hợp lệ đúng chủ tài khoản mới mua được nhân vật trong cửa hàng (`401`/`403`/`200`). |

---

### 3.4. Nhóm Tệp Phân Hệ Phía Người Chơi (`CoTyPhuWeb/PhiaNguoiChoi/`)

#### A. Các Màn Hình Giao Diện HTML (`giao_dien/`)
| Tệp tin | Chức năng chi tiết |
| :--- | :--- |
| [dang_nhap.html](file:///d:/CoTyPhu/CoTyPhuWeb/PhiaNguoiChoi/giao_dien/dang_nhap.html) | Màn hình đăng nhập tài khoản với chức năng điền nhanh 4 tài khoản mẫu để kiểm thử nhanh đa tab. |
| [dang_ky.html](file:///d:/CoTyPhu/CoTyPhuWeb/PhiaNguoiChoi/giao_dien/dang_ky.html) | Màn hình tạo tài khoản mới và chọn linh vật đại diện ban đầu (nhận ngay `25,000 Xu` tân thủ). |
| [trang_chu.html](file:///d:/CoTyPhu/CoTyPhuWeb/PhiaNguoiChoi/giao_dien/trang_chu.html) | Sảnh chính (Lobby Hub): hiển thị nhân vật 3D/2D đang chọn, cửa hàng mua linh vật mới, bảng xếp hạng Tỷ phú, chuyển nhanh chế độ Đấu Đơn / Đấu Đội 2v2 / Chơi Offline, hộp thư bạn bè và cài đặt âm thanh. |
| [danh_sach_phong.html](file:///d:/CoTyPhu/CoTyPhuWeb/PhiaNguoiChoi/giao_dien/danh_sach_phong.html) | Màn hình duyệt danh sách các phòng đang mở trên máy chủ, nhập mã phòng nhanh hoặc lọc theo chế độ chơi. |
| [tao_phong.html](file:///d:/CoTyPhu/CoTyPhuWeb/PhiaNguoiChoi/giao_dien/tao_phong.html) | Biểu mẫu cấu hình tạo phòng chơi mới (tên phòng, mật khẩu, mức cược Xu, vốn khởi điểm, thời gian trận, bật/tắt Bot, chế độ Đơn/Đội). |
| [phong_cho.html](file:///d:/CoTyPhu/CoTyPhuWeb/PhiaNguoiChoi/giao_dien/phong_cho.html) | Phòng chờ trực tuyến chế độ **Đấu Đơn** (4 ghế độc lập): chọn linh vật, bấm sẵn sàng, mời bạn bè, thêm/xóa Bot, chat sảnh và bật Mic đàm thoại nhóm trước khi vào trận. |
| [dau_doi.html](file:///d:/CoTyPhu/CoTyPhuWeb/PhiaNguoiChoi/giao_dien/dau_doi.html) | Phòng chờ trực tuyến chế độ **Đấu Đội 2v2** (chia 2 phe Xanh – Đỏ đối kháng): hỗ trợ mời bạn bè vào đội, tùy chỉnh mức cược/thời gian và đồng bộ WebSocket thời gian thực. |
| [ban_co.html](file:///d:/CoTyPhu/CoTyPhuWeb/PhiaNguoiChoi/giao_dien/ban_co.html) | Màn hình thi đấu Bàn cờ 3D chính: chứa khung dựng WebGL Three.js, 4 bảng HUD góc màn hình của người chơi, đồng hồ đếm ngược, nút tung xúc xắc, hộp thoại mua/nâng cấp/thanh lý đất, bong bóng chat truyện tranh, nút Mic/Loa và bảng tổng kết trao cúp chiến thắng. |
| [vi_xu.html](file:///d:/CoTyPhu/CoTyPhuWeb/PhiaNguoiChoi/giao_dien/vi_xu.html) | Màn hình quản lý Ví Xu cá nhân: điểm danh hằng ngày, chọn nạp gói Xu và xem bảng sao kê 30 giao dịch gần nhất. |
| [lich_su_choi.html](file:///d:/CoTyPhu/CoTyPhuWeb/PhiaNguoiChoi/giao_dien/lich_su_choi.html) | Màn hình tra cứu lịch sử đấu cá nhân và lịch sử các trận đấu toàn máy chủ. |

#### B. Các Tệp Trang Trí Giao Diện CSS (`giao_dien_trang_tri/`)
| Tệp tin | Chức năng chi tiết |
| :--- | :--- |
| [trang_chu.css](file:///d:/CoTyPhu/CoTyPhuWeb/PhiaNguoiChoi/giao_dien_trang_tri/trang_chu.css) | Hệ thống biến màu gốc (Design Tokens phong cách Kem Di Sản), thanh điều hướng dùng chung, modal Bạn bè, khung chat 1-1, thông báo toast/lời mời phòng, cửa hàng nhân vật và bố cục chia đôi chéo của Trang chủ. |
| [dang_nhap.css](file:///d:/CoTyPhu/CoTyPhuWeb/PhiaNguoiChoi/giao_dien_trang_tri/dang_nhap.css) | Định dạng thẻ biểu mẫu đăng nhập và đăng ký tài khoản. |
| [danh_sach_phong.css](file:///d:/CoTyPhu/CoTyPhuWeb/PhiaNguoiChoi/giao_dien_trang_tri/danh_sach_phong.css) | Định dạng lưới thẻ phòng chơi đang mở, bộ lọc và ô nhập mật khẩu phòng. |
| [tao_phong.css](file:///d:/CoTyPhu/CoTyPhuWeb/PhiaNguoiChoi/giao_dien_trang_tri/tao_phong.css) | Định dạng biểu mẫu thiết lập thông số tạo phòng mới. |
| [phong_cho.css](file:///d:/CoTyPhu/CoTyPhuWeb/PhiaNguoiChoi/giao_dien_trang_tri/phong_cho.css) | Định dạng 4 bục đứng nhân vật trong phòng chờ, thanh công cụ đàm thoại nổi (Chat, Mic, Loa) và bảng chỉnh thiết lập phòng. |
| [dau_doi.css](file:///d:/CoTyPhu/CoTyPhuWeb/PhiaNguoiChoi/giao_dien_trang_tri/dau_doi.css) | Mở rộng giao diện phòng chờ cho bố cục phân chia 2 đội (Team A vs Team B) trong chế độ 2v2. |
| [ban_co.css](file:///d:/CoTyPhu/CoTyPhuWeb/PhiaNguoiChoi/giao_dien_trang_tri/ban_co.css) | Toàn bộ giao diện HUD phủ trên canvas 3D: thẻ tài sản 4 góc, hiệu ứng đổ xúc xắc, thẻ sự kiện Địa danh/Khí vận/Cơ hội, bong bóng chat comic bay trên HUD, hộp xác nhận thoát trận và màn hình vinh danh cuối trận. |
| [vi_xu.css](file:///d:/CoTyPhu/CoTyPhuWeb/PhiaNguoiChoi/giao_dien_trang_tri/vi_xu.css) | Định dạng các gói nạp Xu, thẻ điểm danh và bảng lịch sử giao dịch/lịch sử đấu. |

#### C. Các Mô-đun Xử Lý Logic & Giao Tiếp Mạng JavaScript (`xu_ly_giao_dien/`)
| Tệp tin | Chức năng chi tiết |
| :--- | :--- |
| [ket_noi_may_chu.js](file:///d:/CoTyPhu/CoTyPhuWeb/PhiaNguoiChoi/xu_ly_giao_dien/ket_noi_may_chu.js) | **Thư viện mạng trung tâm phía Client (`window.KetNoiMayChu`)**: quản lý phiên độc lập từng tab (`sessionStorage` + `wsToken`), hàm `goiApi()` chuẩn hóa `fetch` JSON; tự động kết nối & tái kết nối WebSocket (`ketNoiPhongWebSocket` dừng khi gặp mã `1008`); hệ thống Bạn bè, polling lời mời phòng (4s/lần) & chat 1-1; khung Chat sảnh; và mô-đun Voice Chat nhóm (`khoiTaoMicPhong`, `khoiTaoLoaPhong`) kết hợp mạng lưới **WebRTC P2P (`RTCPeerConnection` + STUN/TURN)** với cơ chế **WebSocket Audio Relay dự phòng** (lấy mẫu xuống `16 kHz`, nén `G.711 μ-law` kèm ngưỡng chống ồn VAD RMS). |
| [dang_nhap.js](file:///d:/CoTyPhu/CoTyPhuWeb/PhiaNguoiChoi/xu_ly_giao_dien/dang_nhap.js) | Xử lý sự kiện đăng nhập/đăng ký, lưu thông tin phiên kèm `wsToken` và chuyển hướng thông minh về trang người dùng đang yêu cầu (`?next=...`). |
| [trang_chu.js](file:///d:/CoTyPhu/CoTyPhuWeb/PhiaNguoiChoi/xu_ly_giao_dien/trang_chu.js) | Tải dữ liệu tổng quan sảnh, chọn/mua nhân vật từ cửa hàng có đồng bộ giá từ máy chủ, ghép/vào nhanh phòng Đấu Đơn hoặc Đấu Đội 2v2 và quản lý cài đặt nhạc nền/âm thanh. |
| [danh_sach_phong.js](file:///d:/CoTyPhu/CoTyPhuWeb/PhiaNguoiChoi/xu_ly_giao_dien/danh_sach_phong.js) | Nạp danh sách phòng thời gian thực, xử lý kiểm tra mật khẩu khi vào phòng khóa và điều hướng đúng sang `phong_cho.html` hoặc `dau_doi.html` tùy chế độ phòng. |
| [tao_phong.js](file:///d:/CoTyPhu/CoTyPhuWeb/PhiaNguoiChoi/xu_ly_giao_dien/tao_phong.js) | Gửi yêu cầu `POST /api/phong/tao` và đưa chủ phòng vào thẳng màn hình chờ tương ứng. |
| [phong_cho.js](file:///d:/CoTyPhu/CoTyPhuWeb/PhiaNguoiChoi/xu_ly_giao_dien/phong_cho.js) | Điều phối toàn bộ trạng thái phòng chờ Đấu Đơn qua WebSocket (`CAP_NHAT_PHONG`, `CHAT_PHONG`, `VOICE_SIGNAL`, `BAT_DAU_VAN`), khóa/mở nút bắt đầu cho chủ phòng và tự động rời phòng khi đóng trang. |
| [dau_doi.js](file:///d:/CoTyPhu/CoTyPhuWeb/PhiaNguoiChoi/xu_ly_giao_dien/dau_doi.js) | Điều phối phòng chờ Đấu Đội 2v2, phân bổ ghế theo cặp đồng đội, đồng bộ cấu hình cược/vốn/thời gian qua WebSocket và tích hợp mời bạn bè trực tiếp vào đội. |
| [ban_co.js](file:///d:/CoTyPhu/CoTyPhuWeb/PhiaNguoiChoi/xu_ly_giao_dien/ban_co.js) | **Engine Bàn cờ 3D & Đồng bộ Trận đấu (`CoTyPhu3D`)**: dựng mô hình bàn cờ 40 ô Việt Nam bằng Three.js, công trình nhà/khách sạn 3D, hiệu ứng nhảy từng ô khớp tiếng lồng tiếng nhân vật (`hop`/`land`), AI Bot tự động ra quyết định, gửi/nhận sự kiện WebSocket (`TUNG_XUC_XAC`, `DONG_BO_DI_CHUYEN`, `SU_KIEN_BAN_CO`, `DONG_BO_VAN_CHOI`, `XAC_NHAN_DONG_BO`, `NGUOI_CHOI_THOAT_TRAN`, `KET_THUC_VAN`), khôi phục trạng thái theo `seq` khi máy chủ hiệu chỉnh và chặn nút Back quay lại trận đã thoát. |
| [vi_xu.js](file:///d:/CoTyPhu/CoTyPhuWeb/PhiaNguoiChoi/xu_ly_giao_dien/vi_xu.js) | Xử lý giao diện Ví Xu (điểm danh, nạp Xu) và bảng hiển thị lịch sử đấu (`lich_su_choi.html`). |

#### D. Tài Nguyên Hình Ảnh (`hinh_anh/`) & Kiểm Thử Phía Client (`tests/`)
| Tệp tin / Nhóm tệp | Chức năng chi tiết |
| :--- | :--- |
| [background.jpg](file:///d:/CoTyPhu/CoTyPhuWeb/PhiaNguoiChoi/hinh_anh/ban_co/background.jpg) | Ảnh nền thảm cỏ không gian xung quanh bàn cờ 3D. |
| [dong_xu.svg](file:///d:/CoTyPhu/CoTyPhuWeb/PhiaNguoiChoi/hinh_anh/giao_dien/dong_xu.svg) & [logo_ty_phu.svg](file:///d:/CoTyPhu/CoTyPhuWeb/PhiaNguoiChoi/hinh_anh/giao_dien/logo_ty_phu.svg) | Biểu tượng vector đồng Xu tiền tệ và huy hiệu logo chính thức của trò chơi. |
| `hinh_anh/nhan_vat/char1.png` .. `char4.png` | Bộ 4 ảnh chân dung chất lượng cao hiển thị trên khung HUD người chơi và sảnh chọn nhân vật. |
| `hinh_anh/quan_co/p1_*` .. `p4_*` & `p6_*` .. `p9_*` | Bộ **16 tệp ảnh PNG** (`frame1` và `frame2` tạo hoạt ảnh nhấp nháy sống động trên bàn cờ 3D) cho 4 nhân vật mặc định (*Sói Xám, Mèo Lái Tàu, Cún Váy Xanh, Chó Becgie*) và 4 nhân vật cửa hàng (*Cáo Quạt, Hươu Cao Cổ, Lừa Cà Rốt, Ếch Rapper*). |
| [ban_co_dong_bo.test.cjs](file:///d:/CoTyPhu/CoTyPhuWeb/PhiaNguoiChoi/tests/ban_co_dong_bo.test.cjs) | Kiểm thử cơ chế đồng bộ mạng trên `ban_co.js`: đảm bảo gói hiệu chỉnh (`hieuChinh: true`) từ máy chủ ghi đè trạng thái dự đoán sai ở cùng số thứ tự `seq`, ghế đã phá sản không thể thao tác và đồng hồ khán giả về `0` phải chờ người giữ lượt chốt kết quả. |
| [ban_co_voice.test.cjs](file:///d:/CoTyPhu/CoTyPhuWeb/PhiaNguoiChoi/tests/ban_co_voice.test.cjs) | Kiểm thử bộ lập lịch âm thanh Web Audio API khi quân cờ nhảy nhiều bước liên tiếp trên bàn cờ 3D mà không bị ngắt quãng trước câu thoại đáp đất cuối cùng. |
| [nhan_vat_cua_hang.test.cjs](file:///d:/CoTyPhu/CoTyPhuWeb/PhiaNguoiChoi/tests/nhan_vat_cua_hang.test.cjs) | Kiểm thử tính toàn vẹn của 4 nhân vật trả phí mới (`ID 6..9`), lọc bỏ cache nhân vật cũ đã ngừng hỗ trợ, quy trình đăng xuất xóa phiên an toàn và khóa mở khóa nhân vật chỉ khi máy chủ xác nhận thanh toán thành công. |
