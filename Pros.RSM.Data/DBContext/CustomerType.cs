using System;
using System.Collections.Generic;

namespace Pros.RSM.Data.DBContext
{
    public partial class CustomerType
    {
        public CustomerType()
        {
            Customer = new HashSet<Customer>();
            PurchaseInvoice = new HashSet<PurchaseInvoice>();
            Trip = new HashSet<Trip>();
        }

        public byte RowKey { get; set; }
        public string CustomerTypeName { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? ModifiedBy { get; set; }

        public virtual ICollection<Customer> Customer { get; set; }
        public virtual ICollection<PurchaseInvoice> PurchaseInvoice { get; set; }
        public virtual ICollection<Trip> Trip { get; set; }
    }
}
