using System;
using System.Collections.Generic;

namespace Pros.RSM.Data.DBContext
{
    public partial class StaffReimbursement
    {
        public long RowKey { get; set; }
        public long? ExpenseKey { get; set; }
        public long? SupplierPaymentKey { get; set; }
        public long? StaffSalaryKey { get; set; }
        public DateTime ReimburseDate { get; set; }
        public decimal ReimburseAmount { get; set; }
        public string Remarks { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? ModifiedBy { get; set; }
        public long? StaffPaymentKey { get; set; }

        public virtual Expense ExpenseKeyNavigation { get; set; }
        public virtual StaffPayment StaffPaymentKeyNavigation { get; set; }
        public virtual StaffSalary StaffSalaryKeyNavigation { get; set; }
        public virtual SupplierPayment SupplierPaymentKeyNavigation { get; set; }
    }
}
