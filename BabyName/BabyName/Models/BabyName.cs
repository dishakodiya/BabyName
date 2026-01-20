using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace BabyName.Models
{
    public partial class BabyName
    {
        public int NameId { get; set; }

        public string Name { get; set; } = null!;

        public string? Meaning { get; set; }

        public string? Religion { get; set; }

        public int? ReligionId { get; set; }

        public string? GenderName { get; set; }

        public string? CategoryName { get; set; }

        public int? CategoryId { get; set; }

        public int? UserId { get; set; }

        [NotMapped]
        public string? UserName { get; set; }
        public DateOnly? Created { get; set; }

        public DateOnly? Modified { get; set; }

        [JsonIgnore]
        public virtual ICollection<CategorieWeisName> CategorieWeisNames { get; set; } = new List<CategorieWeisName>();

        [JsonIgnore]
        public virtual Category? Category { get; set; } = null!;

        [JsonIgnore]
        public virtual ICollection<FavoriteBabyName> FavoriteBabyNames { get; set; } = new List<FavoriteBabyName>();

        [JsonIgnore]
        public virtual Religion? ReligionNavigation { get; set; } = null!;

        [JsonIgnore]
        public virtual ICollection<ReligionsWeisName> ReligionsWeisNames { get; set; } = new List<ReligionsWeisName>();

        [JsonIgnore]
        public virtual User? User { get; set; } = null!;
    }
    public class CategoryDropDownModel
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = null!;
    }
    public class ReligionDropDownModel
    {
        public int ReligionId { get; set; }
        public string ReligionName { get; set; } = null!;
    }

}
