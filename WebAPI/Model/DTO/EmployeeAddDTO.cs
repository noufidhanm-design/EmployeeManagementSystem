using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WebAPI.Model.Enums;
using Microsoft.AspNetCore.Http;

namespace WebAPI.Model.DTO
{
    public class EmployeeAddDTO
    {
        [Required(ErrorMessage = "Name of the Employee is required")]
        [MaxLength(50)]
        public string Name { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string Designation { get; set; } = string.Empty;

        public decimal? Salary { get; set; }
        public bool IsActive { get; set; }

        public DateTime? JoinDate { get; set; }
        public DateTime? DOB { get; set; }
        public Gender Gender { get; set; }
        public MaritalStatus MaritalStatus { get; set; }
        public string Nationality { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string EmpId { get; set; }
   
        public decimal? Allowance { get; set; }

        public IFormFile? profilePhotoFile { get; set; }
    }

}
