using System;
using System.Collections.Generic;

namespace Pros.RSM.Data.DBContext
{
    public partial class Designation
    {
        public Designation()
        {
            DesignationPermission = new HashSet<DesignationPermission>();
            StaffDetails = new HashSet<StaffDetails>();
        }

        public byte RowKey { get; set; }
        public short? CompanyKey { get; set; }
        public string DesignationName { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? ModifiedBy { get; set; }

        public virtual ICollection<DesignationPermission> DesignationPermission { get; set; }
        public virtual ICollection<StaffDetails> StaffDetails { get; set; }
    }
}
