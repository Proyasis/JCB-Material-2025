using System;
using System.Collections.Generic;

namespace Pros.RSM.Data.DBContext
{
    public partial class VehicleType
    {
        public VehicleType()
        {
            Vehicle = new HashSet<Vehicle>();
            VehicleRent = new HashSet<VehicleRent>();
        }

        public byte RowKey { get; set; }
        public short? CompanyKey { get; set; }
        public string VehicleTypeName { get; set; }
        public bool ShowMeterReading { get; set; }
        public long? GstmasterKey { get; set; }
        public bool IsActive { get; set; }
        public string VehicleCategory { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? ModifiedBy { get; set; }

        public virtual Gstmaster GstmasterKeyNavigation { get; set; }
        public virtual ICollection<Vehicle> Vehicle { get; set; }
        public virtual ICollection<VehicleRent> VehicleRent { get; set; }
    }
}
