using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace BabyName.Models;

public partial class Religion
{
    public int ReligionId { get; set; }

    public string ReligionName { get; set; } = null!;

    public int? UserId { get; set; }

    [NotMapped]
    public string? UserName { get; set; }

    public DateOnly? Created { get; set; }

    public DateOnly? Modified { get; set; }

    [JsonIgnore]
    public virtual ICollection<BabyName> BabyNames { get; set; } = new List<BabyName>();

    [JsonIgnore]
    public virtual ICollection<ReligionsWeisName> ReligionsWeisNames { get; set; } = new List<ReligionsWeisName>();

    [JsonIgnore]
    public virtual User? User { get; set; } = null!;
}
