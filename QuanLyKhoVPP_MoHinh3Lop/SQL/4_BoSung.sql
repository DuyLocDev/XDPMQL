-- Chay sau cung (chay lai nhieu lan duoc)
USE [QL_NhapKhoVPP]
GO
-- Sua loi: sua phieu "Tu choi" bi vi pham CK_PhieuNhap_TuChoi vi LyDoTuChoi bi xoa ma trang thai giu nguyen
ALTER PROCEDURE dbo.usp_PhieuNhap_Sua
    @MaPhieuNhap INT, @MaNguoiLap VARCHAR(20), @NgayNhap DATE, @MaNCC VARCHAR(20),
    @SoChungTu NVARCHAR(30) = NULL, @GhiChu NVARCHAR(255) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM PhieuNhap WHERE MaPhieuNhap = @MaPhieuNhap AND MaNguoiLap = @MaNguoiLap
                   AND TrangThai IN (N'Nháp', N'Từ chối'))
    BEGIN RAISERROR(N'Chỉ được sửa phiếu Nháp hoặc Từ chối do chính mình lập.', 16, 1); RETURN; END;
    IF NOT EXISTS (SELECT 1 FROM NhaCungCap WHERE MaNCC = @MaNCC AND TrangThai = 1)
    BEGIN RAISERROR(N'Nhà cung cấp không tồn tại hoặc đang ngừng giao dịch.', 16, 1); RETURN; END;

    UPDATE PhieuNhap SET NgayNhap = @NgayNhap, MaNCC = @MaNCC, SoChungTu = @SoChungTu, GhiChu = @GhiChu,
        TrangThai = N'Nháp', LyDoTuChoi = NULL, NguoiXacNhan = NULL, NgayXacNhan = NULL
    WHERE MaPhieuNhap = @MaPhieuNhap;
END
GO
-- Sua loi: thong ke theo danh muc cong ca phieu chua xac nhan / ngoai ky
ALTER PROCEDURE dbo.usp_ThongKe_TheoDanhMuc @TuNgay DATE, @DenNgay DATE
AS
BEGIN
    SET NOCOUNT ON;
    SELECT dm.MaDanhMuc, dm.TenDanhMuc,
        ISNULL(SUM(x.SoLuongThucNhap), 0) AS TongSoLuongNhap,
        ISNULL(SUM(CAST(x.SoLuongThucNhap AS BIGINT) * CAST(x.DonGia AS BIGINT)), 0) AS TongGiaTriNhap
    FROM DanhMuc dm
    LEFT JOIN (SELECT sp.MaDanhMuc, ct.SoLuongThucNhap, ct.DonGia
               FROM ChiTietPhieuNhap ct
               JOIN PhieuNhap pn ON pn.MaPhieuNhap = ct.MaPhieuNhap
               JOIN SanPham sp ON sp.MaSanPham = ct.MaSanPham
               WHERE pn.TrangThai = N'Đã xác nhận' AND pn.NgayNhap BETWEEN @TuNgay AND @DenNgay) x
        ON x.MaDanhMuc = dm.MaDanhMuc
    GROUP BY dm.MaDanhMuc, dm.TenDanhMuc
    ORDER BY TongGiaTriNhap DESC, dm.TenDanhMuc;
END
GO
IF OBJECT_ID('dbo.usp_ChiTietPhieuNhap_XoaHet') IS NOT NULL DROP PROCEDURE dbo.usp_ChiTietPhieuNhap_XoaHet
IF OBJECT_ID('dbo.usp_PhieuNhap_ChuyenTrangThai') IS NOT NULL DROP PROCEDURE dbo.usp_PhieuNhap_ChuyenTrangThai
GO
IF OBJECT_ID('dbo.usp_ChiTietPhieuNhap_XoaTheoPhieu') IS NOT NULL DROP PROCEDURE dbo.usp_ChiTietPhieuNhap_XoaTheoPhieu
GO
CREATE PROCEDURE dbo.usp_ChiTietPhieuNhap_XoaTheoPhieu @MaPhieuNhap INT
AS
BEGIN
    DELETE ct FROM ChiTietPhieuNhap ct JOIN PhieuNhap pn ON pn.MaPhieuNhap = ct.MaPhieuNhap
    WHERE ct.MaPhieuNhap = @MaPhieuNhap AND pn.TrangThai = N'Nháp';
END
GO
IF OBJECT_ID('dbo.usp_PhieuNhap_GuiDuyet') IS NOT NULL DROP PROCEDURE dbo.usp_PhieuNhap_GuiDuyet
GO
CREATE PROCEDURE dbo.usp_PhieuNhap_GuiDuyet @MaPhieuNhap INT, @MaNguoiDung VARCHAR(20)
AS
BEGIN
    UPDATE PhieuNhap SET TrangThai = N'Chờ duyệt', LyDoTuChoi = NULL, NguoiXacNhan = NULL, NgayXacNhan = NULL
    WHERE MaPhieuNhap = @MaPhieuNhap AND MaNguoiLap = @MaNguoiDung AND TrangThai IN (N'Nháp', N'Từ chối')
      AND EXISTS (SELECT 1 FROM ChiTietPhieuNhap WHERE MaPhieuNhap = @MaPhieuNhap);
    IF @@ROWCOUNT = 0 RAISERROR(N'Chỉ gửi duyệt phiếu Nháp/Từ chối do chính mình lập và có chi tiết.', 16, 1);
END
GO
IF OBJECT_ID('dbo.usp_PhieuNhap_Huy') IS NOT NULL DROP PROCEDURE dbo.usp_PhieuNhap_Huy
GO
CREATE PROCEDURE dbo.usp_PhieuNhap_Huy @MaPhieuNhap INT, @MaNguoiDung VARCHAR(20)
AS
BEGIN
    UPDATE PhieuNhap SET TrangThai = N'Đã hủy'
    WHERE MaPhieuNhap = @MaPhieuNhap AND MaNguoiLap = @MaNguoiDung AND TrangThai IN (N'Nháp', N'Từ chối');
    IF @@ROWCOUNT = 0 RAISERROR(N'Chỉ hủy phiếu Nháp hoặc Từ chối do chính mình lập.', 16, 1);
END
GO
IF OBJECT_ID('dbo.usp_PhieuNhap_XacNhan') IS NOT NULL DROP PROCEDURE dbo.usp_PhieuNhap_XacNhan
GO
CREATE PROCEDURE dbo.usp_PhieuNhap_XacNhan @MaPhieuNhap INT, @MaNguoiDung VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRANSACTION;
    UPDATE PhieuNhap SET TrangThai = N'Đã xác nhận', NguoiXacNhan = @MaNguoiDung, NgayXacNhan = GETDATE()
    WHERE MaPhieuNhap = @MaPhieuNhap AND TrangThai = N'Chờ duyệt' AND EXISTS (SELECT 1 FROM NguoiDung WHERE MaNguoiDung = @MaNguoiDung AND VaiTro = 'QuanLyKho' AND TrangThai = 1);
    IF @@ROWCOUNT = 0
    BEGIN
        ROLLBACK;
        RAISERROR(N'Chỉ Quản lý kho được xác nhận phiếu đang Chờ duyệt.', 16, 1);
        RETURN;
    END
    UPDATE sp SET SoLuongTon = sp.SoLuongTon + ct.SoLuongThucNhap
    FROM SanPham sp JOIN ChiTietPhieuNhap ct ON ct.MaSanPham = sp.MaSanPham
    WHERE ct.MaPhieuNhap = @MaPhieuNhap;
    COMMIT;
END
GO
IF OBJECT_ID('dbo.usp_PhieuNhap_TuChoi') IS NOT NULL DROP PROCEDURE dbo.usp_PhieuNhap_TuChoi
GO
CREATE PROCEDURE dbo.usp_PhieuNhap_TuChoi @MaPhieuNhap INT, @MaNguoiDung VARCHAR(20), @LyDo NVARCHAR(255)
AS
BEGIN
    IF LEN(LTRIM(ISNULL(@LyDo, N''))) = 0
    BEGIN RAISERROR(N'Phải nhập lý do từ chối.', 16, 1); RETURN; END
    UPDATE PhieuNhap SET TrangThai = N'Từ chối', NguoiXacNhan = @MaNguoiDung, NgayXacNhan = GETDATE(), LyDoTuChoi = @LyDo
    WHERE MaPhieuNhap = @MaPhieuNhap AND TrangThai = N'Chờ duyệt' AND EXISTS (SELECT 1 FROM NguoiDung WHERE MaNguoiDung = @MaNguoiDung AND VaiTro = 'QuanLyKho' AND TrangThai = 1);
    IF @@ROWCOUNT = 0 RAISERROR(N'Chỉ Quản lý kho được từ chối phiếu đang Chờ duyệt.', 16, 1);
END
GO
