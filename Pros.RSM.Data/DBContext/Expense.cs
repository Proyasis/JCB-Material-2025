using System;
using System.Collections.Generic;

namespace Pros.RSM.Data.DBContext
{
    public partial class Expense
    {
        public Expense()
        {
            DailyCollectionExpense = new HashSet<DailyCollectionExpense>();
            StaffReimbursement = new HashSet<StaffReimbursement>();
        }

        public long RowKey { get; set; }
        public short? CompanyKey { get; set; }
        public DateTime ExpenseDate { get; set; }
        public int ExpenseTypeKey { get; set; }
        public int? VehicleKey { get; set; }
        public int SpentByStaffKey { get; set; }
        public decimal Amount { get; set; }
        public string Remarks { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? ModifiedBy { get; set; }
        public bool? IsSpentByStaff { get; set; }
        public long? TripKey { get; set; }

        public virtual ExpenseType ExpenseTypeKeyNavigation { get; set; }
        public virtual StaffDetails SpentByStaffKeyNavigation { get; set; }
        public virtual Trip TripKeyNavigation { get; set; }
        public virtual Vehicle VehicleKeyNavigation { get; set; }
        public virtual ICollection<DailyCollectionExpense> DailyCollectionExpense { get; set; }
        public virtual ICollection<StaffReimbursement> StaffReimbursement { get; set; }
    }
}
