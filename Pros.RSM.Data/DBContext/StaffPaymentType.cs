using System;
using System.Collections.Generic;

namespace Pros.RSM.Data.DBContext
{
    public partial class StaffPaymentType: IAuditable
    {
        public byte RowKey { get; set; }
        public string PaymentTypeName { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? ModifiedBy { get; set; }
    }
}
