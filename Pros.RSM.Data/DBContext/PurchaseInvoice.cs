using System;
using System.Collections.Generic;

namespace Pros.RSM.Data.DBContext
{
    public partial class PurchaseInvoice
    {
        public PurchaseInvoice()
        {
            PurchaseInvoiceDetail = new HashSet<PurchaseInvoiceDetail>();
            PurchaseInvoicePayment = new HashSet<PurchaseInvoicePayment>();
        }

        public long RowKey { get; set; }
        public short? CompanyKey { get; set; }
        public DateTime? InvoiceDate { get; set; }
        public string InvoiceNumber { get; set; }
        public byte? SupplierTypeKey { get; set; }
        public long? SupplierKey { get; set; }
        public string OneTimeSupplieName { get; set; }
        public string OneTimeSuppliePhone { get; set; }
        public string OneTimeSupplieAddress { get; set; }
        public bool? IsRegistered { get; set; }
        public byte? OneTimeSupplierStateKey { get; set; }
        public string OneTimeSupplierGstinnumber { get; set; }
        public decimal? TotalAmount { get; set; }
        public decimal? Discount { get; set; }
        public decimal? RoundOff { get; set; }
        public decimal? DueAmount { get; set; }
        public byte? TaxRateTypeKey { get; set; }
        public long? PaymentKey { get; set; }
        public string VoucherNumber { get; set; }
        public int SerialNumber { get; set; }
        public string Remarks { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? ModifiedBy { get; set; }

        public virtual SupplierPayment PaymentKeyNavigation { get; set; }
        public virtual Supplier SupplierKeyNavigation { get; set; }
        public virtual SupplierType SupplierTypeKeyNavigation { get; set; }
        public virtual ICollection<PurchaseInvoiceDetail> PurchaseInvoiceDetail { get; set; }
        public virtual ICollection<PurchaseInvoicePayment> PurchaseInvoicePayment { get; set; }
    }
}
