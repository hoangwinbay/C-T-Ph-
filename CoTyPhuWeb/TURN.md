# Gọi nhóm qua TURN

Dùng một VPS Linux có IPv4 công khai gắn trực tiếp vào giao diện mạng, cài Docker và cho phép cổng 3478 TCP/UDP cùng dải 49160–49259 UDP. Địa chỉ web trycloudflare.com vẫn phục vụ game. Trình duyệt kết nối trực tiếp tới địa chỉ riêng của dịch vụ TURN.

Chạy một lần trong thư mục riêng trên VPS. Đặt TURN_IP bằng IPv4 công khai của VPS trước khi chạy.

```sh
set -eu
: "${TURN_IP:?Cần đặt TURN_IP}"
umask 077
set -C
secret=$(openssl rand -hex 32)
cat > turnserver.conf <<EOF
listening-ip=$TURN_IP
relay-ip=$TURN_IP
listening-port=3478
min-port=49160
max-port=49259
realm=cotyphu
fingerprint
use-auth-secret
static-auth-secret=$secret
no-cli
no-tls
no-dtls
no-multicast-peers
no-tcp-relay
user-quota=24
total-quota=200
denied-peer-ip=0.0.0.0-0.255.255.255
denied-peer-ip=10.0.0.0-10.255.255.255
denied-peer-ip=100.64.0.0-100.127.255.255
denied-peer-ip=127.0.0.0-127.255.255.255
denied-peer-ip=169.254.0.0-169.254.255.255
denied-peer-ip=172.16.0.0-172.31.255.255
denied-peer-ip=192.168.0.0-192.168.255.255
EOF
cat > game-turn.env <<EOF
TURN_URLS=turn:$TURN_IP:3478?transport=udp,turn:$TURN_IP:3478?transport=tcp
TURN_SECRET=$secret
EOF
unset secret
docker run -d --name cotyphu-turn --restart unless-stopped --network host \
  --user "$(id -u):$(id -g)" -v "$PWD/turnserver.conf:/etc/coturn/turnserver.conf:ro" \
  coturn/coturn -c /etc/coturn/turnserver.conf --log-file=stdout --pidfile=/tmp/turn.pid
```

Chuyển hai biến trong game-turn.env vào môi trường chạy Java qua kênh bảo mật. Giữ cả hai tệp ngoài kho mã và thư mục web. Triển khai lại máy chủ Java từ mã mới, sau đó tải lại trang trên cả bốn máy và đăng nhập lại nếu phiên đã hết hạn. Không có hai biến này, game chỉ dùng STUN. Thông tin TURN tạm thời có hiệu lực hai giờ.

Để kiểm tra trên máy phát triển, chạy Java với hai biến trên, PORT=18081 và cơ sở dữ liệu thử nghiệm trống. Chạy lệnh dưới đây từ thư mục gốc với Chrome và Playwright đã cài. Bài kiểm tra tạo bốn tài khoản và một phòng, ép dùng TURN, rồi kiểm tra âm thanh nhận được tăng ở từng kết nối.

```powershell
$env:TEST_TURN = '1'
node tests/voice-web.cjs
```
