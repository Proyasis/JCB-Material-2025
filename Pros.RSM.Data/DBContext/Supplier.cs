using System;
using System.Collections.Generic;

namespace Pros.RSM.Data.DBContext
{
    public partial class Supplier
    {
        public Supplier()
        {
            PurchaseInvoice = new HashSet<PurchaseInvoice>();
            SupplierOpening = new HashSet<SupplierOpening>();
            SupplierPayment = new HashSet<SupplierPayment>();
        }

        public long RowKey { get; set; }
        public short? CompanyKey { get; set; }
        public string SupplierName { get; set; }
        public string MobileNumber { get; set; }
        public string ContactAddress { get; set; }
        public decimal? OpeningBalance { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? ModifiedBy { get; set; }
        public bool? IsRegistered { get; set; }
        public byte? StateKey { get; set; }
        public string Gstinnumber { get; set; }

        public virtual State StateKeyNavigation { get; set; }
        public virtual ICollection<PurchaseInvoice> PurchaseInvoice { get; set; }
        public virtual ICollection<SupplierOpening> SupplierOpening { get; set; }
        public virtual ICollection<SupplierPayment> SupplierPayment { get; set; }
    }
}
