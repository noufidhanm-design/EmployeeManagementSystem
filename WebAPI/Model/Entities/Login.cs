using System.ComponentModel.DataAnnotations;

namespace WebAPI.Model.Entities
{
    public class Login
    {
        [Required]
        public string UserName { get; set; }
        [Required]
        public string Password { get; set; }

    }
}
