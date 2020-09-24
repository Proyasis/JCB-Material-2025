using System;
using System.Collections.Generic;

namespace Pros.RSM.Data.DBContext
{
    public partial class DesignationPermission
    {
        public int RowKey { get; set; }
        public short? CompanyKey { get; set; }
        public byte DesignationKey { get; set; }
        public int? MenuKey { get; set; }
        public short? ActionKey { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? ModifiedBy { get; set; }

        public virtual Action ActionKeyNavigation { get; set; }
        public virtual Designation DesignationKeyNavigation { get; set; }
        public virtual Menu MenuKeyNavigation { get; set; }
    }
}
