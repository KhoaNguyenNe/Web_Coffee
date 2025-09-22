# Hệ thống quản lý giao hàng cho nhân viên

## Tổng quan

Hệ thống này cho phép nhân viên giao hàng quản lý các đơn hàng cần giao, nhận giao hàng và theo dõi lịch sử giao hàng.

## Chức năng chính

### 1. Danh sách đơn hàng chưa giao

- Hiển thị tất cả đơn hàng có trạng thái "Chưa giao"
- Thông tin hiển thị:
  - Mã đơn hàng
  - Tên khách hàng
  - Tổng tiền
  - Ngày đặt hàng
  - Thông tin người nhận
  - Địa chỉ giao hàng
  - Số lượng sản phẩm

### 2. Chi tiết đơn hàng

- Xem thông tin chi tiết của đơn hàng
- Thông tin khách hàng
- Thông tin giao hàng
- Danh sách sản phẩm trong đơn hàng
- Chức năng nhận giao hàng (chuyển trạng thái từ "Chưa giao" sang "Đang giao")
- Chức năng hoàn thành giao hàng (chuyển trạng thái từ "Đang giao" sang "Đã giao")

### 3. Lịch sử giao hàng

- Xem tất cả đơn hàng đã giao hoặc đang giao
- Tìm kiếm theo:
  - Tên khách hàng
  - Mã đơn hàng
- Lọc theo trạng thái:
  - Đang giao
  - Đã giao

## Cách sử dụng

### Đăng nhập

1. Đăng nhập với tài khoản có vai trò "Nhân viên giao hàng"
2. Hệ thống sẽ chuyển hướng đến trang quản lý giao hàng

### Nhận giao hàng

1. Vào trang "Đơn hàng chưa giao"
2. Xem danh sách các đơn hàng cần giao
3. Click "Xem chi tiết" để xem thông tin đầy đủ
4. Click "Nhận giao" để nhận đơn hàng (trạng thái chuyển thành "Đang giao")

### Hoàn thành giao hàng

1. Sau khi giao hàng thành công
2. Vào chi tiết đơn hàng đang giao
3. Click "Hoàn thành giao hàng" (trạng thái chuyển thành "Đã giao")

### Xem lịch sử

1. Vào trang "Lịch sử giao hàng"
2. Sử dụng chức năng tìm kiếm và lọc để tìm đơn hàng cần xem
3. Click "Xem chi tiết" để xem thông tin đầy đủ

## Cấu trúc dữ liệu

### Trạng thái đơn hàng

- **Chưa giao**: Đơn hàng mới, chưa có nhân viên nhận giao
- **Đang giao**: Đơn hàng đã được nhân viên nhận giao
- **Đã giao**: Đơn hàng đã được giao thành công

### Thông tin hiển thị

- Mã đơn hàng
- Ngày đặt hàng
- Ngày giao hàng (nếu đã giao)
- Trạng thái
- Thông tin khách hàng
- Thông tin người nhận
- Địa chỉ giao hàng
- Danh sách sản phẩm
- Tổng tiền

## Bảo mật

- Chỉ người dùng có vai trò "Nhân viên giao hàng" mới có thể truy cập
- Sử dụng authorization để kiểm soát quyền truy cập
- Tất cả các thao tác đều được ghi log

## Giao diện

- Sử dụng CSS có sẵn từ main.css
- Responsive design cho mobile và desktop
- Giao diện thân thiện, dễ sử dụng
- Sử dụng các component có sẵn như product-card, cart-item, etc.
