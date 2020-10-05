using System;
using System.Collections.Generic;

namespace Pros.RSM.Data.DBContext
{
    public partial class Vehicle
    {
        public Vehicle()
        {
            Expense = new HashSet<Expense>();
            PurchaseInvoiceDetail = new HashSet<PurchaseInvoiceDetail>();
            Trip = new HashSet<Trip>();
            VehicleRent = new HashSet<VehicleRent>();
        }

        public int RowKey { get; set; }
        public short? CompanyKey { get; set; }
        public byte VehicleTypeKey { get; set; }
        public string VehicleName { get; set; }
        public string RegistrationNumber { get; set; }
        public string ChassisNumber { get; set; }
        public string EngineNumber { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public DateTime? InsuranceDate { get; set; }
        public byte RentTypeKey { get; set; }
        public decimal? RentAmount { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? ModifiedBy { get; set; }
        public decimal? IncRentAmount { get; set; }

        public virtual RentType RentTypeKeyNavigation { get; set; }
        public virtual VehicleType VehicleTypeKeyNavigation { get; set; }
        public virtual ICollection<Expense> Expense { get; set; }
        public virtual ICollection<PurchaseInvoiceDetail> PurchaseInvoiceDetail { get; set; }
        public virtual ICollection<Trip> Trip { get; set; }
        public virtual ICollection<VehicleRent> VehicleRent { get; set; }
    }
}
