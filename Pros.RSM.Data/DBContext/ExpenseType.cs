using System;
using System.Collections.Generic;

namespace Pros.RSM.Data.DBContext
{
    public partial class ExpenseType
    {
        public ExpenseType()
        {
            Expense = new HashSet<Expense>();
            PurchaseInvoiceDetail = new HashSet<PurchaseInvoiceDetail>();
        }

        public int RowKey { get; set; }
        public short? CompanyKey { get; set; }
        public string ExpenseTypeName { get; set; }
        public bool IsVehicleExpense { get; set; }
        public bool? IsTaxable { get; set; }
        public long? GstmasterKey { get; set; }
        public byte? DefaultUnitKey { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? ModifiedBy { get; set; }

        public virtual Gstmaster GstmasterKeyNavigation { get; set; }
        public virtual ICollection<Expense> Expense { get; set; }
        public virtual ICollection<PurchaseInvoiceDetail> PurchaseInvoiceDetail { get; set; }
    }
}
