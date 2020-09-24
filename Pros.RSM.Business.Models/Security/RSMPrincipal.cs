using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace Pros.RSM.Business.Models.Security
{
    public class RSMPrincipal : IRSMPrincipal
    {
        public RSMPrincipal(string UserId)
        {
            this.Identity = new GenericIdentity(UserId);
        }
        public Int32 UserKey { get; set; }
        public string Name { get; set; }
        public Int32? StaffKey { get; set; }
        public short? CompanyKey { get; set; }
        public string CompanyName { get; set; }
        public short? BranchKey { get; set; }
        public short RoleKey { get; set; }
        public short? DesignationKey { get; set; }
        public bool IsGSTIN { get; set; }
        public IIdentity Identity
        {
            get;
            private set;
        }

        public bool IsInRole(string role)
        {
            return false;
        }
    }
}
