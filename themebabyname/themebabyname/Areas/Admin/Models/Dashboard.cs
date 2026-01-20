namespace themebabyname.Areas.Admin.Models
{
    public class Dashboard
    { 
        public int BabyNameCount { get; set; }
        public int UserCount { get; set; } 
        public int CategoryCount { get; set; }
        public int ReligionCount { get; set; }



        public List<BabyName> BabyNames { get; set; } = new List<BabyName>();


    }
}
