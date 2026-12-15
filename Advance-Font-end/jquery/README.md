# Bài 2 - jQuery

## Yêu cầu
- In ra bài nộp thứ 5 trên LMS.
- Hiển thị các chủ đề, tình trạng có bài tập hay không và deadline của từng bài tập.

## Cách thực hiện
1. Đăng nhập LMS UEH và mở trang môn học.
2. Nhấn F12, chọn Console.
3. Sao chép toàn bộ nội dung file `script.js`, dán vào Console và nhấn Enter.
4. Xem kết quả và chụp ảnh màn hình để minh chứng.

## Giải thích
- `.eq(4)`: chọn bài tập thứ 5.
- `.each()`: duyệt các chủ đề và bài tập.
- `.find()`: tìm tên chủ đề, tên bài tập và deadline.
- `.length`: kiểm tra chủ đề có bài tập hay không.
- `[data-region="activity-dates"] div:contains("Due:")`: lấy hạn nộp.


