using System;
using System.Collections.Generic;

namespace Pros.RSM.Data.DBContext
{
    public partial class PurchaseInvoicePayment
    {
        public long RowKey { get; set; }
        public long PurchaseInvoiceKey { get; set; }
        public long SupplierPaymentKey { get; set; }
        public decimal? Discount { get; set; }
        public DateTime PaymentDate { get; set; }
        public decimal PaidAmount { get; set; }
        public string Remarks { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? ModifiedBy { get; set; }

        public virtual PurchaseInvoice PurchaseInvoiceKeyNavigation { get; set; }
        public virtual SupplierPayment SupplierPaymentKeyNavigation { get; set; }
    }
}
