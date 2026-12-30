
using System.ComponentModel.DataAnnotations;

namespace QuanLySinhVien.sql.Models
{
    public class Khoa
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string TenKhoa { get; set; } = string.Empty;

        public ICollection<SinhVien> SinhViens { get; set; } = new List<SinhVien>();
    }
}