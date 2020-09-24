using System;
using System.Collections.Generic;

namespace Pros.RSM.Data.DBContext
{
    public partial class WageType
    {
        public WageType()
        {
            StaffDetailsWage = new HashSet<StaffDetailsWage>();
            StaffWageDetail = new HashSet<StaffWageDetail>();
        }

        public byte RowKey { get; set; }
        public string WageTypeName { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? ModifiedBy { get; set; }
        public string WageTypeCode { get; set; }

        public virtual ICollection<StaffDetailsWage> StaffDetailsWage { get; set; }
        public virtual ICollection<StaffWageDetail> StaffWageDetail { get; set; }
    }
}
