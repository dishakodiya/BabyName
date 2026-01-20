using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace BabyName.Models
{
    public partial class CategorieWeisName
    {
        public int CategorieWeisNamesId { get; set; }

        public int? NameId { get; set; }

        public string Name { get; set; } = null!;

        public string? CategoryName { get; set; }

        public int? CategoryId { get; set; }

        public int? UserId { get; set; }

        [NotMapped]
        public string? UserName { get; set; } 

        public DateOnly? Created { get; set; }

        public DateOnly? Modified { get; set; }

        [JsonIgnore]
        public virtual Category? Category { get; set; } = null!;

        [JsonIgnore]
        public virtual BabyName? NameNavigation { get; set; } = null!;

        [JsonIgnore]
        public virtual User? User { get; set; } = null!;
    }
    public class BabyNameDropDownModel
    {
        public int NameId { get; set; }
        public string Name { get; set; } = null!;
    }

}
