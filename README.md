Ở giai đoạn 2. Đồ án được tôi chỉnh sửa và bổ sung lại phần cơ sở dữ liệu cụ thể như sau:
- Thêm các bảng: Màu sắc, Biến thể sản phẩm, Dòng sản phẩm, Thương hiệu
- Bỏ bảng tồn kho. Số lượng tồn được xem xét thành thuộc tính của bảng biến thể.
- Các mối quan hệ của các bảng như sau:
+ Quan hệ Nhân Viên - Tài Khoản: Mỗi Tài Khoản thuộc về đúng 1 Nhân Viên. Một Nhân Viên có thể có hoặc không có Tài Khoản. 
+ Quan hệ Nhân Viên – Phiếu nhập: Một Phiếu Nhập: được tạo bởi đúng 1 NhânVien có thể chưa được duyệt, hoặc được duyệt bởi 1 Nhân viên khác. Một Nhân Vien: có thể tạo nhiều Phiếu Nhập, có thể duyệt nhiều Phiếu Nhập.
+ Quan hệ Phiếu Nhập – Chi Tiết Phiếu Nhập: Một Phiếu Nhập có nhiều Chi Tiết Phiếu Nhập. Mỗi Chi Tiết Phiếu Nhập thuộc về 1 Phiếu Nhập
+ Quan hệ Sản Phẩm – Biến Thể Sản Phẩm: Một Sản Phẩm có nhiều Biến thể sản phẩm. Mỗi Biến Thể Sản Phẩm thuộc về 1 Sản Phẩm.
+ Quan hệ Biến Thể Sản Phẩm – Màu Sắc: Một Màu Sắc có thể dùng cho nhiều Biến Thể Sản Phẩm. Mỗi Biến Thể Sản Phẩm có 1 Màu Sắc.
+ Quan hệ Phiếu Nhập – Nhà Cung Cấp: Một Nhà Cung Cấp có thể có nhiều Phiếu Nhập. Mỗi Phiếu Nhập nhập hàng từ 1 Nhà Cung Cấp.
+ Quan hệ Biến Thể Sản Phẩm – Lịch Sử Nhập Xuất Sản Phẩm: Một Biến Thể Sản Phẩm có nhiều bản ghi Lịch Sử Nhập Xuất Sản Phẩm. Mỗi Lịch Sử Nhập Xuất Sản Phẩm gắn với 1 Biến Thể Sản Phẩm.
+ Quan hệ Hóa Đơn – Chi Tiết Hóa Đơn – Biến Thể Sản Phẩm: Một Hoá Đơn có nhiều Chi Tiết Hoá Đơn. Mỗi Chi Tiết Hoá Đơn: thuộc về 1 Hoá Đơn bán 1 Biến Thể Sản Phẩm.
- Thêm thông tin vào class DBContext.
