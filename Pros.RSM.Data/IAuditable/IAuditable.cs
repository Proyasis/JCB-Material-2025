using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pros.RSM.Data.DBContext
{
    public interface IAuditable
    {
        DateTime CreatedDate { get; set; }
        int CreatedBy { get; set; }
        Nullable<DateTime> ModifiedDate { get; set; }
        Nullable<int> ModifiedBy { get; set; }
    }
}
