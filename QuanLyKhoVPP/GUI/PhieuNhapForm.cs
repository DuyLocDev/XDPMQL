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
    partial class PhieuNhapForm : Form
    {
        private readonly PhieuNhapBLL bll = new PhieuNhapBLL();
        private readonly DataTable lines = new DataTable();
        private int id;
        private bool editable;
        private DataRow head;

        public PhieuNhapForm(int maPhieu)
        {
            InitializeComponent();
            id = maPhieu;
            dtpNgayNhap.Value = DateTime.Today;
            lines.Columns.Add("MaSanPham");
            lines.Columns.Add("TenSanPham");
            lines.Columns.Add("SoLuongTheoChungTu", typeof(int));
            lines.Columns.Add("SoLuongThucNhap", typeof(int));
            lines.Columns.Add("DonGia", typeof(decimal));
            lines.Columns.Add("ThanhTien", typeof(decimal), "SoLuongThucNhap * DonGia");
            Ui.Try(NapDuLieu);
        }

        private void NapDuLieu()
        {
            if (id > 0)
            {
                var ds = bll.LayChiTiet(id);
                head = ds.Tables[0].Rows[0];
                foreach (DataRow r in ds.Tables[1].Rows)
                    lines.Rows.Add(r["MaSanPham"], r["TenSanPham"], r["SoLuongTheoChungTu"], r["SoLuongThucNhap"], r["DonGia"]);
            }
            editable = Session.VaiTro == "NhanVienKho" && (head == null ||
                ((string)head["MaNguoiLap"] == Session.Ma && ((string)head["TrangThai"] == "Nháp" || (string)head["TrangThai"] == "Từ chối")));

            pnlDong.Visible = btnLuu.Visible = editable;
            btnIn.Visible = id > 0;

            // Phieu chi xem: lay ca NCC da ngung giao dich
            Ui.Fill(cboNCC, editable ? new NhaCungCapBLL().DangGiaoDich() : new NhaCungCapBLL().DanhSach(null), "MaNCC", "TenNCC");
            Ui.Fill(cboSanPham, new SanPhamBLL().DangKinhDoanh(), "MaSanPham", "TenSanPham");
            dgv.DataSource = lines;
            if (head != null)
            {
                Text += " " + head["MaPhieuHienThi"];
                dtpNgayNhap.Value = (DateTime)head["NgayNhap"];
                cboNCC.SelectedValue = head["MaNCC"];
                txtSoCT.Text = Convert.ToString(head["SoChungTu"]);
                txtGhiChu.Text = Convert.ToString(head["GhiChu"]);
            }
            dtpNgayNhap.Enabled = cboNCC.Enabled = editable;
            txtSoCT.ReadOnly = txtGhiChu.ReadOnly = !editable;
            ShowTotal(head);
        }

        private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var r = ((DataRowView)dgv.Rows[e.RowIndex].DataBoundItem).Row;
            cboSanPham.SelectedValue = r["MaSanPham"];
            numSLChungTu.Value = (int)r["SoLuongTheoChungTu"];
            numSLThucNhap.Value = (int)r["SoLuongThucNhap"];
            numDonGia.Value = (decimal)r["DonGia"];
        }

        // Lam noi dong lech so luong chung tu / thuc nhap
        private void dgv_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            var row = dgv.Rows[e.RowIndex];
            var r = ((DataRowView)row.DataBoundItem).Row;
            row.DefaultCellStyle.BackColor = (int)r["SoLuongTheoChungTu"] != (int)r["SoLuongThucNhap"] ? Color.Khaki : Color.White;
        }

        private void dgv_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            Ui.FormatGrid(dgv);
        }

        private void btnThemDong_Click(object sender, EventArgs e) { Ui.Try(AddLine); }

        private void btnXoaDong_Click(object sender, EventArgs e)
        {
            if (dgv.CurrentRow == null) return;
            lines.Rows.Remove(((DataRowView)dgv.CurrentRow.DataBoundItem).Row);
            ShowTotal(head);
        }

        private void btnLuu_Click(object sender, EventArgs e) { Ui.Try(Save); }
        private void btnIn_Click(object sender, EventArgs e) { Ui.Try(PrintSlip); }
        private void btnDong_Click(object sender, EventArgs e) { Close(); }

        // In du lieu da luu trong database
        void PrintSlip()
        {
            var ds = bll.LayChiTiet(id);
            var h = ds.Tables[0].Rows[0];
            Printer.Print("PHIẾU NHẬP KHO " + h["MaPhieuHienThi"],
                new[] {
                    "Đơn vị: Đại lý văn phòng phẩm - Kho Hà Nội",
                    "Ngày nhập: " + ((DateTime)h["NgayNhap"]).ToString("dd/MM/yyyy") + "     Số chứng từ: " + h["SoChungTu"],
                    "Nhà cung cấp: " + h["TenNCC"],
                    "Địa chỉ: " + h["DiaChiNCC"] + "     Điện thoại: " + h["DienThoaiNCC"],
                    "Trạng thái: " + h["TrangThai"] + "     Ghi chú: " + h["GhiChu"]
                },
                ds.Tables[1],
                new[] { "STT", "MaSanPham", "TenSanPham", "DonViTinh", "SoLuongTheoChungTu", "SoLuongThucNhap", "DonGia", "ThanhTien" },
                new[] {
                    "Tổng tiền: " + Convert.ToDecimal(h["TongTien"]).ToString("N0") + " đ", "",
                    "Người lập phiếu            Người giao hàng            Thủ kho            Người xác nhận",
                    "", "", "Người lập: " + h["TenNguoiLap"] + "          Người xác nhận: " + h["TenNguoiXacNhan"]
                });
        }

        void ShowTotal(DataRow head)
        {
            var total = lines.Compute("SUM(ThanhTien)", "");
            lblTong.Text = "Tổng tiền: " + (total == DBNull.Value ? "0" : ((decimal)total).ToString("N0")) + " đ";
            if (head != null)
                lblTong.Text += "   |   " + head["TrangThai"] + "   |   Người lập: " + head["TenNguoiLap"]
                    + "\nNgười xử lý: " + head["TenNguoiXacNhan"] + "   " + head["LyDoTuChoi"];
        }

        void AddLine()
        {
            if (cboSanPham.SelectedValue == null) throw new Exception("Chọn sản phẩm.");
            string ma = (string)cboSanPham.SelectedValue;
            bll.KiemTraDong(new ChiTietPhieuNhapDTO { MaSanPham = ma, SoLuongTheoChungTu = (int)numSLChungTu.Value,
                SoLuongThucNhap = (int)numSLThucNhap.Value, DonGia = numDonGia.Value });
            var found = lines.Select("MaSanPham = '" + ma.Replace("'", "''") + "'");
            var r = found.Length > 0 ? found[0] : lines.NewRow();
            r["MaSanPham"] = ma;
            r["TenSanPham"] = cboSanPham.Text;
            r["SoLuongTheoChungTu"] = (int)numSLChungTu.Value;
            r["SoLuongThucNhap"] = (int)numSLThucNhap.Value;
            r["DonGia"] = numDonGia.Value;
            if (found.Length == 0) lines.Rows.Add(r);
            ShowTotal(null);
        }

        // Gom du lieu thanh DTO roi chuyen cho BLL
        void Save()
        {
            var p = new PhieuNhapDTO { MaPhieuNhap = id, NgayNhap = dtpNgayNhap.Value.Date, MaNCC = cboNCC.SelectedValue as string,
                SoChungTu = txtSoCT.Text.Trim(), MaNguoiLap = Session.Ma, GhiChu = txtGhiChu.Text.Trim() };
            foreach (DataRow r in lines.Rows)
                p.ChiTiet.Add(new ChiTietPhieuNhapDTO { MaSanPham = (string)r["MaSanPham"], SoLuongTheoChungTu = (int)r["SoLuongTheoChungTu"],
                    SoLuongThucNhap = (int)r["SoLuongThucNhap"], DonGia = (decimal)r["DonGia"] });
            id = bll.Luu(p);
            MessageBox.Show("Đã lưu phiếu.");
            Close();
        }
    }
}
