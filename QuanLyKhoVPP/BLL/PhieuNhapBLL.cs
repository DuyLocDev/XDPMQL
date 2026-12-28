using System;
using System.Data;
using QuanLyKhoVPP.DAL;
using QuanLyKhoVPP.DTO;

namespace QuanLyKhoVPP.BLL
{
    public class PhieuNhapBLL
    {
        readonly PhieuNhapDAL dal = new PhieuNhapDAL();

        public DataTable TimKiem(DateTime tu, DateTime den, string soChungTu, string trangThai, string nguoiLap)
        {
            if (tu > den) throw new Exception("Từ ngày phải nhỏ hơn hoặc bằng đến ngày.");
            return dal.TimKiem(tu, den, Check.Keyword(soChungTu), trangThai, nguoiLap);
        }

        public DataSet LayChiTiet(int ma) { return dal.LayChiTiet(ma); }

        public int Luu(PhieuNhapDTO p)
        {
            Check.Required(p.MaNCC, "Nhà cung cấp");
            if (p.ChiTiet.Count == 0) throw new Exception("Phiếu phải có ít nhất 1 sản phẩm.");
            foreach (var d in p.ChiTiet) KiemTraDong(d);
            return dal.Luu(p);
        }

        public void KiemTraDong(ChiTietPhieuNhapDTO d)
        {
            Check.Required(d.MaSanPham, "Sản phẩm");
            if (d.SoLuongThucNhap <= 0) throw new Exception("Số lượng thực nhập phải lớn hơn 0.");
            if (d.SoLuongTheoChungTu < 0 || d.DonGia < 0) throw new Exception("Số lượng và đơn giá không được âm.");
        }

        public void GuiDuyet(int ma, string nguoiDung) { dal.ChuyenTrangThai("usp_PhieuNhap_GuiDuyet", ma, nguoiDung); }
        public void Huy(int ma, string nguoiDung) { dal.ChuyenTrangThai("usp_PhieuNhap_Huy", ma, nguoiDung); }
        public void XacNhan(int ma, string nguoiDung) { dal.ChuyenTrangThai("usp_PhieuNhap_XacNhan", ma, nguoiDung); }
        public void TuChoi(int ma, string nguoiDung, string lyDo)
        {
            Check.Required(lyDo, "Lý do từ chối");
            dal.TuChoi(ma, nguoiDung, lyDo.Trim());
        }
    }

    public class BaoCaoBLL
    {
        readonly BaoCaoDAL dal = new BaoCaoDAL();
        static readonly string[] Procs = { null, "usp_ThongKe_TheoDanhMuc", "usp_ThongKe_TheoNhaCungCap", "usp_ThongKe_TheoThang" };

        // loai: 0 = chi tiet, 1 = theo nhom hang, 2 = theo NCC, 3 = theo thang
        public DataTable Xem(int loai, DateTime tu, DateTime den, string ncc, string nhom, string sanPham)
        {
            if (tu > den) throw new Exception("Từ ngày phải nhỏ hơn hoặc bằng đến ngày.");
            return loai == 0 ? dal.ChiTiet(tu, den, ncc, nhom, sanPham) : dal.ThongKe(Procs[loai], tu, den);
        }

        public decimal TongGiaTri(DataTable t)
        {
            string column = t.Columns.Contains("ThanhTien") ? "ThanhTien" : "TongGiaTriNhap";
            decimal sum = 0;
            foreach (DataRow r in t.Rows) sum += Convert.ToDecimal(r[column]);
            return sum;
        }
    }
}
