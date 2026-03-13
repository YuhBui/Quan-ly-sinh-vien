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
    NgaySinh NVARCHAR(20), 
    Lop NVARCHAR(50)
);
GO

INSERT INTO SinhVien (MSSV, HoTen, GioiTinh, NgaySinh, Lop) VALUES ('0013168', N'Bùi Quang Huy', N'Nam', '17/02/2005', '68PM3');
INSERT INTO SinhVien (MSSV, HoTen, GioiTinh, NgaySinh, Lop) VALUES ('0056162', N'Ngô Thanh Hoa', N'Nữ', '22/03/2004', '68PM3');
INSERT INTO SinhVien (MSSV, HoTen, GioiTinh, NgaySinh, Lop) VALUES ('0099405', N'Hoàng Thái Tùng', N'Nam', '17/04/2005', '68PM4');
INSERT INTO SinhVien (MSSV, HoTen, GioiTinh, NgaySinh, Lop) VALUES ('0081084', N'Ngô Thị Linh', N'Nữ', '31/12/2004', '68PM6');
INSERT INTO SinhVien (MSSV, HoTen, GioiTinh, NgaySinh, Lop) VALUES ('0040032', N'Đỗ Mai Nga', N'Nữ', '29/10/2004', '68PM4');
INSERT INTO SinhVien (MSSV, HoTen, GioiTinh, NgaySinh, Lop) VALUES ('0066546', N'Hồ Thúy Anh', N'Nữ', '13/03/2004', '68PM5');
INSERT INTO SinhVien (MSSV, HoTen, GioiTinh, NgaySinh, Lop) VALUES ('0053997', N'Trần Hải Thắng', N'Nam', '27/08/2005', '68PM6');
INSERT INTO SinhVien (MSSV, HoTen, GioiTinh, NgaySinh, Lop) VALUES ('0040234', N'Nguyễn Thái Sơn', N'Nam', '01/01/2004', '68PM2');
INSERT INTO SinhVien (MSSV, HoTen, GioiTinh, NgaySinh, Lop) VALUES ('0075843', N'Vũ Hữu Phong', N'Nam', '11/02/2005', '68PM3');
INSERT INTO SinhVien (MSSV, HoTen, GioiTinh, NgaySinh, Lop) VALUES ('0052617', N'Võ Thúy Linh', N'Nữ', '11/06/2004', '68PM4');
INSERT INTO SinhVien (MSSV, HoTen, GioiTinh, NgaySinh, Lop) VALUES ('0015932', N'Trần Hồng Trà', N'Nữ', '17/08/2005', '68PM1');
INSERT INTO SinhVien (MSSV, HoTen, GioiTinh, NgaySinh, Lop) VALUES ('0044928', N'Trần Ngọc Hà', N'Nữ', '05/03/2004', '68PM4');
INSERT INTO SinhVien (MSSV, HoTen, GioiTinh, NgaySinh, Lop) VALUES ('0073899', N'Ngô Quang Anh', N'Nam', '08/06/2005', '68PM6');
INSERT INTO SinhVien (MSSV, HoTen, GioiTinh, NgaySinh, Lop) VALUES ('0036324', N'Hồ Minh Tùng', N'Nam', '29/11/2004', '68PM4');
INSERT INTO SinhVien (MSSV, HoTen, GioiTinh, NgaySinh, Lop) VALUES ('0083866', N'Bùi Minh Lâm', N'Nam', '03/09/2005', '68PM3');
INSERT INTO SinhVien (MSSV, HoTen, GioiTinh, NgaySinh, Lop) VALUES ('0073187', N'Ngô Văn Tùng', N'Nam', '11/12/2005', '68PM4');
INSERT INTO SinhVien (MSSV, HoTen, GioiTinh, NgaySinh, Lop) VALUES ('0072313', N'Ngô Đức Hải', N'Nam', '07/10/2004', '68PM5');
INSERT INTO SinhVien (MSSV, HoTen, GioiTinh, NgaySinh, Lop) VALUES ('0074048', N'Bùi Hữu Thắng', N'Nam', '28/08/2005', '68PM3');
INSERT INTO SinhVien (MSSV, HoTen, GioiTinh, NgaySinh, Lop) VALUES ('0093540', N'Hoàng Đình Tùng', N'Nam', '06/03/2005', '68PM3');
INSERT INTO SinhVien (MSSV, HoTen, GioiTinh, NgaySinh, Lop) VALUES ('0038849', N'Đỗ Thúy Anh', N'Nữ', '22/06/2005', '68PM2');