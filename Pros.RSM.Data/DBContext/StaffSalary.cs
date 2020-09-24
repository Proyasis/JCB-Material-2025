using System;
using System.Collections.Generic;

namespace Pros.RSM.Data.DBContext
{
    public partial class StaffSalary
    {
        public StaffSalary()
        {
            SalaryPayment = new HashSet<SalaryPayment>();
            StaffBattaPayment = new HashSet<StaffBattaPayment>();
            StaffReimbursement = new HashSet<StaffReimbursement>();
            StaffRepayment = new HashSet<StaffRepayment>();
            StaffSalaryOther = new HashSet<StaffSalaryOther>();
            StaffWageDetail = new HashSet<StaffWageDetail>();
        }

        public long RowKey { get; set; }
        public byte SalaryTypeKey { get; set; }
        public int? StaffKey { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public byte? SalaryMonth { get; set; }
        public short? SalaryYear { get; set; }
        public decimal MonthlySalary { get; set; }
        public decimal? NoOfDaysWorked { get; set; }
        public decimal? LossOfPay { get; set; }
        public decimal? NetSalary { get; set; }
        public decimal TotalSalary { get; set; }
        public decimal? RoundOff { get; set; }
        public decimal? PaidAmount { get; set; }
        public DateTime? PaymentDate { get; set; }
        public string Remarks { get; set; }
        public bool IsApproved { get; set; }
        public decimal? AdvanceDeducted { get; set; }
        public decimal? ReimubrsePaid { get; set; }
        public decimal? BattaPaid { get; set; }
        public decimal? OverTimeRate { get; set; }
        public decimal? OverTimeAmount { get; set; }
        public decimal? OverTimeHours { get; set; }
        public decimal? TotalWorkingDays { get; set; }
        public long? StaffPaymentKey { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? ModifiedBy { get; set; }
        public decimal? StaffOldAmount { get; set; }

        public virtual StaffDetails StaffKeyNavigation { get; set; }
        public virtual StaffPayment StaffPaymentKeyNavigation { get; set; }
        public virtual ICollection<SalaryPayment> SalaryPayment { get; set; }
        public virtual ICollection<StaffBattaPayment> StaffBattaPayment { get; set; }
        public virtual ICollection<StaffReimbursement> StaffReimbursement { get; set; }
        public virtual ICollection<StaffRepayment> StaffRepayment { get; set; }
        public virtual ICollection<StaffSalaryOther> StaffSalaryOther { get; set; }
        public virtual ICollection<StaffWageDetail> StaffWageDetail { get; set; }
    }
}
