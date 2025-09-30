USE BookStore;

-- Thêm dữ liệu vào Category (Thể loại)
INSERT INTO dbo.Category (CategoryID, Name, Description) VALUES
(3, N'Tiểu Thuyết', N'Sách tiểu thuyết hấp dẫn'),
(4, N'Khoa Học', N'Sách khoa học và công nghệ'),
(5, N'Lịch Sử', N'Sách về lịch sử Việt Nam và thế giới'),
(6, N'Văn Học Việt Nam', N'Tác phẩm văn học kinh điển Việt Nam'),
(7, N'Trẻ Em', N'Sách thiếu nhi giáo dục');

-- Thêm dữ liệu vào Supplier (Nhà cung cấp)
INSERT INTO dbo.Supplier (SupplierId, Name) VALUES
(3, N'Nhà Xuất Bản Kim Đồng'),
(4, N'Nhà Xuất Bản Giáo Dục'),
(5, N'Nhà Xuất Bản Thế Giới'),
(6, N'Nhà Xuất Bản Tổng Hợp TP.HCM'),
(7, N'Nhà Xuất Bản Trẻ');

-- Thêm dữ liệu vào BookData (Sách)
INSERT INTO dbo.BookData (ISBN, CategoryID, Title, Author, Price, SupplierID, Year, Edition, Publisher, InStock) VALUES
('1234567891', 1, N'Đồi Gió Hú', N'Emily Brontë', 45.00, 3, N'2020', N'01', N'Nhà Xuất Bản Thế Giới', 150),
('0987654311', 2, N'Vật Lý Cơ Bản', N'Nguyễn Văn A', 60.50, 2, N'2021', N'02', N'Nhà Xuất Bản Giáo Dục', 80),
('1111111111', 3, N'Lịch Sử Việt Nam', N'Trần Quang', 35.00, 4, N'2019', N'01', N'Nhà Xuất Bản Tổng Hợp TP.HCM', 200),
('2222222222', 4, N'Truyện Kiều', N'Nguyễn Du', 25.00, 1, N'2022', N'03', N'Nhà Xuất Bản Kim Đồng', 120),
('3333333333', 5, N'Chuyện Con Mèo Dạy Hải Âu Bay', N'Luis Sepúlveda', 30.00, 5, N'2020', N'01', N'Nhà Xuất Bản Trẻ', 90),
('4444444444', 1, N'Harry Potter và Hòn Đá Phù Thủy', N'J.K. Rowling', 55.00, 3, N'2021', N'02', N'Nhà Xuất Bản Thế Giới', 180),
('5555555555', 2, N'Hóa Học Ứng Dụng', N'Lê Thị B', 70.00, 2, N'2022', N'01', N'Nhà Xuất Bản Giáo Dục', 60),
('6666666666', 3, N'Lịch Sử Thế Giới', N'Phan Văn C', 40.00, 4, N'2020', N'01', N'Nhà Xuất Bản Tổng Hợp TP.HCM', 150);

-- Thêm dữ liệu vào UserData (Người dùng)
INSERT INTO dbo.UserData (UserID, UserName, Password, Type, Manager, FullName) VALUES
(3, N'admin1', N'matkhau123', N'AD', 1, N'Nguyễn Văn Admin'),
(4, N'user1', N'123456', N'US', 0, N'Trần Thị Hồng'),
(5, N'user2', N'pass789', N'US', 0, N'Lê Văn Nam'),
(6, N'user3', N'abc123', N'US', 0, N'Phạm Thị Lan'),
(7, N'manager2', N'admin456', N'AD', 1, N'Hoàng Văn Quyền');

-- Thêm dữ liệu vào Orders (Đơn hàng)
INSERT INTO dbo.Orders (OrderID, UserID, OrderDate, Status, DiscountPercent) VALUES
(1, 2, '2025-09-01 10:00:00', 'P', 10),
(2, 3, '2025-09-15 14:30:00', 'C', 5),
(3, 4, '2025-09-20 09:15:00', 'P', 0);

-- Thêm dữ liệu vào OrderItem (Chi tiết đơn hàng)
INSERT INTO dbo.OrderItem (OrderID, ISBN, Quantity) VALUES
(1, '1234567890', 2),
(1, '0987654321', 1),
(2, '1111111111', 3),
(3, '2222222222', 1);

-- Thêm dữ liệu vào DiscountData (Mã giảm giá)
INSERT INTO dbo.DiscountData (Ccode, Discount, DiscountDesc) VALUES
('DISC10', 10.00, N'Giảm 10% cho đơn hàng trên 100k'),
('DISC20', 20.00, N'Giảm 20% cho thành viên VIP'),
('DISC5', 5.00, N'Giảm 5% cho đơn hàng đầu tiên');

-- Thêm dữ liệu vào ShoppingCart (Giỏ hàng)
INSERT INTO dbo.ShoppingCart (UserID, ISBN, Quantity, DateAdded) VALUES
(2, '1234567890', 1, '2025-09-30 11:00:00'),
(3, '3333333333', 2, '2025-09-30 11:10:00'),
(4, '4444444444', 1, '2025-09-30 11:20:00');

-- Thêm dữ liệu vào Wishlist (Danh sách yêu thích)
INSERT INTO dbo.Wishlist (UserId, Isbn) VALUES
(2, '5555555555'),
(3, '6666666666'),
(4, '1234567890');

-- Thêm dữ liệu vào Review (Đánh giá)
INSERT INTO dbo.Review (ISBN, UserID, Content) VALUES
('1234567890', 2, N'Sách rất hay, nội dung hấp dẫn!'),
('0987654321', 3, N'Tốt cho người mới học vật lý.'),
('1111111111', 4, N'Lịch sử được trình bày chi tiết.');