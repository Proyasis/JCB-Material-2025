using System;
using System.Collections.Generic;

namespace Pros.RSM.Data.DBContext
{
    public partial class MenuType
    {
        public MenuType()
        {
            Menu = new HashSet<Menu>();
        }

        public short RowKey { get; set; }
        public string MenuTypeName { get; set; }
        public string IconClassName { get; set; }
        public short DisplayOrder { get; set; }
        public bool IsActive { get; set; }
        public DateTime DateAdded { get; set; }
        public int AddedBy { get; set; }
        public DateTime? DateModified { get; set; }
        public int? ModifiedBy { get; set; }

        public virtual ICollection<Menu> Menu { get; set; }
    }
}
