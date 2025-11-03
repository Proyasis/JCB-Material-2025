using System;
using System.Collections.Generic;

namespace Pros.RSM.Business.Models.ViewModels
{
    public class UnitModel : BaseModel
    {
        public int Id { get; set; }
        public string UnitName { get; set; } = string.Empty;
        public bool Active { get; set; }
    }
}
