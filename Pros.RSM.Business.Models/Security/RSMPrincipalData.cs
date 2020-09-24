using System;
using System.Collections.Generic;
using System.Text;

namespace Pros.RSM.Business.Models.Security
{
    public class RSMPrincipalData
    {
        public Int32 UserKey { get; set; }
      
        public string Name { get; set; }
        public Int32? StaffKey { get; set; }
        public short? CompanyKey { get; set; }
        public string CompanyName { get; set; }
        public short? BranchKey { get; set; }
        public short RoleKey { get; set; }
        public short? DesignationKey { get; set; }
        public bool IsGSTIN { get; set; }
        public string TokenString { get; set; }
        public string ProductKey { get; set; }
        public string ApiURL { get; set; }
        public DateTime? TokenExpire { get; set; }
    }
}
