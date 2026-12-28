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
    partial class DanhMucPage : UserControl
    {
        private readonly DanhMucBLL bll = new DanhMucBLL();

        public DanhMucPage()
        {
            InitializeComponent();
        }

        private void TaiLai()
        {
            dgv.DataSource = bll.DanhSach(txtTim.Text);
        }

        private void LamMoi()
        {
            txtMaDanhMuc.Clear();
            txtTenDanhMuc.Clear();
            txtMoTa.Clear();
            chkTrangThai.Checked = true;
            txtMaDanhMuc.Enabled = true;
            dgv.ClearSelection();
        }

        private void Luu(bool laThem)
        {
            bll.Luu(new DanhMucDTO
            {
                MaDanhMuc = txtMaDanhMuc.Text.Trim(),
                TenDanhMuc = Chuoi(txtTenDanhMuc),
                MoTa = Chuoi(txtMoTa),
                TrangThai = chkTrangThai.Checked
            }, laThem);
            TaiLai();
            LamMoi();
        }

        private void DanhMucPage_VisibleChanged(object sender, EventArgs e)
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
                txtMaDanhMuc.Text = Convert.ToString(r["MaDanhMuc"]);
                txtTenDanhMuc.Text = Convert.ToString(r["TenDanhMuc"]);
                txtMoTa.Text = Convert.ToString(r["MoTa"]);
                chkTrangThai.Checked = (bool)r["TrangThai"];
                txtMaDanhMuc.Enabled = false;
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
                if (txtMaDanhMuc.Enabled) throw new Exception("Hãy chọn một dòng trên lưới.");
                if (!Ui.Confirm("Xóa " + txtMaDanhMuc.Text + "? (Nếu đã phát sinh dữ liệu sẽ chuyển sang ngừng hoạt động)")) return;
                bll.Xoa(txtMaDanhMuc.Text);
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
