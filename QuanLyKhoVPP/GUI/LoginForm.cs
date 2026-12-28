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
    partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            Ui.Try(() =>
            {
                Session.User = new NguoiDungBLL().DangNhap(txtTen.Text, txtMatKhau.Text);
                DialogResult = DialogResult.OK;
            });
        }
    }
}
