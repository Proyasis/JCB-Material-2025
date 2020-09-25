using Pros.RSM.Business.Models.Resources;
using System.ComponentModel.DataAnnotations;

namespace Pros.RSM.Business.Models.ViewModels
{
    public class UnitOfMeasureModel : BaseModel
    {
        public byte RowKey { get; set; }

        public string UOMCode { get; set; }

        public string UOMName { get; set; }
        public bool IsActive { get; set; }
        public bool IsActiveText { get; set; }
    }
}
