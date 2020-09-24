using System;
using System.Collections.Generic;

namespace Pros.RSM.Data.DBContext
{
    public partial class StaffReceipt
    {
        public StaffReceipt()
        {
            StaffRepayment = new HashSet<StaffRepayment>();
        }

        public long RowKey { get; set; }
        public int StaffKey { get; set; }
        public decimal AmountReceived { get; set; }
        public DateTime ReceiptDate { get; set; }
        public string Remarks { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? ModifiedBy { get; set; }
        public bool? IsAdvanceAutomatic { get; set; }

        public virtual StaffDetails StaffKeyNavigation { get; set; }
        public virtual ICollection<StaffRepayment> StaffRepayment { get; set; }
    }
}
