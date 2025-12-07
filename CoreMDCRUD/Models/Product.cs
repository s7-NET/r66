using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CoreMDCRUD.Models
{
    public class Product
    {
        [Key]
        public int ProductId { get; set; }
        public string? ProductName { get; set; }

        public decimal ProductPrice { get; set; }
        [ForeignKey("CategoryId")]

        public int CategoryId {  get; set; }

        public Category? Category { get; set; }

    }
}
