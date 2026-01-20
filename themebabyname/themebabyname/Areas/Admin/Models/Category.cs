using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
namespace themebabyname.Areas.Admin.Models
{
    public class Category
    {
       public int CategoryId { get; set; } // Not nullable to match backend

       [Required]
       public string CategoryName { get; set; } = string.Empty;

        public int? UserId { get; set; } // Nullable to match backend

        public string? UserName { get; set; }

        public DateOnly? Created { get; set; } 

        public DateOnly? Modified { get; set; } = DateOnly.FromDateTime(DateTime.Now);
        // Removed UserList property
    }
    public class UserDropDownModel
    {
        public int UserId { get; set; }
        public string UserName { get; set; } = null!;
    }
}


