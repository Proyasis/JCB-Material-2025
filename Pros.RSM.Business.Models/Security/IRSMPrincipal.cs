using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace Pros.RSM.Business.Models.Security
{
    public interface IRSMPrincipal : IPrincipal
    {
        Int32 UserKey { get; set; }
        string Name { get; set; }
    }
}
