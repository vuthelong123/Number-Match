# Nhật ký dùng AI

| Việc | Công cụ | AI làm gì | Bạn phải sửa gì |
|---|---|---|---|
| Chọn hướng triển khai & nền tảng build | Antigravity IDE (Gemini) | So sánh build WebGL vs APK, tư vấn khung dọc `9:16` và hosting itch.io | Tự chốt dùng Unity 6, tự chuẩn bị bộ ảnh `Block_1..3`, `Arrow 0`, `BG1` và kiểm tra yêu cầu đề |
| Dựng kiến trúc script, vật lý 2D & cơ chế Car Match | Antigravity IDE (Gemini) | Viết 20 script chia 5 thư mục (`Core`, `Data`, `Pooling`, `Gameplay`, `UI`), cấu hình `Rigidbody2D`/`BoxCollider2D` và lắp `SampleScene` | Định hướng đổi từ xe sang khối số + mũi tên, chạy Play Mode kiểm tra trực tiếp luật chặn đường và ghép 3 |
| Thiết kế dữ liệu 5 màn JSON & kiểm chứng giải được | Antigravity IDE (Gemini) | Tạo `Level_01.json`–`Level_05.json`, viết `LevelLoader` và chạy solver kiểm chứng thắng/thua | Tự đọc hiểu cấu trúc JSON để thêm màn 6; chỉnh `settings.json` của IDE tắt `formatOnSave` vì lưu `Level_05.json` bị tự động xuống dòng quá dài |
| Triển khai Object Pooling & 1 Prefab dùng chung | Antigravity IDE (Gemini) | Tạo `ComponentPool`, `BlockPool`, `ObstaclePool`, 1 prefab `NumberBlock` và `BlockVisualCatalog` | Quyết định sài  Object Pooling  tự kiểm tra trong Unity Hierarchy lúc Play để xác nhận block trả về pool thay vì `Destroy` và hiểu cách tái sử dụng 1 prefab cho cả 3 số |
| Chỉnh hiển thị khung khay, thùng gỗ & mũi tên | Antigravity IDE (Gemini) | Chuyển khung khay/bàn sang 9-slice (`Full Rect`), chỉnh màu thùng gỗ và khoảng cách mũi tên không đè lên số | Kiểm tra lại trực quan trên Game View và xác nhận Console sạch lỗi, sạch cảnh báo |
| Chỉnh lại luồng UI Menu, TopBar & màn Thua | Antigravity IDE (Gemini) | Xóa 2 nút `< >` ở TopBar, thêm `StartMenuPanel` (`PLAY`/`EXIT`) và thêm nút `EXIT` ở `LosePanel` | Phát hiện 2 nút chuyển màn ở TopBar bất hợp lý (phải thắng mới được qua màn) và phát hiện khay/khung bàn vẫn lộ ở màn Start Menu nên yêu cầu ẩn đi chỉ hiện map nền |
| Build WebGL từ Unity 6 & đăng lên itch.io | Antigravity IDE (Gemini) | Hướng dẫn `Switch Platform` sang Web, chỉnh `Gzip` + `Decompression Fallback` và cấu hình embed trên itch.io | Tự build, nén đúng chuẩn `.zip` có `index.html` ở tầng gốc, tự test nút `EXIT` và toàn bộ luồng chơi trên trình duyệt rồi bật Public |

