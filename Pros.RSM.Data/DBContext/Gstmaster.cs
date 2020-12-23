using System;
using System.Collections.Generic;

namespace Pros.RSM.Data.DBContext
{
    public partial class Gstmaster
    {
        public Gstmaster()
        {
            ExpenseType = new HashSet<ExpenseType>();
            Trip = new HashSet<Trip>();
            VehicleType = new HashSet<VehicleType>();
        }

        public long RowKey { get; set; }
        public short? CompanyKey { get; set; }
        public string Hsnsaccode { get; set; }
        public string Description { get; set; }
        public decimal Cgstper { get; set; }
        public decimal Sgstper { get; set; }
        public decimal Igstper { get; set; }
        public decimal CessPer { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? ModifiedBy { get; set; }

        public virtual ICollection<ExpenseType> ExpenseType { get; set; }
        public virtual ICollection<Trip> Trip { get; set; }
        public virtual ICollection<VehicleType> VehicleType { get; set; }
    }
}
