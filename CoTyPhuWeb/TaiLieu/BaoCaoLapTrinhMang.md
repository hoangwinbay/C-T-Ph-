# BÁO CÁO HỌC PHẦN LẬP TRÌNH MẠNG
## ĐỀ TÀI: XÂY DỰNG HỆ THỐNG TRÒ CHƠI TRỰC TUYẾN NHIỀU NGƯỜI CHƠI "TỶ PHÚ ĐẤT VIỆT 3D" DỰA TRÊN KIẾN TRÚC RESTFUL API, WEBSOCKET VÀ WEBRTC

> [!IMPORTANT]
> **Thông tin phiên bản mã nguồn:** Báo cáo được biên soạn dựa trên mã nguồn thực tế của hệ thống `CoTyPhuWeb` (nhánh `main`, commit `414298d`), sử dụng nền tảng **Java 21 / Spring Boot 3.4.4**, giao thức song công **WebSocket (RFC 6455)**, truyền thông giọng nói thời gian thực **WebRTC (STUN/TURN + WebSocket μ-law Relay)**, hệ cơ sở dữ liệu đa nền tảng (**PostgreSQL / SQL Server / H2**) và đồ họa **Three.js 3D Isometric**.
> Tài liệu tra cứu chi tiết từng thư mục và tệp tin đi kèm: [CauTrucThuMucVaTepTin.md](file:///d:/CoTyPhu/CoTyPhuWeb/TaiLieu/CauTrucThuMucVaTepTin.md).

---

## MỤC LỤC
- **CHƯƠNG 1: CƠ SỞ LÝ THUYẾT**
  - 1.1. Tổng quan về Lập trình mạng và Kiến trúc Client – Server trong trò chơi trực tuyến
  - 1.2. Bộ giao thức TCP/IP và So sánh giao thức tầng giao vận TCP – UDP
  - 1.3. Giao thức HTTP, Kiến trúc RESTful API và Quản lý định danh đa phiên
  - 1.4. Giao thức WebSocket (RFC 6455) – Truyền thông song công thời gian thực
  - 1.5. Giao thức WebRTC, STUN/TURN (RFC 5389/5766) và Mã hóa âm thanh G.711 μ-law
  - 1.6. Xử lý đồng thời (Concurrency), Đồng bộ luồng và Công nghệ nền tảng
- **CHƯƠNG 2: PHÂN TÍCH VÀ THIẾT KẾ HỆ THỐNG**
  - 2.1. Mô tả bài toán và Xác định yêu cầu hệ thống
  - 2.2. Phân tích Tác nhân và Sơ đồ Ca sử dụng (Use Case)
  - 2.3. Thiết kế Kiến trúc mạng đa kênh tổng thể
  - 2.4. Thiết kế Giao thức tầng ứng dụng (REST Endpoints & Đặc tả gói tin WebSocket)
  - 2.5. Thiết kế Cơ chế Đồng bộ trạng thái bàn cờ, Điều phối AI Bot và Chịu lỗi đứt kết nối
  - 2.6. Thiết kế Lược đồ Cơ sở dữ liệu và Tổ chức phân gói mã nguồn
- **CHƯƠNG 3: CÀI ĐẶT VÀ KIỂM THỬ**
  - 3.1. Môi trường phát triển, Đóng gói và Triển khai hệ thống
  - 3.2. Cài đặt chi tiết các phân hệ lập trình mạng trọng tâm
  - 3.3. Kiểm thử hệ thống mạng và Đánh giá kết quả thực nghiệm
  - 3.4. Đánh giá tổng kết và Hướng phát triển

---

# CHƯƠNG 1: CƠ SỞ LÝ THUYẾT

## 1.1. Tổng quan về Lập trình mạng và Kiến trúc Client – Server trong trò chơi trực tuyến

**Lập trình mạng (Network Programming)** là lĩnh vực kỹ thuật phần mềm nghiên cứu việc thiết kế, xây dựng các tiến trình phần mềm phân tán có khả năng trao đổi dữ liệu với nhau qua hạ tầng mạng máy tính thông qua các giao diện lập trình (Socket, HTTP, WebSocket, RTC) và các quy ước giao thức chuẩn hóa.

Đối với các hệ thống **trò chơi trực tuyến nhiều người chơi theo lượt (Multiplayer Turn-Based Online Game)** như Cờ Tỷ Phú, bài toán lập trình mạng đặt ra bốn thách thức cốt lõi:
1. **Tính nhất quán trạng thái (State Consistency):** Mọi máy khách (trình duyệt của 2–4 người chơi trong cùng một phòng) phải nhìn thấy cùng một kết quả xúc xắc, vị trí quân cờ, số dư tiền mặt và quyền sở hữu bất động sản tại mọi thời điểm.
2. **Thẩm quyền máy chủ và chống gian lận (Server Authority & Anti-Cheat):** Máy khách trên trình duyệt là môi trường không tin cậy; máy chủ phải nắm quyền xác thực danh tính, kiểm tra thành viên phòng, kiểm soát người sở hữu lượt đi hiện tại và sinh số ngẫu nhiên (xúc xắc).
3. **Độ trễ thấp và thông báo đẩy hai chiều (Low-Latency Push):** Khi một người chơi tung xúc xắc, mua đất, gửi tin nhắn chat hoặc thoát trận, các người chơi còn lại phải nhận được cập nhật tức thì mà không phải chờ chu kỳ hỏi vòng (polling).
4. **Truyền thông đa phương tiện xuyên mạng (NAT Traversal & Real-Time Voice):** Người chơi ở các mạng gia đình hoặc mạng di động khác nhau (đứng sau NAT/Firewall) cần đàm thoại giọng nói trực tiếp trong phòng chờ và trên bàn cờ.

Để giải quyết trọn vẹn các yêu cầu trên, dự án `CoTyPhuWeb` áp dụng **mô hình kiến trúc Lai (Hybrid Client–Server & P2P Relay)**:
- **Mô hình Client – Server tập trung có thẩm quyền** cho toàn bộ dữ liệu định danh, phòng chơi, giao dịch tiền tệ Ví Xu và đồng bộ trạng thái ván đấu.
- **Mô hình P2P Mesh có máy chủ báo hiệu và chuyển tiếp dự phòng (WebRTC + TURN + WebSocket Relay)** cho luồng âm thanh đàm thoại nhóm thời gian thực.

---

## 1.2. Bộ giao thức TCP/IP và So sánh giao thức tầng giao vận TCP – UDP

Hệ thống hoạt động trên chồng giao thức **TCP/IP 4 tầng** (Tầng Ứng dụng, Tầng Giao vận, Tầng Mạng và Tầng Liên kết dữ liệu), trong đó hai giao thức tầng Giao vận là **TCP** và **UDP** được phối hợp sử dụng đúng theo đặc tính kỹ thuật của từng loại lưu lượng:

| Tiêu chí so sánh | Giao thức TCP (Transmission Control Protocol) | Giao thức UDP (User Datagram Protocol) |
| :--- | :--- | :--- |
| **Đặc tính kết nối** | Hướng kết nối (Connection-oriented), bắt tay 3 bước (`SYN`, `SYN-ACK`, `ACK`). | Không kết nối (Connectionless), gửi gói tin độc lập. |
| **Độ tin cậy & Thứ tự** | Đảm bảo không mất gói, chống trùng lặp và giữ nguyên thứ tự byte nhờ số thứ tự (Sequence Number) & `ACK`. | Không đảm bảo gói đến đích, không tự phát lại, có thể đảo thứ tự gói. |
| **Kiểm soát tắc nghẽn** | Có cơ chế cửa sổ trượt (Sliding Window) và kiểm soát tắc nghẽn mạng. | Không có; tốc độ phát phụ thuộc tầng ứng dụng. |
| **Độ trễ khi mất gói** | Có hiện tượng *Head-of-Line Blocking* (gói sau phải chờ gói trước truyền lại). | Độ trễ cực thấp; bỏ qua khung âm thanh trễ để ưu tiên khung mới nhất. |
| **Ứng dụng trong `CoTyPhuWeb`** | Vận chuyển toàn bộ **HTTP RESTful API** và kênh **WebSocket (`/ws/cotyphu`)** đảm bảo không bao giờ thất lạc sự kiện mua đất, trừ Xu hay chuyển lượt. | Vận chuyển luồng âm thanh thời gian thực **SRTP / ICE / STUN / TURN** của **WebRTC** giúp đàm thoại giọng nói tự nhiên, độ trễ thấp. |

---

## 1.3. Giao thức HTTP, Kiến trúc RESTful API và Quản lý định danh đa phiên

### 1.3.1. Giao thức HTTP và RESTful API
**HTTP (Hypertext Transfer Protocol)** hoạt động theo mô hình Yêu cầu – Phản hồi (*Request – Response*). Kiến trúc **REST (Representational State Transfer)** tổ chức các chức năng nghiệp vụ thành các tài nguyên định danh bằng URI thống nhất (`/api/tai-khoan`, `/api/phong`, `/api/van-choi`, `/api/xu`, `/api/ban-be`, `/api/lich-su`), thao tác qua các phương thức chuẩn (`GET`, `POST`, `PUT`, `DELETE`) và trao đổi tải dữ liệu dưới định dạng **JSON (JavaScript Object Notation – RFC 8259)** mã hóa `UTF-8`.

RESTful API đặc biệt phù hợp cho các tác vụ **khởi tạo, truy vấn danh mục và giao dịch bền vững** (đăng ký, đăng nhập, lấy bảng xếp hạng, mua nhân vật cửa hàng, nạp/điểm danh Xu, tạo phòng), nơi mỗi yêu cầu có điểm đầu – điểm cuối rõ ràng và tận dụng trực tiếp ngữ nghĩa mã trạng thái HTTP (`200 OK`, `204 No Content`, `400 Bad Request`, `401 Unauthorized`, `403 Forbidden`, `404 Not Found`, `409 Conflict`).

### 1.3.2. Bài toán chia sẻ Cookie trình duyệt và Cơ chế định danh kép (`HttpSession` + `wsToken`)
Trong lập trình mạng trên nền Web, trình duyệt chia sẻ chung một kho `Cookie` (`JSESSIONID`) cho tất cả các tab cùng nguồn gốc (`Origin`). Nếu hệ thống chỉ dựa vào `HttpSession` qua Cookie:
- Khi người kiểm thử hoặc người chơi mở Tab 1 đăng nhập `soixam`, sau đó mở Tab 2 đăng nhập `meolaitau`, phiên `JSESSIONID` trên trình duyệt sẽ bị đổi sang `meolaitau`, làm Tab 1 khi mở kết nối WebSocket sẽ bị nhận nhầm danh tính là `meolaitau`.

Hệ thống `CoTyPhuWeb` giải quyết triệt để vấn đề này bằng **cơ chế định danh kép**:
1. **Phía HTTP Session:** Khi đăng nhập/đăng ký thành công, máy chủ gọi `request.changeSessionId()` (chống tấn công *Session Fixation*) và gắn `maTaiKhoan` vào `HttpSession` với cờ bảo mật `HttpOnly=true` và `SameSite=Lax`.
2. **Phía Token phiên WebSocket (`wsToken`):** Máy chủ đồng thời sinh một mã thông báo ngẫu nhiên mật mã học **256-bit** (`32 bytes` từ `SecureRandom`, mã hóa Base64URL, thời hạn TTL 24 giờ) trả về trong phản hồi đăng nhập. Mỗi tab trình duyệt lưu hồ sơ kèm `wsToken` riêng biệt vào `sessionStorage` (vốn cô lập hoàn toàn giữa các tab). Khi nâng cấp lên WebSocket (`/ws/cotyphu?phong=XXXX&wsToken=...`), máy chủ ưu tiên xác thực `wsToken` trước rồi mới dự phòng sang `HttpSession`, cho phép 4 tab trên cùng một trình duyệt đóng vai 4 người chơi độc lập một cách an toàn.

---

## 1.4. Giao thức WebSocket (RFC 6455) – Truyền thông song công thời gian thực

### 1.4.1. Nguyên lý bắt tay nâng cấp và truyền khung dữ liệu
Khác với HTTP truyền thống (máy chủ không thể chủ động gửi dữ liệu nếu máy khách không gửi yêu cầu trước), **WebSocket (RFC 6455)** thiết lập một đường ống truyền thông **song công toàn phần (Full-Duplex)** trên một kết nối TCP duy nhất:

1. **Giai đoạn bắt tay (HTTP Upgrade Handshake):** Máy khách gửi bản tin HTTP `GET /ws/cotyphu` kèm các trường tiêu đề `Upgrade: websocket`, `Connection: Upgrade`, `Sec-WebSocket-Key` và `Sec-WebSocket-Version: 13`. Nếu xác thực hợp lệ, máy chủ băm khóa với chuỗi GUID chuẩn của RFC 6455 và trả về mã **`101 Switching Protocols`**.
2. **Giai đoạn truyền khung tin (Data Framing):** Sau khi nâng cấp thành công, kết nối TCP được giữ mở liên tục. Dữ liệu JSON được đóng gói trong các `TextFrame` có phần đầu (header) chỉ từ **2 đến 10 byte** (nhỏ hơn hàng chục lần so với HTTP Header lặp lại mỗi lần polling), cho phép cả Client và Server phát thông điệp bất đồng bộ bất cứ lúc nào.

### 1.4.2. Mã hóa đường truyền TLS 1.3 (`HTTPS` & `WSS`) và Bảo mật kênh WebSocket đa lớp
Để ngăn chặn triệt để tấn công nghe lén hoặc sửa đổi gói tin trên đường truyền (*Man-in-the-Middle*), kênh HTTP và WebSocket được bọc trực tiếp bên trong tầng **TLS 1.3 / TLS 1.2 (RFC 8446)** tạo thành **`https://`** và **`wss://`**:
- **Mã hóa xác thực AEAD (Authenticated Encryption with Associated Data):** Chỉ cho phép các bộ mật mã hiện đại có tính bí mật chuyển tiếp hoàn hảo (*Forward Secrecy*) như `TLS_AES_256_GCM_SHA384`, `TLS_AES_128_GCM_SHA256` và `TLS_CHACHA20_POLY1305_SHA256` sử dụng chứng chỉ số X.509 RSA 2048-bit trong kho khóa `PKCS#12`. Mọi khung tin từ Server đến Client đều được mã hóa và gắn thẻ xác thực GCM/Poly1305, nếu bị can thiệp dù chỉ 1 bit trên đường mạng sẽ bị hủy ngay lập tức.
- **Chống tấn công hạ cấp giao thức (Protocol Downgrade Protection):** Cổng HTTP `8080` tự động chuyển hướng `307` sang cổng HTTPS `8443` kèm tiêu đề `Strict-Transport-Security` (HSTS), cờ Cookie `Secure=true`, đồng thời `CauHinhWebSocket` từ chối mọi yêu cầu bắt tay `wss://` mang `Origin` `http://` không mã hóa.
- **Kiểm tra `Origin` tại bước bắt tay:** Đối chiếu tên miền trong header `Origin` với `Host` / `X-Forwarded-Host` hoặc danh sách cho phép (`allowlist`) để chặn tấn công *Cross-Site WebSocket Hijacking (CSWSH)*.
- **Xác thực tư cách thành viên phòng:** Không tin tưởng tham số `maTaiKhoan` hay `maCode` do client tự điền trong thân JSON; luôn ánh xạ từ `session.getId()` sang tài khoản đã xác thực ở bước bắt tay.
- **Giới hạn bộ đệm và kích thước tải (`Payload Limit`):** Chặn gói tin vượt quá `64 KB` ngay tại `ServerContainer` để chống tấn công tràn bộ nhớ (*Memory Exhaustion DoS*).
- **Giới hạn tốc độ gói tin (`Rate Limiting`):** Áp dụng bộ đếm cửa sổ thời gian theo giây (*Fixed-Window Counter*) tách riêng cho tin điều khiển và gói âm thanh để chống ngập lụt thông điệp (*Message Flooding*).

---

## 1.5. Giao thức WebRTC, STUN/TURN (RFC 5389/5766) và Mã hóa âm thanh G.711 μ-law

### 1.5.1. Báo hiệu WebRTC và Xuyên NAT với STUN / TURN
**WebRTC (Web Real-Time Communication)** cho phép các trình duyệt thiết lập luồng âm thanh ngang hàng độ trễ thấp. Vì WebRTC không tự quy định giao thức báo hiệu, hệ thống sử dụng chính kênh **WebSocket của phòng chơi** làm **Signaling Server** để trao đổi:
- **SDP (Session Description Protocol):** Gói `OFFER` và `ANSWER` thống nhất codec âm thanh (như Opus), tốc độ lấy mẫu và khóa mã hóa DTLS-SRTP.
- **ICE (Interactive Connectivity Establishment):** Thu thập các địa chỉ ứng viên (`ICE Candidate`) để tìm đường đi tối ưu giữa hai trình duyệt:
  - **Host Candidate:** Kết nối trực tiếp qua IP nội bộ khi cùng mạng LAN.
  - **Server Reflexive Candidate (qua máy chủ STUN – RFC 5389):** Trình duyệt hỏi máy chủ STUN công cộng (`stun.l.google.com:19302`) để biết địa chỉ IP/cổng công khai phía ngoài bộ định tuyến NAT.
  - **Relayed Candidate (qua máy chủ TURN – RFC 5766):** Khi hai người chơi đứng sau NAT đối xứng (*Symmetric NAT* phổ biến trên mạng 4G/5G hoặc tường lửa doanh nghiệp) khiến kết nối P2P trực tiếp thất bại, máy chủ `coturn` đóng vai trò trạm trung chuyển các gói UDP âm thanh. Thông tin đăng nhập TURN được máy chủ Java cấp phát động theo chuẩn **TURN REST API** dùng chữ ký `HMAC-SHA1` có thời hạn ngắn (2 giờ).

### 1.5.2. Cơ chế dự phòng truyền âm thanh qua WebSocket bằng nén G.711 μ-law
Trong môi trường triển khai không cấu hình máy chủ TURN riêng và tường lửa chặn hoàn toàn cổng UDP, kết nối WebRTC P2P có thể không đạt trạng thái `connected`. Để đảm bảo đàm thoại vẫn hoạt động xuyên mọi mạng chỉ cần cổng TCP WebSocket, hệ thống bổ sung thuật toán **nén âm thanh G.711 μ-law kết hợp VAD**:
- Tín hiệu PCM dấu phẩy động `Float32` từ micro (thường ở `44.1 kHz` hoặc `48 kHz`) được nội suy tuyến tính hạ tần số lấy mẫu xuống **`16 kHz`**.
- Mỗi mẫu biên độ `16-bit` tuyến tính được nén phi tuyến logarit theo chuẩn **μ-law** thành đúng **`1 byte` (`8-bit`)**, giảm 50% băng thông so với PCM 16-bit trong khi vẫn giữ độ rõ tiếng nói cao.
- Bộ đo năng lượng bình phương trung bình căn (**RMS – Root Mean Square**) loại bỏ các khung im lặng (`RMS < 0.0015` sau chu kỳ giữ đuôi `hangover`), chỉ đóng gói Base64 gửi qua WebSocket khi người chơi thực sự phát âm và chỉ phát ở máy nhận khi kết nối WebRTC trực tiếp giữa hai bên chưa thông.

---

## 1.6. Xử lý đồng thời (Concurrency), Đồng bộ luồng và Công nghệ nền tảng

Máy chủ trò chơi trực tuyến phục vụ đồng thời nhiều phòng và nhiều kết nối socket trên mô hình đa luồng của **Apache Tomcat NIO**:
- **Cấu trúc dữ liệu an toàn luồng (`ConcurrentHashMap`):** Dùng cho bảng ánh xạ token, danh sách phiên theo phòng, bộ đếm tần suất gửi tin và bộ nhớ đệm trạng thái ván chơi.
- **Khóa hạt mịn theo từng phòng (`Per-Room Monitor Lock`):** Khi xác thực và tăng số thứ tự `seq` của trạng thái bàn cờ, máy chủ chỉ khóa trên đối tượng khóa riêng của mã phòng đó (`synchronized (layKhoaPhong(code))`), giúp các phòng khác nhau vận hành song song hoàn toàn không nghẽn cổ chai.
- **Đồng bộ ghi trên phiên WebSocket (`synchronized (WebSocketSession)`):** Đặc tả Jakarta WebSocket không cho phép hai luồng gọi `sendMessage()` đồng thời trên cùng một `WebSocketSession`; việc khóa trên đối tượng phiên ngăn chặn lỗi `IllegalStateException: TEXT_PARTIAL_WRITING` khi vừa có luồng phát sự kiện bàn cờ vừa có luồng chuyển tiếp gói âm thanh.
- **Giao dịch nguyên tử cấp CSDL (`@Transactional` & Điều kiện SQL chống âm):** Đảm bảo mọi thao tác trừ Xu cược, mua nhân vật cửa hàng và trao thưởng cuối trận thỏa mãn tính chất **ACID**, không bao giờ xảy ra lỗi *Race Condition* trừ tiền hai lần hoặc làm âm số dư Ví Xu.

---

# CHƯƠNG 2: PHÂN TÍCH VÀ THIẾT KẾ HỆ THỐNG

## 2.1. Mô tả bài toán và Xác định yêu cầu hệ thống

**Tỷ Phú Đất Việt 3D – Hành Trình Di Sản (`CoTyPhuWeb`)** là hệ thống trò chơi Cờ Tỷ Phú trực tuyến lấy bối cảnh 40 địa danh văn hóa – du lịch nổi tiếng trải dài khắp Việt Nam (Hà Nội, Vịnh Hạ Long, Phố Cổ Hội An, Cố Đô Huế, Đà Lạt, Phú Quốc, TP. Hồ Chí Minh...). Người chơi đăng nhập trên trình duyệt, tích lũy tiền tệ ngoài sảnh (**Ví Xu**), kết bạn, lập phòng chờ **Đấu Đơn (4 người)** hoặc **Đấu Đội (2v2)**, trò chuyện qua văn bản hoặc giọng nói và tranh tài trên bàn cờ 3D Isometric.

### 2.1.1. Yêu cầu chức năng
1. **Phân hệ Tài khoản & Cửa hàng linh vật:** Đăng ký (tặng `25,000 Xu`), đăng nhập cấp phiên kép (`HttpSession` + `wsToken`), đăng xuất thu hồi phiên, tải ảnh đại diện cá nhân, chọn hoặc mua thêm linh vật trả phí trong cửa hàng (`Sói Xám`, `Mèo Lái Tàu`, `Cún Váy Xanh`, `Chó Becgie` mặc định; `Cáo Quạt`, `Hươu Cao Cổ`, `Lừa Cà Rốt`, `Ếch Rapper` mở khóa bằng Xu).
2. **Phân hệ Xã hội & Bạn bè trực tuyến:** Tìm kiếm người chơi theo tên/tài khoản, gửi – chấp nhận – từ chối – hủy kết bạn, hiển thị chấm trạng thái trực tuyến thời gian thực, nhắn tin riêng 1-1 và gửi lời mời vào thẳng phòng chờ.
3. **Phân hệ Sảnh & Phòng chờ thời gian thực:** Xem danh sách phòng công khai, lọc chế độ chơi, tạo phòng tùy chỉnh (mật khẩu, mức cược Xu, vốn khởi điểm bàn cờ, thời gian trận 10–45 phút, chế độ Đấu Đơn `DON` / Đấu Đội `DOI`), đổi linh vật, bấm Sẵn sàng, thêm/xóa Máy (AI Bot) và đồng bộ cấu hình phòng tức thì.
4. **Phân hệ Bàn cờ 3D & Luật chơi đồng bộ mạng:** Tung 2 xúc xắc từ máy chủ, di chuyển quân cờ 3D nhảy từng ô khớp âm thanh lồng tiếng, mua đất, nâng cấp 5 cấp công trình, thu tiền thuê (nhân đôi khi độc quyền bộ màu, nhân hệ số Lễ hội, miễn thuê khi Cúp điện), thẻ Khí vận / Cơ hội, Nhà tù, Du lịch, Thanh lý tài sản cứu nguy phá sản, Thoát trận giữa chừng và xét thắng theo **Thắng Đột Tử** (4 Danh thắng Tím / 3 Bộ màu / Toàn tuyến cạnh bàn cờ), **Phá sản đối thủ** hoặc **Hết giờ đếm ngược**.
5. **Phân hệ Đàm thoại & Tương tác trong trận:** Khung chat phòng chờ, bong bóng thoại truyện tranh (*Comic Speech Bubbles*) bay trực tiếp tại góc HUD người chơi trên bàn cờ và Voice Chat nhóm bật/tắt Mic – Loa độc lập.
6. **Phân hệ Ví Xu & Lịch sử đấu:** Điểm danh hằng ngày (`+5,000 Xu`), nạp gói Xu, trừ cược khi bắt đầu ván, cộng quỹ thưởng cho người thắng, ghi sổ cái giao dịch và lưu bảng xếp hạng lịch sử trận đấu.

### 2.1.2. Yêu cầu phi chức năng về mạng và an toàn thông tin
- **Tính toàn vẹn thứ tự đồng bộ:** Loại bỏ hoàn toàn hiện tượng trượt trạng thái (*Desynchronization*) khi gói tin mạng đến trễ hoặc người chơi bấm thao tác ngoài lượt.
- **Khả năng chịu lỗi mạng:** Tự động kết nối lại WebSocket tối đa 8 lần (cách nhau 2 giây) khi mạng chập chờn; giữ ghế 5 giây khi tải lại trang hoặc chuyển từ phòng chờ sang bàn cờ; tự động giải phóng ghế và dọn phòng mồ côi nếu người chơi đóng trình duyệt hẳn.
- **Độc lập hệ quản trị CSDL:** Vận hành mượt trên đám mây với PostgreSQL, trong phòng máy thực hành với Microsoft SQL Server, hoặc chạy độc lập 0-cấu-hình với H2 nhúng bền vững.

---

## 2.2. Phân tích Tác nhân và Sơ đồ Ca sử dụng (Use Case)

Hệ thống gồm 3 tác nhân chính:
- **Người chơi (Player):** Người dùng đã đăng nhập, thực hiện các chức năng sảnh, bạn bè, ví xu, tham gia phòng và thao tác lượt đi của ghế mình sở hữu.
- **Chủ phòng (Room Host):** Người chơi giữ quyền điều hành phòng chờ (chỉnh mức cược/vốn/thời gian, thêm/xóa Bot, phát lệnh bắt đầu trận đấu).
- **Người điều phối Bot / Máy chủ (Server & Bot Coordinator):** Máy chủ nắm thẩm quyền xác thực lượt, sinh xúc xắc, chốt thưởng; đồng thời ủy quyền có kiểm soát cho đúng 1 máy khách còn thi đấu trong phòng tính toán nước đi của các ghế AI Bot rồi gửi lên máy chủ thẩm định.

```mermaid
flowchart LR
    P["Tác nhân: Người chơi"]
    H["Tác nhân: Chủ phòng"]
    S["Tác nhân: Máy chủ & Bộ lập lịch"]

    subgraph UC_Sanh["Phân hệ Tài khoản, Kinh tế & Xã hội (HTTP REST)"]
        UC1["Đăng ký / Đăng nhập / Cấp wsToken"]
        UC2["Quản lý Hồ sơ & Mua Linh vật Cửa hàng"]
        UC3["Ví Xu: Điểm danh, Nạp gói & Sao kê"]
        UC4["Kết bạn, Trạng thái Online, Chat 1-1 & Mời phòng"]
        UC5["Tra cứu Bảng xếp hạng & Lịch sử đấu"]
    end

    subgraph UC_Phong["Phân hệ Phòng chờ & Thi đấu Thời gian thực (REST + WebSocket + WebRTC)"]
        UC6["Tạo phòng / Tìm phòng / Vào phòng (Đơn & 2v2)"]
        UC7["Chọn Linh vật, Sẵn sàng & Chat phòng"]
        UC8["Tùy chỉnh Thiết lập, Thêm/Xóa Bot & Bắt đầu ván"]
        UC9["Tung xúc xắc, Mua/Nâng cấp đất & Đồng bộ trạng thái seq"]
        UC10["Đàm thoại Voice Chat nhóm (WebRTC STUN/TURN & Audio Relay)"]
        UC11["Thoát trận / Tổng kết xếp hạng & Trao thưởng Xu"]
    end

    P --> UC1
    P --> UC2
    P --> UC3
    P --> UC4
    P --> UC5
    P --> UC6
    P --> UC7
    P --> UC9
    P --> UC10
    P --> UC11

    H --> UC8
    H -. "Kế thừa" .-> P

    UC9 --> S
    UC10 --> S
    UC11 --> S
```

---

## 2.3. Thiết kế Kiến trúc mạng đa kênh tổng thể

Kiến trúc hệ thống được chia thành **3 tầng vật lý/logic** giao tiếp qua **3 kênh giao thức mạng chuyên biệt** nhằm tối ưu hóa cả độ tin cậy dữ liệu lẫn độ trễ thời gian thực:

```mermaid
flowchart TB
    subgraph ClientTier["Tầng Máy Khách (Trình duyệt Web - Đa Tab Độc Lập)"]
        UI["10 Màn hình HTML5/CSS3 + Engine Bàn cờ Three.js 3D (ban_co.js)"]
        NET["Mô-đun Mạng Trung Tâm: ket_noi_may_chu.js (sessionStorage + wsToken)"]
        RTC["Bộ Xử Lý Âm Thanh: WebRTC Mesh + Bộ Nén G.711 mu-law 16kHz"]
        UI --> NET
        UI --> RTC
    end

    subgraph MediaNet["Hạ Tầng Xuyên NAT (UDP/TCP)"]
        STUN["Máy chủ Google STUN (stun.l.google.com:19302)"]
        TURN["Máy chủ coturn TURN Relay (Cổng 3478 + UDP 49160-49259)"]
    end

    subgraph ServerTier["Tầng Máy Chủ Ứng Dụng (Spring Boot 3.4.4 / Embedded Tomcat NIO)"]
        REST["8 REST Controllers (/api/**)"]
        WSH["Cổng WebSocket (/ws/cotyphu): CauHinhWebSocket + XacThucWebSocket + XuLyWebSocket"]
        GAME["Lõi Điều Phối & Luật Chơi: QuanLyLuotChoi (Cache Snapshot seq + Per-Room Lock)"]
        DAO["Tầng Truy Xuất Dữ Liệu: 7 lớp DAO (JdbcTemplate + @Transactional)"]

        REST --> GAME
        REST --> DAO
        REST --> WSH
        WSH --> GAME
        WSH --> DAO
        GAME --> DAO
    end

    subgraph DataTier["Tầng Cơ Sở Dữ Liệu (HikariCP Pool - Ưu tiên 3 cấp)"]
        PG["1. PostgreSQL (DATABASE_URL)"]
        MS["2. MS SQL Server (localhost:1433)"]
        H2["3. H2 Embedded Persistent (~/.cotyphu-web/data)"]
    end

    NET -- "1. Kênh HTTP/JSON (REST API + Cookie/Session)" --> REST
    NET <== "2. Kênh WebSocket Song Công (JSON Events + Signaling + Audio Fallback)" ==> WSH
    RTC <== "3. Kênh Âm Thanh P2P SRTP/ICE" ==> STUN
    RTC <== "Chuyển tiếp RTP xuyên Symmetric NAT" ==> TURN
    DAO --> PG
    DAO --> MS
    DAO --> H2
```

**Điểm nổi bật trong thiết kế phối hợp kênh (Hybrid REST + WebSocket Push):**
- Các thao tác thay đổi cấu trúc bền vững như *Tham gia phòng* (`POST /api/phong/{maCode}/tham-gia`), *Thêm Bot*, *Chỉnh cấu hình* hay *Bắt đầu trận đấu* (`POST /api/van-choi/bat-dau`) được gửi qua **HTTP REST** để máy khách gọi nhận ngay phản hồi thành công hoặc thông báo lỗi nghiệp vụ tường minh (`400`/`403`/`404`).
- Ngay sau khi `JdbcTemplate` cam kết dữ liệu xuống CSDL, Controller gọi trực tiếp sang `XuLyWebSocket.phatCapNhatPhong()` hoặc `phatThongDiepPhong("BAT_DAU_VAN")` để **đẩy (push)** trạng thái mới xuống toàn bộ các thành viên đang mở kết nối WebSocket trong phòng đó chỉ trong vài mili-giây.

---

## 2.4. Thiết kế Giao thức tầng ứng dụng (REST Endpoints & Đặc tả gói tin WebSocket)

### 2.4.1. Đặc tả hệ thống Endpoint HTTP RESTful API

Toàn bộ giao diện REST của máy chủ gồm **28 endpoint** phân bổ vào 8 Controller rõ ràng:

| Phân hệ (Controller) | Phương thức & Đường dẫn URI | Chức năng & Cơ chế bảo vệ mạng |
| :--- | :--- | :--- |
| **Trang chủ** (`TrangChuController`) | `GET /`, `GET /index.html` | Forward nội bộ tới `/giao_dien/dang_nhap.html` (`200 OK`, không tốn vòng redirect). |
| | `GET /api/trang-chu/tong-quan` | Trả về Top 8 Tỷ phú, danh sách phòng đang mở, 8 trận gần nhất & dùng làm endpoint Healthcheck. |
| | `GET /api/trang-chu/dia-danh` | Trả về cấu hình 40 ô địa danh Việt Nam từ CSDL. |
| | `GET /api/am-thanh-nhan-vat` | Trả về dữ liệu âm thanh lồng tiếng nhảy/đáp đất của các nhân vật. |
| **Tài khoản** (`TaiKhoanController`) | `POST /api/tai-khoan/dang-ky` | Kiểm tra biểu thức chính quy tài khoản, băm mật khẩu SHA-256, tạo phiên & cấp `wsToken`. |
| | `POST /api/tai-khoan/dang-nhap` | Xác thực thông tin, đổi `SessionId` chống gắn cố định phiên, trả hồ sơ ẩn mật khẩu kèm `wsToken`. |
| | `POST /api/tai-khoan/dang-xuat` | Thu hồi `wsToken` qua header `X-WS-Token` và hủy `HttpSession` (`204 No Content`). |
| | `GET /api/tai-khoan/{id}` | Đồng bộ hồ sơ tài khoản, số dư Xu và danh sách nhân vật sở hữu mới nhất. |
| | `PUT /api/tai-khoan/{id}/nhan-vat` | Đổi nhân vật mặc định (bắt buộc khớp `HttpSession` và đã sở hữu nếu là linh vật trả phí). |
| | `PUT /api/tai-khoan/{id}/anh-dai-dien` | Cập nhật ảnh đại diện DataURL Base64 (kiểm tra MIME ảnh & giới hạn `<= 200 KB`). |
| **Phòng chơi** (`PhongController`) | `GET /api/phong` | Liệt kê các phòng công khai đang mở (tự động xóa trường `matKhauPhong` trước khi xuất JSON). |
| | `GET /api/phong/{maCode}` | Xem chi tiết phòng và danh sách ghế người chơi hiện tại. |
| | `POST /api/phong/tao` | Tạo phòng Đấu Đơn (`DON`) hoặc Đấu Đội (`DOI`), kiểm tra đủ số dư cược và quyền nhân vật. |
| | `POST /api/phong/{maCode}/tham-gia` | Kiểm tra trạng thái `CHO`, mật khẩu phòng, giới hạn chỗ, số dư cược; xếp ghế & phát `CAP_NHAT_PHONG`. |
| | `POST /api/phong/{maCode}/cap-nhat` | Đổi linh vật hoặc trạng thái Sẵn sàng tại ghế ngồi & phát cập nhật WebSocket. |
| | `POST /api/phong/{maCode}/them-bot` | Thêm 1 AI Bot với linh vật chưa trùng vào ghế trống tiếp theo. |
| | `POST /api/phong/{maCode}/xoa-bot` | Xóa AI Bot ở ghế cuối cùng khỏi phòng chờ. |
| | `POST /api/phong/{maCode}/cau-hinh` | Chỉ cho phép Chủ phòng cập nhật mức cược, vốn khởi điểm, thời gian trận khi phòng đang `CHO`. |
| | `POST /api/phong/{maCode}/roi-phong` | Rời phòng, tự động chuyển quyền Chủ phòng hoặc đóng phòng nếu hết người thật. |
| **Bạn bè** (`BanBeController`) | `GET /api/ban-be/{maTk}` | Cập nhật dấu thời gian hoạt động (Online Presence 20s), trả danh sách bạn bè & lời mời kết bạn. |
| | `GET /api/ban-be/tim` | Tìm người chơi theo từ khóa kèm trạng thái quan hệ (`BAN_BE`, `DA_GUI`, `CHO_DUYET`). |
| | `POST /api/ban-be/gui-loi-moi` | Gửi lời mời kết bạn mới (hoặc tự kết bạn nếu đối phương đã gửi lời mời trước đó). |
| | `POST /api/ban-be/phan-hoi` | Chấp nhận hoặc từ chối lời mời kết bạn. |
| | `DELETE /api/ban-be/{maTk}/{maBan}` | Hủy quan hệ bạn bè hai chiều. |
| | `POST /api/ban-be/moi-phong` | Gửi lời mời bạn bè vào mã phòng chờ (`DON` hoặc `DOI`). |
| | `GET /api/ban-be/loi-moi-phong/{maTk}` | Nhận danh sách lời mời vào phòng đang chờ hiển thị popup tức thì. |
| | `POST /api/ban-be/loi-moi-phong/{id}/xu-ly` | Đánh dấu đã nhận/bỏ qua lời mời phòng. |
| | `GET` & `POST /api/ban-be/tin-nhan...` | Lấy lịch sử và gửi tin nhắn trò chuyện riêng 1-1 giữa hai người bạn (tối đa 300 ký tự). |
| **Ván chơi** (`VanChoiController`) | `POST /api/van-choi/bat-dau` | Tự lấp Bot nếu bật, trừ Xu cược của người thật, tạo bản ghi `VanChoi` & phát `BAT_DAU_VAN`. |
| | `GET /api/van-choi/phong/{maCode}` | Trả thông tin phòng, ván đang chạy và bản sao `trangThaiDongBo` mới nhất cho người tải lại trang. |
| | `POST /api/van-choi/tung-xuc-xac` | API dự phòng tung 2 xúc xắc từ máy chủ và phát sự kiện tới phòng. |
| | `POST /api/van-choi/ket-thuc` | Tổng kết trận đấu chống trùng lặp, cộng quỹ thưởng Xu, ghi `LichSuChoi` & phát `KET_THUC_VAN`. |
| **Ví Xu & Shop** (`XuController`) | `GET /api/xu/{maTk}` | Xem số dư Xu, trạng thái điểm danh hôm nay và 30 giao dịch gần nhất. |
| | `POST /api/xu/diem-danh` | Nhận thưởng điểm danh mỗi ngày 1 lần (`+5,000 Xu`). |
| | `POST /api/xu/nap-goi` | Nạp gói Xu mô phỏng (`+10,000`, `+50,000` hoặc `+200,000 Xu`). |
| | `GET /api/xu/cua-hang-nhan-vat` | Lấy danh mục 4 linh vật cửa hàng (`ID 6..9`) và giá bán từ CSDL. |
| | `POST /api/xu/mua-nhan-vat` | Giao dịch có khóa dòng CSDL & kiểm tra `HttpSession`, trừ `20,000 Xu` và mở khóa vĩnh viễn linh vật. |
| **Lịch sử** (`LichSuController`) | `GET /api/lich-su/tai-khoan/{maTk}` | Truy vấn 50 trận đấu gần nhất của một tài khoản. |
| | `GET /api/lich-su/gan-day` | Truy vấn 30 trận đấu gần nhất toàn máy chủ. |
| **WebRTC TURN** (`TurnController`) | `GET /api/phong/{code}/turn` | Cấp thông tin xác thực TURN tạm thời (`urls`, `username`, `credential` HMAC-SHA1 TTL 2h) cho thành viên phòng. |

---

### 2.4.2. Thiết kế Khuôn dạng Gói tin JSON trên Kênh WebSocket (`/ws/cotyphu`)

Mọi thông điệp truyền trên `/ws/cotyphu?phong=<MA_CODE>&wsToken=<TOKEN>` đều là chuỗi văn bản JSON có kích thước tối đa `65,536` ký tự, bắt buộc chứa trường khóa phân loại **`"loai"`**. Máy chủ tuyệt đối không tin trường `maCode` hay `maTaiKhoan` do máy khách gửi trong payload mà luôn ghi đè bằng định danh đã xác minh gắn với phiên kết nối.

| Mã gói tin (`loai`) | Chiều truyền | Cấu trúc trường dữ liệu chính (Payload Schema) | Chức năng & Quy tắc thẩm định tại Máy chủ |
| :--- | :--- | :--- | :--- |
| `PING` / `PONG` | Hai chiều | `{ loai: "PING" }` -> `{ loai: "PONG", ts }` | Nhịp tim giữ kết nối định kỳ 25 giây từ Client kết hợp `MaxSessionIdleTimeout = 180s` trên Tomcat để thu hồi socket treo mà không rớt qua Proxy. |
| `DANG_KY_PHONG` | Client -> Server | `{ loai, maCode }` | Đăng ký chuyển phiên vào kênh phòng `maCode`; máy chủ kiểm tra `laThanhVienPhong`, nếu sai đóng socket với mã `1008`. |
| `CAP_NHAT_PHONG` | **Server -> Client** | `{ loai, maCode, phong }` | Máy chủ đẩy toàn bộ danh sách ghế, linh vật, trạng thái sẵn sàng (đã ẩn mật khẩu phòng) khi có người vào/ra/đổi cấu hình. |
| `CAP_NHAT_THIET_LAP` | Client -> Server -> Room | `{ loai, maCode, cauHinh }` | Chỉ Chủ phòng hiệu lực ở trạng thái `CHO` mới được đồng bộ cấu hình đã lọc biên an toàn (`vonKhoiDiem`, `mucCuocXu`, `thoiGianTranPhut`, `thoiGianLuotGiay`). |
| `CHAT_PHONG` | Client -> Server -> Room | `{ loai, maCode, nguoiGui, nhanVat, viTriGhe, noiDung, thoiGian }` | Máy chủ loại bỏ ký tự điều khiển, cắt `noiDung <= 200` ký tự và **gán cứng `nguoiGui`, `nhanVat`, `viTriGhe` từ hồ sơ ghế thật** trên máy chủ (chống giả mạo bong bóng chat). |
| `BAT_DAU_VAN` | **Server -> Client** | `{ loai, maCode, phong, vanChoi }` | Tín hiệu điều hướng đồng loạt tất cả trình duyệt từ `phong_cho.html` / `dau_doi.html` sang `ban_co.html`. |
| `TUNG_XUC_XAC` | Client -> Server -> Room | `{ loai, maCode, viTriGhe, xucXac1, xucXac2 }` | Client chỉ gửi `{ loai, viTriGhe }`. Máy chủ kiểm tra `kiemTraQuyenHanhDong`, tự quay 2 xúc xắc bằng `ThreadLocalRandom` rồi phát kết quả cho cả 4 máy. |
| `DONG_BO_DI_CHUYEN` | Client -> Server -> Peers | `{ loai, maCode, viTriGhe, xucXac1, xucXac2, buocNhay... }` | Phát quảng bá hoạt ảnh di chuyển của ghế đang giữ lượt tới các máy khách còn lại; từ chối và gửi bản hiệu chỉnh nếu sai quyền lượt. |
| `SU_KIEN_BAN_CO` | Client -> Server -> Peers | `{ loai, expectedSeat, suKien, trangThaiDongBo, seq }` | Gửi sự kiện nghiệp vụ (mua đất, nâng cấp, trả thuê, thẻ bài, kết thúc lượt) kèm bản chụp trạng thái mới. Máy chủ kiểm tra `expectedSeat`, tăng `seq = curSeq + 1`, lưu cache và phát cho các máy bạn. |
| `XAC_NHAN_DONG_BO` | **Server -> Sender** | `{ loai, maCode, seq }` | Phản hồi `ACK` riêng cho người vừa gửi `SU_KIEN_BAN_CO` xác nhận bản chụp đã được máy chủ chấp thuận ở phiên bản `seq`. |
| `DONG_BO_VAN_CHOI` | **Server -> Client** | `{ loai, maCode, hieuChinh?, trangThaiDongBo }` | Gửi bản chụp chuẩn của máy chủ cho người mới kết nối lại, hoặc ép khôi phục trạng thái (`hieuChinh: true`) khi client gửi thao tác bất hợp lệ. |
| `NGUOI_CHOI_THOAT_TRAN` | Client -> Server -> Peers | `{ loai, maCode, viTriGhe, trangThaiDongBo }` | Xác minh chủ sở hữu ghế, đánh dấu ghế phá sản ngay trong cache máy chủ, giải phóng toàn bộ đất về vô chủ, chuyển lượt nếu cần và tăng `seq`. |
| `KET_THUC_VAN` | Hai chiều | `{ loai, maCode, viTriGheThang, lyDoThang, ketQua... }` | Máy chủ kiểm tra `kiemTraQuyenKetThucVan` và lọc bỏ mọi trường `ketQua` giả từ client; chỉ API chốt thưởng CSDL mới được đính kèm `ketQua.quyThuongXu`. |
| `VOICE_SIGNAL` | Client -> Server -> Peers | `{ loai, action, from, to?, sdp?, candidate?, sr?, d? }` | Khóa cứng quyền sở hữu `voicePeerId` (`from`) theo từng phiên socket (chống giả mạo `LEAVE`/`MUTE`), giới hạn `SDP <= 24 KB`, `ICE <= 2 KB` và chỉ cho phép `action` thuộc `allowlist`. |

---

### 2.4.3. Biểu đồ Tuần tự Giao tiếp Mạng (Sequence Diagrams)

#### A. Quy trình Đăng nhập cấp `wsToken` và Bắt tay Bảo mật WebSocket
```mermaid
sequenceDiagram
    autonumber
    participant C as "Trình duyệt (Tab Người chơi)"
    participant Auth as "TaiKhoanController"
    participant Token as "XacThucWebSocket"
    participant WSInt as "CauHinhWebSocket (Interceptor)"
    participant WSH as "XuLyWebSocket"

    C->>Auth: POST /api/tai-khoan/dang-nhap (tenDangNhap, matKhau)
    Auth->>Auth: Xác thực SHA-256 & request.changeSessionId()
    Auth->>Token: capToken(maTaiKhoan) [Sinh khóa 256-bit SecureRandom]
    Token-->>Auth: wsToken (TTL 24h)
    Auth-->>C: 200 OK (Hồ sơ TaiKhoan + wsToken + Set-Cookie JSESSIONID)
    Note over C: Lưu hồ sơ + wsToken vào sessionStorage riêng của Tab

    C->>WSInt: GET /ws/cotyphu?phong=VN8899&wsToken=... (Upgrade: websocket)
    WSInt->>WSInt: Kiểm tra Origin khớp Host / X-Forwarded-Host
    WSInt->>Token: xacThucToken(wsToken) (dự phòng HttpSession)
    Token-->>WSInt: maTaiKhoan hợp lệ
    WSInt-->>C: 101 Switching Protocols (Gắn ATTR_MA_TAI_KHOAN vào session)
    WSH->>WSH: Kiểm tra laThanhVienPhong("VN8899", maTaiKhoan)
    WSH-->>C: Đẩy ngay CAP_NHAT_PHONG & DONG_BO_VAN_CHOI (nếu ván đang diễn ra)
```

#### B. Quy trình Đồng bộ Lượt đi theo Số thứ tự `seq` và Hiệu chỉnh Xung đột
```mermaid
sequenceDiagram
    autonumber
    participant P1 as "Client Ghế 0 (Đang giữ lượt)"
    participant P2 as "Client Ghế 1 (Đang chờ)"
    participant WS as "XuLyWebSocket"
    participant GM as "QuanLyLuotChoi (Server Authority)"

    P1->>WS: TUNG_XUC_XAC { viTriGhe: 0 }
    WS->>GM: kiemTraQuyenHanhDong(phong, tk1, seat=0) -> Hợp lệ
    GM->>GM: XucXac.tungHaiXucXac() -> [4, 3]
    WS-->>P1: TUNG_XUC_XAC { viTriGhe: 0, xucXac1: 4, xucXac2: 3 }
    WS-->>P2: TUNG_XUC_XAC { viTriGhe: 0, xucXac1: 4, xucXac2: 3 }

    P1->>WS: SU_KIEN_BAN_CO { expectedSeat: 0, trangThaiDongBo (chuyển lượt -> 1) }
    WS->>GM: xacThucVaCapNhatTrangThai(phong, tk1, expectedSeat=0, snap)
    GM-->>WS: KetQuaDongBo(hopLe=true, seq=15, snapMoi)
    WS-->>P2: SU_KIEN_BAN_CO { seq: 15, trangThaiDongBo }
    WS-->>P1: XAC_NHAN_DONG_BO { seq: 15 }

    Note over P1,GM: Tình huống P1 gửi nhầm/gian lận gói tin khi lượt đã chuyển sang Ghế 1
    P1->>WS: SU_KIEN_BAN_CO { expectedSeat: 0, trangThaiDongBo }
    WS->>GM: xacThucVaCapNhatTrangThai(phong, tk1, expectedSeat=0)
    GM-->>WS: KetQuaDongBo(hopLe=false, seq=15, snapChuanHienTai)
    WS-->>P1: DONG_BO_VAN_CHOI { hieuChinh: true, seq: 15, trangThaiDongBo }
    Note over P2: P2 không bị làm phiền bởi gói lỗi của P1
```

#### C. Quy trình Thiết lập Đàm thoại Nhóm WebRTC + TURN + WebSocket Audio Relay
```mermaid
sequenceDiagram
    autonumber
    participant A as "Trình duyệt A (peerId nhỏ hơn)"
    participant S as "Máy chủ Java (TurnController + XuLyWebSocket)"
    participant B as "Trình duyệt B (peerId lớn hơn)"
    participant T as "Máy chủ coturn (STUN/TURN)"

    A->>S: GET /api/phong/VN8899/turn
    S-->>A: 200 OK { urls, username: exp:uid, credential: HMAC-SHA1 }
    B->>S: GET /api/phong/VN8899/turn
    S-->>B: 200 OK { urls, username, credential }

    B->>S: WS VOICE_SIGNAL { action: "JOIN", from: peerB }
    S-->>A: WS VOICE_SIGNAL { action: "JOIN", from: peerB }
    Note over A,B: Chống xung đột Glare: chỉ bên có peerId < remoteId phát OFFER
    A->>S: WS VOICE_SIGNAL { action: "OFFER", from: peerA, to: peerB, sdp }
    S-->>B: WS VOICE_SIGNAL { action: "OFFER", from: peerA, to: peerB, sdp }
    B->>S: WS VOICE_SIGNAL { action: "ANSWER", from: peerB, to: peerA, sdp }
    S-->>A: WS VOICE_SIGNAL { action: "ANSWER", from: peerB, to: peerA, sdp }
    A->>S: WS VOICE_SIGNAL { action: "ICE", candidate }
    S-->>B: WS VOICE_SIGNAL { action: "ICE", candidate }

    alt Kênh WebRTC P2P hoặc TURN kết nối thành công
        A<-->T: Truyền luồng âm thanh SRTP trực tiếp / qua TURN Relay
        T<-->B: Phát qua thẻ HTMLAudioElement độ trễ cực thấp
    else Đang đàm phán ICE hoặc mạng chặn hoàn toàn UDP
        A->>S: WS VOICE_SIGNAL { action: "AUDIO", sr: 16000, d: Base64_MuLaw }
        S-->>B: Chuyển tiếp gói AUDIO (tối đa 80 gói/giây) -> Giải mã WebAudio API
    end
```

---

## 2.5. Thiết kế Cơ chế Đồng bộ trạng thái bàn cờ, Điều phối AI Bot và Chịu lỗi đứt kết nối

1. **Đánh số phiên bản trạng thái tuần tự (`seq`):**
   Mỗi phòng đang thi đấu có một bản ghi trạng thái chuẩn lưu trong `trangThaiPhongCache` và một số nguyên tăng đơn điệu `seq` trong `trangThaiSeqCache`. Phía máy khách (`ban_co.js`) duy trì biến `lastAppliedSeq`: mọi gói đồng bộ thông thường có `snapshot.seq <= lastAppliedSeq` đều bị bỏ qua để tránh áp dụng lại gói tin cũ đến muộn; riêng khi máy chủ bật cờ `hieuChinh: true`, máy khách buộc phải chấp nhận bản chụp tại `snapshot.seq >= lastAppliedSeq` để xóa bỏ mọi thay đổi dự đoán sai cục bộ.
2. **Bầu chọn động Người điều phối AI Bot (`timMaTaiKhoanDieuPhoiBot`):**
   Trong phòng có cả người chơi thật và Máy (Bot), nếu tất cả các trình duyệt cùng tự chạy AI cho Bot thì sẽ phát sinh nhiều luồng quyết định mâu thuẫn nhau. Máy chủ giải quyết bằng quy tắc tất định: **chỉ tài khoản người chơi thật đầu tiên chưa phá sản trong danh sách ghế** được cấp quyền gửi nước đi cho ghế Bot. Ngay khi người chơi này thoát trận hoặc phá sản, quyền điều phối Bot tự động chuyển mượt mà sang người chơi thật tiếp theo còn trụ lại trên bàn cờ.
3. **Cơ chế Ân hạn Mất kết nối 5 giây (`Grace Period Cleanup`):**
   Khi sự kiện `afterConnectionClosed` xảy ra trên WebSocket (có thể do người chơi bấm `F5` tải lại trang, chuyển hướng từ `phong_cho.html` sang `ban_co.html`, hoặc rớt Wi-Fi thoáng qua), máy chủ không xóa người chơi ngay lập tức mà đặt lịch trên `ScheduledExecutorService` sau **5 giây**. Hết 5 giây, nếu tài khoản đó vẫn không mở lại bất kỳ phiên WebSocket nào vào phòng và phòng vẫn đang ở trạng thái `CHO`, máy chủ mới tự động gọi `phongDAO.roiPhong()` và phát `CAP_NHAT_PHONG` để giải phóng ghế cho người khác.

---

## 2.6. Thiết kế Lược đồ Cơ sở dữ liệu và Tổ chức phân gói mã nguồn

Hệ thống gồm **12 bảng quan hệ** được thiết kế chuẩn hóa, tương thích đồng thời với cú pháp của **PostgreSQL**, **Microsoft SQL Server** và **H2 Database**:

```mermaid
erDiagram
    TaiKhoan ||--o{ PhongChoi : "làm chủ phòng"
    TaiKhoan ||--o{ NguoiChoi : "ngồi ghế"
    TaiKhoan ||--o{ GiaoDichXu : "phát sinh giao dịch"
    TaiKhoan ||--o{ LichSuChoi : "ghi nhận thành tích"
    TaiKhoan ||--o{ BanBe : "kết bạn hai chiều"
    TaiKhoan ||--o{ LoiMoiPhong : "gửi/nhận lời mời"
    PhongChoi ||--|{ NguoiChoi : "chứa tối đa 4 ghế"
    PhongChoi ||--o{ VanChoi : "khởi tạo trận"
    VanChoi ||--o{ TaiSan : "quản lý ô sở hữu"
    VanChoi ||--o{ LichSuChoi : "tổng kết xếp hạng"
    DiaDanh ||--o{ TaiSan : "được mua/nâng cấp"

    TaiKhoan {
        int ma_tai_khoan PK
        varchar ten_dang_nhap UK
        varchar mat_khau_hash
        varchar ho_ten
        int nhan_vat_mac_dinh
        varchar nhan_vat_so_huu
        text anh_dai_dien
        bigint so_du_xu
        int so_tran_thang
        int so_tran_choi
        date ngay_diem_danh
    }
    PhongChoi {
        int ma_phong PK
        varchar ma_code UK
        varchar ten_phong
        varchar mat_khau_phong
        int ma_chu_phong FK
        bigint muc_cuoc_xu
        int von_khoi_diem
        int thoi_gian_tran_phut
        varchar che_do_choi
        varchar trang_thai
    }
    NguoiChoi {
        int ma_nguoi_choi PK
        int ma_phong FK
        int ma_tai_khoan FK
        boolean la_bot
        int vi_tri_ghe
        int nhan_vat
        boolean san_sang
        int tien_mat
        int vi_tri_o
    }
    VanChoi {
        int ma_van PK
        int ma_phong FK
        int luot_hien_tai
        int tong_so_luot
        int thoi_gian_con_lai_giay
        varchar trang_thai
        int ma_nguoi_thang FK
    }
    DiaDanh {
        int ma_o PK
        varchar ten_dia_danh
        varchar loai_o
        varchar nhom_mau
        varchar canh_ban_co
        int gia_mua
    }
    TaiSan {
        int ma_tai_san PK
        int ma_van FK
        int ma_o FK
        int vi_tri_ghe_so_huu
        int cap_cong_trinh
        int he_so_le_hoi
        boolean co_khien
        int so_luot_cup_dien
    }
    GiaoDichXu {
        int ma_giao_dich PK
        int ma_tai_khoan FK
        varchar loai_giao_dich
        bigint so_xu
        bigint so_du_sau
    }
    LichSuChoi {
        int ma_lich_su PK
        int ma_van FK
        int ma_tai_khoan FK
        int hang_chung_cuoc
        int tai_san_cuoi_tran
        bigint xu_thay_doi
        varchar ket_qua
    }
    BanBe {
        int ma_ket_ban PK
        int ma_nguoi_gui FK
        int ma_nguoi_nhan FK
        varchar trang_thai
    }
    LoiMoiPhong {
        int ma_loi_moi PK
        int ma_nguoi_moi FK
        int ma_nguoi_nhan FK
        varchar ma_code
        varchar loai_phong
        varchar trang_thai
    }
    NhanVatCuaHang {
        int ma_nhan_vat PK
        varchar ten_nhan_vat
        bigint gia_xu
    }
    AmThanhNhanVat {
        int ma_nhan_vat PK
        varchar ten_nhan_vat
        text am_thanh_nhay
        text am_thanh_dap_dat
    }
```

---

# CHƯƠNG 3: CÀI ĐẶT VÀ KIỂM THỬ

## 3.1. Môi trường phát triển, Đóng gói và Triển khai hệ thống

### 3.1.1. Bảng công nghệ và môi trường cài đặt
| Thành phần | Công nghệ / Phiên bản sử dụng | Vai trò trong dự án |
| :--- | :--- | :--- |
| **Ngôn ngữ & Runtime Server** | Java 21 LTS (tương thích chạy trên JDK 21–24) | Xử lý bất đồng bộ, quản lý đa luồng, mật mã học `SecureRandom` / `HmacSHA1` / `SHA-256`. |
| **Khung ứng dụng mạng** | Spring Boot `3.4.4` (Apache Tomcat `10.1.39` NIO) | Cung cấp HTTP Server, RESTful DispatcherServlet, Jakarta WebSocket Server & DI Container. |
| **Truy xuất dữ liệu & Pool** | Spring JDBC + HikariCP (Max Pool = 10) | Kết nối hiệu năng cao tới PostgreSQL (`42.7.5`), MS SQL Server hoặc H2 Embedded. |
| **Giao diện & Đồ họa 3D** | HTML5, CSS3, Vanilla ES6+, Three.js WebGL | Dựng cảnh bàn cờ 3D Isometric, giao tiếp `fetch`, `WebSocket`, `RTCPeerConnection`, `WebAudio`. |
| **Hạ tầng Xuyên NAT** | Google STUN + `coturn/coturn` Docker | Thu thập ứng viên ICE và chuyển tiếp luồng âm thanh UDP/TCP qua cổng `3478`. |
| **Công cụ Build & Kiểm thử** | Maven Wrapper `3.9.9`, JUnit 5, Mockito, Node `test`, Playwright | Đóng gói fat-JAR `cotyphu-web-1.0.0.jar` và tự động hóa kiểm thử 3 tầng. |

### 3.1.2. Quy trình đóng gói và khởi chạy
Hệ thống được thiết kế để khởi chạy ngay lập tức mà không đòi hỏi cài đặt CSDL thủ công (nhờ cơ chế tự động tạo và nạp dữ liệu trên H2 bền vững tại `~/.cotyphu-web/data/cotyphu_db`):

```powershell
# 1. Đóng gói gói thực thi Spring Boot tại thư mục MayChuJava
.\CoTyPhuWeb\MayChuJava\mvnw.cmd -f CoTyPhuWeb\MayChuJava\pom.xml -B -DskipTests package

# 2. Khởi chạy máy chủ (mặc định cổng 8080, có thể đổi qua --server.port=8085)
java -XX:+UseSerialGC -Xms64m -Xmx320m -jar CoTyPhuWeb\MayChuJava\target\cotyphu-web-1.0.0.jar --cotyphu.frontend.dir=CoTyPhuWeb\PhiaNguoiChoi
```

Khi triển khai lên môi trường đám mây qua [Dockerfile](file:///d:/CoTyPhu/Dockerfile), chỉ cần truyền biến môi trường `DATABASE_URL` (PostgreSQL) cùng cặp `TURN_URLS` / `TURN_SECRET` (theo [TURN.md](file:///d:/CoTyPhu/CoTyPhuWeb/TURN.md)) để kích hoạt đầy đủ lưu trữ phân tán và Voice Chat xuyên mạng.

---

## 3.2. Cài đặt chi tiết các phân hệ lập trình mạng trọng tâm

### 3.2.1. Mã hóa đường truyền TLS 1.3 (`CauHinhTls`), Bảo mật bắt tay `WSS` và Định danh đa tab (`CauHinhWebSocket` & `XacThucWebSocket`)
- **Mã hóa tầng giao vận TLS 1.3 & Chuyển hướng tự động ([CauHinhTls.java](file:///d:/CoTyPhu/CoTyPhuWeb/MayChuJava/src/main/java/com/cotyphu/config/CauHinhTls.java) & [application.properties](file:///d:/CoTyPhu/CoTyPhuWeb/MayChuJava/src/main/resources/application.properties)):** Máy chủ nhúng Tomcat mở cổng chính **`8443` (`HTTPS` / `WSS`)** nạp chứng chỉ `PKCS#12` (`classpath:keystore/cotyphu-tls.p12`, `SAN=localhost,127.0.0.1,::1`) với giao thức `TLSv1.3,TLSv1.2`, tự động gắn `Strict-Transport-Security` (HSTS), `Secure` Cookie và mở thêm cổng phụ `8080` tự động chuyển hướng sang `https://...:8443`.
- **Bảo mật bắt tay `wss://` và Hạn ngạch kết nối ([CauHinhWebSocket.java](file:///d:/CoTyPhu/CoTyPhuWeb/MayChuJava/src/main/java/com/cotyphu/websocket/CauHinhWebSocket.java#L56-L190)):** Đăng ký endpoint `/ws/cotyphu`, giới hạn bộ đệm khung tin `64 KB`, áp đặt `MaxSessionIdleTimeout = 180,000 ms` (3 phút) và kiểm soát truy cập nhiều lớp ngay trong `XacThucHandshakeInterceptor`:
  - **Chống giả mạo nguồn gốc & hạ cấp giao thức (`originHopLe`):** Đối chiếu tên miền `Origin` với `X-Forwarded-Host` hoặc `Host`, đồng thời bắt buộc `Origin` phải có scheme `https://` khi kết nối trên kênh `wss://` (trả `403 FORBIDDEN` nếu vi phạm).
  - **Xác thực danh tính thống nhất & Mã hóa dữ liệu bằng `Cipher` AES-256-GCM (`MaHoaDuLieuAes` + `XacThucWebSocket`):** Lớp [MaHoaDuLieuAes.java](file:///d:/CoTyPhu/CoTyPhuWeb/MayChuJava/src/main/java/com/cotyphu/config/MaHoaDuLieuAes.java) sử dụng trực tiếp `javax.crypto.Cipher` (`AES/GCM/NoPadding`, khóa 256-bit dẫn xuất qua `SHA-256`, IV ngẫu nhiên 12-byte từ `SecureRandom` và thẻ toàn vẹn 128-bit) để: (1) mã hóa mật khẩu phòng chơi (`mat_khau_phong`) dưới định dạng `AES:<Base64URL>` trước khi ghi xuống CSDL và đối chiếu hằng thời gian `MessageDigest.isEqual()`, và (2) mã hóa/giải mã tải tin có thời hạn của `wsToken` trong [XacThucWebSocket.java](file:///d:/CoTyPhu/CoTyPhuWeb/MayChuJava/src/main/java/com/cotyphu/websocket/XacThucWebSocket.java).
  - **Hạn ngạch kết nối đồng thời chống DoS (`choPhepMoKetNoiMoi`):** Giới hạn tối đa **8 kết nối mở/tài khoản** và **24 kết nối mở/địa chỉ IP** (`429 TOO_MANY_REQUESTS`).

### 3.2.6. Tổng hợp 8/8 Phương pháp Bảo mật Lập trình mạng Java trong Đề tài

| STT | Phương pháp bảo mật | Thư viện / Lớp Java sử dụng | Tệp cài đặt & Công dụng thực tế trong `CoTyPhuWeb` |
| :-: | :--- | :--- | :--- |
| **1** | **Mã hóa kết nối TLS** | `SSLContext`, `SSLEngine` (tương đương NIO của `SSLSocket`) | Mã hóa toàn bộ dữ liệu truyền qua mạng `HTTPS` & `WSS` bằng giao thức `TLSv1.3` / `TLSv1.2` ([application.properties](file:///d:/CoTyPhu/CoTyPhuWeb/MayChuJava/src/main/resources/application.properties), [BaoMatTlsTest.java](file:///d:/CoTyPhu/CoTyPhuWeb/MayChuJava/src/test/java/com/cotyphu/BaoMatTlsTest.java)). |
| **2** | **Bảo mật phía Server** | Tomcat JSSE NIO Connector (tương đương NIO của `SSLServerSocket`) | Tiếp nhận kết nối TCP có TLS trên cổng `8443` với keystore `PKCS#12`, bật HSTS & tự chuyển hướng `8080 -> 8443` ([CauHinhTls.java](file:///d:/CoTyPhu/CoTyPhuWeb/MayChuJava/src/main/java/com/cotyphu/config/CauHinhTls.java)). |
| **3** | **Xác thực tài khoản** | `HttpSession`, `SecureRandom`, `HandshakeInterceptor` | Kiểm tra tài khoản/mật khẩu đăng nhập, cấp phiên kép `HttpSession` + `wsToken` và chặn kết nối trái phép ngay khi bắt tay ([TaiKhoanController.java](file:///d:/CoTyPhu/CoTyPhuWeb/MayChuJava/src/main/java/com/cotyphu/controller/TaiKhoanController.java), [CauHinhWebSocket.java](file:///d:/CoTyPhu/CoTyPhuWeb/MayChuJava/src/main/java/com/cotyphu/websocket/CauHinhWebSocket.java)). |
| **4** | **Băm mật khẩu** | `java.security.MessageDigest` (`SHA-256`) | Băm mật khẩu người dùng một chiều trước khi lưu vào bảng `TaiKhoan`, tuyệt đối không lưu văn bản gốc ([TaiKhoanDAO.java](file:///d:/CoTyPhu/CoTyPhuWeb/MayChuJava/src/main/java/com/cotyphu/dao/TaiKhoanDAO.java)). |
| **5** | **Mã hóa dữ liệu (AES)** | `javax.crypto.Cipher` (`AES/GCM/NoPadding`, `SecretKeySpec`, `GCMParameterSpec`) | Mã hóa đối xứng AES-256-GCM cho mật khẩu phòng chơi (`mat_khau_phong`) trong CSDL và tải tin xác thực `wsToken` ([MaHoaDuLieuAes.java](file:///d:/CoTyPhu/CoTyPhuWeb/MayChuJava/src/main/java/com/cotyphu/config/MaHoaDuLieuAes.java)). |
| **6** | **Kiểm tra dữ liệu** | `java.util.regex.Pattern`, `java.util.regex.Matcher` | Kiểm tra định dạng `SAFE_PEER_ID`, lọc ký tự điều khiển `CTRL_CHARS`, xác thực `tenDangNhap` và MIME ảnh Base64 ([XuLyWebSocket.java](file:///d:/CoTyPhu/CoTyPhuWeb/MayChuJava/src/main/java/com/cotyphu/websocket/XuLyWebSocket.java), [TaiKhoanController.java](file:///d:/CoTyPhu/CoTyPhuWeb/MayChuJava/src/main/java/com/cotyphu/controller/TaiKhoanController.java)). |
| **7** | **Giới hạn kết nối** | `ServerSocket`, `ConcurrentHashMap` Connection Quota | Giới hạn tối đa `8` kết nối/tài khoản và `24` kết nối/IP (`429`), kiểm tra cổng `ServerSocket` và giới hạn `HikariPool = 10` ([XuLyWebSocket.java](file:///d:/CoTyPhu/CoTyPhuWeb/MayChuJava/src/main/java/com/cotyphu/websocket/XuLyWebSocket.java), [CauHinhTls.java](file:///d:/CoTyPhu/CoTyPhuWeb/MayChuJava/src/main/java/com/cotyphu/config/CauHinhTls.java)). |
| **8** | **Timeout** | `ServerContainer.setDefaultMaxSessionIdleTimeout` (tương đương `setSoTimeout()`) | Tự ngắt chờ khi Client không phản hồi sau `180s` kết hợp nhịp tim `PING/PONG` `25s`, hẹn giờ `5s` dọn ghế đứt mạng và `loginTimeout=2s` CSDL ([CauHinhWebSocket.java](file:///d:/CoTyPhu/CoTyPhuWeb/MayChuJava/src/main/java/com/cotyphu/websocket/CauHinhWebSocket.java)). |

### 3.2.2. Chống giả mạo gói tin, Khóa Peer Voice, Rate Limiting tự ngắt và Thu hồi phiên tức thì (`XuLyWebSocket`)
Tệp [XuLyWebSocket.java](file:///d:/CoTyPhu/CoTyPhuWeb/MayChuJava/src/main/java/com/cotyphu/websocket/XuLyWebSocket.java) thực thi mô hình kiểm định Zero-Trust trên từng khung tin:
- **Chống giả mạo người gửi và dữ liệu bàn cờ:** Trong `CHAT_PHONG`, máy chủ bỏ qua tên/ghế do client gửi mà gắn trực tiếp `tenHienThi`, `nhanVat`, `viTriGhe` từ bản ghi `NguoiChoi` thật của phiên; trong `DONG_BO_DI_CHUYEN` kiểm tra biên xúc xắc `1..6`; trong `SU_KIEN_BAN_CO` bắt buộc có `trangThaiDongBo`; trong `KET_THUC_VAN` kiểm tra `kiemTraQuyenKetThucVan` và loại bỏ mọi trường `ketQua` giả mạo thưởng Xu.
- **Khóa quyền sở hữu định danh giọng nói (`xacMinhQuyenSoHuuVoicePeer`):** Mỗi phiên WebSocket chỉ được gắn với duy nhất một `voicePeerId` (`from`), chặn đứng hành vi thành viên khác gửi giả gói `LEAVE`/`MUTE`/`OFFER` để ngắt Mic đối thủ, đồng thời giới hạn kích thước `SDP <= 24 KB` và `ICE <= 2 KB`.
- **Rate Limiting hai ngưỡng kèm tự động ngắt Flood:** Giới hạn **30 tin điều khiển/giây** và **80 khung âm thanh/giây**; phiên cố tình spam vượt ngưỡng `>= 5` lần sẽ bị đóng cưỡng bức với mã `1008 POLICY_VIOLATION`.
- **Thu hồi phiên tức thì (`dongPhienTheoToken` & `dongPhienTrongPhong`):** Khi người dùng gọi đăng xuất hoặc rời phòng, máy chủ chủ động đóng ngay lập tức các kết nối WebSocket đang mở của token/tài khoản đó, không cho phép tiếp tục nghe lén kênh phòng.

### 3.2.3. Kiểm soát thẩm quyền lượt, Đánh số `seq` và Xử lý thoát trận (`QuanLyLuotChoi` & `ban_co.js`)
Trong [QuanLyLuotChoi.java](file:///d:/CoTyPhu/CoTyPhuWeb/MayChuJava/src/main/java/com/cotyphu/game/QuanLyLuotChoi.java#L157-L295), mọi thao tác làm biến đổi trạng thái bàn cờ đều đi qua khóa đồng bộ cấp phòng `synchronized (layKhoaPhong(code))`:
- Khi nhận gói `SU_KIEN_BAN_CO`, phương thức `xacThucVaCapNhatTrangThai` đối chiếu ghế gửi lên (`expectedSeat`) với ghế đang giữ lượt thực tế trên máy chủ (`currentSeat`) và kiểm tra tài khoản gửi có phải chủ ghế hoặc người điều phối Bot hợp lệ hay không.
- Nếu hợp lệ, máy chủ cấp số thứ tự mới `nextSeq = curSeq + 1L`, lưu bản chụp vào `trangThaiPhongCache`, phát sự kiện cho cả phòng và gửi `XAC_NHAN_DONG_BO` về người gửi.
- Nếu không hợp lệ (do hai gói tin đụng độ hoặc client can thiệp trái phép), máy chủ **không phát tán gói lỗi sang người chơi khác** mà chỉ gửi riêng gói `DONG_BO_VAN_CHOI` kèm `"hieuChinh": true` về đúng phiên vi phạm để hàm `apDungTrangThaiTuMayChu(snapshot, true)` trong [ban_co.js](file:///d:/CoTyPhu/CoTyPhuWeb/PhiaNguoiChoi/xu_ly_giao_dien/ban_co.js) cưỡng bức đồng bộ lại tiền mặt, vị trí ô và trạng thái Nhà tù.
- Khi người chơi xác nhận thoát trận giữa chừng (`NGUOI_CHOI_THOAT_TRAN`), phương thức `ghiNhanThoatTranTrongCache` tự động đặt ghế đó sang trạng thái phá sản (`isBankrupt: true`, `money: 0`), thu hồi toàn bộ ô đất/khiên/cúp điện của ghế đó về trạng thái đất trống, chuyển lượt sang ghế sống kế tiếp và tăng `seq` để trận đấu của những người còn lại tiếp diễn liền mạch không bị treo lượt.

### 3.2.4. Cấp khóa TURN động HMAC-SHA1 và Đàm thoại nhóm WebRTC + μ-law Relay (`TurnController` & `ket_noi_may_chu.js`)
Hệ thống âm thanh mạng được cài đặt hoàn chỉnh ở cả hai phía:
- **Phía Máy chủ ([TurnController.java](file:///d:/CoTyPhu/CoTyPhuWeb/MayChuJava/src/main/java/com/cotyphu/controller/TurnController.java#L31-L49)):** Kiểm tra người gọi đã đăng nhập và thực sự ngồi ghế trong phòng `{code}`, sau đó tạo `username = (epochNow + 7200) + ":" + userId` và ký bằng khóa bí mật `TURN_SECRET` qua thuật toán `HmacSHA1` tương thích trực tiếp với cơ chế `use-auth-secret` của máy chủ `coturn`, kèm header `Cache-Control: no-store`.
- **Phía Máy khách ([ket_noi_may_chu.js](file:///d:/CoTyPhu/CoTyPhuWeb/PhiaNguoiChoi/xu_ly_giao_dien/ket_noi_may_chu.js#L1203-L1689)):**
  - Thiết lập mạng lưới `RTCPeerConnection` giữa tối đa 4 người chơi (6 cặp kết nối song phương = 12 luồng âm thanh một chiều).
  - Giải quyết triệt để lỗi đụng độ **WebRTC Glare** (hai bên cùng gửi `OFFER` một lúc khi vừa vào phòng) bằng cách so sánh định danh chuỗi: khi nhận `JOIN`, chỉ phía có `peerId < remoteId` chủ động tạo `OFFER`, phía còn lại phản hồi `JOIN` có đích danh và chờ nhận `OFFER` để sinh `ANSWER`. Các gói `ICE Candidate` đến sớm trước `remoteDescription` được xếp vào hàng đợi `pendingIce` và nạp ngay sau khi đặt SDP thành công.
  - Song song đó, bộ thu `ScriptProcessor` hạ mẫu âm thanh xuống `16 kHz`, nén từng mẫu bằng `encodeMuLaw` kèm cổng chống ồn `rms >= 0.0015` để phát dự phòng qua WebSocket, và tự động tắt phát relay (`isPeerConnected(msg.from)`) ngay khi đường truyền WebRTC P2P/TURN giữa hai máy đã thông suốt.

### 3.2.5. Toàn vẹn giao dịch Ví Xu đa luồng và Hiện diện trực tuyến (`XuDAO` & `BanBeController`)
- Tại [XuDAO.java](file:///d:/CoTyPhu/CoTyPhuWeb/MayChuJava/src/main/java/com/cotyphu/dao/XuDAO.java#L41-L101), mọi biến động số dư đều thực hiện bằng câu lệnh SQL điều kiện nguyên tử:
  `UPDATE TaiKhoan SET so_du_xu = so_du_xu + ? WHERE ma_tai_khoan = ? AND so_du_xu + ? >= 0`
  kết hợp khóa dòng tài khoản trước khi kiểm tra danh sách nhân vật sở hữu trong giao dịch `@Transactional`, ngăn chặn hoàn toàn lỗi hai luồng gửi yêu cầu mua cùng lúc làm trừ Xu hai lần.
- Tại [BanBeController.java](file:///d:/CoTyPhu/CoTyPhuWeb/MayChuJava/src/main/java/com/cotyphu/controller/BanBeController.java#L24-L71), bảng `hoatDongGanNhat` ghi nhận nhịp tim (heartbeat) mỗi khi trình duyệt đồng bộ lời mời phòng định kỳ (4 giây/lần) và xác định trạng thái `dangHoatDong` với ngưỡng `20,000 ms`, phục vụ hiển thị chấm xanh trực tuyến và khung chat bạn bè 1-1.

---

## 3.3. Kiểm thử hệ thống mạng và Đánh giá kết quả thực nghiệm

### 3.3.1. Chiến lược kiểm thử đa tầng
Hệ thống áp dụng quy trình kiểm thử tự động 3 cấp độ kết hợp kiểm thử kịch bản tích hợp đa phiên:
1. **Kiểm thử Đơn vị & Tích hợp Máy chủ (JUnit 5 + Mockito + SpringBootTest + Java `HttpClient`):** Kiểm chứng trực tiếp logic bảo mật WebSocket, luật chơi, khóa giao dịch đồng thời và phân quyền HTTP Session trên CSDL H2 cô lập.
2. **Kiểm thử Đơn vị Mô-đun Mạng & Giao diện Máy khách (Node.js `node:test` + `node:vm`):** Chạy mã nguồn thực của `ket_noi_may_chu.js`, `trang_chu.js` và `ban_co.js` trong hộp cát ảo hóa để kiểm chứng xử lý gói hiệu chỉnh `seq`, khóa thao tác ghế phá sản, bộ lập lịch âm thanh và bảo mật cửa hàng.
3. **Kiểm thử Đầu-Cuối Đa Trình Duyệt (Playwright Chromium – `tests/voice.cjs` & `tests/voice-web.cjs`):** Khởi chạy 4 trang trình duyệt độc lập có luồng âm thanh giả lập của Chrome để đo năng lượng âm thanh nhận được (`inbound-rtp totalAudioEnergy`) trên đủ 12 kết nối WebRTC/TURN từ phòng chờ vào tới bàn cờ 3D.

---

### 3.3.2. Kết quả thực thi Bộ kiểm thử Tự động phía Máy chủ Java (JUnit 5)

Lệnh kiểm thử thực thi trên dự án:
```powershell
.\CoTyPhuWeb\MayChuJava\mvnw.cmd -f CoTyPhuWeb\MayChuJava\pom.xml -B test
```

**Kết quả tổng hợp:** Thực thi **16/16 ca kiểm thử thành công (Tỷ lệ đạt: 100%, 0 Failures, 0 Errors)**:

| Lớp kiểm thử | Tên ca kiểm thử (Test Method) | Nội dung kiểm chứng mạng & nghiệp vụ | Thời gian / Kết quả |
| :--- | :--- | :--- | :---: |
| [BaoMatTlsTest](file:///d:/CoTyPhu/CoTyPhuWeb/MayChuJava/src/test/java/com/cotyphu/BaoMatTlsTest.java) | `xacMinhMaHoaHttpsVaWssTrenTls13VaChongHaCapOrigin` | Đàm phán thành công `TLSv1.3` trên Tomcat thật, kiểm tra header `HSTS`, cờ Cookie `Secure + HttpOnly`, truyền khung `PING`->`PONG` qua **`wss://`** và chặn `403` khi dùng `http://` Origin nối vào `wss://`. | **PASS** (2/2 ca đạt) |
| | `xacMinhMaHoaDuLieuAes256GcmChoMatKhauPhongVaToken` | Kiểm chứng `Cipher` `AES/GCM/NoPadding` sinh IV ngẫu nhiên, phát hiện sửa đổi thẻ GCM, lưu mật khẩu phòng dạng `AES:...` trong CSDL và kiểm tra đúng/sai mật khẩu phòng qua HTTPS. | **PASS** |
| [DongBoWebSocketTest](file:///d:/CoTyPhu/CoTyPhuWeb/MayChuJava/src/test/java/com/cotyphu/DongBoWebSocketTest.java) | `chiMayChuGuiHieuChinhKhiBanSaoBiTuChoi` | Khi Client gửi snapshot bị từ chối, thiếu snapshot hoặc cố giả mạo gói `DONG_BO_VAN_CHOI`, máy chủ chặn phát tán và chỉ gửi gói `hieuChinh: true` (`seq=8`) về đúng người gửi. | **PASS** (4/4 ca đạt) |
| | `tuChoiPhienChuaXacThucVaKhongPhaiThanhVienPhong` | Phiên thiếu danh tính xác thực ở bước bắt tay hoặc tài khoản không thuộc phòng bị đóng ngay với mã `POLICY_VIOLATION (1008)`. | **PASS** |
| | `chongGiaMaoDanhTinhChatVaVoicePeerVaKetThucVan` | Chặn mạo danh ghế/tên trong `CHAT_PHONG`, chặn giả mạo `voicePeerId` ngắt Mic người khác trong `VOICE_SIGNAL`, chặn `KET_THUC_VAN` trái phép và lọc bỏ `ketQua` thưởng Xu giả. | **PASS** |
| | `gioiHanKetNoiThuHoiPhienVaNgatFloodRateLimit` | Xác minh nhịp tim `PING`->`PONG`, thu hồi tức thì socket đang mở khi đăng xuất/rời phòng, giới hạn tối đa 8 kết nối/tài khoản và tự ngắt `1008` khi spam vượt Rate Limit. | **PASS** |
| [LuatChoiVaXuTest](file:///d:/CoTyPhu/CoTyPhuWeb/MayChuJava/src/test/java/com/cotyphu/LuatChoiVaXuTest.java) | `kiemTra40DiaDanhVaTinhTienThueDocQuyen` | Nạp đủ 40 ô địa danh, tính đúng tiền thuê nhân đôi khi độc quyền bộ màu và kích hoạt Thắng Đột Tử khi gom đủ 4 Danh thắng Tím. | **PASS** (Tổng lớp: `13.740 s`) |
| | `kiemTraChongAmSoDuViXuVaMaHoaMatKhau` | Mật khẩu được băm khác bản rõ, cộng/trừ Xu chính xác và ném `IllegalStateException` khi trừ vượt số dư. | **PASS** |
| | `kiemTraChuyenDoiDatabaseUrlPostgres` | Phân tích chính xác URI `postgresql://user:pass@host:5432/db?sslmode=require` (kể cả ký tự mã hóa URL `%40`) sang chuẩn JDBC. | **PASS** |
| | `xoaNhanVatCuMaKhongThayDoiSoDu` | Tự động dọn dẹp mã nhân vật cũ đã ngừng hỗ trợ khi khởi động lại mà vẫn bảo toàn nguyên vẹn số dư Ví Xu. | **PASS** |
| | `muaNhanVatChiTruXuMotLanVaLuuQuyenSoHuu` | Mua linh vật cửa hàng trừ đúng `20,000 Xu`, lưu quyền sở hữu, ghi sổ cái `MUA_NHAN_VAT` và chặn mua trùng lần hai. | **PASS** |
| | `haiGiaoDichCungLucKhongTruXuHaiLan` | Dùng `CyclicBarrier(2)` bắn đồng thời 2 luồng mua nhân vật trên cùng 1 tài khoản: đúng 1 luồng thành công, 1 luồng bị chặn, không bao giờ trừ Xu hai lần. | **PASS** |
| | `kiemTraPhanQuyenLuotNguoiVaBotVaThoatTran` | Kiểm chứng toàn diện quyền giữ lượt ghế 0 -> ghế 1 -> ghế Bot (chỉ người điều phối Bot được đi), tự chuyển quyền điều phối Bot khi người trước thoát trận và chống cộng thưởng trùng lặp khi kết thúc ván. | **PASS** |
| [TrangDangNhapTest](file:///d:/CoTyPhu/CoTyPhuWeb/MayChuJava/src/test/java/com/cotyphu/TrangDangNhapTest.java) | `traTrangDangNhapKhongCanChuyenHuong` (2 tham số: `/`, `/index.html`) | Máy chủ Tomcat thật trên cổng ngẫu nhiên trả thẳng HTML `form-dang-nhap` với mã `200 OK` cho cả `/` và `/index.html`. | **PASS** (Tổng lớp: `3.677 s`) |
| | `chiPhienDungTaiKhoanMoiDuocMuaNhanVat` | Kiểm thử HTTP thật với `CookieManager`: chưa đăng nhập trả `401`, mua hộ tài khoản khác trả `403`, đúng chủ phiên trả `200`, sau khi đăng xuất gọi lại trả `401`. | **PASS** |

---

### 3.3.3. Kết quả thực thi Bộ kiểm thử Tự động phía Máy khách (Node.js Test Suite)

Lệnh kiểm thử thực thi:
```powershell
node CoTyPhuWeb\PhiaNguoiChoi\tests\ban_co_dong_bo.test.cjs
node CoTyPhuWeb\PhiaNguoiChoi\tests\ban_co_voice.test.cjs
node CoTyPhuWeb\PhiaNguoiChoi\tests\nhan_vat_cua_hang.test.cjs
```

**Kết quả tổng hợp:** Thực thi **14/14 ca kiểm thử thành công (Tỷ lệ đạt: 100%, 0 Fail)** trong tổng thời gian `83.88 ms`:

| Tệp kiểm thử | Số ca | Nội dung xác minh phía Client | Thời gian | Kết quả |
| :--- | :---: | :--- | :---: | :---: |
| [ban_co_dong_bo.test.cjs](file:///d:/CoTyPhu/CoTyPhuWeb/PhiaNguoiChoi/tests/ban_co_dong_bo.test.cjs) | 3 / 3 | (1) Gói hiệu chỉnh `hieuChinh: true` của máy chủ ghi đè chính xác tiền mặt & trạng thái tù dự đoán sai ở cùng `seq` đồng thời bỏ qua gói cũ `seq` nhỏ hơn; (2) Ghế vừa phá sản có thể phát bàn giao lượt nhưng bị khóa thao tác; (3) Đồng hồ đếm ngược ở máy khán giả về `0` chờ đúng người giữ lượt chốt kết quả tránh xung đột báo thắng kép. | `25.47 ms` | **100% PASS** |
| [ban_co_voice.test.cjs](file:///d:/CoTyPhu/CoTyPhuWeb/PhiaNguoiChoi/tests/ban_co_voice.test.cjs) | 6 / 6 | Kiểm tra trên 6 cấu hình nhân vật (`0..5`): chuỗi nhảy 4 ô phát đúng 3 âm `hop` (`0ms`, `245ms`, `490ms`) và câu thoại/âm `land` ngay ở bước đáp cuối (`735ms`) không bị trễ nhịp. | `27.32 ms` | **100% PASS** |
| [nhan_vat_cua_hang.test.cjs](file:///d:/CoTyPhu/CoTyPhuWeb/PhiaNguoiChoi/tests/nhan_vat_cua_hang.test.cjs) | 5 / 5 | (1) Đủ 4 linh vật mới `ID 6..9` với 2 frame PNG phân biệt hợp lệ; (2) Cache cũ trên `localStorage` không thể mở khóa lậu nhân vật trả phí; (3) `dangXuat()` gửi `POST /api/tai-khoan/dang-xuat` và dọn sạch phiên kể cả khi mất mạng; (4) Bàn cờ offline giữ đủ 4 ghế và nạp đúng sprite nhân vật đã mua; (5) Shop chỉ mở khóa sau phản hồi thanh toán xác thực từ máy chủ. | `31.09 ms` | **100% PASS** |

---

### 3.3.4. Bảng kịch bản kiểm thử tích hợp giao tiếp mạng đầu-cuối (System Network Test Cases)

| Mã TC | Kịch bản kiểm thử mạng | Các bước thực hiện | Kết quả thực tế ghi nhận | Đánh giá |
| :---: | :--- | :--- | :--- | :---: |
| **TC-01** | Cô lập định danh 4 tab trên cùng trình duyệt | Mở 4 tab Chrome, đăng nhập lần lượt `soixam`, `meolaitau`, `cunvayxanh`, `chobecgie` và cùng vào 1 mã phòng. | Nhờ `sessionStorage` + `wsToken` riêng mỗi tab, cả 4 tab nhận đúng 4 ghế `0..3`, không bị ghi đè danh tính bởi Cookie chung. | **Đạt** |
| **TC-02** | Bảo vệ phòng khóa mật khẩu & ẩn mật khẩu trên mạng | Tạo phòng có mật khẩu, kiểm tra JSON trả về từ `GET /api/phong` và gói `CAP_NHAT_PHONG` trên DevTools Network. | Trường `matKhauPhong` luôn là `null` trên mọi gói JSON mạng; chỉ cờ boolean `coMatKhau: true` được hiển thị, nhập sai mật khẩu bị chặn `403`. | **Đạt** |
| **TC-03** | Chuyển trang đồng loạt khi bắt đầu trận (`BAT_DAU_VAN`) | 3 người chơi bấm Sẵn sàng tại `phong_cho.html` (hoặc `dau_doi.html`), Chủ phòng bấm **Bắt đầu**. | Máy chủ trừ Xu cược của người chơi thật và phát `BAT_DAU_VAN`; cả 4 trình duyệt tự động chuyển sang `ban_co.html` đồng bộ. | **Đạt** |
| **TC-04** | Đồng bộ xúc xắc ngẫu nhiên từ máy chủ & hoạt ảnh nhảy 3D | Đến lượt Ghế 0 bấm **Đổ Xúc Xắc** trên `ban_co.html`. | Cả 4 màn hình nhận cùng cặp giá trị `(xucXac1, xucXac2)` từ máy chủ và diễn hoạt quân cờ nhảy từng ô khớp nhau. | **Đạt** |
| **TC-05** | Chống cướp lượt và tự hiệu chỉnh trạng thái (`hieuChinh`) | Dùng Console trên tab không giữ lượt gửi thủ công gói WebSocket `SU_KIEN_BAN_CO` hoặc `TUNG_XUC_XAC`. | Máy chủ từ chối cập nhật cache, không phát sang tab khác và trả gói `DONG_BO_VAN_CHOI` (`hieuChinh: true`) khôi phục lại trạng thái tab gửi sai. | **Đạt** |
| **TC-06** | Khôi phục trận đấu khi tải lại trang (`F5`) và Ân hạn 5 giây | Đang ở phòng chờ hoặc giữa trận trên `ban_co.html`, nhấn `F5` tải lại tab trình duyệt. | Kết nối lại trong `< 5s` nên không bị xóa khỏi phòng chờ; trên bàn cờ tự nạp lại toàn bộ tiền, nhà cửa và lượt hiện tại từ `trangThaiDongBo`. | **Đạt** |
| **TC-07** | Tự động rời phòng chờ khi đóng hẳn tab quá 5 giây | Người chơi ở phòng chờ đóng hẳn tab trình duyệt mà không bấm nút Rời phòng. | Sau đúng 5 giây không thấy kết nối lại, `donPhongScheduler` tự xóa ghế và đẩy `CAP_NHAT_PHONG` cập nhật cho các thành viên còn lại. | **Đạt** |
| **TC-08** | Thoát trận giữa chừng & chuyển giao quyền điều phối Bot | Phòng có 2 người + 2 Bot; Người chơi ở Ghế 0 (đang điều phối Bot) bấm xác nhận Thoát trận. | Ghế 0 chuyển sang phá sản, toàn bộ đất của Ghế 0 trở về đất trống, quyền điều phối 2 Bot tự động chuyển sang Người chơi Ghế 1, ván đấu không bị kẹt. | **Đạt** |
| **TC-09** | Chat bong bóng thoại & Voice Chat nhóm 4 người | Gửi tin nhắn chat trên bàn cờ và bật Mic đàm thoại nhóm (kiểm thử qua `tests/voice.cjs` & `tests/voice-web.cjs`). | Bong bóng chat truyện tranh hiển thị đúng góc HUD nhân vật; 4 client thiết lập đủ 12 luồng âm thanh hoạt động ổn định hoặc tự chuyển qua μ-law Relay. | **Đạt** |
| **TC-10** | Tổng kết ván đấu, cộng thưởng Ví Xu chống lặp & lưu Lịch sử | Trận đấu kết thúc khi 1 người gom đủ 4 Danh thắng Tím; nhiều máy cùng gọi thông báo kết thúc. | `vanDaKetThucSet` đảm bảo chỉ tính thưởng đúng 1 lần duy nhất, cộng quỹ Xu cho người thắng và lưu đủ 4 dòng xếp hạng vào `LichSuChoi`. | **Đạt** |

---

## 3.4. Đánh giá tổng kết và Hướng phát triển

### 3.4.1. Kết quả đạt được
- Đã xây dựng hoàn chỉnh hệ thống trò chơi trực tuyến nhiều người chơi **Tỷ Phú Đất Việt 3D (`CoTyPhuWeb`)** vận hành ổn định trên kiến trúc mạng đa giao thức **HTTP RESTful + WebSocket + WebRTC (STUN/TURN & G.711 μ-law Relay)**.
- Giải quyết triệt để các bài toán kỹ thuật cốt lõi của lập trình mạng thực tế: xác thực bắt tay WebSocket chống CSWSH, định danh đa tab độc lập bằng `wsToken`, kiểm soát tần suất gói tin (Rate Limiting), đồng bộ trạng thái tuần tự có thẩm quyền theo `seq`, tự động bàn giao quyền điều phối AI Bot khi có người thoát trận và giao dịch Ví Xu nguyên tử đa luồng.
- Toàn bộ **30/30 bài kiểm thử tự động** (16 ca Máy chủ Java JUnit 5 gồm kiểm thử mã hóa `TLSv1.3 / WSS` & `Cipher AES-256-GCM` + 14 ca Máy khách Node.js) đều vượt qua 100%, đạt trọn vẹn **8/8 phương pháp bảo mật lập trình mạng Java**, đóng gói sẵn sàng triển khai qua cả JAR độc lập lẫn container Docker.

### 3.4.2. Hạn chế hiện tại và Hướng phát triển
- **Lưu trữ bộ nhớ đệm phân tán:** Hiện tại bản chụp trạng thái ván chơi (`trangThaiPhongCache`), danh sách `wsToken` và hộp thoại chat bạn bè 1-1 (tối đa 80 tin/cặp) được lưu trên bộ nhớ RAM của một tiến trình máy chủ đơn lẻ (`ConcurrentHashMap`). Trong tương lai, khi mở rộng ngang (Horizontal Scaling) nhiều thực thể máy chủ phía sau Load Balancer, hệ thống có thể tích hợp **Redis Pub/Sub & Redis Cache** để chia sẻ trạng thái phòng và định tuyến thông điệp WebSocket liên máy chủ.
- **Nâng cấp máy chủ âm thanh SFU:** Mô hình WebRTC Mesh hiện tại rất tối ưu cho phòng tối đa 4 người chơi của Cờ Tỷ Phú (`N*(N-1) = 12` luồng); nếu mở rộng thêm chế độ Khán giả (Spectator Mode) đông người, có thể tích hợp kiến trúc **SFU (Selective Forwarding Unit)** để giảm băng thông tải lên cho từng máy khách.
