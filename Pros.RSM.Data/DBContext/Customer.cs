using System;
using System.Collections.Generic;

namespace Pros.RSM.Data.DBContext
{
    public partial class Customer
    {
        public Customer()
        {
            CustomerOpening = new HashSet<CustomerOpening>();
            CustomerPayment = new HashSet<CustomerPayment>();
            CustomerReceipt = new HashSet<CustomerReceipt>();
            InvoiceMaster = new HashSet<InvoiceMaster>();
            Site = new HashSet<Site>();
            Trip = new HashSet<Trip>();
            VehicleRent = new HashSet<VehicleRent>();
        }

        public long RowKey { get; set; }
        public short? CompanyKey { get; set; }
        public string CustomerName { get; set; }
        public string MobileNumber { get; set; }
        public string ContactAddress { get; set; }
        public byte CustomerTypeKey { get; set; }
        public decimal? OpeningBalance { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? ModifiedBy { get; set; }
        public byte? StateKey { get; set; }
        public string Gstinnumber { get; set; }

        public virtual CustomerType CustomerTypeKeyNavigation { get; set; }
        public virtual State StateKeyNavigation { get; set; }
        public virtual ICollection<CustomerOpening> CustomerOpening { get; set; }
        public virtual ICollection<CustomerPayment> CustomerPayment { get; set; }
        public virtual ICollection<CustomerReceipt> CustomerReceipt { get; set; }
        public virtual ICollection<InvoiceMaster> InvoiceMaster { get; set; }
        public virtual ICollection<Site> Site { get; set; }
        public virtual ICollection<Trip> Trip { get; set; }
        public virtual ICollection<VehicleRent> VehicleRent { get; set; }
    }
}
