using System;
using System.Collections.Generic;

namespace Pros.RSM.Data.DBContext
{
    public partial class ActivityLog
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public string Thread { get; set; }
        public string Level { get; set; }
        public string Logger { get; set; }
        public string Message { get; set; }
        public string Exception { get; set; }
        public int? AppUserKey { get; set; }
        public string MenuCode { get; set; }
        public string ActionCode { get; set; }
        public string HostName { get; set; }
        public string RowKey { get; set; }
    }
}
