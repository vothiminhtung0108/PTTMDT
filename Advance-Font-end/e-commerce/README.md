# BeePhone – Bài thực hành Bootstrap

BeePhone là website mô phỏng cửa hàng điện thoại. Bài thực hành dựa trên tài liệu *Hướng dẫn làm website bằng Bootstrap* và áp dụng Bootstrap 3.3.7, jQuery cùng CSS riêng để xây dựng giao diện. Dữ liệu sản phẩm và đơn hàng là dữ liệu mẫu trong các trang HTML.

## Nội dung thực hiện

- [Trang chủ](index.html) dùng Navbar, Carousel và lưới Bootstrap để trình bày danh mục và sản phẩm nổi bật.
- [Trang chi tiết sản phẩm](product-detail.html) hiển thị giá, thông tin sản phẩm và các lựa chọn như màu sắc, dung lượng. Ảnh thu nhỏ có thể được chọn và phóng to bằng xZoom.
- [Trang trạng thái đơn hàng](order-status.html) hiển thị sản phẩm, số lượng, giá và tiến độ của đơn hàng mẫu.

## Thay đổi so với mẫu

Phần đánh giá ở trang chủ và trang chi tiết dùng [Bootstrap Star Rating](https://github.com/kartik-v/bootstrap-star-rating) để thay các thẻ `glyphicon-star` trong tài liệu. Plugin dùng giao diện `krajee-svg` và hiển thị điểm theo thang 5 sao, kể cả nửa sao. Điểm được đặt sẵn trong HTML và hiển thị ở chế độ chỉ xem.

## Cách chạy

Mở `index.html` bằng trình duyệt hoặc chạy bằng Live Server trong VS Code. Cần kết nối Internet để tải Bootstrap, jQuery và các ảnh dùng đường dẫn trực tuyến.
