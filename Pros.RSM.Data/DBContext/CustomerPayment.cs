using System;
using System.Collections.Generic;

namespace Pros.RSM.Data.DBContext
{
    public partial class CustomerPayment
    {
        public CustomerPayment()
        {
            CustomerRepayment = new HashSet<CustomerRepayment>();
        }

        public long RowKey { get; set; }
        public long CustomerKey { get; set; }
        public decimal PaidAmount { get; set; }
        public DateTime PaymentDate { get; set; }
        public string Remarks { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? ModifiedBy { get; set; }

        public virtual Customer CustomerKeyNavigation { get; set; }
        public virtual ICollection<CustomerRepayment> CustomerRepayment { get; set; }
    }
}
