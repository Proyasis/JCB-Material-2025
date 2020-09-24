using System;
using System.Collections.Generic;

namespace Pros.RSM.Data.DBContext
{
    public partial class AutoNumberType
    {
        public AutoNumberType()
        {
            AutoNumberConfig = new HashSet<AutoNumberConfig>();
        }

        public byte RowKey { get; set; }
        public string AutoNumberName { get; set; }
        public bool IsActive { get; set; }

        public virtual ICollection<AutoNumberConfig> AutoNumberConfig { get; set; }
    }
}
