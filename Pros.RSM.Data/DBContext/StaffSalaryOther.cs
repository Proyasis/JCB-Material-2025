using System;
using System.Collections.Generic;

namespace Pros.RSM.Data.DBContext
{
    public partial class StaffSalaryOther
    {
        public long RowKey { get; set; }
        public long StaffSalaryKey { get; set; }
        public int OtherAmountTypeKey { get; set; }
        public decimal Amount { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? ModifiedBy { get; set; }

        public virtual OtherAmountType OtherAmountTypeKeyNavigation { get; set; }
        public virtual StaffSalary StaffSalaryKeyNavigation { get; set; }
    }
}
