using System;
using System.Collections.Generic;

namespace Pros.RSM.Data.DBContext
{
    public partial class PurchaseInvoiceDetail
    {
        public long RowKey { get; set; }
        public long PurchaseInvoiceKey { get; set; }
        public int ExpenseTypeKey { get; set; }
        public decimal? PurchasedUnit { get; set; }
        public byte? UnitOfMeasureKey { get; set; }
        public decimal? Rate { get; set; }
        public decimal? RateWithGst { get; set; }
        public decimal? Amount { get; set; }
        public decimal? AmountWithGst { get; set; }
        public decimal? Cgstper { get; set; }
        public decimal? Cgstamount { get; set; }
        public decimal? Sgstper { get; set; }
        public decimal? Sgstamount { get; set; }
        public decimal? Igstper { get; set; }
        public decimal? Igstamount { get; set; }
        public int? VehicleKey { get; set; }
        public string Remarks { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? ModifiedBy { get; set; }

        public virtual ExpenseType ExpenseTypeKeyNavigation { get; set; }
        public virtual PurchaseInvoice PurchaseInvoiceKeyNavigation { get; set; }
        public virtual Vehicle VehicleKeyNavigation { get; set; }
    }
}
