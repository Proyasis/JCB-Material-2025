using System;
using System.Collections.Generic;

namespace Pros.RSM.Data.DBContext
{
    public partial class StaffPayment
    {
        public StaffPayment()
        {
            OpeningPayment = new HashSet<OpeningPayment>();
            SalaryPayment = new HashSet<SalaryPayment>();
            StaffBattaPayment = new HashSet<StaffBattaPayment>();
            StaffReimbursement = new HashSet<StaffReimbursement>();
            StaffSalary = new HashSet<StaffSalary>();
        }

        public long RowKey { get; set; }
        public int StaffKey { get; set; }
        public decimal PaidAmount { get; set; }
        public DateTime PaymentDate { get; set; }
        public string Remarks { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? ModifiedBy { get; set; }
        public bool? IsPaymentAutomatic { get; set; }

        public virtual StaffDetails StaffKeyNavigation { get; set; }
        public virtual ICollection<OpeningPayment> OpeningPayment { get; set; }
        public virtual ICollection<SalaryPayment> SalaryPayment { get; set; }
        public virtual ICollection<StaffBattaPayment> StaffBattaPayment { get; set; }
        public virtual ICollection<StaffReimbursement> StaffReimbursement { get; set; }
        public virtual ICollection<StaffSalary> StaffSalary { get; set; }
    }
}
