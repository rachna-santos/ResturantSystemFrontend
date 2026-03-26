using System.ComponentModel.DataAnnotations;

namespace ResturantSystemFrontend.Model
{
    public class tableTDO
    {
        [Key]
        public int TableId { get; set; }
        public int TableNumber { get; set; }
        public int? Capacity { get; set; }
        public string? Status { get; set; }

    }
}

