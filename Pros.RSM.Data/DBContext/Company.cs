using System;
using System.Collections.Generic;

namespace Pros.RSM.Data.DBContext
{
    public partial class Company
    {
        public Company()
        {
            CompanyMenu = new HashSet<CompanyMenu>();
            Login = new HashSet<Login>();
        }

        public short RowKey { get; set; }
        public string CompanyName { get; set; }
        public bool IsActive { get; set; }
        public string Address { get; set; }
        public string PhoneNumber1 { get; set; }
        public string PhoneNumber2 { get; set; }
        public string EmailId { get; set; }
        public string WebSite { get; set; }
        public string CompanyLogo { get; set; }
        public string Gstinnumber { get; set; }
        public byte? StateKey { get; set; }
        public int? AppUserKey { get; set; }
        public decimal? BaseWorkingDays { get; set; }
        public decimal? OpeningBalance { get; set; }
        public string ActivationKey { get; set; }
        public int? LoginLimit { get; set; }

        public virtual State StateKeyNavigation { get; set; }
        public virtual ICollection<CompanyMenu> CompanyMenu { get; set; }
        public virtual ICollection<Login> Login { get; set; }
    }
}
