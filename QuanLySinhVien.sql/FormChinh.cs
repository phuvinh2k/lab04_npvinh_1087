using Microsoft.EntityFrameworkCore;
using QuanLySinhVien.sql.Models;

namespace QuanLySinhVien.sql
{
    public partial class FormChinh : Form
    {
        private int? idDangSua = null;

        public FormChinh()
        {
            InitializeComponent();
        }

        private void FormChinh_Load(object? sender, EventArgs e)
        {
            LayDanhSachKhoa();
            LamMoiForm();
            LayDanhSachSinhVien();
        }

        private void LayDanhSachKhoa()
        {
            try
            {
                using var db = new QuanLySinhVienDbContext();
                var listKhoa = db.Khoas.OrderBy(k => k.TenKhoa).ToList();
                cboKhoa.DataSource = listKhoa;
                cboKhoa.DisplayMember = "TenKhoa";
                cboKhoa.ValueMember = "Id";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không thể tải danh sách Khoa:\n{ex.Message}", "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LayDanhSachSinhVien()
        {
            try
            {
                using var db = new QuanLySinhVienDbContext();
                var listStudent = db.SinhViens
                    .Include(sv => sv.Khoa)
                    .Select(sv => new
                    {
                        sv.Id,
                        sv.MaSV,
                        sv.HoTen,
                        sv.NgaySinh,
                        sv.GioiTinh,
                        Khoa = sv.Khoa == null ? "" : sv.Khoa.TenKhoa,
                        sv.DiemTB,
                        sv.KhoaId
                    })
                    .ToList();

                dgvSinhVien.DataSource = listStudent;
                dgvSinhVien.Columns["Id"]!.Visible = false;
                dgvSinhVien.Columns["KhoaId"]!.Visible = false;

                lblTongSo.Text = $"Tổng số sinh viên: {db.SinhViens.Count()}";
                lblTrangThai.Text = "Sẵn sàng";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không thể kết nối cơ sở dữ liệu:\n{ex.Message}", "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblTrangThai.Text = "Lỗi kết nối CSDL";
            }
        }

        private void LamMoiForm()
        {
            txtMaSV.Clear();
            txtHoTen.Clear();
            txtDiemTB.Clear();
            dtpNgaySinh.Value = new DateTime(2000, 1, 1);
            rdoNam.Checked = true;
            if (cboKhoa.Items.Count > 0) cboKhoa.SelectedIndex = 0;
            txtMaSV.Enabled = true;
            idDangSua = null;
            dgvSinhVien.ClearSelection();
        }

        private void btnThemKhoa_Click(object? sender, EventArgs e)
        {
            using var formThemKhoa = new FormThemKhoa();
            if (formThemKhoa.ShowDialog() != DialogResult.OK) return;

            try
            {
                using var db = new QuanLySinhVienDbContext();
                string tenMoi = formThemKhoa.TenKhoaMoi!;
                if (db.Khoas.Any(k => k.TenKhoa == tenMoi))
                {
                    MessageBox.Show("Tên khoa đã tồn tại!", "Trùng dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var khoaMoi = new Khoa { TenKhoa = tenMoi };
                db.Khoas.Add(khoaMoi);
                db.SaveChanges();

                LayDanhSachKhoa();
                cboKhoa.SelectedValue = khoaMoi.Id;
                MessageBox.Show("Thêm khoa mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lưu thất bại:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoaKhoa_Click(object? sender, EventArgs e)
        {
            if (cboKhoa.SelectedValue == null) return;
            int khoaId = Convert.ToInt32(cboKhoa.SelectedValue);

            try
            {
                using var db = new QuanLySinhVienDbContext();
                if (db.SinhViens.Any(sv => sv.KhoaId == khoaId))
                {
                    MessageBox.Show("Không thể xóa khoa vì vẫn còn sinh viên thuộc khoa này!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var khoa = db.Khoas.Find(khoaId);
                if (khoa == null) return;

                if (MessageBox.Show($"Xóa khoa \"{khoa.TenKhoa}\"?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;

                db.Khoas.Remove(khoa);
                db.SaveChanges();
                LayDanhSachKhoa();
                LayDanhSachSinhVien();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Xóa khoa thất bại:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThem_Click(object? sender, EventArgs e)
        {
            if (!ValidateStudentInput(out string maSV, out string hoTen, out double? diemTB, out int khoaId))
                return;

            try
            {
                using var db = new QuanLySinhVienDbContext();
                if (db.SinhViens.Any(sv => sv.MaSV == maSV))
                {
                    MessageBox.Show($"Mã SV \"{maSV}\" đã tồn tại!", "Trùng dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                db.SinhViens.Add(new SinhVien
                {
                    MaSV = maSV,
                    HoTen = hoTen,
                    NgaySinh = dtpNgaySinh.Value,
                    GioiTinh = rdoNam.Checked ? "Nam" : "Nữ",
                    KhoaId = khoaId,
                    DiemTB = diemTB
                });

                db.SaveChanges();
                MessageBox.Show("Thêm sinh viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LamMoiForm();
                LayDanhSachSinhVien();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lưu thất bại:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSua_Click(object? sender, EventArgs e)
        {
            if (idDangSua == null)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateStudentInput(out _, out string hoTen, out double? diemTB, out int khoaId))
                return;

            try
            {
                using var db = new QuanLySinhVienDbContext();
                var sv = db.SinhViens.Find(idDangSua.Value);
                if (sv == null) return;

                sv.HoTen = hoTen;
                sv.NgaySinh = dtpNgaySinh.Value;
                sv.GioiTinh = rdoNam.Checked ? "Nam" : "Nữ";
                sv.KhoaId = khoaId;
                sv.DiemTB = diemTB;

                db.SaveChanges();
                MessageBox.Show("Cập nhật sinh viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LamMoiForm();
                LayDanhSachSinhVien();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Cập nhật thất bại:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object? sender, EventArgs e)
        {
            if (idDangSua == null)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa sinh viên này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                using var db = new QuanLySinhVienDbContext();
                var sv = db.SinhViens.Find(idDangSua.Value);
                if (sv == null) return;

                db.SinhViens.Remove(sv);
                db.SaveChanges();
                MessageBox.Show("Xóa sinh viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LamMoiForm();
                LayDanhSachSinhVien();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Xóa thất bại:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLamMoi_Click(object? sender, EventArgs e)
        {
            LamMoiForm();
        }

        private void dgvSinhVien_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvSinhVien.Rows[e.RowIndex];

            idDangSua = Convert.ToInt32(row.Cells["Id"].Value);
            txtMaSV.Text = row.Cells["MaSV"].Value?.ToString() ?? "";
            txtHoTen.Text = row.Cells["HoTen"].Value?.ToString() ?? "";
            dtpNgaySinh.Value = Convert.ToDateTime(row.Cells["NgaySinh"].Value);
            string gt = row.Cells["GioiTinh"].Value?.ToString() ?? "Nam";
            rdoNam.Checked = gt == "Nam";
            rdoNu.Checked = gt != "Nam";
            cboKhoa.SelectedValue = Convert.ToInt32(row.Cells["KhoaId"].Value);
            txtDiemTB.Text = row.Cells["DiemTB"].Value?.ToString() ?? "";
            txtMaSV.Enabled = false;
        }

        private bool ValidateStudentInput(out string maSV, out string hoTen, out double? diemTB, out int khoaId)
        {
            maSV = txtMaSV.Text.Trim();
            hoTen = txtHoTen.Text.Trim();
            diemTB = null;
            khoaId = 0;

            if (string.IsNullOrWhiteSpace(maSV) || string.IsNullOrWhiteSpace(hoTen))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Mã SV và Họ tên!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!string.IsNullOrWhiteSpace(txtDiemTB.Text))
            {
                if (!double.TryParse(txtDiemTB.Text.Trim(), out double diem))
                {
                    MessageBox.Show("Điểm TB phải là số hợp lệ!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
                if (diem < 0 || diem > 10)
                {
                    MessageBox.Show("Điểm TB phải nằm trong khoảng 0 - 10!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
                diemTB = diem;
            }

            if (cboKhoa.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn Khoa!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            khoaId = Convert.ToInt32(cboKhoa.SelectedValue);
            return true;
        }
    }
}