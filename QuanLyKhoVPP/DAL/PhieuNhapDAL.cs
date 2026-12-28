using System;
using System.Data;
using QuanLyKhoVPP.DTO;

namespace QuanLyKhoVPP.DAL
{
    public class PhieuNhapDAL
    {
        public DataTable TimKiem(DateTime tu, DateTime den, string soChungTu, string trangThai, string nguoiLap)
        {
            return DbHelper.Table("usp_PhieuNhap_TimKiem", "@TuNgay", tu, "@DenNgay", den,
                "@SoChungTu", soChungTu, "@TrangThai", trangThai, "@MaNguoiLap", nguoiLap);
        }

        public DataSet LayChiTiet(int ma) { return DbHelper.Query("usp_PhieuNhap_LayChiTiet", "@MaPhieuNhap", ma); }

        public void ChuyenTrangThai(string proc, int ma, string nguoiDung)
        {
            DbHelper.Exec(proc, "@MaPhieuNhap", ma, "@MaNguoiDung", nguoiDung);
        }

        public void TuChoi(int ma, string nguoiDung, string lyDo)
        {
            DbHelper.Exec("usp_PhieuNhap_TuChoi", "@MaPhieuNhap", ma, "@MaNguoiDung", nguoiDung, "@LyDo", lyDo);
        }

        // Luu Master-Detail trong cung 1 transaction; tra ve ma phieu
        public int Luu(PhieuNhapDTO p)
        {
            using (var cn = DbHelper.Open())
            using (var tx = cn.BeginTransaction())
            {
                int ma = p.MaPhieuNhap;
                var cmd = DbHelper.Command(cn, tx, ma == 0 ? "usp_PhieuNhap_Them" : "usp_PhieuNhap_Sua",
                    "@NgayNhap", p.NgayNhap, "@MaNCC", p.MaNCC, "@SoChungTu", p.SoChungTu,
                    "@MaNguoiLap", p.MaNguoiLap, "@GhiChu", p.GhiChu);
                if (ma == 0)
                {
                    var output = cmd.Parameters.Add("@MaPhieuNhap", SqlDbType.Int);
                    output.Direction = ParameterDirection.Output;
                    cmd.ExecuteNonQuery();
                    ma = (int)output.Value;
                }
                else
                {
                    cmd.Parameters.AddWithValue("@MaPhieuNhap", ma);
                    cmd.ExecuteNonQuery();
                    DbHelper.Command(cn, tx, "usp_ChiTietPhieuNhap_XoaTheoPhieu", "@MaPhieuNhap", ma).ExecuteNonQuery();
                }
                foreach (var d in p.ChiTiet)
                    DbHelper.Command(cn, tx, "usp_ChiTietPhieuNhap_Them", "@MaPhieuNhap", ma, "@MaSanPham", d.MaSanPham,
                        "@SoLuongTheoChungTu", d.SoLuongTheoChungTu, "@SoLuongThucNhap", d.SoLuongThucNhap,
                        "@DonGia", d.DonGia).ExecuteNonQuery();
                tx.Commit();
                return ma;
            }
        }
    }

    public class BaoCaoDAL
    {
        public DataTable ChiTiet(DateTime tu, DateTime den, string ncc, string nhom, string sanPham)
        {
            return DbHelper.Table("usp_BaoCao_NhapKhoTheoKy", "@TuNgay", tu, "@DenNgay", den,
                "@MaNCC", ncc, "@MaDanhMuc", nhom, "@MaSanPham", sanPham);
        }

        public DataTable ThongKe(string proc, DateTime tu, DateTime den) { return DbHelper.Table(proc, "@TuNgay", tu, "@DenNgay", den); }
    }
}
