using System;
using System.Collections.Generic;

// Lop DTO: chi chua du lieu, truyen giua cac lop
namespace QuanLyKhoVPP.DTO
{
    public class NguoiDungDTO
    {
        public string MaNguoiDung { get; set; }
        public string TenDangNhap { get; set; }
        public string MatKhau { get; set; }
        public string HoTen { get; set; }
        public string VaiTro { get; set; }
        public bool TrangThai { get; set; }
    }

    public class DanhMucDTO
    {
        public string MaDanhMuc { get; set; }
        public string TenDanhMuc { get; set; }
        public string MoTa { get; set; }
        public bool TrangThai { get; set; }
    }

    public class NhaCungCapDTO
    {
        public string MaNCC { get; set; }
        public string TenNCC { get; set; }
        public string DiaChi { get; set; }
        public string SoDienThoai { get; set; }
        public string Email { get; set; }
        public string NguoiLienHe { get; set; }
        public bool TrangThai { get; set; }
    }

    public class SanPhamDTO
    {
        public string MaSanPham { get; set; }
        public string TenSanPham { get; set; }
        public string MaDanhMuc { get; set; }
        public string DonViTinh { get; set; }
        public int SoLuongTon { get; set; }
        public bool TrangThai { get; set; }
    }

    public class ChiTietPhieuNhapDTO
    {
        public string MaSanPham { get; set; }
        public int SoLuongTheoChungTu { get; set; }
        public int SoLuongThucNhap { get; set; }
        public decimal DonGia { get; set; }
    }

    public class PhieuNhapDTO
    {
        public int MaPhieuNhap { get; set; }
        public DateTime NgayNhap { get; set; }
        public string MaNCC { get; set; }
        public string SoChungTu { get; set; }
        public string MaNguoiLap { get; set; }
        public string GhiChu { get; set; }
        public List<ChiTietPhieuNhapDTO> ChiTiet = new List<ChiTietPhieuNhapDTO>();
    }

    public static class Session
    {
        public static NguoiDungDTO User;
        public static string Ma { get { return User.MaNguoiDung; } }
        public static string HoTen { get { return User.HoTen; } }
        public static string VaiTro { get { return User.VaiTro; } }
    }
}
