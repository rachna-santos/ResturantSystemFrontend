using System.ComponentModel.DataAnnotations;

namespace ResturantSystemFrontend.Model
{
    public class MenuItems
    {
        [Key]
        public int MenuItemId { get; set; }
        public string MenuName { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string Category { get; set; }
        public bool IsAvailable { get; set; }

    }
}

