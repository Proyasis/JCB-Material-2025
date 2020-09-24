using System;
using System.Collections.Generic;

namespace Pros.RSM.Data.DBContext
{
    public partial class BloodGroup
    {
        public byte RowKey { get; set; }
        public string BloodGroupName { get; set; }
        public string BloodGroupNameLocal { get; set; }
        public byte DisplayOrder { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime ModifiedDate { get; set; }
        public int ModifiedBy { get; set; }
    }
}
