using System.ComponentModel.DataAnnotations;   // <-- add this

namespace Pros.RSM.Data.DBContext
{
    public class Material
    {
        [Key]
        public int Id { get; set; }
        public string MaterialTypeName { get; set; }
        public string UnitName { get; set; }
    }
}
