-- =====================================================================
-- TỶ PHÚ ĐẤT VIỆT 3D - HÀNH TRÌNH DI SẢN
-- Tệp: DuLieuDiaDanh.sql
-- Mô tả: Khởi tạo 40 ô bàn cờ Di Sản Việt Nam (đồng bộ 100% board_data.js)
-- =====================================================================

USE CoTyPhuDB;
GO

IF OBJECT_ID(N'dbo.TaiSan', N'U') IS NOT NULL DELETE FROM dbo.TaiSan;
DELETE FROM dbo.DiaDanh;
GO

INSERT INTO dbo.DiaDanh (ma_o, ten_dia_danh, loai_o, nhom_mau, ma_mau_hex, canh_ban_co, gia_mua, tien_thue_co_ban, tien_thue_bo_mau, tien_thue_khach_san, bieu_tuong, mo_ta) VALUES
(0,  N'ĐIỂM XUẤT PHÁT',          N'start',      NULL,            NULL,       N'corner', 0,    0,   0,   0,    N'🚩', N'Ô khởi đầu hành trình. Nhận 2 Tỷ mỗi khi đi qua hoặc dừng lại.'),
(1,  N'Văn Miếu - Quốc Tử Giám', N'property',   N'group1',       N'#b36b3c', N'top',    500,  50,  100, 375,  N'🏛️', N'Trường đại học đầu tiên của Việt Nam tại Thủ đô Hà Nội.'),
(2,  N'CƠ HỘI',                  N'chance',     NULL,            NULL,       N'top',    0,    0,   0,   0,    N'❓', N'Rút 1 thẻ Cơ Hội ngẫu nhiên.'),
(3,  N'Hoàng thành Thăng Long',  N'property',   N'group1',       N'#b36b3c', N'top',    900,  90,  180, 675,  N'🏯', N'Quần thể di tích gắn liền với lịch sử kinh thành Thăng Long - Hà Nội.'),
(4,  N'Chùa Một Cột',            N'property',   N'group1',       N'#b36b3c', N'top',    700,  70,  140, 525,  N'🪷', N'Kiến trúc độc đáo hình đóa sen vươn lên giữa hồ nước tại Hà Nội.'),
(5,  N'Vịnh Hạ Long',            N'property',   N'group2',       N'#5c99b8', N'top',    1500, 150, 300, 1125, N'⛵', N'Di sản Thiên nhiên Thế giới tại Quảng Ninh với hàng nghìn đảo đá vôi kỳ vĩ.'),
(6,  N'Đền Trần',                N'property',   N'group2',       N'#5c99b8', N'top',    1000, 100, 200, 750,  N'⛩️', N'Khu di tích lịch sử văn hóa thờ các vị vua triều Trần tại Nam Định.'),
(7,  N'Tam Đảo',                 N'special',    N'specialPurple',N'#966ec7', N'top',    500,  100, 1000,1000, N'💎', N'Ô Đặc Biệt Tím (500 Triệu) - Thị trấn mờ sương Vĩnh Phúc.'),
(8,  N'Phố cổ Hà Nội',           N'property',   N'group2',       N'#5c99b8', N'top',    1400, 140, 280, 1050, N'🏮', N'Khu phố 36 phố phường sầm uất tại Hà Nội.'),
(9,  N'THUẾ',                    N'tax',        NULL,            NULL,       N'top',    0,    0,   0,   0,    N'💸', N'Đóng thuế tài sản bằng 10% tổng giá trị tiền mặt và bất động sản hiện có.'),
(10, N'NHÀ TÙ CÔN ĐẢO',          N'jail',       NULL,            NULL,       N'corner', 0,    50,  0,   0,    N'⛓️', N'Đi ngang qua: Chỉ thăm tù (phí 50 Triệu). Bị bắt vào: Chờ xúc xắc đôi hoặc trả tiền bảo lãnh.'),
(11, N'Tràng An',                N'property',   N'group3',       N'#cf6378', N'left',   1700, 170, 340, 1275, N'🚣', N'Quần thể danh thắng Tràng An (Ninh Bình) - Di sản hỗn hợp văn hóa và thiên nhiên.'),
(12, N'KHÍ VẬN',                 N'fate',       NULL,            NULL,       N'left',   0,    0,   0,   0,    N'🔮', N'Rút 1 thẻ Khí Vận ngẫu nhiên.'),
(13, N'Phong Nha - Kẻ Bàng',     N'property',   N'group3',       N'#cf6378', N'left',   1900, 190, 380, 1425, N'🦇', N'Vương quốc hang động kỳ bí tại Quảng Bình.'),
(14, N'Sa Pa',                   N'property',   N'group3',       N'#cf6378', N'left',   1800, 180, 360, 1350, N'🏔️', N'Thành phố trong sương dưới chân đỉnh Fansipan (Lào Cai).'),
(15, N'Thác Pongour',            N'special',    N'specialPurple',N'#966ec7', N'left',   500,  100, 1000,1000, N'💎', N'Ô Đặc Biệt Tím (500 Triệu) - Nam thiên đệ nhất thác tại Lâm Đồng.'),
(16, N'Mù Cang Chải',            N'property',   N'group4',       N'#d88b35', N'left',   1600, 160, 320, 1200, N'🌾', N'Danh thắng ruộng bậc thang kỳ vĩ tại Yên Bái.'),
(17, N'DỊCH CHUYỂN',             N'teleport',   NULL,            NULL,       N'left',   0,    0,   0,   0,    N'🌀', N'Cổng không gian dịch chuyển người chơi tới một vị trí ngẫu nhiên trên bản đồ.'),
(18, N'Phú Quốc',                N'property',   N'group4',       N'#d88b35', N'left',   2200, 220, 440, 1650, N'🏝️', N'Đảo Ngọc thiên đường du lịch biển tại Kiên Giang.'),
(19, N'Hang Sơn Đoòng',          N'property',   N'group4',       N'#d88b35', N'left',   2800, 280, 560, 2100, N'🌌', N'Hang động tự nhiên lớn nhất thế giới - Ô đất giá trị nhất bản đồ!'),
(20, N'VÀO TÙ',                  N'go_to_jail', NULL,            NULL,       N'corner', 0,    0,   0,   0,    N'🚨', N'Áp giải thẳng tới NHÀ TÙ CÔN ĐẢO (Ô 10) và không nhận lương xuất phát.'),
(21, N'Rừng tràm Trà Sư',        N'property',   N'group5',       N'#c95746', N'bottom', 1500, 150, 300, 1125, N'🌿', N'Khu rừng ngập nước tiêu biểu vùng Tây Sông Hậu (An Giang).'),
(22, N'CƠ HỘI',                  N'chance',     NULL,            NULL,       N'bottom', 0,    0,   0,   0,    N'❓', N'Rút 1 thẻ Cơ Hội ngẫu nhiên.'),
(23, N'Chợ Bến Thành',           N'property',   N'group5',       N'#c95746', N'bottom', 1700, 170, 340, 1275, N'🏪', N'Biểu tượng giao thương sầm uất lâu đời tại trung tâm TP. Hồ Chí Minh.'),
(24, N'Địa đạo Củ Chi',          N'property',   N'group5',       N'#c95746', N'bottom', 1600, 160, 320, 1200, N'🪖', N'Hệ thống phòng thủ trong lòng đất kỳ vĩ tại TP. Hồ Chí Minh.'),
(25, N'Mũi Cà Mau',              N'special',    N'specialPurple',N'#966ec7', N'bottom', 500,  100, 1000,1000, N'💎', N'Ô Đặc Biệt Tím (500 Triệu) - Điểm cực Nam thiêng liêng của Tổ quốc.'),
(26, N'Bến Nhà Rồng',            N'property',   N'group6',       N'#e0a238', N'bottom', 1400, 140, 280, 1050, N'🚢', N'Di tích lịch sử bên sông Sài Gòn.'),
(27, N'LỄ HỘI DI SẢN',           N'festival',   NULL,            NULL,       N'bottom', 0,    0,   0,   0,    N'🎆', N'Chọn 1 địa danh của bạn để tổ chức Lễ hội Di sản (+1 hệ số thuê, tối đa ×3).'),
(28, N'Dinh Độc Lập',            N'property',   N'group6',       N'#e0a238', N'bottom', 2000, 200, 400, 1500, N'🏛️', N'Di tích quốc gia đặc biệt mang dấu ấn lịch sử hào hùng tại TP. Hồ Chí Minh.'),
(29, N'Nhà thờ Đức Bà',          N'property',   N'group6',       N'#e0a238', N'bottom', 1800, 180, 360, 1350, N'⛪', N'Công trình kiến trúc cổ kính nổi bật tại trung tâm Sài Gòn.'),
(30, N'SÂN BAY',                 N'airport',    NULL,            NULL,       N'corner', 0,    0,   0,   0,    N'✈️', N'Đặt vé máy bay để bay thẳng đến bất kỳ ô nào.'),
(31, N'Cố đô Huế',               N'property',   N'group7',       N'#6e9b62', N'right',  1600, 160, 320, 1200, N'👑', N'Quần thể di tích Cố đô Huế - Di sản Văn hóa Thế giới.'),
(32, N'KHÍ VẬN',                 N'fate',       NULL,            NULL,       N'right',  0,    0,   0,   0,    N'🔮', N'Rút 1 thẻ Khí Vận ngẫu nhiên.'),
(33, N'Chùa Thiên Mụ',           N'property',   N'group7',       N'#6e9b62', N'right',  1000, 100, 200, 750,  N'🛕', N'Ngôi chùa cổ linh thiêng bên dòng sông Hương thơ mộng.'),
(34, N'Cầu Tràng Tiền',          N'property',   N'group7',       N'#6e9b62', N'right',  1100, 110, 220, 825,  N'🌉', N'Cây cầu lịch sử bắc qua sông Hương gắn liền với xứ Huế mộng mơ.'),
(35, N'Bà Nà Hills',             N'special',    N'specialPurple',N'#966ec7', N'right',  500,  100, 1000,1000, N'💎', N'Ô Đặc Biệt Tím (500 Triệu) - Quần thể du lịch trên đỉnh Núi Chúa (Đà Nẵng).'),
(36, N'Thánh địa Mỹ Sơn',        N'property',   N'group8',       N'#4f78a8', N'right',  1300, 130, 260, 975,  N'🗿', N'Quần thể đền đài Chăm Pa cổ kính tại Quảng Nam.'),
(37, N'VẬN RỦI',                 N'misfortune', NULL,            NULL,       N'right',  0,    0,   0,   0,    N'⚡', N'Rút 1 thẻ Vận Rủi! Có thể gặp phạt tiền, sửa nhà hoặc lùi bước.'),
(38, N'Cầu Rồng Đà Nẵng',        N'property',   N'group8',       N'#4f78a8', N'right',  1700, 170, 340, 1275, N'🐉', N'Biểu tượng hiện đại phun lửa, phun nước bắc qua sông Hàn (Đà Nẵng).'),
(39, N'Tháp Chàm',               N'property',   N'group8',       N'#4f78a8', N'right',  1300, 130, 260, 975,  N'🧱', N'Kiến trúc đền tháp gạch nung tinh xảo của văn hóa Chăm Pa.');
GO
