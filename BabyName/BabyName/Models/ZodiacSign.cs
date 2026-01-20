using Microsoft.AspNetCore.Mvc.ModelBinding;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace BabyName.Models
{
public partial class ZodiacSign
{
    public int ZodiacSignId { get; set; }

    public string? Element { get; set; }

    public string? ImageUrl { get; set; }

    [NotMapped] // ✨ Don't try to map IFormFile to DB
    public IFormFile? Image { get; set; }

    public int? UserId { get; set; }

    public DateOnly? Created { get; set; }

    public DateOnly? Modified { get; set; }

    [BindNever]
    [JsonIgnore]
    public virtual User? User { get; set; } = null!;

    
}
    //public class ZodiacSignDto
    //{
    //    public string Element { get; set; }
    //    public IFormFile Image { get; set; }
    //    public string ImageUrl { get; set; } // Will be set after saving the image
    //    public int UserId { get; set; }
    //}
}