using System;
using System.Collections.Generic;

namespace Pros.RSM.Data.DBContext
{
    public partial class Login
    {
        public int RowKey { get; set; }
        public string AppUserName { get; set; }
        public short? CompanyKey { get; set; }
        public string LoginId { get; set; }
        public byte[] Password { get; set; }
        public int? StaffDetailsKey { get; set; }
        public short? RoleKey { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? ModifiedBy { get; set; }
        public string PhoneNo { get; set; }
        public string EmailId { get; set; }

        public virtual Company CompanyKeyNavigation { get; set; }
        public virtual Role RoleKeyNavigation { get; set; }
        public virtual StaffDetails StaffDetailsKeyNavigation { get; set; }
    }
}
