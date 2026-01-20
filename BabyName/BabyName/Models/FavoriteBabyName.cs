using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace BabyName.Models;

public partial class FavoriteBabyName
{
    public int FavoriteId { get; set; }

    public int UserId { get; set; }

    public int NameId { get; set; }

    public DateOnly? Created { get; set; }

    public DateOnly? Modified { get; set; }

    [JsonIgnore]
    public virtual BabyName? Name { get; set; } = null!;

    [JsonIgnore]
    public virtual User? User { get; set; } = null!;
}
