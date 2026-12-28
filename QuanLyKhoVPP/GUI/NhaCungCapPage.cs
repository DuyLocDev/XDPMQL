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
    partial class NhaCungCapPage : UserControl
    {
        private readonly NhaCungCapBLL bll = new NhaCungCapBLL();

        public NhaCungCapPage()
        {
            InitializeComponent();
        }

        private void TaiLai()
        {
            dgv.DataSource = bll.DanhSach(txtTim.Text);
        }

        private void LamMoi()
        {
            txtMaNCC.Clear();
            txtTenNCC.Clear();
            txtDiaChi.Clear();
            txtSoDienThoai.Clear();
            txtEmail.Clear();
            txtNguoiLienHe.Clear();
            chkTrangThai.Checked = true;
            txtMaNCC.Enabled = true;
            dgv.ClearSelection();
        }

        private void Luu(bool laThem)
        {
            bll.Luu(new NhaCungCapDTO
            {
                MaNCC = txtMaNCC.Text.Trim(),
                TenNCC = Chuoi(txtTenNCC),
                DiaChi = Chuoi(txtDiaChi),
                SoDienThoai = Chuoi(txtSoDienThoai),
                Email = Chuoi(txtEmail),
                NguoiLienHe = Chuoi(txtNguoiLienHe),
                TrangThai = chkTrangThai.Checked
            }, laThem);
            TaiLai();
            LamMoi();
        }

        private void NhaCungCapPage_VisibleChanged(object sender, EventArgs e)
        {
            if (!Visible) return;
            Ui.Try(() =>
            {
                TaiLai();
            });
        }

        private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            Ui.Try(() =>
            {
                DataRow r = ((DataRowView)dgv.Rows[e.RowIndex].DataBoundItem).Row;
                txtMaNCC.Text = Convert.ToString(r["MaNCC"]);
                txtTenNCC.Text = Convert.ToString(r["TenNCC"]);
                txtDiaChi.Text = Convert.ToString(r["DiaChi"]);
                txtSoDienThoai.Text = Convert.ToString(r["SoDienThoai"]);
                txtEmail.Text = Convert.ToString(r["Email"]);
                txtNguoiLienHe.Text = Convert.ToString(r["NguoiLienHe"]);
                chkTrangThai.Checked = (bool)r["TrangThai"];
                txtMaNCC.Enabled = false;
            });
        }

        private void dgv_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            Ui.FormatGrid(dgv);
        }

        private void btnTim_Click(object sender, EventArgs e) { Ui.Try(TaiLai); }
        private void btnLamMoi_Click(object sender, EventArgs e) { LamMoi(); }
        private void btnThem_Click(object sender, EventArgs e) { Ui.Try(() => Luu(true)); }
        private void btnSua_Click(object sender, EventArgs e) { Ui.Try(() => Luu(false)); }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            Ui.Try(() =>
            {
                if (txtMaNCC.Enabled) throw new Exception("Hãy chọn một dòng trên lưới.");
                if (!Ui.Confirm("Xóa " + txtMaNCC.Text + "? (Nếu đã phát sinh dữ liệu sẽ chuyển sang ngừng hoạt động)")) return;
                bll.Xoa(txtMaNCC.Text);
                TaiLai();
                LamMoi();
            });
        }

        private static string Chuoi(TextBox t)
        {
            return t.Text.Trim() == "" ? null : t.Text.Trim();
        }

    }
}
