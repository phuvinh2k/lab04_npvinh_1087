namespace QuanLySinhVien.sql
{
    partial class FormThemKhoa
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTenKhoa;
        private TextBox txtTenKhoa;
        private Button btnLuu;
        private Button btnHuy;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTenKhoa = new Label();
            txtTenKhoa = new TextBox();
            btnLuu = new Button();
            btnHuy = new Button();
            SuspendLayout();

            lblTenKhoa.AutoSize = true;
            lblTenKhoa.Location = new Point(20, 22);
            lblTenKhoa.Name = "lblTenKhoa";
            lblTenKhoa.Size = new Size(66, 15);
            lblTenKhoa.Text = "Tên Khoa:";

            txtTenKhoa.Location = new Point(20, 45);
            txtTenKhoa.Name = "txtTenKhoa";
            txtTenKhoa.Size = new Size(290, 23);

            btnLuu.BackColor = Color.FromArgb(16, 185, 129);
            btnLuu.ForeColor = Color.White;
            btnLuu.Location = new Point(120, 88);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(90, 32);
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = false;
            btnLuu.Click += btnLuu_Click;

            btnHuy.Location = new Point(220, 88);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(90, 32);
            btnHuy.Text = "Hủy";
            btnHuy.Click += btnHuy_Click;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(334, 141);
            Controls.Add(btnHuy);
            Controls.Add(btnLuu);
            Controls.Add(txtTenKhoa);
            Controls.Add(lblTenKhoa);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormThemKhoa";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Thêm Khoa Mới";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}