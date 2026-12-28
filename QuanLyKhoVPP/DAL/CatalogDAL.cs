using System.Data;
using QuanLyKhoVPP.DTO;

namespace QuanLyKhoVPP.DAL
{
    public class NguoiDungDAL
    {
        public DataTable DangNhap(string ten, string bam) { return DbHelper.Table("usp_NguoiDung_DangNhap", "@TenDangNhap", ten, "@MatKhauBam", bam); }
        public DataTable DanhSach(string tuKhoa) { return DbHelper.Table("usp_NguoiDung_DanhSach", "@TuKhoa", tuKhoa); }
        public void Them(NguoiDungDTO x, string bam)
        {
            DbHelper.Exec("usp_NguoiDung_Them", "@MaNguoiDung", x.MaNguoiDung, "@TenDangNhap", x.TenDangNhap,
                "@MatKhauBam", bam, "@HoTen", x.HoTen, "@VaiTro", x.VaiTro);
        }
        public void Sua(NguoiDungDTO x, string bam)
        {
            DbHelper.Exec("usp_NguoiDung_Sua", "@MaNguoiDung", x.MaNguoiDung, "@HoTen", x.HoTen,
                "@VaiTro", x.VaiTro, "@TrangThai", x.TrangThai, "@MatKhauBam", bam);
        }
    }

    public class DanhMucDAL
    {
        public DataTable DanhSach(string tuKhoa) { return DbHelper.Table("usp_DanhMuc_DanhSach", "@TuKhoa", tuKhoa); }
        public void Them(DanhMucDTO x) { DbHelper.Exec("usp_DanhMuc_Them", "@MaDanhMuc", x.MaDanhMuc, "@TenDanhMuc", x.TenDanhMuc, "@MoTa", x.MoTa); }
        public void Sua(DanhMucDTO x) { DbHelper.Exec("usp_DanhMuc_Sua", "@MaDanhMuc", x.MaDanhMuc, "@TenDanhMuc", x.TenDanhMuc, "@MoTa", x.MoTa, "@TrangThai", x.TrangThai); }
        public void Xoa(string ma) { DbHelper.Exec("usp_DanhMuc_Xoa", "@MaDanhMuc", ma); }
    }

    public class NhaCungCapDAL
    {
        public DataTable DanhSach(string tuKhoa, bool? trangThai) { return DbHelper.Table("usp_NhaCungCap_DanhSach", "@TuKhoa", tuKhoa, "@TrangThai", trangThai); }
        public void Them(NhaCungCapDTO x)
        {
            DbHelper.Exec("usp_NhaCungCap_Them", "@MaNCC", x.MaNCC, "@TenNCC", x.TenNCC, "@DiaChi", x.DiaChi,
                "@SoDienThoai", x.SoDienThoai, "@Email", x.Email, "@NguoiLienHe", x.NguoiLienHe);
        }
        public void Sua(NhaCungCapDTO x)
        {
            DbHelper.Exec("usp_NhaCungCap_Sua", "@MaNCC", x.MaNCC, "@TenNCC", x.TenNCC, "@DiaChi", x.DiaChi,
                "@SoDienThoai", x.SoDienThoai, "@Email", x.Email, "@NguoiLienHe", x.NguoiLienHe, "@TrangThai", x.TrangThai);
        }
        public void Xoa(string ma) { DbHelper.Exec("usp_NhaCungCap_Xoa", "@MaNCC", ma); }
    }

    public class SanPhamDAL
    {
        public DataTable TimKiem(string tuKhoa, bool? hoatDong) { return DbHelper.Table("usp_SanPham_TimKiem", "@TuKhoa", tuKhoa, "@ChiHoatDong", hoatDong ?? false); }
        public void Them(SanPhamDTO x)
        {
            DbHelper.Exec("usp_SanPham_Them", "@MaSanPham", x.MaSanPham, "@TenSanPham", x.TenSanPham,
                "@MaDanhMuc", x.MaDanhMuc, "@DonViTinh", x.DonViTinh, "@SoLuongTon", x.SoLuongTon);
        }
        public void Sua(SanPhamDTO x)
        {
            DbHelper.Exec("usp_SanPham_Sua", "@MaSanPham", x.MaSanPham, "@TenSanPham", x.TenSanPham,
                "@MaDanhMuc", x.MaDanhMuc, "@DonViTinh", x.DonViTinh, "@TrangThai", x.TrangThai);
        }
        public void Xoa(string ma) { DbHelper.Exec("usp_SanPham_Xoa", "@MaSanPham", ma); }
    }
}
