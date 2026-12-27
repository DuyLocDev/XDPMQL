USE [QL_NhapKhoVPP]
GO
/****** Object:  StoredProcedure [dbo].[usp_BaoCao_NhapKhoTheoKy]    Script Date: 12/27/2026 7:38:19 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   PROCEDURE [dbo].[usp_BaoCao_NhapKhoTheoKy]
    @TuNgay    DATE,
    @DenNgay   DATE,
    @MaNCC     VARCHAR(20) = NULL,
    @MaDanhMuc VARCHAR(20) = NULL,
    @MaSanPham VARCHAR(20) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        pn.MaPhieuNhap,
        CONCAT(N'PN', RIGHT(REPLICATE('0', 6) + CAST(pn.MaPhieuNhap AS VARCHAR(10)), 6)) AS MaPhieuHienThi,
        pn.NgayNhap,
        ncc.TenNCC,
        dm.TenDanhMuc,
        sp.MaSanPham,
        sp.TenSanPham,
        sp.DonViTinh,
        ct.SoLuongTheoChungTu,
        ct.SoLuongThucNhap,
        (ct.SoLuongThucNhap - ct.SoLuongTheoChungTu) AS ChenhLechSoLuong,
        ct.DonGia,
        (CAST(ct.SoLuongThucNhap AS BIGINT) * CAST(ct.DonGia AS BIGINT)) AS ThanhTien
    FROM PhieuNhap pn
    INNER JOIN ChiTietPhieuNhap ct ON pn.MaPhieuNhap = ct.MaPhieuNhap
    INNER JOIN SanPham sp ON ct.MaSanPham = sp.MaSanPham
    INNER JOIN DanhMuc dm ON sp.MaDanhMuc = dm.MaDanhMuc
    INNER JOIN NhaCungCap ncc ON pn.MaNCC = ncc.MaNCC
    WHERE pn.TrangThai = N'Đã xác nhận'
      AND pn.NgayNhap BETWEEN @TuNgay AND @DenNgay
      AND (@MaNCC IS NULL OR pn.MaNCC = @MaNCC)
      AND (@MaDanhMuc IS NULL OR sp.MaDanhMuc = @MaDanhMuc)
      AND (@MaSanPham IS NULL OR sp.MaSanPham = @MaSanPham)
    ORDER BY pn.NgayNhap, pn.MaPhieuNhap, sp.MaSanPham;
END;
GO
/****** Object:  StoredProcedure [dbo].[usp_ChiTietPhieuNhap_Them]    Script Date: 12/27/2026 7:38:19 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[usp_ChiTietPhieuNhap_Them]
    @MaPhieuNhap        INT,
    @MaSanPham          VARCHAR(20),
    @SoLuongTheoChungTu INT,
    @SoLuongThucNhap    INT,
    @DonGia             DECIMAL(18,0)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @TrangThaiPhieu NVARCHAR(20);
    SELECT @TrangThaiPhieu = TrangThai FROM PhieuNhap WHERE MaPhieuNhap = @MaPhieuNhap;

    IF @TrangThaiPhieu IS NULL
    BEGIN
        RAISERROR(N'Phiếu nhập không tồn tại.', 16, 1);
        RETURN;
    END;

    IF @TrangThaiPhieu NOT IN (N'Nháp', N'Từ chối')
    BEGIN
        RAISERROR(N'Chỉ được thêm chi tiết khi phiếu ở trạng thái Nháp hoặc Từ chối.', 16, 1);
        RETURN;
    END;

    IF NOT EXISTS (SELECT 1 FROM SanPham WHERE MaSanPham = @MaSanPham AND TrangThai = 1)
    BEGIN
        RAISERROR(N'Sản phẩm không tồn tại hoặc đã ngừng kinh doanh.', 16, 1);
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM ChiTietPhieuNhap WHERE MaPhieuNhap = @MaPhieuNhap AND MaSanPham = @MaSanPham)
    BEGIN
        RAISERROR(N'Sản phẩm đã có trong phiếu nhập này, không được thêm trùng.', 16, 1);
        RETURN;
    END;

    INSERT INTO ChiTietPhieuNhap (MaPhieuNhap, MaSanPham, SoLuongTheoChungTu, SoLuongThucNhap, DonGia)
    VALUES (@MaPhieuNhap, @MaSanPham, @SoLuongTheoChungTu, @SoLuongThucNhap, @DonGia);
END;
GO
/****** Object:  StoredProcedure [dbo].[usp_ChiTietPhieuNhap_XoaTheoPhieu]    Script Date: 12/27/2026 7:38:19 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[usp_ChiTietPhieuNhap_XoaTheoPhieu] @MaPhieuNhap INT
AS
BEGIN
    DELETE ct FROM ChiTietPhieuNhap ct JOIN PhieuNhap pn ON pn.MaPhieuNhap = ct.MaPhieuNhap
    WHERE ct.MaPhieuNhap = @MaPhieuNhap AND pn.TrangThai = N'Nháp';
END
GO
/****** Object:  StoredProcedure [dbo].[usp_DanhMuc_DanhSach]    Script Date: 12/27/2026 7:38:19 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[usp_DanhMuc_DanhSach]
    @TuKhoa    NVARCHAR(100) = NULL,
    @TrangThai BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT MaDanhMuc, TenDanhMuc, MoTa, TrangThai
    FROM DanhMuc
    WHERE (@TuKhoa IS NULL OR MaDanhMuc LIKE N'%' + @TuKhoa + N'%' OR TenDanhMuc LIKE N'%' + @TuKhoa + N'%')
      AND (@TrangThai IS NULL OR TrangThai = @TrangThai)
    ORDER BY MaDanhMuc;
END;
GO
/****** Object:  StoredProcedure [dbo].[usp_DanhMuc_Sua]    Script Date: 12/27/2026 7:38:19 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[usp_DanhMuc_Sua]
    @MaDanhMuc  VARCHAR(20),
    @TenDanhMuc NVARCHAR(100),
    @MoTa       NVARCHAR(255) = NULL,
    @TrangThai  BIT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM DanhMuc WHERE MaDanhMuc = @MaDanhMuc)
    BEGIN
        RAISERROR(N'Không tìm thấy nhóm hàng cần cập nhật.', 16, 1);
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM DanhMuc WHERE TenDanhMuc = @TenDanhMuc AND MaDanhMuc <> @MaDanhMuc)
    BEGIN
        RAISERROR(N'Tên nhóm hàng đã được sử dụng bởi nhóm khác.', 16, 1);
        RETURN;
    END;

    UPDATE DanhMuc
    SET TenDanhMuc = @TenDanhMuc,
        MoTa       = @MoTa,
        TrangThai  = @TrangThai
    WHERE MaDanhMuc = @MaDanhMuc;
END;
GO
/****** Object:  StoredProcedure [dbo].[usp_DanhMuc_Them]    Script Date: 12/27/2026 7:38:19 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[usp_DanhMuc_Them]
    @MaDanhMuc  VARCHAR(20),
    @TenDanhMuc NVARCHAR(100),
    @MoTa       NVARCHAR(255) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM DanhMuc WHERE MaDanhMuc = @MaDanhMuc)
    BEGIN
        RAISERROR(N'Mã nhóm hàng đã tồn tại. Vui lòng nhập mã khác.', 16, 1);
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM DanhMuc WHERE TenDanhMuc = @TenDanhMuc)
    BEGIN
        RAISERROR(N'Tên nhóm hàng đã tồn tại. Vui lòng nhập tên khác.', 16, 1);
        RETURN;
    END;

    INSERT INTO DanhMuc (MaDanhMuc, TenDanhMuc, MoTa, TrangThai)
    VALUES (@MaDanhMuc, @TenDanhMuc, @MoTa, 1);
END;
GO
/****** Object:  StoredProcedure [dbo].[usp_DanhMuc_Xoa]    Script Date: 12/27/2026 7:38:19 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[usp_DanhMuc_Xoa]
    @MaDanhMuc VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM DanhMuc WHERE MaDanhMuc = @MaDanhMuc)
    BEGIN
        RAISERROR(N'Không tìm thấy nhóm hàng cần xóa.', 16, 1);
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM SanPham WHERE MaDanhMuc = @MaDanhMuc)
    BEGIN
        UPDATE DanhMuc SET TrangThai = 0 WHERE MaDanhMuc = @MaDanhMuc;
        RETURN;
    END;

    DELETE FROM DanhMuc WHERE MaDanhMuc = @MaDanhMuc;
END;
GO
/****** Object:  StoredProcedure [dbo].[usp_NguoiDung_DangNhap]    Script Date: 12/27/2026 7:38:19 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[usp_NguoiDung_DangNhap]
    @TenDangNhap VARCHAR(50),
    @MatKhauBam  CHAR(64)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @MaNguoiDung VARCHAR(20), @HoTen NVARCHAR(100), @VaiTro VARCHAR(20), @TrangThai BIT;

    SELECT
        @MaNguoiDung = MaNguoiDung,
        @HoTen       = HoTen,
        @VaiTro      = VaiTro,
        @TrangThai   = TrangThai
    FROM NguoiDung
    WHERE TenDangNhap = @TenDangNhap
      AND MatKhauBam  = @MatKhauBam;

    IF @MaNguoiDung IS NULL
    BEGIN
        RAISERROR(N'Tên đăng nhập hoặc mật khẩu không đúng. Vui lòng kiểm tra lại.', 16, 1);
        RETURN;
    END;

    IF @TrangThai = 0
    BEGIN
        RAISERROR(N'Tài khoản đang bị khóa. Vui lòng liên hệ Quản trị viên.', 16, 1);
        RETURN;
    END;

    SELECT @MaNguoiDung AS MaNguoiDung, @TenDangNhap AS TenDangNhap, @HoTen AS HoTen, @VaiTro AS VaiTro, @TrangThai AS TrangThai;
END;
GO
/****** Object:  StoredProcedure [dbo].[usp_NguoiDung_DanhSach]    Script Date: 12/27/2026 7:38:19 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[usp_NguoiDung_DanhSach]
    @TuKhoa    NVARCHAR(100) = NULL,
    @VaiTro    VARCHAR(20) = NULL,
    @TrangThai BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT MaNguoiDung, TenDangNhap, HoTen, VaiTro, TrangThai
    FROM NguoiDung
    WHERE (@TuKhoa IS NULL OR MaNguoiDung LIKE N'%' + @TuKhoa + N'%' OR TenDangNhap LIKE N'%' + @TuKhoa + N'%' OR HoTen LIKE N'%' + @TuKhoa + N'%')
      AND (@VaiTro IS NULL OR VaiTro = @VaiTro)
      AND (@TrangThai IS NULL OR TrangThai = @TrangThai)
    ORDER BY MaNguoiDung;
END;
GO
/****** Object:  StoredProcedure [dbo].[usp_NguoiDung_Sua]    Script Date: 12/27/2026 7:38:19 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[usp_NguoiDung_Sua]
    @MaNguoiDung VARCHAR(20),
    @HoTen       NVARCHAR(100),
    @VaiTro      VARCHAR(20),
    @TrangThai   BIT,
    @MatKhauBam  CHAR(64) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM NguoiDung WHERE MaNguoiDung = @MaNguoiDung)
    BEGIN
        RAISERROR(N'Không tìm thấy tài khoản người dùng.', 16, 1);
        RETURN;
    END;

    UPDATE NguoiDung
    SET HoTen      = @HoTen,
        VaiTro     = @VaiTro,
        TrangThai  = @TrangThai,
        MatKhauBam = ISNULL(@MatKhauBam, MatKhauBam)
    WHERE MaNguoiDung = @MaNguoiDung;
END;
GO
/****** Object:  StoredProcedure [dbo].[usp_NguoiDung_Them]    Script Date: 12/27/2026 7:38:19 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[usp_NguoiDung_Them]
    @MaNguoiDung VARCHAR(20),
    @TenDangNhap VARCHAR(50),
    @MatKhauBam  CHAR(64),
    @HoTen       NVARCHAR(100),
    @VaiTro      VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM NguoiDung WHERE MaNguoiDung = @MaNguoiDung)
    BEGIN
        RAISERROR(N'Mã người dùng đã tồn tại.', 16, 1);
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM NguoiDung WHERE TenDangNhap = @TenDangNhap)
    BEGIN
        RAISERROR(N'Tên đăng nhập đã tồn tại.', 16, 1);
        RETURN;
    END;

    INSERT INTO NguoiDung (MaNguoiDung, TenDangNhap, MatKhauBam, HoTen, VaiTro, TrangThai)
    VALUES (@MaNguoiDung, @TenDangNhap, @MatKhauBam, @HoTen, @VaiTro, 1);
END;
GO
/****** Object:  StoredProcedure [dbo].[usp_NhaCungCap_DanhSach]    Script Date: 12/27/2026 7:38:19 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[usp_NhaCungCap_DanhSach]
    @TuKhoa    NVARCHAR(150) = NULL,
    @TrangThai BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT MaNCC, TenNCC, DiaChi, SoDienThoai, Email, NguoiLienHe, TrangThai
    FROM NhaCungCap
    WHERE (@TuKhoa IS NULL OR MaNCC LIKE N'%' + @TuKhoa + N'%' OR TenNCC LIKE N'%' + @TuKhoa + N'%' OR SoDienThoai LIKE N'%' + @TuKhoa + N'%')
      AND (@TrangThai IS NULL OR TrangThai = @TrangThai)
    ORDER BY MaNCC;
END;
GO
/****** Object:  StoredProcedure [dbo].[usp_NhaCungCap_Sua]    Script Date: 12/27/2026 7:38:19 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[usp_NhaCungCap_Sua]
    @MaNCC       VARCHAR(20),
    @TenNCC      NVARCHAR(150),
    @DiaChi      NVARCHAR(255) = NULL,
    @SoDienThoai VARCHAR(15),
    @Email       VARCHAR(100) = NULL,
    @NguoiLienHe NVARCHAR(100) = NULL,
    @TrangThai   BIT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM NhaCungCap WHERE MaNCC = @MaNCC)
    BEGIN
        RAISERROR(N'Không tìm thấy nhà cung cấp.', 16, 1);
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM NhaCungCap WHERE TenNCC = @TenNCC AND MaNCC <> @MaNCC)
    BEGIN
        RAISERROR(N'Tên nhà cung cấp đã tồn tại.', 16, 1);
        RETURN;
    END;

    UPDATE NhaCungCap
    SET TenNCC      = @TenNCC,
        DiaChi      = @DiaChi,
        SoDienThoai = @SoDienThoai,
        Email       = @Email,
        NguoiLienHe = @NguoiLienHe,
        TrangThai   = @TrangThai
    WHERE MaNCC = @MaNCC;
END;
GO
/****** Object:  StoredProcedure [dbo].[usp_NhaCungCap_Them]    Script Date: 12/27/2026 7:38:19 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[usp_NhaCungCap_Them]
    @MaNCC       VARCHAR(20),
    @TenNCC      NVARCHAR(150),
    @DiaChi      NVARCHAR(255) = NULL,
    @SoDienThoai VARCHAR(15),
    @Email       VARCHAR(100) = NULL,
    @NguoiLienHe NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM NhaCungCap WHERE MaNCC = @MaNCC)
    BEGIN
        RAISERROR(N'Mã nhà cung cấp đã tồn tại.', 16, 1);
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM NhaCungCap WHERE TenNCC = @TenNCC)
    BEGIN
        RAISERROR(N'Tên nhà cung cấp đã tồn tại.', 16, 1);
        RETURN;
    END;

    INSERT INTO NhaCungCap (MaNCC, TenNCC, DiaChi, SoDienThoai, Email, NguoiLienHe, TrangThai)
    VALUES (@MaNCC, @TenNCC, @DiaChi, @SoDienThoai, @Email, @NguoiLienHe, 1);
END;
GO
/****** Object:  StoredProcedure [dbo].[usp_NhaCungCap_Xoa]    Script Date: 12/27/2026 7:38:19 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[usp_NhaCungCap_Xoa]
    @MaNCC VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM NhaCungCap WHERE MaNCC = @MaNCC)
    BEGIN
        RAISERROR(N'Không tìm thấy nhà cung cấp.', 16, 1);
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM PhieuNhap WHERE MaNCC = @MaNCC)
    BEGIN
        UPDATE NhaCungCap SET TrangThai = 0 WHERE MaNCC = @MaNCC;
        RETURN;
    END;

    DELETE FROM NhaCungCap WHERE MaNCC = @MaNCC;
END;
GO
/****** Object:  StoredProcedure [dbo].[usp_PhieuNhap_GuiDuyet]    Script Date: 12/27/2026 7:38:19 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[usp_PhieuNhap_GuiDuyet] @MaPhieuNhap INT, @MaNguoiDung VARCHAR(20)
AS
BEGIN
    UPDATE PhieuNhap SET TrangThai = N'Chờ duyệt', LyDoTuChoi = NULL, NguoiXacNhan = NULL, NgayXacNhan = NULL
    WHERE MaPhieuNhap = @MaPhieuNhap AND MaNguoiLap = @MaNguoiDung AND TrangThai IN (N'Nháp', N'Từ chối')
      AND EXISTS (SELECT 1 FROM ChiTietPhieuNhap WHERE MaPhieuNhap = @MaPhieuNhap);
    IF @@ROWCOUNT = 0 RAISERROR(N'Chỉ gửi duyệt phiếu Nháp/Từ chối do chính mình lập và có chi tiết.', 16, 1);
END
GO
/****** Object:  StoredProcedure [dbo].[usp_PhieuNhap_Huy]    Script Date: 12/27/2026 7:38:19 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[usp_PhieuNhap_Huy] @MaPhieuNhap INT, @MaNguoiDung VARCHAR(20)
AS
BEGIN
    UPDATE PhieuNhap SET TrangThai = N'Đã hủy'
    WHERE MaPhieuNhap = @MaPhieuNhap AND MaNguoiLap = @MaNguoiDung AND TrangThai IN (N'Nháp', N'Từ chối');
    IF @@ROWCOUNT = 0 RAISERROR(N'Chỉ hủy phiếu Nháp hoặc Từ chối do chính mình lập.', 16, 1);
END
GO
/****** Object:  StoredProcedure [dbo].[usp_PhieuNhap_LayChiTiet]    Script Date: 12/27/2026 7:38:19 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[usp_PhieuNhap_LayChiTiet]
    @MaPhieuNhap INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        pn.MaPhieuNhap,
        CONCAT(N'PN', RIGHT(REPLICATE('0', 6) + CAST(pn.MaPhieuNhap AS VARCHAR(10)), 6)) AS MaPhieuHienThi,
        pn.NgayNhap,
        pn.MaNCC,
        ncc.TenNCC,
        ncc.DiaChi AS DiaChiNCC,
        ncc.SoDienThoai AS DienThoaiNCC,
        pn.SoChungTu,
        pn.MaNguoiLap,
        nl.HoTen AS TenNguoiLap,
        pn.NguoiXacNhan,
        nx.HoTen AS TenNguoiXacNhan,
        pn.NgayXacNhan,
        pn.LyDoTuChoi,
        pn.GhiChu,
        pn.TrangThai,
        ISNULL((
            SELECT SUM(CAST(SoLuongThucNhap AS BIGINT) * CAST(DonGia AS BIGINT))
            FROM ChiTietPhieuNhap
            WHERE MaPhieuNhap = pn.MaPhieuNhap
        ), 0) AS TongTien
    FROM PhieuNhap pn
    INNER JOIN NhaCungCap ncc ON pn.MaNCC = ncc.MaNCC
    INNER JOIN NguoiDung nl ON pn.MaNguoiLap = nl.MaNguoiDung
    LEFT JOIN NguoiDung nx ON pn.NguoiXacNhan = nx.MaNguoiDung
    WHERE pn.MaPhieuNhap = @MaPhieuNhap;

    SELECT
        ROW_NUMBER() OVER (ORDER BY ct.MaSanPham) AS STT,
        ct.MaPhieuNhap,
        ct.MaSanPham,
        sp.TenSanPham,
        sp.DonViTinh,
        ct.SoLuongTheoChungTu,
        ct.SoLuongThucNhap,
        (ct.SoLuongThucNhap - ct.SoLuongTheoChungTu) AS ChenhLechSoLuong,
        ct.DonGia,
        (CAST(ct.SoLuongThucNhap AS BIGINT) * CAST(ct.DonGia AS BIGINT)) AS ThanhTien
    FROM ChiTietPhieuNhap ct
    INNER JOIN SanPham sp ON ct.MaSanPham = sp.MaSanPham
    WHERE ct.MaPhieuNhap = @MaPhieuNhap;
END;
GO
/****** Object:  StoredProcedure [dbo].[usp_PhieuNhap_Sua]    Script Date: 12/27/2026 7:38:19 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- Sua loi: sua phieu "Tu choi" bi vi pham CK_PhieuNhap_TuChoi vi LyDoTuChoi bi xoa ma trang thai giu nguyen
CREATE PROCEDURE [dbo].[usp_PhieuNhap_Sua]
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
/****** Object:  StoredProcedure [dbo].[usp_PhieuNhap_Them]    Script Date: 12/27/2026 7:38:19 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[usp_PhieuNhap_Them]
    @NgayNhap    DATE,
    @MaNCC       VARCHAR(20),
    @SoChungTu   NVARCHAR(30) = NULL,
    @MaNguoiLap  VARCHAR(20),
    @GhiChu      NVARCHAR(255) = NULL,
    @MaPhieuNhap INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM NhaCungCap WHERE MaNCC = @MaNCC AND TrangThai = 1)
    BEGIN
        RAISERROR(N'Nhà cung cấp không tồn tại hoặc đang ngừng giao dịch.', 16, 1);
        RETURN;
    END;

    IF NOT EXISTS (SELECT 1 FROM NguoiDung WHERE MaNguoiDung = @MaNguoiLap AND TrangThai = 1)
    BEGIN
        RAISERROR(N'Người lập phiếu không hợp lệ hoặc tài khoản đã bị khóa.', 16, 1);
        RETURN;
    END;

    INSERT INTO PhieuNhap (NgayNhap, MaNCC, SoChungTu, MaNguoiLap, GhiChu, TrangThai)
    VALUES (ISNULL(@NgayNhap, CAST(GETDATE() AS DATE)), @MaNCC, @SoChungTu, @MaNguoiLap, @GhiChu, N'Nháp');

    SET @MaPhieuNhap = SCOPE_IDENTITY();
END;
GO
/****** Object:  StoredProcedure [dbo].[usp_PhieuNhap_TimKiem]    Script Date: 12/27/2026 7:38:19 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[usp_PhieuNhap_TimKiem]
    @TuNgay     DATE = NULL,
    @DenNgay    DATE = NULL,
    @MaNCC      VARCHAR(20) = NULL,
    @SoChungTu  NVARCHAR(30) = NULL,
    @TrangThai  NVARCHAR(20) = NULL,
    @MaNguoiLap VARCHAR(20) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        pn.MaPhieuNhap,
        CONCAT(N'PN', RIGHT(REPLICATE('0', 6) + CAST(pn.MaPhieuNhap AS VARCHAR(10)), 6)) AS MaPhieuHienThi,
        pn.NgayNhap,
        pn.MaNCC,
        ncc.TenNCC,
        pn.SoChungTu,
        pn.MaNguoiLap,
        nl.HoTen AS TenNguoiLap,
        pn.NguoiXacNhan,
        nx.HoTen AS TenNguoiXacNhan,
        pn.NgayXacNhan,
        pn.LyDoTuChoi,
        pn.GhiChu,
        pn.TrangThai,
        ISNULL(SUM(CAST(ct.SoLuongThucNhap AS BIGINT) * CAST(ct.DonGia AS BIGINT)), 0) AS TongTien
    FROM PhieuNhap pn
    INNER JOIN NhaCungCap ncc ON pn.MaNCC = ncc.MaNCC
    INNER JOIN NguoiDung nl ON pn.MaNguoiLap = nl.MaNguoiDung
    LEFT JOIN NguoiDung nx ON pn.NguoiXacNhan = nx.MaNguoiDung
    LEFT JOIN ChiTietPhieuNhap ct ON pn.MaPhieuNhap = ct.MaPhieuNhap
    WHERE (@TuNgay IS NULL OR pn.NgayNhap >= @TuNgay)
      AND (@DenNgay IS NULL OR pn.NgayNhap <= @DenNgay)
      AND (@MaNCC IS NULL OR pn.MaNCC = @MaNCC)
      AND (@SoChungTu IS NULL OR pn.SoChungTu LIKE N'%' + @SoChungTu + N'%')
      AND (@TrangThai IS NULL OR pn.TrangThai = @TrangThai)
      AND (@MaNguoiLap IS NULL OR pn.MaNguoiLap = @MaNguoiLap)
    GROUP BY
        pn.MaPhieuNhap, pn.NgayNhap, pn.MaNCC, ncc.TenNCC,
        pn.SoChungTu, pn.MaNguoiLap, nl.HoTen, pn.NguoiXacNhan,
        nx.HoTen, pn.NgayXacNhan, pn.LyDoTuChoi, pn.GhiChu, pn.TrangThai
    ORDER BY pn.NgayNhap DESC, pn.MaPhieuNhap DESC;
END;
GO
/****** Object:  StoredProcedure [dbo].[usp_PhieuNhap_TuChoi]    Script Date: 12/27/2026 7:38:19 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[usp_PhieuNhap_TuChoi] @MaPhieuNhap INT, @MaNguoiDung VARCHAR(20), @LyDo NVARCHAR(255)
AS
BEGIN
    IF LEN(LTRIM(ISNULL(@LyDo, N''))) = 0
    BEGIN RAISERROR(N'Phải nhập lý do từ chối.', 16, 1); RETURN; END
    UPDATE PhieuNhap SET TrangThai = N'Từ chối', NguoiXacNhan = @MaNguoiDung, NgayXacNhan = GETDATE(), LyDoTuChoi = @LyDo
    WHERE MaPhieuNhap = @MaPhieuNhap AND TrangThai = N'Chờ duyệt' AND EXISTS (SELECT 1 FROM NguoiDung WHERE MaNguoiDung = @MaNguoiDung AND VaiTro = 'QuanLyKho' AND TrangThai = 1);
    IF @@ROWCOUNT = 0 RAISERROR(N'Chỉ Quản lý kho được từ chối phiếu đang Chờ duyệt.', 16, 1);
END
GO
/****** Object:  StoredProcedure [dbo].[usp_PhieuNhap_XacNhan]    Script Date: 12/27/2026 7:38:19 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[usp_PhieuNhap_XacNhan] @MaPhieuNhap INT, @MaNguoiDung VARCHAR(20)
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
/****** Object:  StoredProcedure [dbo].[usp_SanPham_Sua]    Script Date: 12/27/2026 7:38:19 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[usp_SanPham_Sua]
    @MaSanPham  VARCHAR(20),
    @TenSanPham NVARCHAR(150),
    @MaDanhMuc  VARCHAR(20),
    @DonViTinh  NVARCHAR(30),
    @TrangThai  BIT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM SanPham WHERE MaSanPham = @MaSanPham)
    BEGIN
        RAISERROR(N'Không tìm thấy sản phẩm cần cập nhật.', 16, 1);
        RETURN;
    END;

    IF NOT EXISTS (SELECT 1 FROM DanhMuc WHERE MaDanhMuc = @MaDanhMuc AND TrangThai = 1)
    BEGIN
        RAISERROR(N'Nhóm hàng không tồn tại hoặc đã ngừng sử dụng.', 16, 1);
        RETURN;
    END;

    UPDATE SanPham
    SET TenSanPham = @TenSanPham,
        MaDanhMuc  = @MaDanhMuc,
        DonViTinh  = @DonViTinh,
        TrangThai  = @TrangThai
    WHERE MaSanPham = @MaSanPham;
END;
GO
/****** Object:  StoredProcedure [dbo].[usp_SanPham_Them]    Script Date: 12/27/2026 7:38:19 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[usp_SanPham_Them]
    @MaSanPham  VARCHAR(20),
    @TenSanPham NVARCHAR(150),
    @MaDanhMuc  VARCHAR(20),
    @DonViTinh  NVARCHAR(30),
    @SoLuongTon INT = 0
AS
BEGIN
    SET NOCOUNT ON;

    IF @SoLuongTon < 0
    BEGIN
        RAISERROR(N'Tồn đầu kỳ không được nhỏ hơn 0.', 16, 1);
        RETURN;
    END;

    IF NOT EXISTS (SELECT 1 FROM DanhMuc WHERE MaDanhMuc = @MaDanhMuc AND TrangThai = 1)
    BEGIN
        RAISERROR(N'Nhóm hàng không tồn tại hoặc đã ngừng sử dụng.', 16, 1);
        RETURN;
    END;

    INSERT INTO SanPham (MaSanPham, TenSanPham, MaDanhMuc, DonViTinh, SoLuongTon, TrangThai)
    VALUES (@MaSanPham, @TenSanPham, @MaDanhMuc, @DonViTinh, @SoLuongTon, 1);
END;
GO
/****** Object:  StoredProcedure [dbo].[usp_SanPham_TimKiem]    Script Date: 12/27/2026 7:38:19 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   PROCEDURE [dbo].[usp_SanPham_TimKiem]
    @TuKhoa     NVARCHAR(150) = NULL,
    @MaDanhMuc  VARCHAR(20) = NULL,
    @ChiHoatDong BIT = 0
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        sp.MaSanPham,
        sp.TenSanPham,
        sp.MaDanhMuc,
        dm.TenDanhMuc,
        sp.DonViTinh,
        sp.SoLuongTon,
        sp.TrangThai
    FROM SanPham sp
    INNER JOIN DanhMuc dm ON sp.MaDanhMuc = dm.MaDanhMuc
    WHERE (@TuKhoa IS NULL OR sp.MaSanPham LIKE N'%' + @TuKhoa + N'%' OR sp.TenSanPham LIKE N'%' + @TuKhoa + N'%')
      AND (@MaDanhMuc IS NULL OR sp.MaDanhMuc = @MaDanhMuc)
      AND (@ChiHoatDong = 0 OR (sp.TrangThai = 1 AND dm.TrangThai = 1))
    ORDER BY sp.MaSanPham;
END;
GO
/****** Object:  StoredProcedure [dbo].[usp_SanPham_Xoa]    Script Date: 12/27/2026 7:38:19 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[usp_SanPham_Xoa]
    @MaSanPham VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM SanPham WHERE MaSanPham = @MaSanPham)
    BEGIN
        RAISERROR(N'Không tìm thấy sản phẩm cần xóa.', 16, 1);
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM ChiTietPhieuNhap WHERE MaSanPham = @MaSanPham)
    BEGIN
        UPDATE SanPham SET TrangThai = 0 WHERE MaSanPham = @MaSanPham;
        RETURN;
    END;

    DELETE FROM SanPham WHERE MaSanPham = @MaSanPham;
END;
GO
/****** Object:  StoredProcedure [dbo].[usp_ThongKe_TheoDanhMuc]    Script Date: 12/27/2026 7:38:19 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- Sua loi: thong ke theo danh muc cong ca phieu chua xac nhan / ngoai ky
CREATE PROCEDURE [dbo].[usp_ThongKe_TheoDanhMuc] @TuNgay DATE, @DenNgay DATE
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
/****** Object:  StoredProcedure [dbo].[usp_ThongKe_TheoNhaCungCap]    Script Date: 12/27/2026 7:38:19 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[usp_ThongKe_TheoNhaCungCap]
    @TuNgay  DATE,
    @DenNgay DATE
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        ncc.MaNCC,
        ncc.TenNCC,
        COUNT(DISTINCT pn.MaPhieuNhap) AS SoPhieuDaXacNhan,
        ISNULL(SUM(ct.SoLuongThucNhap), 0) AS TongSoLuongNhap,
        ISNULL(SUM(CAST(ct.SoLuongThucNhap AS BIGINT) * CAST(ct.DonGia AS BIGINT)), 0) AS TongGiaTriNhap
    FROM NhaCungCap ncc
    LEFT JOIN PhieuNhap pn
        ON ncc.MaNCC = pn.MaNCC
       AND pn.TrangThai = N'Đã xác nhận'
       AND pn.NgayNhap BETWEEN @TuNgay AND @DenNgay
    LEFT JOIN ChiTietPhieuNhap ct ON pn.MaPhieuNhap = ct.MaPhieuNhap
    GROUP BY ncc.MaNCC, ncc.TenNCC
    ORDER BY TongGiaTriNhap DESC, ncc.TenNCC;
END;
GO
/****** Object:  StoredProcedure [dbo].[usp_ThongKe_TheoThang]    Script Date: 12/27/2026 7:38:19 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[usp_ThongKe_TheoThang]
    @TuNgay  DATE,
    @DenNgay DATE
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        YEAR(pn.NgayNhap) AS Nam,
        MONTH(pn.NgayNhap) AS Thang,
        FORMAT(pn.NgayNhap, 'yyyy-MM') AS ThangNam,
        COUNT(DISTINCT pn.MaPhieuNhap) AS SoPhieuDaXacNhan,
        ISNULL(SUM(ct.SoLuongThucNhap), 0) AS TongSoLuongNhap,
        ISNULL(SUM(CAST(ct.SoLuongThucNhap AS BIGINT) * CAST(ct.DonGia AS BIGINT)), 0) AS TongGiaTriNhap
    FROM PhieuNhap pn
    INNER JOIN ChiTietPhieuNhap ct ON pn.MaPhieuNhap = ct.MaPhieuNhap
    WHERE pn.TrangThai = N'Đã xác nhận'
      AND pn.NgayNhap BETWEEN @TuNgay AND @DenNgay
    GROUP BY YEAR(pn.NgayNhap), MONTH(pn.NgayNhap), FORMAT(pn.NgayNhap, 'yyyy-MM')
    ORDER BY Nam, Thang;
END;
GO
