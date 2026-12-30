namespace QuanLySinhVien.sql
{
    partial class FormChinh
    {
        private System.ComponentModel.IContainer components = null;
        private GroupBox grpThongTin;
        private Label lblMaSV;
        private TextBox txtMaSV;
        private Label lblHoTen;
        private TextBox txtHoTen;
        private Label lblNgaySinh;
        private DateTimePicker dtpNgaySinh;
        private Label lblGioiTinh;
        private RadioButton rdoNam;
        private RadioButton rdoNu;
        private Label lblKhoa;
        private ComboBox cboKhoa;
        private Button btnThemKhoa;
        private Button btnXoaKhoa;
        private Label lblDiemTB;
        private TextBox txtDiemTB;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnLamMoi;
        private DataGridView dgvSinhVien;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblTrangThai;
        private ToolStripStatusLabel lblTongSo;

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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormChinh));
            grpThongTin = new GroupBox();
            btnLamMoi = new Button();
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            txtDiemTB = new TextBox();
            lblDiemTB = new Label();
            btnXoaKhoa = new Button();
            btnThemKhoa = new Button();
            cboKhoa = new ComboBox();
            lblKhoa = new Label();
            rdoNu = new RadioButton();
            rdoNam = new RadioButton();
            lblGioiTinh = new Label();
            dtpNgaySinh = new DateTimePicker();
            lblNgaySinh = new Label();
            txtHoTen = new TextBox();
            lblHoTen = new Label();
            txtMaSV = new TextBox();
            lblMaSV = new Label();
            dgvSinhVien = new DataGridView();
            statusStrip1 = new StatusStrip();
            lblTrangThai = new ToolStripStatusLabel();
            lblTongSo = new ToolStripStatusLabel();
            grpThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).BeginInit();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // grpThongTin
            // 
            grpThongTin.Controls.Add(btnLamMoi);
            grpThongTin.Controls.Add(btnXoa);
            grpThongTin.Controls.Add(btnSua);
            grpThongTin.Controls.Add(btnThem);
            grpThongTin.Controls.Add(txtDiemTB);
            grpThongTin.Controls.Add(lblDiemTB);
            grpThongTin.Controls.Add(btnXoaKhoa);
            grpThongTin.Controls.Add(btnThemKhoa);
            grpThongTin.Controls.Add(cboKhoa);
            grpThongTin.Controls.Add(lblKhoa);
            grpThongTin.Controls.Add(rdoNu);
            grpThongTin.Controls.Add(rdoNam);
            grpThongTin.Controls.Add(lblGioiTinh);
            grpThongTin.Controls.Add(dtpNgaySinh);
            grpThongTin.Controls.Add(lblNgaySinh);
            grpThongTin.Controls.Add(txtHoTen);
            grpThongTin.Controls.Add(lblHoTen);
            grpThongTin.Controls.Add(txtMaSV);
            grpThongTin.Controls.Add(lblMaSV);
            grpThongTin.Location = new Point(11, 12);
            grpThongTin.Margin = new Padding(4, 5, 4, 5);
            grpThongTin.Name = "grpThongTin";
            grpThongTin.Padding = new Padding(4, 5, 4, 5);
            grpThongTin.Size = new Size(260, 486);
            grpThongTin.TabIndex = 0;
            grpThongTin.TabStop = false;
            grpThongTin.Text = "Thông Tin SV";
            // 
            // btnLamMoi
            // 
            btnLamMoi.Location = new Point(133, 440);
            btnLamMoi.Margin = new Padding(4, 5, 4, 5);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(113, 34);
            btnLamMoi.TabIndex = 0;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.FromArgb(220, 38, 38);
            btnXoa.ForeColor = Color.White;
            btnXoa.Location = new Point(13, 440);
            btnXoa.Margin = new Padding(4, 5, 4, 5);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(113, 34);
            btnXoa.TabIndex = 1;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnSua
            // 
            btnSua.BackColor = Color.FromArgb(37, 99, 235);
            btnSua.ForeColor = Color.White;
            btnSua.Location = new Point(133, 400);
            btnSua.Margin = new Padding(4, 5, 4, 5);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(113, 37);
            btnSua.TabIndex = 2;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Click += btnSua_Click;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.FromArgb(16, 185, 129);
            btnThem.ForeColor = Color.White;
            btnThem.Location = new Point(13, 400);
            btnThem.Margin = new Padding(4, 5, 4, 5);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(113, 37);
            btnThem.TabIndex = 3;
            btnThem.Text = "+ Thêm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // txtDiemTB
            // 
            txtDiemTB.Location = new Point(13, 360);
            txtDiemTB.Margin = new Padding(4, 5, 4, 5);
            txtDiemTB.Name = "txtDiemTB";
            txtDiemTB.Size = new Size(95, 27);
            txtDiemTB.TabIndex = 4;
            // 
            // lblDiemTB
            // 
            lblDiemTB.AutoSize = true;
            lblDiemTB.Location = new Point(13, 337);
            lblDiemTB.Margin = new Padding(4, 0, 4, 0);
            lblDiemTB.Name = "lblDiemTB";
            lblDiemTB.Size = new Size(69, 20);
            lblDiemTB.TabIndex = 5;
            lblDiemTB.Text = "Điểm TB:";
            // 
            // btnXoaKhoa
            // 
            btnXoaKhoa.BackColor = Color.FromArgb(220, 38, 38);
            btnXoaKhoa.ForeColor = Color.White;
            btnXoaKhoa.Location = new Point(217, 297);
            btnXoaKhoa.Margin = new Padding(4, 5, 4, 5);
            btnXoaKhoa.Name = "btnXoaKhoa";
            btnXoaKhoa.Size = new Size(29, 34);
            btnXoaKhoa.TabIndex = 6;
            btnXoaKhoa.Text = "-";
            btnXoaKhoa.UseVisualStyleBackColor = false;
            btnXoaKhoa.Click += btnXoaKhoa_Click;
            // 
            // btnThemKhoa
            // 
            btnThemKhoa.BackColor = Color.FromArgb(245, 158, 11);
            btnThemKhoa.ForeColor = Color.White;
            btnThemKhoa.Location = new Point(183, 297);
            btnThemKhoa.Margin = new Padding(4, 5, 4, 5);
            btnThemKhoa.Name = "btnThemKhoa";
            btnThemKhoa.Size = new Size(29, 34);
            btnThemKhoa.TabIndex = 7;
            btnThemKhoa.Text = "+";
            btnThemKhoa.UseVisualStyleBackColor = false;
            btnThemKhoa.Click += btnThemKhoa_Click;
            // 
            // cboKhoa
            // 
            cboKhoa.DropDownStyle = ComboBoxStyle.DropDownList;
            cboKhoa.FormattingEnabled = true;
            cboKhoa.Location = new Point(13, 298);
            cboKhoa.Margin = new Padding(4, 5, 4, 5);
            cboKhoa.Name = "cboKhoa";
            cboKhoa.Size = new Size(163, 28);
            cboKhoa.TabIndex = 8;
            // 
            // lblKhoa
            // 
            lblKhoa.AutoSize = true;
            lblKhoa.Location = new Point(13, 274);
            lblKhoa.Margin = new Padding(4, 0, 4, 0);
            lblKhoa.Name = "lblKhoa";
            lblKhoa.Size = new Size(46, 20);
            lblKhoa.TabIndex = 9;
            lblKhoa.Text = "Khoa:";
            // 
            // rdoNu
            // 
            rdoNu.AutoSize = true;
            rdoNu.Location = new Point(83, 238);
            rdoNu.Margin = new Padding(4, 5, 4, 5);
            rdoNu.Name = "rdoNu";
            rdoNu.Size = new Size(50, 24);
            rdoNu.TabIndex = 10;
            rdoNu.Text = "Nữ";
            // 
            // rdoNam
            // 
            rdoNam.AutoSize = true;
            rdoNam.Checked = true;
            rdoNam.Location = new Point(13, 238);
            rdoNam.Margin = new Padding(4, 5, 4, 5);
            rdoNam.Name = "rdoNam";
            rdoNam.Size = new Size(62, 24);
            rdoNam.TabIndex = 11;
            rdoNam.TabStop = true;
            rdoNam.Text = "Nam";
            // 
            // lblGioiTinh
            // 
            lblGioiTinh.AutoSize = true;
            lblGioiTinh.Location = new Point(13, 214);
            lblGioiTinh.Margin = new Padding(4, 0, 4, 0);
            lblGioiTinh.Name = "lblGioiTinh";
            lblGioiTinh.Size = new Size(68, 20);
            lblGioiTinh.TabIndex = 12;
            lblGioiTinh.Text = "Giới tính:";
            // 
            // dtpNgaySinh
            // 
            dtpNgaySinh.Format = DateTimePickerFormat.Short;
            dtpNgaySinh.Location = new Point(13, 174);
            dtpNgaySinh.Margin = new Padding(4, 5, 4, 5);
            dtpNgaySinh.Name = "dtpNgaySinh";
            dtpNgaySinh.Size = new Size(152, 27);
            dtpNgaySinh.TabIndex = 13;
            // 
            // lblNgaySinh
            // 
            lblNgaySinh.AutoSize = true;
            lblNgaySinh.Location = new Point(13, 151);
            lblNgaySinh.Margin = new Padding(4, 0, 4, 0);
            lblNgaySinh.Name = "lblNgaySinh";
            lblNgaySinh.Size = new Size(77, 20);
            lblNgaySinh.TabIndex = 14;
            lblNgaySinh.Text = "Ngày sinh:";
            // 
            // txtHoTen
            // 
            txtHoTen.Location = new Point(13, 114);
            txtHoTen.Margin = new Padding(4, 5, 4, 5);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(232, 27);
            txtHoTen.TabIndex = 15;
            // 
            // lblHoTen
            // 
            lblHoTen.AutoSize = true;
            lblHoTen.Location = new Point(13, 91);
            lblHoTen.Margin = new Padding(4, 0, 4, 0);
            lblHoTen.Name = "lblHoTen";
            lblHoTen.Size = new Size(57, 20);
            lblHoTen.TabIndex = 16;
            lblHoTen.Text = "Họ tên:";
            // 
            // txtMaSV
            // 
            txtMaSV.Location = new Point(13, 54);
            txtMaSV.Margin = new Padding(4, 5, 4, 5);
            txtMaSV.Name = "txtMaSV";
            txtMaSV.Size = new Size(232, 27);
            txtMaSV.TabIndex = 17;
            // 
            // lblMaSV
            // 
            lblMaSV.AutoSize = true;
            lblMaSV.Location = new Point(13, 31);
            lblMaSV.Margin = new Padding(4, 0, 4, 0);
            lblMaSV.Name = "lblMaSV";
            lblMaSV.Size = new Size(54, 20);
            lblMaSV.TabIndex = 18;
            lblMaSV.Text = "Mã SV:";
            // 
            // dgvSinhVien
            // 
            dgvSinhVien.AllowUserToAddRows = false;
            dgvSinhVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSinhVien.ColumnHeadersHeight = 29;
            dgvSinhVien.Location = new Point(264, 21);
            dgvSinhVien.Margin = new Padding(4, 5, 4, 5);
            dgvSinhVien.MultiSelect = false;
            dgvSinhVien.Name = "dgvSinhVien";
            dgvSinhVien.ReadOnly = true;
            dgvSinhVien.RowHeadersWidth = 51;
            dgvSinhVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSinhVien.Size = new Size(600, 486);
            dgvSinhVien.TabIndex = 0;
            dgvSinhVien.CellClick += dgvSinhVien_CellClick;
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(20, 20);
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblTrangThai, lblTongSo });
            statusStrip1.Location = new Point(0, 512);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Padding = new Padding(1, 0, 19, 0);
            statusStrip1.Size = new Size(894, 26);
            statusStrip1.TabIndex = 1;
            // 
            // lblTrangThai
            // 
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(736, 20);
            lblTrangThai.Spring = true;
            lblTrangThai.Text = "Sẵn sàng";
            lblTrangThai.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblTongSo
            // 
            lblTongSo.Name = "lblTongSo";
            lblTongSo.Size = new Size(138, 20);
            lblTongSo.Text = "Tổng số sinh viên: 0";
            // 
            // FormChinh
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(894, 538);
            Controls.Add(dgvSinhVien);
            Controls.Add(grpThongTin);
            Controls.Add(statusStrip1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(4, 5, 4, 5);
            Name = "FormChinh";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "QuanLySinhVien";
            Load += FormChinh_Load;
            grpThongTin.ResumeLayout(false);
            grpThongTin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).EndInit();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}