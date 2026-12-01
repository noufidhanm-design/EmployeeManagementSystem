using System.ComponentModel.DataAnnotations;

namespace WebAPI.Model.DTO
{
    public class DepartmentAddDTO
    {
        public string Name { get; set; }
        [Required]
        public string Code { get; set; }
        [Required]
        public string Head { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
    }
}
