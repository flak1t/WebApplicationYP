using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace OurDecor.Models
{
    [Table("material_types")]
    public class MaterialType
    {

        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public decimal DefectPercentage { get; set; }

        public virtual ICollection<Material> Materials { get; set; } = new List<Material>();
    }
}
