namespace themebabyname.Models
{
    public class ZodiacSign
    {
        public int ZodiacSignId { get; set; }

        public string? Element { get; set; } = string.Empty;

        public string? ImageUrl { get; set; }

        public IFormFile? Image { get; set; }

        public int? UserId { get; set; }

        public DateOnly? Created { get; set; }

        public DateOnly? Modified { get; set; } = DateOnly.FromDateTime(DateTime.Now);

    }
    public class UserDropDownModel
    {
        public int UserId { get; set; }
        public string UserName { get; set; } = null!;
    }
}
