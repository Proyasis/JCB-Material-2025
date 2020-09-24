using System;
using System.Collections.Generic;

namespace Pros.RSM.Data.DBContext
{
    public partial class UnitOfMeasure
    {
        public byte RowKey { get; set; }
        public string Uomcode { get; set; }
        public string Uomname { get; set; }
        public string Uomgstcode { get; set; }
        public string Uomgstname { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? ModifiedBy { get; set; }
    }
}
