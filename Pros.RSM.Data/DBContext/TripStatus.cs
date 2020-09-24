using System;
using System.Collections.Generic;

namespace Pros.RSM.Data.DBContext
{
    public partial class TripStatus
    {
        public TripStatus()
        {
            Trip = new HashSet<Trip>();
        }

        public byte RowKey { get; set; }
        public string TripStatusName { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? ModifiedBy { get; set; }

        public virtual ICollection<Trip> Trip { get; set; }
    }
}
