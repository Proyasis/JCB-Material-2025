using System;
using System.Collections.Generic;

namespace Pros.RSM.Data.DBContext
{
    public partial class OtherAmountType
    {
        public OtherAmountType()
        {
            StaffSalaryOther = new HashSet<StaffSalaryOther>();
        }

        public int RowKey { get; set; }
        public short? CompanyKey { get; set; }
        public string OtherAmountTypeName { get; set; }
        public bool IsAddition { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? ModifiedBy { get; set; }

        public virtual ICollection<StaffSalaryOther> StaffSalaryOther { get; set; }
    }
}
