namespace themebabyname.Areas.Admin.Models
{
    public class ReligionsWeisName
    {
        public int ReligionsWeisNamesId { get; set; }

        public int? NameId { get; set; }
        public string Name { get; set; } = string.Empty;

        public string? Religion { get; set; }
        public int? ReligionId { get; set; }

        public int? UserId { get; set; }

        public string? UserName { get; set; }

        public DateOnly? Created { get; set; }

        public DateOnly? Modified { get; set; } = DateOnly.FromDateTime(DateTime.Now);
    }
}
