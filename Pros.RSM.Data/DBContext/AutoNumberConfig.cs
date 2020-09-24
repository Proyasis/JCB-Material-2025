using System;
using System.Collections.Generic;

namespace Pros.RSM.Data.DBContext
{
    public partial class AutoNumberConfig
    {
        public int RowKey { get; set; }
        public short? CompanyKey { get; set; }
        public byte? AutoNumberTypeKey { get; set; }
        public string SufixText { get; set; }
        public string PrefixText { get; set; }
        public byte LeadZeros { get; set; }
        public long? StartValue { get; set; }
        public bool IsActive { get; set; }

        public virtual AutoNumberType AutoNumberTypeKeyNavigation { get; set; }
    }
}
