using System;
using System.Collections.Generic;

namespace Pros.RSM.Data.DBContext
{
    public partial class StaffRepayment
    {
        public long RowKey { get; set; }
        public long? StaffReceiptKey { get; set; }
        public long StaffAdvanceKey { get; set; }
        public long? StaffSalaryKey { get; set; }
        public DateTime ReceiptDate { get; set; }
        public decimal ReceivedAmount { get; set; }
        public string Remarks { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? ModifiedBy { get; set; }

        public virtual StaffAdvance StaffAdvanceKeyNavigation { get; set; }
        public virtual StaffReceipt StaffReceiptKeyNavigation { get; set; }
        public virtual StaffSalary StaffSalaryKeyNavigation { get; set; }
    }
}
