namespace themebabyname.Models
{
    public class IndexModel
    {
        public int NameId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string? Meaning { get; set; }

        public string? Religion { get; set; }

        public int? ReligionId { get; set; }

        public string? GenderName { get; set; }

        public string? CategoryName { get; set; }

        public int? CategoryId { get; set; }

        public int? UserId { get; set; }

        public string? UserName { get; set; }

        public DateOnly? Created { get; set; }

        public DateOnly? Modified { get; set; } = DateOnly.FromDateTime(DateTime.Now);

        //public List<string>? ReligionList { get; set; }

        //public List<string>? CategoryList { get; set; }

    }
}
