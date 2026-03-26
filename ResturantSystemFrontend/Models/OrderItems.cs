using ResturantSystemFrontend.Model;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ResturantSystemFrontend.Models
{
    public class OrderItems
    {
        [Key]
        public int OrderItemId { get; set; }
        [ForeignKey("Orders")]
        public int OrderId { get; set; }
        public Orders Orders { get; set; }
        [ForeignKey("MenuItems")]
        public int MenuItemId { get; set; }
        public MenuItems MenuItems { get; set; }
        public int Quantity { get; set; }
        public decimal TotalPrice { get; set; }
    }
}
