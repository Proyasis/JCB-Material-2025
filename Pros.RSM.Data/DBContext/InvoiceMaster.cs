using System;
using System.Collections.Generic;

namespace Pros.RSM.Data.DBContext
{
    public partial class InvoiceMaster
    {
        public InvoiceMaster()
        {
            InvoiceDetail = new HashSet<InvoiceDetail>();
        }

        public long RowKey { get; set; }
        public short? CompanyKey { get; set; }
        public long? CustomerKey { get; set; }
        public string InvoiceNumber { get; set; }
        public DateTime InvoiceDate { get; set; }
        public long? SerialNumber { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? ModifiedBy { get; set; }

        public virtual Customer CustomerKeyNavigation { get; set; }
        public virtual ICollection<InvoiceDetail> InvoiceDetail { get; set; }
    }
}
