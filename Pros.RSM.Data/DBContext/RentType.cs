using System;
using System.Collections.Generic;

namespace Pros.RSM.Data.DBContext
{
    public partial class RentType
    {
        public RentType()
        {
            StaffDetails = new HashSet<StaffDetails>();
            Trip = new HashSet<Trip>();
            Vehicle = new HashSet<Vehicle>();
        }

        public byte RowKey { get; set; }
        public string RentTypeCode { get; set; }
        public string RentTypeName { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? ModifiedBy { get; set; }

        public virtual ICollection<StaffDetails> StaffDetails { get; set; }
        public virtual ICollection<Trip> Trip { get; set; }
        public virtual ICollection<Vehicle> Vehicle { get; set; }
    }
}
