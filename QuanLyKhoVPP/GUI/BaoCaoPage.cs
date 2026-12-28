using QuanLyKhoVPP.BLL;
using QuanLyKhoVPP.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyKhoVPP
{
    partial class BaoCaoPage : UserControl
    {
        // historyOnly: chi tra cuu lich su nhap (nhan vien kho)
        public BaoCaoPage(bool historyOnly)
        {
            InitializeComponent();
            dtpTu.Value = new DateTime(DateTime.Today.Year, 1, 1);
            cboLoai.SelectedIndex = 0;
            cboLoai.Enabled = !historyOnly;
        }

        private void BaoCaoPage_VisibleChanged(object sender, EventArgs e)
        {
            if (!Visible) return;
            Ui.Try(() =>
            {
                Ui.Fill(cboNCC, new NhaCungCapBLL().DanhSach(null), "MaNCC", "TenNCC", "(Tất cả)");
                Ui.Fill(cboNhom, new DanhMucBLL().DanhSach(null), "MaDanhMuc", "TenDanhMuc", "(Tất cả)");
                Ui.Fill(cboSanPham, new SanPhamBLL().DanhSach(null), "MaSanPham", "TenSanPham", "(Tất cả)");
            });
        }

        private void cboLoai_SelectedIndexChanged(object sender, EventArgs e)
        {
            cboNCC.Enabled = cboNhom.Enabled = cboSanPham.Enabled = cboLoai.SelectedIndex == 0;
        }

        private void Xem()
        {
            var bll = new BaoCaoBLL();
            var t = bll.Xem(cboLoai.SelectedIndex, dtpTu.Value.Date, dtpDen.Value.Date,
                cboNCC.SelectedValue as string, cboNhom.SelectedValue as string, cboSanPham.SelectedValue as string);
            dgv.DataSource = t;
            lblTong.Text = "Tổng giá trị: " + bll.TongGiaTri(t).ToString("N0") + " đ";
        }

        private void InBaoCao()
        {
            var t = dgv.DataSource as DataTable;
            if (t == null) throw new Exception("Bấm Xem trước khi in.");
            var boQua = new List<string> { "SoLuongTheoChungTu", "ChenhLechSoLuong", "Nam", "Thang" };
            if (cboLoai.SelectedIndex == 0) boQua.AddRange(new[] { "MaPhieuNhap", "TenDanhMuc" });
            var cot = t.Columns.Cast<DataColumn>().Select(c => c.ColumnName).Where(c => !boQua.Contains(c)).ToArray();
            Printer.Print("BÁO CÁO NHẬP KHO",
                new[] { "Từ ngày " + dtpTu.Value.ToString("dd/MM/yyyy") + " đến ngày " + dtpDen.Value.ToString("dd/MM/yyyy") },
                t, cot, new[] { lblTong.Text });
        }

        private void dgv_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            Ui.FormatGrid(dgv);
        }

        private void btnXem_Click(object sender, EventArgs e) { Ui.Try(Xem); }
        private void btnExcel_Click(object sender, EventArgs e) { Ui.Try(() => Ui.ExportExcel(dgv)); }
        private void btnIn_Click(object sender, EventArgs e) { Ui.Try(InBaoCao); }
    }
}
