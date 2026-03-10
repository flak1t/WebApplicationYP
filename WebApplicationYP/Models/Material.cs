
using System.ComponentModel.DataAnnotations.Schema;


namespace OurDecor.Models
{
    [Table("materials")]
    public class Material
    {
 
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public decimal UnitPrice { get; set; }

        public decimal StockQuantity { get; set; }

        public decimal MinQuantity { get; set; }

        public decimal PackageQuantity { get; set; }

        public string UnitOfMeasure { get; set; } = string.Empty;

        public int MaterialTypeId { get; set; }

        public virtual MaterialType MaterialType { get; set; } = null!;

        public virtual ICollection<ProductMaterial> ProductMaterials { get; set; } = new List<ProductMaterial>();
    }
}
