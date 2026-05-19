using System;
using System.ComponentModel.DataAnnotations;

namespace quanlysinhvien.Models
{
    public class SinhVien
    {
        [Key]
        [Required]
        [StringLength(20)]
        public string MaSinhVien { get; set; } = null!;

        [Required]
        [StringLength(100)]
        public string HoTen { get; set; } = null!;

        [Required]
        [EmailAddress]
        [StringLength(150)]
        public string Email { get; set; } = null!;

        [Required]
        [Phone]
        [StringLength(20)]
        public string SoDienThoai { get; set; } = null!;

        [Required]
        [StringLength(50)]
        public string Lop { get; set; } = null!;

        [DataType(DataType.Date)]
        public DateTime NgaySinh { get; set; }
    }
}