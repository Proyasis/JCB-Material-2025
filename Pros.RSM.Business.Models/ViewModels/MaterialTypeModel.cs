using System;
using System.Collections.Generic;

namespace Pros.RSM.Business.Models.ViewModels
{
    public class MaterialTypeModel : BaseModel
    {
        public int Id { get; set; }

        // Comma separated IDs stored in DB ("1,2,3")
        public string VehicleIds { get; set; }

        // Only for displaying joined vehicle names in list
        public string VehicleName { get; set; }
        public string VehicleTypeName { get; set; }
        public string MaterialTypeName { get; set; }
        public bool Active { get; set; }
        public string UnitName { get; set; }
        // For form binding (multiple vehicle IDs selected)
        public List<string> SelectedVehicleIds { get; set; } = new List<string>();
    }
}
