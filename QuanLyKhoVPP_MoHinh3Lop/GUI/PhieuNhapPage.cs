using QuanLyKhoVPP.BLL;
using QuanLyKhoVPP.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyKhoVPP
{
    class PhieuNhapPage : UserControl
    {
        readonly PhieuNhapBLL bll = new PhieuNhapBLL();
        readonly DataGridView grid = Ui.Grid();
        readonly DateTimePicker from = Ui.Date(new DateTime(DateTime.Today.Year, 1, 1));
        readonly DateTimePicker to = Ui.Date(DateTime.Today);
        readonly ComboBox status = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 110 };
        readonly TextBox number = new TextBox { Width = 100 };
        readonly bool isStaff = Session.VaiTro == "NhanVienKho";

        readonly TextBox code = new TextBox { Width = 90 };

        // mode: "mine" = phieu cua toi, "review" = xem xet phieu, "search" = tra cuu
        public PhieuNhapPage(string mode)
        {
            Dock = DockStyle.Fill;
            status.Items.AddRange(new object[] { "(Tất cả)", "Nháp", "Chờ duyệt", "Đã xác nhận", "Từ chối", "Đã hủy" });
            status.SelectedIndex = mode == "review" ? 2 : 0;
            status.Enabled = mode != "review";
            var filter = Ui.Bar();
            Ui.Add(filter, "Mã phiếu", code);
            Ui.Add(filter, "Từ", from);
            Ui.Add(filter, "Đến", to);
            Ui.Add(filter, "Trạng thái", status);
            Ui.Add(filter, "Số CT", number);
            Ui.Button(filter, "Tìm", Reload);

            var actions = Ui.Bar();
            Ui.Button(actions, mode == "mine" ? "Xem / Sửa / In" : "Xem / In", () => Edit(Selected()));
            if (mode == "mine")
            {
                Ui.Button(actions, "Lập phiếu mới", () => Edit(0));
                Ui.Button(actions, "Gửi duyệt", () => Change(bll.GuiDuyet, "Gửi duyệt phiếu này?"));
                Ui.Button(actions, "Hủy phiếu", () => Change(bll.Huy, "Hủy phiếu này?"));
            }
            if (mode == "review")
            {
                Ui.Button(actions, "Xác nhận nhập kho", () => Change(bll.XacNhan, "Xác nhận phiếu và cộng tồn kho?"));
                Ui.Button(actions, "Từ chối", Reject);
            }
            Controls.Add(grid);
            Controls.Add(actions);
            Controls.Add(filter);
            grid.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) Ui.Try(() => Edit(Selected())); };
            VisibleChanged += (s, e) => { if (Visible) Ui.Try(Reload); };
        }

        void Reload()
        {
            var table = bll.TimKiem(from.Value.Date, to.Value.Date, number.Text,
                status.SelectedIndex == 0 ? null : status.Text, isStaff ? Session.Ma : null);
            var filter = new List<string>();
            if (!isStaff && status.SelectedIndex == 0) filter.Add("TrangThai <> 'Nháp' AND TrangThai <> 'Đã hủy'");
            var key = new string(code.Text.Where(char.IsLetterOrDigit).ToArray());
            if (key != "") filter.Add("MaPhieuHienThi LIKE '%" + key + "%'");
            table.DefaultView.RowFilter = string.Join(" AND ", filter);
            grid.DataSource = table;
            foreach (var c in new[] { "MaPhieuNhap", "MaNCC", "MaNguoiLap", "NguoiXacNhan" })
                if (grid.Columns.Contains(c)) grid.Columns[c].Visible = false;
            if (grid.Columns.Contains("TrangThai")) grid.Columns["TrangThai"].DisplayIndex = 2;
        }

        int Selected()
        {
            if (grid.CurrentRow == null) throw new Exception("Hãy chọn một phiếu.");
            return (int)((DataRowView)grid.CurrentRow.DataBoundItem)["MaPhieuNhap"];
        }

        void Edit(int id)
        {
            using (var f = new PhieuNhapForm(id)) f.ShowDialog();
            Reload();
        }

        void Change(Action<int, string> action, string question)
        {
            int id = Selected();
            if (!Ui.Confirm(question)) return;
            action(id, Session.Ma);
            Reload();
        }

        void Reject()
        {
            int id = Selected();
            using (var f = new Form { Text = "Lý do từ chối", ClientSize = new Size(400, 130), StartPosition = FormStartPosition.CenterParent })
            {
                var text = new TextBox { Multiline = true, Dock = DockStyle.Fill, MaxLength = 255 };
                var ok = new Button { Text = "Từ chối phiếu", Dock = DockStyle.Bottom, DialogResult = DialogResult.OK };
                f.Controls.Add(text);
                f.Controls.Add(ok);
                if (f.ShowDialog() != DialogResult.OK) return;
                bll.TuChoi(id, Session.Ma, text.Text);
            }
            Reload();
        }
    }
}
