/*
CREATE DATABASE QuanLySinhVien;
GO
*/

USE QuanLySinhVien;
GO

CREATE TABLE SinhVien (
    MSSV NVARCHAR(50) PRIMARY KEY,
    HoTen NVARCHAR(100),
    GioiTinh NVARCHAR(10),
    NgaySinh DATE, 
    Lop NVARCHAR(50)
);
GO

INSERT INTO SinhVien (MSSV, HoTen, GioiTinh, NgaySinh, Lop) VALUES ('0013168', N'Bùi Quang Huy', N'Nam', '2005-02-17', '68PM3');
INSERT INTO SinhVien (MSSV, HoTen, GioiTinh, NgaySinh, Lop) VALUES ('0056162', N'Ngô Thanh Hoa', N'Nữ', '2004-03-22', '68PM3');
INSERT INTO SinhVien (MSSV, HoTen, GioiTinh, NgaySinh, Lop) VALUES ('0099405', N'Hoàng Thái Tùng', N'Nam', '2005-04-17', '68PM4');
INSERT INTO SinhVien (MSSV, HoTen, GioiTinh, NgaySinh, Lop) VALUES ('0081084', N'Ngô Thị Linh', N'Nữ', '2004-12-31', '68PM6');
INSERT INTO SinhVien (MSSV, HoTen, GioiTinh, NgaySinh, Lop) VALUES ('0040032', N'Đỗ Mai Nga', N'Nữ', '2004-10-29', '68PM4');
INSERT INTO SinhVien (MSSV, HoTen, GioiTinh, NgaySinh, Lop) VALUES ('0066546', N'Hồ Thúy Anh', N'Nữ', '2004-03-13', '68PM5');
INSERT INTO SinhVien (MSSV, HoTen, GioiTinh, NgaySinh, Lop) VALUES ('0053997', N'Trần Hải Thắng', N'Nam', '2005-08-27', '68PM6');
INSERT INTO SinhVien (MSSV, HoTen, GioiTinh, NgaySinh, Lop) VALUES ('0040234', N'Nguyễn Thái Sơn', N'Nam', '2004-01-01', '68PM2');
INSERT INTO SinhVien (MSSV, HoTen, GioiTinh, NgaySinh, Lop) VALUES ('0075843', N'Vũ Hữu Phong', N'Nam', '2005-02-11', '68PM3');
INSERT INTO SinhVien (MSSV, HoTen, GioiTinh, NgaySinh, Lop) VALUES ('0052617', N'Võ Thúy Linh', N'Nữ', '2004-06-11', '68PM4');
INSERT INTO SinhVien (MSSV, HoTen, GioiTinh, NgaySinh, Lop) VALUES ('0015932', N'Trần Hồng Trà', N'Nữ', '2005-08-17', '68PM1');
INSERT INTO SinhVien (MSSV, HoTen, GioiTinh, NgaySinh, Lop) VALUES ('0044928', N'Trần Ngọc Hà', N'Nữ', '2004-03-05', '68PM4');
INSERT INTO SinhVien (MSSV, HoTen, GioiTinh, NgaySinh, Lop) VALUES ('0073899', N'Ngô Quang Anh', N'Nam', '2005-06-08', '68PM6');
INSERT INTO SinhVien (MSSV, HoTen, GioiTinh, NgaySinh, Lop) VALUES ('0036324', N'Hồ Minh Tùng', N'Nam', '2004-11-29', '68PM4');
INSERT INTO SinhVien (MSSV, HoTen, GioiTinh, NgaySinh, Lop) VALUES ('0083866', N'Bùi Minh Lâm', N'Nam', '2005-09-03', '68PM3');
INSERT INTO SinhVien (MSSV, HoTen, GioiTinh, NgaySinh, Lop) VALUES ('0073187', N'Ngô Văn Tùng', N'Nam', '2005-12-11', '68PM4');
INSERT INTO SinhVien (MSSV, HoTen, GioiTinh, NgaySinh, Lop) VALUES ('0072313', N'Ngô Đức Hải', N'Nam', '2004-10-07', '68PM5');
INSERT INTO SinhVien (MSSV, HoTen, GioiTinh, NgaySinh, Lop) VALUES ('0074048', N'Bùi Hữu Thắng', N'Nam', '2005-08-28', '68PM3');
INSERT INTO SinhVien (MSSV, HoTen, GioiTinh, NgaySinh, Lop) VALUES ('0093540', N'Hoàng Đình Tùng', N'Nam', '2005-03-06', '68PM3');
INSERT INTO SinhVien (MSSV, HoTen, GioiTinh, NgaySinh, Lop) VALUES ('0038849', N'Đỗ Thúy Anh', N'Nữ', '2005-06-22', '68PM2');