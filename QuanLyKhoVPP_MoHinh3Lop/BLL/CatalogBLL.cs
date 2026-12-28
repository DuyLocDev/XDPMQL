using System;
using System.Data;
using System.Security.Cryptography;
using System.Text;
using QuanLyKhoVPP.DAL;
using QuanLyKhoVPP.DTO;

// Lop BLL: kiem tra du lieu va quy tac nghiep vu truoc khi goi DAL
namespace QuanLyKhoVPP.BLL
{
    internal static class Check
    {
        public static void Required(string value, string label)
        {
            if (string.IsNullOrWhiteSpace(value)) throw new Exception("Vui lòng nhập: " + label);
        }

        public static string Keyword(string s) { return string.IsNullOrWhiteSpace(s) ? null : s.Trim(); }
    }

    public class NguoiDungBLL
    {
        readonly NguoiDungDAL dal = new NguoiDungDAL();

        static string Hash(string s)
        {
            using (var sha = SHA256.Create())
                return BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(s))).Replace("-", "");
        }

        public NguoiDungDTO DangNhap(string ten, string matKhau)
        {
            Check.Required(ten, "Tên đăng nhập");
            Check.Required(matKhau, "Mật khẩu");
            var r = dal.DangNhap(ten.Trim(), Hash(matKhau)).Rows[0];
            return new NguoiDungDTO { MaNguoiDung = (string)r["MaNguoiDung"], HoTen = (string)r["HoTen"], VaiTro = (string)r["VaiTro"] };
        }

        public DataTable DanhSach(string tuKhoa) { return dal.DanhSach(Check.Keyword(tuKhoa)); }

        public void Luu(NguoiDungDTO x, bool isNew)
        {
            Check.Required(x.MaNguoiDung, "Mã người dùng");
            Check.Required(x.HoTen, "Họ tên");
            if (isNew)
            {
                Check.Required(x.TenDangNhap, "Tên đăng nhập");
                Check.Required(x.MatKhau, "Mật khẩu");
                dal.Them(x, Hash(x.MatKhau));
            }
            else dal.Sua(x, string.IsNullOrEmpty(x.MatKhau) ? null : Hash(x.MatKhau));
        }
    }

    public class DanhMucBLL
    {
        readonly DanhMucDAL dal = new DanhMucDAL();
        public DataTable DanhSach(string tuKhoa) { return dal.DanhSach(Check.Keyword(tuKhoa)); }
        public void Luu(DanhMucDTO x, bool isNew)
        {
            Check.Required(x.MaDanhMuc, "Mã nhóm");
            Check.Required(x.TenDanhMuc, "Tên nhóm");
            if (isNew) dal.Them(x); else dal.Sua(x);
        }
        public void Xoa(string ma) { dal.Xoa(ma); }
    }

    public class NhaCungCapBLL
    {
        readonly NhaCungCapDAL dal = new NhaCungCapDAL();
        public DataTable DanhSach(string tuKhoa) { return dal.DanhSach(Check.Keyword(tuKhoa), null); }
        public DataTable DangGiaoDich() { return dal.DanhSach(null, true); }
        public void Luu(NhaCungCapDTO x, bool isNew)
        {
            Check.Required(x.MaNCC, "Mã NCC");
            Check.Required(x.TenNCC, "Tên NCC");
            Check.Required(x.SoDienThoai, "Điện thoại");
            if (isNew) dal.Them(x); else dal.Sua(x);
        }
        public void Xoa(string ma) { dal.Xoa(ma); }
    }

    public class SanPhamBLL
    {
        readonly SanPhamDAL dal = new SanPhamDAL();
        public DataTable DanhSach(string tuKhoa) { return dal.TimKiem(Check.Keyword(tuKhoa), null); }
        public DataTable DangKinhDoanh() { return dal.TimKiem(null, true); }
        public void Luu(SanPhamDTO x, bool isNew)
        {
            Check.Required(x.MaSanPham, "Mã sản phẩm");
            Check.Required(x.TenSanPham, "Tên sản phẩm");
            Check.Required(x.MaDanhMuc, "Nhóm hàng");
            Check.Required(x.DonViTinh, "Đơn vị tính");
            if (x.SoLuongTon < 0) throw new Exception("Số lượng tồn không được âm.");
            if (isNew) dal.Them(x); else dal.Sua(x);
        }
        public void Xoa(string ma) { dal.Xoa(ma); }
    }
}
