using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace themebabyname.Areas.Admin.Models
{
    public class Religion
    {
        [Key]
        public int ReligionId { get; set; }

        [Required]
        [StringLength(100)]
        public string ReligionName { get; set; } = string.Empty;

        [ForeignKey("User")]
        public int UserId { get; set; }
       
        public string? UserName { get; set; }

        public DateOnly? Created { get; set; } 

        public DateOnly? Modified { get; set; } = DateOnly.FromDateTime(DateTime.Now);
        public List<UserDropDownModel> UserList { get; set; } = new List<UserDropDownModel>();

    }
   
}
