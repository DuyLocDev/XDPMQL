-- 02_SampleData 
-- Du lieu mau cho database QL_NhapKhoVPP.
-- Chay SAU KHI da chay CreateTables.sql va StoreProcedure.sql, tren database TRONG (chay 1 lan).
--
-- Luu y: StoreProcedure.sql chi co usp_PhieuNhap_Them va usp_ChiTietPhieuNhap_Them
-- cho phan phieu nhap, KHONG co thu tuc gui duyet / xac nhan / tu choi / huy.
-- Vi vay cac buoc chuyen trang thai duoc thuc hien bang UPDATE, mo phong dung nghiep vu:
--   * Xac nhan: TrangThai = 'Da xac nhan', ghi nguoi + ngay xac nhan, CONG ton kho theo SoLuongThucNhap.
--   * Tu choi : TrangThai = 'Tu choi', ghi nguoi + ngay xu ly + ly do (bat buoc theo CHECK).
--   * Cac phieu Nhap / Cho duyet / Da huy khong anh huong ton kho.
-- Mat khau mau cua moi tai khoan: 123456

USE [QL_NhapKhoVPP];
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

BEGIN TRY
    BEGIN TRANSACTION;

    ------------------------------------------------------------
    -- 1. TAI KHOAN (1 Quan tri vien, 1 Quan ly kho, 2 Nhan vien kho)
    ------------------------------------------------------------
    DECLARE @Hash CHAR(64) = CONVERT(CHAR(64), HASHBYTES('SHA2_256', '123456'), 2);

    INSERT INTO dbo.NguoiDung (MaNguoiDung, TenDangNhap, MatKhauBam, HoTen, VaiTro, TrangThai) VALUES
    ('ND01', 'admin',  @Hash, N'Trương Duy Lộc',   'QuanTriVien', 1),
    ('ND02', 'qlkho',  @Hash, N'Trần Đức Long',  'QuanLyKho',   1),
    ('ND03', 'nvkho1', @Hash, N'Lê Quang Minh',   'NhanVienKho', 1),
    ('ND04', 'nvkho2', @Hash, N'Nguyễn Nhật Nam', 'NhanVienKho', 1);

    ------------------------------------------------------------
    -- 2. 5 NHOM HANG
    ------------------------------------------------------------
    EXEC dbo.usp_DanhMuc_Them 'DM01', N'Giấy in và photocopy', N'Giấy A4, A3 các thương hiệu và định lượng';
    EXEC dbo.usp_DanhMuc_Them 'DM02', N'Bút các loại',         N'Bút bi, bút dạ quang, bút xóa, bút chì';
    EXEC dbo.usp_DanhMuc_Them 'DM03', N'Bìa và file hồ sơ',    N'Bìa còng, bìa lá, file kẹp hồ sơ';
    EXEC dbo.usp_DanhMuc_Them 'DM04', N'Dụng cụ văn phòng',    N'Dập ghim, đạn ghim, bấm lỗ, kéo, hồ dán';
    EXEC dbo.usp_DanhMuc_Them 'DM05', N'Thiết bị văn phòng',   N'Máy in, máy tính văn phòng và phụ kiện';

    ------------------------------------------------------------
    -- 3. 5 NHA CUNG CAP (moi NCC chi ban hang dung thuong hieu / nganh hang cua minh)
    ------------------------------------------------------------
    EXEC dbo.usp_NhaCungCap_Them 'NCC01', N'Công ty CP Tập đoàn Thiên Long - CN Hà Nội',
         N'58 Nguyễn Chí Thanh, Q. Đống Đa, Hà Nội', '02438345621', 'kd.hanoi@thienlong.vn', N'Nguyễn Văn An';
    EXEC dbo.usp_NhaCungCap_Them 'NCC02', N'Công ty TNHH Phân phối Giấy Bắc Việt',
         N'125 Nguyễn Văn Cừ, Q. Long Biên, Hà Nội', '02438741298', 'sales@giaybacviet.vn', N'Trần Thị Bình';
    EXEC dbo.usp_NhaCungCap_Them 'NCC03', N'Công ty CP Văn phòng phẩm Hồng Hà',
         N'120 Phố Vọng, Q. Hai Bà Trưng, Hà Nội', '02438692215', 'hotro@hongha.vn', N'Lê Minh Cường';
    EXEC dbo.usp_NhaCungCap_Them 'NCC04', N'Nhà phân phối VPP Deli Miền Bắc',
         N'36 Phạm Hùng, Q. Nam Từ Liêm, Hà Nội', '0983217654', 'deli.north@vpp.vn', N'Phạm Thu Dung';
    EXEC dbo.usp_NhaCungCap_Them 'NCC05', N'Công ty TNHH Thiết bị số Ánh Dương',
         N'210 Trần Duy Hưng, Q. Cầu Giấy, Hà Nội', '02437848136', 'info@anhduong.vn', N'Hoàng Quốc Đạt';

    ------------------------------------------------------------
    -- 4. 16 SAN PHAM (ton dau ky la so luong truoc cac phieu nhap ben duoi)
    ------------------------------------------------------------
    EXEC dbo.usp_SanPham_Them 'SP01', N'Giấy Double A A4 70 gsm',        'DM01', N'Ram',   25;
    EXEC dbo.usp_SanPham_Them 'SP02', N'Giấy IK Plus A4 80 gsm',         'DM01', N'Ram',   18;
    EXEC dbo.usp_SanPham_Them 'SP03', N'Giấy Supreme A4 70 gsm',         'DM01', N'Ram',   30;
    EXEC dbo.usp_SanPham_Them 'SP04', N'Giấy A3 Bãi Bằng 70 gsm',        'DM01', N'Ram',   10;
    EXEC dbo.usp_SanPham_Them 'SP05', N'Bút bi Thiên Long TL-08',        'DM02', N'Chiếc', 120;
    EXEC dbo.usp_SanPham_Them 'SP06', N'Bút dạ quang Thiên Long HL-03',  'DM02', N'Chiếc', 45;
    EXEC dbo.usp_SanPham_Them 'SP07', N'Bút xóa Thiên Long CP-02',       'DM02', N'Chiếc', 35;
    EXEC dbo.usp_SanPham_Them 'SP08', N'Bút chì gỗ HB Hồng Hà',          'DM02', N'Chiếc', 80;
    EXEC dbo.usp_SanPham_Them 'SP09', N'Bìa còng Hồng Hà 2 lỗ',          'DM03', N'Cái',   20;
    EXEC dbo.usp_SanPham_Them 'SP10', N'Bìa lá Thiên Long A4',           'DM03', N'Cái',   150;
    EXEC dbo.usp_SanPham_Them 'SP11', N'File bìa còng 2 lỗ Deli',        'DM03', N'Cái',   22;
    EXEC dbo.usp_SanPham_Them 'SP12', N'Dập ghim số 10 Deli',            'DM04', N'Cái',   30;
    EXEC dbo.usp_SanPham_Them 'SP13', N'Đạn ghim số 10 Thiên Long',      'DM04', N'Hộp',   90;
    EXEC dbo.usp_SanPham_Them 'SP14', N'Đục lỗ 2 lỗ Deli',               'DM04', N'Cái',   12;
    EXEC dbo.usp_SanPham_Them 'SP15', N'Máy in Brother HL-L2321D',       'DM05', N'Chiếc', 4;
    EXEC dbo.usp_SanPham_Them 'SP16', N'Máy tính bỏ túi Casio FX-580VN', 'DM05', N'Chiếc', 6;

    -- SP16 ngung kinh doanh
    UPDATE dbo.SanPham SET TrangThai = 0 WHERE MaSanPham = 'SP16';

    ------------------------------------------------------------
    -- 5. 12 PHIEU NHAP (10, 11, 12/2026), du 5 trang thai
    --    8 Da xac nhan | 1 Cho duyet | 1 Tu choi | 1 Nhap | 1 Da huy
    ------------------------------------------------------------
    DECLARE @PN INT;

    -- [1] Da xac nhan - 05/10/2026 (SP01 chung tu 50, thuc nhap 48)
    EXEC dbo.usp_PhieuNhap_Them '2026-10-05', 'NCC02', N'HD-1001', 'ND03', N'Nhập giấy tháng 10', @PN OUTPUT;
    EXEC dbo.usp_ChiTietPhieuNhap_Them @PN, 'SP01', 50, 48, 72000;
    EXEC dbo.usp_ChiTietPhieuNhap_Them @PN, 'SP02', 30, 30, 76000;
    UPDATE dbo.PhieuNhap SET TrangThai = N'Đã xác nhận', NguoiXacNhan = 'ND02', NgayXacNhan = '2026-10-05T16:10:00' WHERE MaPhieuNhap = @PN;
    UPDATE sp SET SoLuongTon = sp.SoLuongTon + ct.SoLuongThucNhap
    FROM dbo.SanPham sp JOIN dbo.ChiTietPhieuNhap ct ON ct.MaSanPham = sp.MaSanPham WHERE ct.MaPhieuNhap = @PN;

    -- [2] Da xac nhan - 19/10/2026 (SP10 chung tu 100, thuc nhap 95)
    EXEC dbo.usp_PhieuNhap_Them '2026-10-19', 'NCC01', N'HD-1002', 'ND04', N'Nhập bút và bìa Thiên Long', @PN OUTPUT;
    EXEC dbo.usp_ChiTietPhieuNhap_Them @PN, 'SP05', 200, 200, 3200;
    EXEC dbo.usp_ChiTietPhieuNhap_Them @PN, 'SP10', 100, 95, 2000;
    UPDATE dbo.PhieuNhap SET TrangThai = N'Đã xác nhận', NguoiXacNhan = 'ND02', NgayXacNhan = '2026-10-20T08:45:00' WHERE MaPhieuNhap = @PN;
    UPDATE sp SET SoLuongTon = sp.SoLuongTon + ct.SoLuongThucNhap
    FROM dbo.SanPham sp JOIN dbo.ChiTietPhieuNhap ct ON ct.MaSanPham = sp.MaSanPham WHERE ct.MaPhieuNhap = @PN;

    -- [3] Da xac nhan - 04/11/2026 (SP12 chung tu 25, thuc nhap 24)
    EXEC dbo.usp_PhieuNhap_Them '2026-11-04', 'NCC04', N'HD-1101', 'ND03', N'Nhập bìa và dụng cụ Deli', @PN OUTPUT;
    EXEC dbo.usp_ChiTietPhieuNhap_Them @PN, 'SP11', 40, 40, 32000;
    EXEC dbo.usp_ChiTietPhieuNhap_Them @PN, 'SP12', 25, 24, 28000;
    UPDATE dbo.PhieuNhap SET TrangThai = N'Đã xác nhận', NguoiXacNhan = 'ND02', NgayXacNhan = '2026-11-04T15:30:00' WHERE MaPhieuNhap = @PN;
    UPDATE sp SET SoLuongTon = sp.SoLuongTon + ct.SoLuongThucNhap
    FROM dbo.SanPham sp JOIN dbo.ChiTietPhieuNhap ct ON ct.MaSanPham = sp.MaSanPham WHERE ct.MaPhieuNhap = @PN;

    -- [4] Da xac nhan - 16/11/2026 (Hong Ha: but chi + bia cong)
    EXEC dbo.usp_PhieuNhap_Them '2026-11-16', 'NCC03', N'HD-1102', 'ND04', N'Nhập hàng Hồng Hà', @PN OUTPUT;
    EXEC dbo.usp_ChiTietPhieuNhap_Them @PN, 'SP08', 150, 150, 3000;
    EXEC dbo.usp_ChiTietPhieuNhap_Them @PN, 'SP09', 30, 30, 33000;
    UPDATE dbo.PhieuNhap SET TrangThai = N'Đã xác nhận', NguoiXacNhan = 'ND02', NgayXacNhan = '2026-11-16T10:20:00' WHERE MaPhieuNhap = @PN;
    UPDATE sp SET SoLuongTon = sp.SoLuongTon + ct.SoLuongThucNhap
    FROM dbo.SanPham sp JOIN dbo.ChiTietPhieuNhap ct ON ct.MaSanPham = sp.MaSanPham WHERE ct.MaPhieuNhap = @PN;

    -- [5] Da xac nhan - 26/11/2026 (may in)
    EXEC dbo.usp_PhieuNhap_Them '2026-11-26', 'NCC05', N'HD-1103', 'ND03', N'Nhập máy in văn phòng', @PN OUTPUT;
    EXEC dbo.usp_ChiTietPhieuNhap_Them @PN, 'SP15', 5, 5, 3300000;
    UPDATE dbo.PhieuNhap SET TrangThai = N'Đã xác nhận', NguoiXacNhan = 'ND02', NgayXacNhan = '2026-11-27T09:00:00' WHERE MaPhieuNhap = @PN;
    UPDATE sp SET SoLuongTon = sp.SoLuongTon + ct.SoLuongThucNhap
    FROM dbo.SanPham sp JOIN dbo.ChiTietPhieuNhap ct ON ct.MaSanPham = sp.MaSanPham WHERE ct.MaPhieuNhap = @PN;

    -- [6] Da xac nhan - 02/12/2026 (SP03 chung tu 40, thuc nhap 38)
    EXEC dbo.usp_PhieuNhap_Them '2026-12-02', 'NCC02', N'HD-1201', 'ND03', N'Nhập giấy đầu tháng 12', @PN OUTPUT;
    EXEC dbo.usp_ChiTietPhieuNhap_Them @PN, 'SP01', 60, 60, 73000;
    EXEC dbo.usp_ChiTietPhieuNhap_Them @PN, 'SP03', 40, 38, 65000;
    EXEC dbo.usp_ChiTietPhieuNhap_Them @PN, 'SP04', 20, 20, 140000;
    UPDATE dbo.PhieuNhap SET TrangThai = N'Đã xác nhận', NguoiXacNhan = 'ND02', NgayXacNhan = '2026-12-02T14:15:00' WHERE MaPhieuNhap = @PN;
    UPDATE sp SET SoLuongTon = sp.SoLuongTon + ct.SoLuongThucNhap
    FROM dbo.SanPham sp JOIN dbo.ChiTietPhieuNhap ct ON ct.MaSanPham = sp.MaSanPham WHERE ct.MaPhieuNhap = @PN;

    -- [7] Da xac nhan - 07/12/2026
    EXEC dbo.usp_PhieuNhap_Them '2026-12-07', 'NCC01', N'HD-1202', 'ND04', N'Nhập bút và đạn ghim', @PN OUTPUT;
    EXEC dbo.usp_ChiTietPhieuNhap_Them @PN, 'SP05', 300, 300, 3100;
    EXEC dbo.usp_ChiTietPhieuNhap_Them @PN, 'SP13', 100, 100, 6000;
    UPDATE dbo.PhieuNhap SET TrangThai = N'Đã xác nhận', NguoiXacNhan = 'ND02', NgayXacNhan = '2026-12-07T11:05:00' WHERE MaPhieuNhap = @PN;
    UPDATE sp SET SoLuongTon = sp.SoLuongTon + ct.SoLuongThucNhap
    FROM dbo.SanPham sp JOIN dbo.ChiTietPhieuNhap ct ON ct.MaSanPham = sp.MaSanPham WHERE ct.MaPhieuNhap = @PN;

    -- [8] Da xac nhan - 10/12/2026 (SP11 chung tu 30, thuc nhap 28)
    EXEC dbo.usp_PhieuNhap_Them '2026-12-10', 'NCC04', N'HD-1203', 'ND03', N'Nhập file bìa và đục lỗ', @PN OUTPUT;
    EXEC dbo.usp_ChiTietPhieuNhap_Them @PN, 'SP11', 30, 28, 32000;
    EXEC dbo.usp_ChiTietPhieuNhap_Them @PN, 'SP14', 15, 15, 45000;
    UPDATE dbo.PhieuNhap SET TrangThai = N'Đã xác nhận', NguoiXacNhan = 'ND02', NgayXacNhan = '2026-12-10T16:40:00' WHERE MaPhieuNhap = @PN;
    UPDATE sp SET SoLuongTon = sp.SoLuongTon + ct.SoLuongThucNhap
    FROM dbo.SanPham sp JOIN dbo.ChiTietPhieuNhap ct ON ct.MaSanPham = sp.MaSanPham WHERE ct.MaPhieuNhap = @PN;

    -- [9] Cho duyet - 11/12/2026
    EXEC dbo.usp_PhieuNhap_Them '2026-12-11', 'NCC02', N'HD-1204', 'ND03', N'Phiếu chờ quản lý duyệt', @PN OUTPUT;
    EXEC dbo.usp_ChiTietPhieuNhap_Them @PN, 'SP02', 40, 40, 76000;
    UPDATE dbo.PhieuNhap SET TrangThai = N'Chờ duyệt' WHERE MaPhieuNhap = @PN;

    -- [10] Tu choi - 09/12/2026 (SP08 chung tu 200, thuc nhap 180)
    EXEC dbo.usp_PhieuNhap_Them '2026-12-09', 'NCC03', N'HD-1205', 'ND04', N'Phiếu bị từ chối do sai lệch số lượng', @PN OUTPUT;
    EXEC dbo.usp_ChiTietPhieuNhap_Them @PN, 'SP08', 200, 180, 3000;
    UPDATE dbo.PhieuNhap
    SET TrangThai = N'Từ chối', NguoiXacNhan = 'ND02', NgayXacNhan = '2026-12-09T15:25:00',
        LyDoTuChoi = N'Số lượng thực nhập không khớp chứng từ (thiếu 20 chiếc), vui lòng kiểm tra lại với nhà cung cấp.'
    WHERE MaPhieuNhap = @PN;

    -- [11] Nhap - 15/12/2026
    EXEC dbo.usp_PhieuNhap_Them '2026-12-15', 'NCC01', N'HD-1206', 'ND03', N'Phiếu lưu nháp', @PN OUTPUT;
    EXEC dbo.usp_ChiTietPhieuNhap_Them @PN, 'SP07', 25, 25, 9500;

    -- [12] Da huy - 20/11/2026
    EXEC dbo.usp_PhieuNhap_Them '2026-11-20', 'NCC04', N'HD-1104', 'ND04', N'Phiếu lập nhầm và đã hủy', @PN OUTPUT;
    EXEC dbo.usp_ChiTietPhieuNhap_Them @PN, 'SP12', 20, 20, 28000;
    UPDATE dbo.PhieuNhap SET TrangThai = N'Đã hủy' WHERE MaPhieuNhap = @PN;

    COMMIT TRANSACTION;
    PRINT N'Đã thêm dữ liệu mẫu cho QL_NhapKhoVPP thành công.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO

------------------------------------------------------------
-- 6. KIEM TRA SAU KHI THEM
------------------------------------------------------------
SELECT TrangThai, COUNT(*) AS SoPhieu FROM dbo.PhieuNhap GROUP BY TrangThai;

SELECT p.MaPhieuNhap, p.NgayNhap, p.MaNCC, p.TrangThai,
       SUM(c.SoLuongThucNhap * c.DonGia) AS TongGiaTri
FROM dbo.PhieuNhap p
JOIN dbo.ChiTietPhieuNhap c ON c.MaPhieuNhap = p.MaPhieuNhap
GROUP BY p.MaPhieuNhap, p.NgayNhap, p.MaNCC, p.TrangThai
ORDER BY p.MaPhieuNhap;

SELECT MaSanPham, TenSanPham, DonViTinh, SoLuongTon, TrangThai FROM dbo.SanPham ORDER BY MaSanPham;
GO
