using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace QuanLySinhVien.sql.Models
{
    public class SinhVien
    {
        [Browsable(false)]
        public int Id { get; set; }

        [Required]
        [StringLength(20)]
        [DisplayName("Mã SV")]
        public string MaSV { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        [DisplayName("Họ tên")]
        public string HoTen { get; set; } = string.Empty;

        [DisplayName("Ngày sinh")]
        public DateTime NgaySinh { get; set; }

        [Required]
        [StringLength(10)]
        [DisplayName("Giới tính")]
        public string GioiTinh { get; set; } = string.Empty;

        [Range(0, 10)]
        [DisplayName("Điểm TB")]
        public double? DiemTB { get; set; }

        [Browsable(false)]
        public int KhoaId { get; set; }

        [DisplayName("Khoa")]
        public Khoa? Khoa { get; set; }
    }
}