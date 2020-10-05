using System;
using System.Collections.Generic;

namespace Pros.RSM.Data.DBContext
{
    public partial class StaffDetails
    {
        public StaffDetails()
        {
            DailyCollection = new HashSet<DailyCollection>();
            Expense = new HashSet<Expense>();
            Login = new HashSet<Login>();
            MenuAccess = new HashSet<MenuAccess>();
            StaffAdvance = new HashSet<StaffAdvance>();
            StaffBattaPayment = new HashSet<StaffBattaPayment>();
            StaffDetailsWage = new HashSet<StaffDetailsWage>();
            StaffOpening = new HashSet<StaffOpening>();
            StaffPayment = new HashSet<StaffPayment>();
            StaffReceipt = new HashSet<StaffReceipt>();
            StaffSalary = new HashSet<StaffSalary>();
            SupplierPayment = new HashSet<SupplierPayment>();
            TripCleanerKeyNavigation = new HashSet<Trip>();
            TripDriverKeyNavigation = new HashSet<Trip>();
        }

        public int RowKey { get; set; }
        public short? CompanyKey { get; set; }
        public string StaffName { get; set; }
        public byte? Gender { get; set; }
        public string PhoneNo { get; set; }
        public string PhoneNo2 { get; set; }
        public string EmailId { get; set; }
        public byte? DesignationKey { get; set; }
        public string LoginId { get; set; }
        public string PermanentAddress { get; set; }
        public string PresentAddress { get; set; }
        public byte? SalaryTypeKey { get; set; }
        public decimal? SalaryAmount { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? ModifiedBy { get; set; }
        public byte[] Password { get; set; }
        public decimal? OpeningBalance { get; set; }
        public byte? WageTypeKey { get; set; }

        public virtual Designation DesignationKeyNavigation { get; set; }
        public virtual RentType WageTypeKeyNavigation { get; set; }
        public virtual ICollection<DailyCollection> DailyCollection { get; set; }
        public virtual ICollection<Expense> Expense { get; set; }
        public virtual ICollection<Login> Login { get; set; }
        public virtual ICollection<MenuAccess> MenuAccess { get; set; }
        public virtual ICollection<StaffAdvance> StaffAdvance { get; set; }
        public virtual ICollection<StaffBattaPayment> StaffBattaPayment { get; set; }
        public virtual ICollection<StaffDetailsWage> StaffDetailsWage { get; set; }
        public virtual ICollection<StaffOpening> StaffOpening { get; set; }
        public virtual ICollection<StaffPayment> StaffPayment { get; set; }
        public virtual ICollection<StaffReceipt> StaffReceipt { get; set; }
        public virtual ICollection<StaffSalary> StaffSalary { get; set; }
        public virtual ICollection<SupplierPayment> SupplierPayment { get; set; }
        public virtual ICollection<Trip> TripCleanerKeyNavigation { get; set; }
        public virtual ICollection<Trip> TripDriverKeyNavigation { get; set; }
    }
}
