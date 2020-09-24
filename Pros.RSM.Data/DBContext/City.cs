using System;
using System.Collections.Generic;

namespace Pros.RSM.Data.DBContext
{
    public partial class City
    {
        public int RowKey { get; set; }
        public string CityName { get; set; }
        public string CityCode { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? ModifiedBy { get; set; }
        public byte StateKey { get; set; }

        public virtual State StateKeyNavigation { get; set; }
    }
}
