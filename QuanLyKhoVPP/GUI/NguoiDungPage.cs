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
    partial class NguoiDungPage : UserControl
    {
        private readonly NguoiDungBLL bll = new NguoiDungBLL();

        public NguoiDungPage()
        {
            InitializeComponent();
            cboVaiTro.SelectedIndex = 0;
        }

        private void TaiLai()
        {
            dgv.DataSource = bll.DanhSach(txtTim.Text);
        }

        private void LamMoi()
        {
            txtMaNguoiDung.Clear();
            txtTenDangNhap.Clear();
            txtHoTen.Clear();
            cboVaiTro.SelectedIndex = 0;
            txtMatKhau.Clear();
            chkTrangThai.Checked = true;
            txtMaNguoiDung.Enabled = txtTenDangNhap.Enabled = true;
            dgv.ClearSelection();
        }

        private void Luu(bool laThem)
        {
            bll.Luu(new NguoiDungDTO
            {
                MaNguoiDung = txtMaNguoiDung.Text.Trim(),
                TenDangNhap = Chuoi(txtTenDangNhap),
                HoTen = Chuoi(txtHoTen),
                VaiTro = cboVaiTro.Text,
                MatKhau = txtMatKhau.Text,
                TrangThai = chkTrangThai.Checked
            }, laThem);
            TaiLai();
            LamMoi();
        }

        private void NguoiDungPage_VisibleChanged(object sender, EventArgs e)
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
                txtMaNguoiDung.Text = Convert.ToString(r["MaNguoiDung"]);
                txtTenDangNhap.Text = Convert.ToString(r["TenDangNhap"]);
                txtHoTen.Text = Convert.ToString(r["HoTen"]);
                cboVaiTro.Text = Convert.ToString(r["VaiTro"]);
                chkTrangThai.Checked = (bool)r["TrangThai"];
                txtMaNguoiDung.Enabled = txtTenDangNhap.Enabled = false;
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

        private static string Chuoi(TextBox t)
        {
            return t.Text.Trim() == "" ? null : t.Text.Trim();
        }

    }
}
