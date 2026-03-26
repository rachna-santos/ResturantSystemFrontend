using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ResturantSystemFrontend.Models
{
    public class Orders
    {
        [Key]
        public int OrderId { get; set; }
        [ForeignKey("Tables")]
        public int TableId { get; set; }
        public Tables Tables { get; set; }
        public DateTime OrderTime { get; set; }
        public string Status { get; set; }

    }
}
