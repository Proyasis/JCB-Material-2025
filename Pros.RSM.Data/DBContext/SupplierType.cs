using System;
using System.Collections.Generic;

namespace Pros.RSM.Data.DBContext
{
    public partial class SupplierType
    {
        public SupplierType()
        {
            PurchaseInvoice = new HashSet<PurchaseInvoice>();
        }

        public byte RowKey { get; set; }
        public string SupplierTypeName { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? ModifiedBy { get; set; }

        public virtual ICollection<PurchaseInvoice> PurchaseInvoice { get; set; }
    }
}
