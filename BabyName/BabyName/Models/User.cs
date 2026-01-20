using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace BabyName.Models;

public partial class User
{
    public int UserId { get; set; }

    public string UserName { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string Role { get; set; } = null!;

    public DateOnly? Created { get; set; }

    public DateOnly? Modified { get; set; }
    
    [JsonIgnore]
    public virtual ICollection<BabyName> BabyNames { get; set; } = new List<BabyName>();

    [JsonIgnore]
    public virtual ICollection<CategorieWeisName> CategorieWeisNames { get; set; } = new List<CategorieWeisName>();

    [JsonIgnore]
    public virtual ICollection<Category> Categories { get; set; } = new List<Category>();

    [JsonIgnore]
    public virtual ICollection<FavoriteBabyName> FavoriteBabyNames { get; set; } = new List<FavoriteBabyName>();

    [JsonIgnore]
    public virtual ICollection<Religion> Religions { get; set; } = new List<Religion>();

    [JsonIgnore]
    public virtual ICollection<ReligionsWeisName> ReligionsWeisNames { get; set; } = new List<ReligionsWeisName>();

    [JsonIgnore]
    public virtual ICollection<ZodiacSign> ZodiacSigns { get; set; } = new List<ZodiacSign>();
}


