using System;
using System.Collections.Generic;

namespace Pros.RSM.Data.DBContext
{
    public partial class VehicleRentDetail
    {
        public long RowKey { get; set; }
        public long VehicleRentKey { get; set; }
        public decimal StartRange { get; set; }
        public decimal? EndRange { get; set; }
        public decimal Amount { get; set; }
        public bool IsMinimum { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? ModifiedBy { get; set; }

        public virtual VehicleRent VehicleRentKeyNavigation { get; set; }
    }
}
