using System.ComponentModel.DataAnnotations.Schema;

namespace themebabyname.Areas.Admin.Models
{
    public class CategorieWeisName
    {
        public int CategorieWeisNamesId { get; set; }
        public int? NameId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? CategoryName { get; set; }
        public int? CategoryId { get; set; }
        public int? UserId { get; set; }

        [NotMapped]
        public string? UserName { get; set; } 

        public DateOnly? Created { get; set; }
        public DateOnly? Modified { get; set; } = DateOnly.FromDateTime(DateTime.Now);
    }

    public class BabyNameDropDownModel
    {
        public int NameId { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}