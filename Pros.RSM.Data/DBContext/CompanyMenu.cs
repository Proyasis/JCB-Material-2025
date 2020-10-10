using System;
using System.Collections.Generic;

namespace Pros.RSM.Data.DBContext
{
    public partial class CompanyMenu
    {
        public long RowKey { get; set; }
        public int MenuKey { get; set; }
        public short CompanyKey { get; set; }
        public bool IsActive { get; set; }
        public DateTime DateAdded { get; set; }
        public int AddedBy { get; set; }
        public DateTime? DateModified { get; set; }
        public int? ModifiedBy { get; set; }

        public virtual Company CompanyKeyNavigation { get; set; }
        public virtual Menu MenuKeyNavigation { get; set; }
    }
}
