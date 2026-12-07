# School Escape

Bài test kỹ thuật Unity về điều khiển nhân vật góc nhìn thứ ba, tương tác và vượt chướng ngại vật. Char9 xuất phát ở tủ đồ phòng 1, mở cửa thông gió, triển khai các bậc ở phòng 2 và đến cuối ống thông gió để hoàn thành màn.

## Chạy thử

**Bản Windows.** Nếu nhận kèm gói build, giải nén toàn bộ gói rồi mở `School Escape.exe`.

**Trong Unity Editor.** Cần **Unity 2022.3.62f2** và **Git LFS**. Chạy các lệnh sau, sau đó thêm thư mục `unity-test` vào Unity Hub, mở [`SchoolEscape.unity`](Assets/Scenes/SchoolEscape.unity) và bấm **Play**.

```powershell
git lfs install
git clone https://github.com/Qcwerty123/unity-test.git
cd unity-test
git lfs pull
```

## Điều khiển

| Thao tác | Phím hoặc chuột |
| --- | --- |
| Di chuyển | **WASD** |
| Nhảy | **Space** |
| Xoay camera | **Giữ chuột trái** và kéo |
| Mở cửa hoặc kích hoạt nút | Đến gần và click chuột trái vào biểu tượng tương tác |
| Chơi lại | Click **Reset** |

## Phần triển khai

- **Màn chơi.** Hai phòng được ghép từ `MapSchool/1.fbx` và `MapSchool/2.fbx`. Cửa thông gió mở qua tương tác. Nút ở phòng 2 triển khai ba bậc để Char9 vượt qua phòng.
- **Nhân vật và camera.** `CharacterController` xử lý di chuyển và nhảy có coyote time. Animator điều khiển Idle, Run, Jump, Interact và Death. Camera góc nhìn thứ ba theo Char9 và thu khoảng cách khi gặp vật cản.
- **Tương tác.** Biểu tượng xuất hiện khi Char9 đứng đủ gần mục tiêu và đường tương tác thông thoáng. Nút phòng 2 có dấu nhận biết màu hổ phách.
- **Kết thúc lượt chơi.** Chạm bẫy hoặc rơi xuống vực sẽ khóa điều khiển. Animation Death phát khi Char9 chạm bề mặt. Đến cuối ống thông gió sẽ hiển thị kết quả hoàn thành. **Reset** tải lại scene và khôi phục trạng thái ban đầu.

## Build Windows

Trong **File → Build Settings**, kiểm tra **SchoolEscape** đã bật trong **Scenes In Build**. Chọn **Windows 64-bit**, bỏ chọn **Development Build** và bấm **Build**. Khi gửi bản build, nén toàn bộ thư mục đầu ra.
