using System;
using System.Collections.Generic;

namespace Pros.RSM.Data.DBContext
{
    public partial class Role
    {
        public Role()
        {
            Login = new HashSet<Login>();
        }

        public short RowKey { get; set; }
        public string RoleName { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? ModifiedBy { get; set; }

        public virtual ICollection<Login> Login { get; set; }
    }
}
