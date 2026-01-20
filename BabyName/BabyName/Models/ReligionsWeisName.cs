using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace BabyName.Models
{
    public partial class ReligionsWeisName
    {
        public int ReligionsWeisNamesId { get; set; }

        public int? NameId { get; set; }

        public string Name { get; set; } = null!;

        public string? Religion { get; set; }

        public int? ReligionId { get; set; }

        public int? UserId { get; set; }

        [NotMapped]
        public string? UserName { get; set; }

        public DateOnly? Created { get; set; }

        public DateOnly? Modified { get; set; }

        [JsonIgnore]
        public virtual BabyName? NameNavigation { get; set; } = null!;

        [JsonIgnore]
        public virtual Religion? ReligionNavigation { get; set; } = null!;

        [JsonIgnore]
        public virtual User? User { get; set; } = null!;
    }
}
