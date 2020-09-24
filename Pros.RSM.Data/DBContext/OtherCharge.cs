using System;
using System.Collections.Generic;

namespace Pros.RSM.Data.DBContext
{
    public partial class OtherCharge
    {
        public OtherCharge()
        {
            TripOtherCharge = new HashSet<TripOtherCharge>();
        }

        public int RowKey { get; set; }
        public short? CompanyKey { get; set; }
        public string OtherChargeName { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? ModifiedBy { get; set; }
        public bool? IsVehicleCharge { get; set; }

        public virtual ICollection<TripOtherCharge> TripOtherCharge { get; set; }
    }
}
