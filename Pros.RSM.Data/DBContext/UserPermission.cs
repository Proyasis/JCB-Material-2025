using System;
using System.Collections.Generic;

namespace Pros.RSM.Data.DBContext
{
    public partial class UserPermission
    {
        public long RowKey { get; set; }
        public int StaffDetailsKey { get; set; }
        public int? MenuKey { get; set; }
        public short? ActionKey { get; set; }
        public long? DisplayOrder { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? ModifiedBy { get; set; }

        public virtual Action ActionKeyNavigation { get; set; }
        public virtual Menu MenuKeyNavigation { get; set; }
    }
}
