using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace BabyName.Models
{
    public partial class Category
    {
        public int CategoryId { get; set; }

        public string CategoryName { get; set; } = null!;

        public int? UserId { get; set; }

        [NotMapped]
        public string? UserName { get; set; } 

        public DateOnly? Created { get; set; }

        public DateOnly? Modified { get; set; }

        [JsonIgnore]
        public virtual ICollection<BabyName> BabyNames { get; set; } = new List<BabyName>();

        [JsonIgnore]
        public virtual ICollection<CategorieWeisName> CategorieWeisNames { get; set; } = new List<CategorieWeisName>();

        [JsonIgnore]
        public virtual User? User { get; set; } = null!;
    }
    public class UserDropDownModel
    {
        public int UserId { get; set; }
        public string UserName { get; set; } = null!;
    }
}