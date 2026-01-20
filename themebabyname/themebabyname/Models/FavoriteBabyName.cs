using themebabyname.Areas.Admin.Models;

namespace themebabyname.Models
{
    public class FavoriteBabyName
    {
        public int FavoriteId { get; set; }
        public int UserId { get; set; }
        public int NameId { get; set; }
        public DateOnly Created { get; set; }
        public DateOnly Modified { get; set; }

        public BabyName? Name { get; set; } // Navigation
    }
}
