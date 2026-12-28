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
    partial class SanPhamPage : UserControl
    {
        private readonly SanPhamBLL bll = new SanPhamBLL();

        public SanPhamPage()
        {
            InitializeComponent();
        }

        private void TaiLai()
        {
            dgv.DataSource = bll.DanhSach(txtTim.Text);
        }

        private void LamMoi()
        {
            txtMaSanPham.Clear();
            txtTenSanPham.Clear();
            txtDonViTinh.Clear();
            numSoLuongTon.Value = 0;
            chkTrangThai.Checked = true;
            txtMaSanPham.Enabled = numSoLuongTon.Enabled = true;
            dgv.ClearSelection();
        }

        private void Luu(bool laThem)
        {
            bll.Luu(new SanPhamDTO
            {
                MaSanPham = txtMaSanPham.Text.Trim(),
                TenSanPham = Chuoi(txtTenSanPham),
                MaDanhMuc = cboMaDanhMuc.SelectedValue as string,
                DonViTinh = Chuoi(txtDonViTinh),
                SoLuongTon = (int)numSoLuongTon.Value,
                TrangThai = chkTrangThai.Checked
            }, laThem);
            TaiLai();
            LamMoi();
        }

        private void SanPhamPage_VisibleChanged(object sender, EventArgs e)
        {
            if (!Visible) return;
            Ui.Try(() =>
            {
                TaiLai();
            Ui.Fill(cboMaDanhMuc, new DanhMucBLL().DanhSach(null), "MaDanhMuc", "TenDanhMuc");
            });
        }

        private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            Ui.Try(() =>
            {
                DataRow r = ((DataRowView)dgv.Rows[e.RowIndex].DataBoundItem).Row;
                txtMaSanPham.Text = Convert.ToString(r["MaSanPham"]);
                txtTenSanPham.Text = Convert.ToString(r["TenSanPham"]);
                cboMaDanhMuc.SelectedValue = r["MaDanhMuc"];
                txtDonViTinh.Text = Convert.ToString(r["DonViTinh"]);
                numSoLuongTon.Value = Convert.ToDecimal(r["SoLuongTon"]);
                chkTrangThai.Checked = (bool)r["TrangThai"];
                txtMaSanPham.Enabled = numSoLuongTon.Enabled = false;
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
                if (txtMaSanPham.Enabled) throw new Exception("Hãy chọn một dòng trên lưới.");
                if (!Ui.Confirm("Xóa " + txtMaSanPham.Text + "? (Nếu đã phát sinh dữ liệu sẽ chuyển sang ngừng hoạt động)")) return;
                bll.Xoa(txtMaSanPham.Text);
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
