namespace QuanLyKhoVPP
{
    partial class LyDoForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.txtLyDo = new System.Windows.Forms.TextBox();
            this.btnTuChoi = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // txtLyDo
            this.txtLyDo.Name = "txtLyDo";
            this.txtLyDo.Multiline = true;
            this.txtLyDo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtLyDo.MaxLength = 255;
            // btnTuChoi
            this.btnTuChoi.Name = "btnTuChoi";
            this.btnTuChoi.Text = "Từ chối phiếu";
            this.btnTuChoi.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnTuChoi.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnTuChoi.AutoSize = true;
            this.btnTuChoi.Size = new System.Drawing.Size(90, 28);
            // LyDoForm
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Controls.Add(this.txtLyDo);
            this.Controls.Add(this.btnTuChoi);
            this.Name = "LyDoForm";
            this.ClientSize = new System.Drawing.Size(400, 130);
            this.Text = "Lý do từ chối";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TextBox txtLyDo;
        private System.Windows.Forms.Button btnTuChoi;
    }
}
