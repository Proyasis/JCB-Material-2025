using System;
using System.Collections.Generic;

namespace Pros.RSM.Data.DBContext
{
    public partial class Status
    {
        public byte RowKey { get; set; }
        public string StatusName { get; set; }
        public byte IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
    }
}
