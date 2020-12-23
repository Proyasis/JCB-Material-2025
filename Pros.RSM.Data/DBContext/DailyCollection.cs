using System;
using System.Collections.Generic;

namespace Pros.RSM.Data.DBContext
{
    public partial class DailyCollection
    {
        public DailyCollection()
        {
            DailyCollectionDetail = new HashSet<DailyCollectionDetail>();
            DailyCollectionExpense = new HashSet<DailyCollectionExpense>();
            DailyCollectionPayment = new HashSet<DailyCollectionPayment>();
        }

        public long RowKey { get; set; }
        public int StaffKey { get; set; }
        public DateTime CollectionDate { get; set; }
        public decimal? Amount { get; set; }
        public string Remarks { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? ModifiedBy { get; set; }
        public decimal? ExpenseAmount { get; set; }

        public virtual StaffDetails StaffKeyNavigation { get; set; }
        public virtual ICollection<DailyCollectionDetail> DailyCollectionDetail { get; set; }
        public virtual ICollection<DailyCollectionExpense> DailyCollectionExpense { get; set; }
        public virtual ICollection<DailyCollectionPayment> DailyCollectionPayment { get; set; }
    }
}
