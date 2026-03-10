using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;


    [Table("product_types")]
    public class ProductType
    {

        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public decimal Coefficient { get; set; }

        public virtual ICollection<Product> Products { get; set; } = new List<Product>();
    }

