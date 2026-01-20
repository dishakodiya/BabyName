using System.ComponentModel.DataAnnotations;
namespace themebabyname.Areas.Admin.Models
{
    public class User
    {
        public int? UserId { get; set; }

        [Required]
        public string UserName { get; set; } = null!;

        [Required]
        public string Password { get; set; } = null!;

        [Required]
        public string Role { get; set; } = null!;

        public DateOnly? Created { get; set; }

        public DateOnly? Modified { get; set; } = DateOnly.FromDateTime(DateTime.Now);


    }

}

