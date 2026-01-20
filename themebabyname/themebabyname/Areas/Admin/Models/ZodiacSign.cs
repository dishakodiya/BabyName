using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations.Schema;

namespace themebabyname.Areas.Admin.Models
{
    public class ZodiacSign
    {
        public int ZodiacSignId { get; set; }

        public string? Element { get; set; } =  string.Empty;

        public string? ImageUrl { get; set; }

        public IFormFile? Image { get; set; }

        public int? UserId { get; set; }

        public DateOnly? Created { get; set; }

        public DateOnly? Modified { get; set; } =  DateOnly.FromDateTime(DateTime.Now);

        //public virtual User? User { get; set; } = null!;

    }
}
