using System;
using System.Collections.Generic;

namespace Pros.RSM.Data.DBContext
{
    public partial class Action
    {
        public Action()
        {
            DesignationPermission = new HashSet<DesignationPermission>();
            MenuAction = new HashSet<MenuAction>();
            UserPermission = new HashSet<UserPermission>();
        }

        public short RowKey { get; set; }
        public string ActionCode { get; set; }
        public string ActionName { get; set; }
        public bool IsActive { get; set; }
        public DateTime DateAdded { get; set; }
        public int AddedBy { get; set; }
        public DateTime? DateModified { get; set; }
        public int? ModifiedBy { get; set; }

        public virtual ICollection<DesignationPermission> DesignationPermission { get; set; }
        public virtual ICollection<MenuAction> MenuAction { get; set; }
        public virtual ICollection<UserPermission> UserPermission { get; set; }
    }
}
