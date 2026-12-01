using System.ComponentModel.DataAnnotations;
using WebAPI.Model.Enums;

namespace WebAPI.Model.DTO
{
    public class EmployeeGetDTO
    {
        [Required]
        [MaxLength(50)]
        public string Name { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string Designation { get; set; } = string.Empty;

        public decimal Salary { get; set; }
        public bool IsActive { get; set; }

        public DateTime JoinDate { get; set; }
        public DateTime DOB { get; set; }
        public Gender Gender { get; set; }
        public MaritalStatus MaritalStatus { get; set; }
        public string Nationality { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string EmpId { get; set; }

        public decimal Allowance { get; set; }

        public string? profilePhotoFile { get; set; }
    }


}
