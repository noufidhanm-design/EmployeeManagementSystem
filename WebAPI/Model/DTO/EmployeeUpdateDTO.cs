using System.ComponentModel.DataAnnotations;

namespace WebAPI.Model.DTO
{
    public class EmployeeUpdateDTO
    {
        [Required]
        [MaxLength(50)]
        public string Name { get; set; }

        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;

        public string Department { get; set; } = string.Empty;
        public string Designation { get; set; } = string.Empty;

        public decimal Salary { get; set; }
        public decimal Allowance { get; set; }

        public bool IsActive { get; set; }

        public string Address { get; set; } = string.Empty;
        public string? ProfilePhotoFile { get; set; }
    }
}
