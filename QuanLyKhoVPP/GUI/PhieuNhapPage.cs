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
    partial class PhieuNhapPage : UserControl
    {
        private readonly PhieuNhapBLL bll = new PhieuNhapBLL();
        private bool isStaff;

        // mode: "mine" = phieu cua toi, "review" = xem xet phieu, "search" = tra cuu
        public PhieuNhapPage(string mode)
        {
            InitializeComponent();
            isStaff = Session.VaiTro == "NhanVienKho";
            dtpTu.Value = new DateTime(DateTime.Today.Year, 1, 1);
            cboTrangThai.SelectedIndex = mode == "review" ? 2 : 0;
            cboTrangThai.Enabled = mode != "review";
            if (mode == "mine") btnXem.Text = "Xem / Sửa / In";
            btnLapPhieu.Visible = btnGuiDuyet.Visible = btnHuy.Visible = mode == "mine";
            btnXacNhan.Visible = btnTuChoi.Visible = mode == "review";
        }

        private void TaiLai()
        {
            var table = bll.TimKiem(dtpTu.Value.Date, dtpDen.Value.Date, txtSoCT.Text,
                cboTrangThai.SelectedIndex == 0 ? null : cboTrangThai.Text, isStaff ? Session.Ma : null);
            var filter = new List<string>();
            if (!isStaff && cboTrangThai.SelectedIndex == 0) filter.Add("TrangThai <> 'Nháp' AND TrangThai <> 'Đã hủy'");
            var key = new string(txtMaPhieu.Text.Where(char.IsLetterOrDigit).ToArray());
            if (key != "") filter.Add("MaPhieuHienThi LIKE '%" + key + "%'");
            table.DefaultView.RowFilter = string.Join(" AND ", filter);
            dgv.DataSource = table;
            foreach (var c in new[] { "MaPhieuNhap", "MaNCC", "MaNguoiLap", "NguoiXacNhan" })
                if (dgv.Columns.Contains(c)) dgv.Columns[c].Visible = false;
            if (dgv.Columns.Contains("TrangThai")) dgv.Columns["TrangThai"].DisplayIndex = 2;
        }

        private int PhieuDangChon()
        {
            if (dgv.CurrentRow == null) throw new Exception("Hãy chọn một phiếu.");
            return (int)((DataRowView)dgv.CurrentRow.DataBoundItem)["MaPhieuNhap"];
        }

        private void MoPhieu(int id)
        {
            using (var f = new PhieuNhapForm(id)) f.ShowDialog();
            TaiLai();
        }

        private void ChuyenTrangThai(Action<int, string> thaoTac, string cauHoi)
        {
            int id = PhieuDangChon();
            if (!Ui.Confirm(cauHoi)) return;
            thaoTac(id, Session.Ma);
            TaiLai();
        }

        private void TuChoi()
        {
            int id = PhieuDangChon();
            using (var f = new LyDoForm())
            {
                if (f.ShowDialog() != DialogResult.OK) return;
                bll.TuChoi(id, Session.Ma, f.LyDo);
            }
            TaiLai();
        }

        private void PhieuNhapPage_VisibleChanged(object sender, EventArgs e)
        {
            if (Visible) Ui.Try(TaiLai);
        }

        private void dgv_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) Ui.Try(() => MoPhieu(PhieuDangChon()));
        }

        private void dgv_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            Ui.FormatGrid(dgv);
        }

        private void btnTim_Click(object sender, EventArgs e) { Ui.Try(TaiLai); }
        private void btnXem_Click(object sender, EventArgs e) { Ui.Try(() => MoPhieu(PhieuDangChon())); }
        private void btnLapPhieu_Click(object sender, EventArgs e) { Ui.Try(() => MoPhieu(0)); }
        private void btnGuiDuyet_Click(object sender, EventArgs e) { Ui.Try(() => ChuyenTrangThai(bll.GuiDuyet, "Gửi duyệt phiếu này?")); }
        private void btnHuy_Click(object sender, EventArgs e) { Ui.Try(() => ChuyenTrangThai(bll.Huy, "Hủy phiếu này?")); }
        private void btnXacNhan_Click(object sender, EventArgs e) { Ui.Try(() => ChuyenTrangThai(bll.XacNhan, "Xác nhận phiếu và cộng tồn kho?")); }
        private void btnTuChoi_Click(object sender, EventArgs e) { Ui.Try(TuChoi); }
    }
}
