using System;
using System.Collections.Generic;

namespace Pros.RSM.Data.DBContext
{
    public partial class StaffWageDetail
    {
        public long RowKey { get; set; }
        public long StaffSalaryKey { get; set; }
        public byte WageTypeKey { get; set; }
        public decimal BasicWage { get; set; }
        public decimal WageUnit { get; set; }
        public decimal TotalWage { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? ModifiedBy { get; set; }

        public virtual StaffSalary StaffSalaryKeyNavigation { get; set; }
        public virtual WageType WageTypeKeyNavigation { get; set; }
    }
}
