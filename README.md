# Number Match (Car Match Mechanics)

Bản dựng lại cơ chế cốt lõi của game **Car Match** bằng **Unity 6 (`6000.3.30f1`)**, sử dụng khối số (`1`, `2`, `3`) kết hợp mũi tên chỉ hướng di chuyển thay cho hình xe.

- **Bản chơi trực tiếp (WebGL - itch.io):** https://vuthelong123.itch.io/number-match
- **Công cụ:** Unity 6 (2D Legacy Physics, uGUI + TextMeshPro, New Input System), WebGL.

---

## 1. Bạn chọn game nào, và vì sao?

Mình chọn dựng lại cơ chế của **Car Match** (đổi skin từ xe sang khối số `1`, `2`, `3` + mũi tên hướng).

**Lý do chọn:**
- Luật chơi rõ ràng, chặt chẽ nhờ kết hợp 2 cơ chế: **mở đường thoát kẹt theo hướng mũi tên (Unblock)** và **khay chờ ghép 3 (Match-3)**.
- Rất phù hợp để tổ chức **data-driven** (mỗi màn là một file JSON độc lập mô tả lưới, vật cản, vị trí, số và hướng di chuyển) nên dễ thêm màn mới mà không cần sửa code.
- Không phụ thuộc đồ họa nặng, phù hợp quỹ thời gian 3 ngày để tập trung hoàn thiện đúng luật chơi, vật lý 2D, kiến trúc code sạch và bản build Web ổn định.

---

## 2. Bạn làm được gì, chưa làm được gì?

### Đã làm được
- **Core gameplay đúng luật:**
  - Click/chạm nhận diện qua `Physics2D.OverlapPoint` (`InputSystem.Pointer`), kiểm tra chặn đường theo hướng mũi tên bằng `Physics2D.BoxCastAll`.
  - Khối bị chặn sẽ lao nhẹ va vào vật cản và bật về vị trí cũ (`Rigidbody2D.MovePosition`), khối/thùng gỗ bị đụng có phản hồi rung.
  - Khối thoáng đường phóng ra khỏi bàn chơi và bay vào khay chờ, tự gom nhóm các số giống nhau; đủ **3 khối cùng số** thì biến mất và giải phóng ô.
- **Đầy đủ luồng chơi & UI:** Màn hình mở đầu (`PLAY` / `EXIT`), HUD tên màn & số khối còn lại, nút `REPLAY`, bảng **Thắng** (chỉ hiện `NEXT LEVEL` khi thắng), bảng **Thua** khi đầy khay hoặc hết nước đi (`TRY AGAIN` / `EXIT`), tự căn khung dọc `9:16` chơi được trên cả PC và điện thoại.
- **Kiến trúc & tối ưu:** Chia rõ 5 thư mục code (`Core`, `Data`, `Pooling`, `Gameplay`, `UI`), dùng **Object Pooling** (`BlockPool`, `ObstaclePool`) thay cho `Destroy()`, dùng 1 prefab `NumberBlock` + `BlockVisualCatalog` (ScriptableObject), và **5 màn dữ liệu JSON riêng** trong `Assets/Resources/Levels/` (thêm `Level_06.json` là tự nhận, không phải sửa code).

### Chưa làm được
- Chưa có âm thanh (SFX va chạm, ghép 3, thắng/thua) và nhạc nền.
- Chưa có booster hỗ trợ (*Undo*, *Shuffle*, *Hint*) và chưa lưu tiến độ màn đã vượt qua (`PlayerPrefs`) khi tải lại trình duyệt.
- Hiện mới dùng 3 loại khối số (`1`, `2`, `3`) và animation cơ bản (chưa có particle effect).

---

## 3. Màn 5 khó hơn màn 1 ở chỗ nào? Bạn tăng độ khó bằng cách nào?

| Màn | Tên màn | Lưới | Số khối | Thùng gỗ cản | Khối thoáng ban đầu | Sức chứa khay |
|---|---|---:|---:|---:|---:|---:|
| 1 | Warm Up | `3×3` | 9 (`3×1, 3×2, 3×3`) | 0 | 7 / 9 | 5 ô |
| 2 | Crossroads | `4×4` | 12 (`6×1, 3×2, 3×3`) | 0 | 8 / 12 | 5 ô |
| 3 | Fence Gate | `4×4` | 15 (`6×1, 6×2, 3×3`) | 1 | 10 / 15 | 5 ô |
| 4 | Traffic Jam | `5×5` | 18 (`6×1, 6×2, 6×3`) | 3 | 10 / 18 | 5 ô |
| 5 | Gridlock Master | `5×5` | 21 (`9×1, 6×2, 6×3`) | 4 | 8 / 21 | **4 ô** |

**Màn 5 khó hơn Màn 1 ở 4 điểm chính:**
1. **Quy mô bàn chơi & mật độ khối:** Tăng từ `3×3` (9 khối) lên `5×5` (21 khối).
2. **Độ sâu chuỗi chặn đường:** Màn 1 chỉ có 2 khối bị chặn 1–2 lớp; Màn 5 có tới **13/21 khối bị khóa phía sau** 8 khối rìa với chuỗi phụ thuộc sâu 3 lớp (tâm bàn bị chặn liên tiếp).
3. **Vật cản cố định (`obstacles`):** Màn 5 thêm **4 thùng gỗ cản** tạo bố cục 4 trụ ép hướng thoát hẹp hơn.
4. **Siết dung lượng khay (`trayCapacity` từ 5 xuống 4 ô):** Vì chỉ có 3 loại số (`1`, `2`, `3`), khay 7 ô sẽ không bao giờ thua được (tối đa 6 khối lẻ). Giữ 5 ô ở Màn 1–4 và giảm còn **4 ô** ở Màn 5 khiến người chơi chỉ được dư tối đa 1 khối lẻ khi gom bộ 3, buộc phải tính trước 2–3 nước.

---

## 4. Nếu có thêm 1 tuần, bạn làm gì trước tiên?

1. **Âm thanh & Game Feel (ưu tiên số 1):** Thêm SFX (tap, đụng bật, pop ghép 3, thắng/thua), hiệu ứng particle khi ghép 3 và làm nổi bật mũi tên của các khối đang thoáng đường để người chơi đọc bàn nhanh hơn.
2. **Mở rộng chiều sâu màn chơi & công cụ tạo màn:** Thêm các khối số `4`, `5` (chỉ cần thêm vào `BlockVisualCatalog`), mở rộng khay lên 6–7 ô cho màn nâng cao, thêm booster *Undo* / *Shuffle*, và làm công cụ **Level Validator + Solver** trong Unity Editor để kiểm tra tự động mọi màn JSON mới đều giải được.
3. **Lưu tiến độ & đánh bóng Web/Mobile:** Lưu màn đã mở khóa bằng `PlayerPrefs`, thêm màn hình chọn các màn đã qua và tối ưu dung lượng tải WebGL.

---

### Cách thêm màn thứ 6 (không cần sửa code)
Tạo file `Level_06.json` trong `Assets/Resources/Levels/` với `"levelNumber": 6` (tổng số lượng mỗi loại số chia hết cho 3, không trùng tọa độ và không chĩa thẳng vào vật cản). `LevelLoader` tự quét bằng `Resources.LoadAll<TextAsset>("Levels")` và sắp xếp theo `levelNumber`.

📄 **Nhật ký sử dụng AI:** [AI_LOG.md](./AI_LOG.md)
