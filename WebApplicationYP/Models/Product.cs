using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using OurDecor.Models;


[Table("products")]
    public class Product
    {

        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Article { get; set; } = string.Empty;

        public decimal MinPartnerPrice { get; set; }

        public decimal RollWidth { get; set; }

        public int ProductTypeId { get; set; }

        public virtual ProductType ProductType { get; set; } = null!;

        public virtual ICollection<ProductMaterial> ProductMaterials { get; set; } = new List<ProductMaterial>();
    }

