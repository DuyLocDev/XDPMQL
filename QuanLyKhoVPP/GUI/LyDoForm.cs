using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyKhoVPP
{
    partial class LyDoForm : Form
    {
        public LyDoForm()
        {
            InitializeComponent();
        }

        public string LyDo { get { return txtLyDo.Text; } }
    }
}
