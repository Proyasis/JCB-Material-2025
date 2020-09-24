using System;
using System.Collections.Generic;

namespace Pros.RSM.Data.DBContext
{
    public partial class MenuAccess
    {
        public int RowKey { get; set; }
        public int? MenuId { get; set; }
        public int StaffDetailsKey { get; set; }
        public bool IsAccess { get; set; }
        public bool IsView { get; set; }
        public bool IsAdd { get; set; }
        public bool IsUpdate { get; set; }
        public bool IsDelete { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? ModifiedBy { get; set; }

        public virtual Menu Menu { get; set; }
        public virtual StaffDetails StaffDetailsKeyNavigation { get; set; }
    }
}
