using System;
using System.Collections.Generic;

namespace Pros.RSM.Data.DBContext
{
    public partial class OpeningReceipt
    {
        public long RowKey { get; set; }
        public long CustomerOpeningKey { get; set; }
        public long? ReceiptKey { get; set; }
        public DateTime ReceiptDate { get; set; }
        public decimal? Discount { get; set; }
        public decimal ReceivedAmount { get; set; }
        public string Remarks { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? ModifiedBy { get; set; }

        public virtual CustomerOpening CustomerOpeningKeyNavigation { get; set; }
        public virtual CustomerReceipt ReceiptKeyNavigation { get; set; }
    }
}
