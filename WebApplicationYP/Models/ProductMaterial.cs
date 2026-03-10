using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace OurDecor.Models
{
    [Table("product_materials")]
    public class ProductMaterial
    {
        public int Id { get; set; }

        public decimal QuantityRequired { get; set; }

        public int ProductId { get; set; }

        public virtual Product Product { get; set; } = null!;

        public int MaterialId { get; set; }

        public virtual Material Material { get; set; } = null!;
    }
}
