using System.ComponentModel.DataAnnotations;

namespace ResturantSystemFrontend.Models
{
    public class Tables
    {
        [Key]
        public int TableId { get; set; }
        public int TableNumber { get; set; }
        public int Capacity { get; set; }
        public string Status { get; set; }
    }
}
