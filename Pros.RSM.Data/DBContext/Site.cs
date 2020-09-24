using System;
using System.Collections.Generic;

namespace Pros.RSM.Data.DBContext
{
    public partial class Site
    {
        public Site()
        {
            Trip = new HashSet<Trip>();
        }

        public long RowKey { get; set; }
        public string SiteName { get; set; }
        public string SiteAddress { get; set; }
        public long CustomerKey { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? ModifiedBy { get; set; }

        public virtual Customer CustomerKeyNavigation { get; set; }
        public virtual ICollection<Trip> Trip { get; set; }
    }
}
