using System;
using System.Collections.Generic;

namespace Pros.RSM.Data.DBContext
{
    public partial class Audit
    {
        public long RowKey { get; set; }
        public string TableName { get; set; }
        public string ActionName { get; set; }
        public string PrimaryKey { get; set; }
        public string ChangedValues { get; set; }
        public DateTime DateAdded { get; set; }
        public int AddedBy { get; set; }
    }
}
