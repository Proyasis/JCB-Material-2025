using System;
using System.Collections.Generic;

namespace Pros.RSM.Data.DBContext
{
    public partial class VehicleRent
    {
        public VehicleRent()
        {
            VehicleRentDetail = new HashSet<VehicleRentDetail>();
        }

        public long RowKey { get; set; }
        public short? CompanyKey { get; set; }
        public byte VehicleTypeKey { get; set; }
        public int? VehicleKey { get; set; }
        public long? CustomerKey { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? ModifiedBy { get; set; }

        public virtual Customer CustomerKeyNavigation { get; set; }
        public virtual Vehicle VehicleKeyNavigation { get; set; }
        public virtual VehicleType VehicleTypeKeyNavigation { get; set; }
        public virtual ICollection<VehicleRentDetail> VehicleRentDetail { get; set; }
    }
}
