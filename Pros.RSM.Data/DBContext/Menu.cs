using System;
using System.Collections.Generic;

namespace Pros.RSM.Data.DBContext
{
    public partial class Menu
    {
        public Menu()
        {
            CompanyMenu = new HashSet<CompanyMenu>();
            DesignationPermission = new HashSet<DesignationPermission>();
            MenuAccess = new HashSet<MenuAccess>();
            MenuAction = new HashSet<MenuAction>();
            UserPermission = new HashSet<UserPermission>();
        }

        public int RowKey { get; set; }
        public short MenuTypeKey { get; set; }
        public string MenuCode { get; set; }
        public string MenuName { get; set; }
        public string ActionName { get; set; }
        public string ControllerName { get; set; }
        public string OptionalParameter { get; set; }
        public string IconClassName { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; }
        public DateTime DateAdded { get; set; }
        public int AddedBy { get; set; }
        public DateTime? DateModified { get; set; }
        public int? ModifiedBy { get; set; }

        public virtual MenuType MenuTypeKeyNavigation { get; set; }
        public virtual ICollection<CompanyMenu> CompanyMenu { get; set; }
        public virtual ICollection<DesignationPermission> DesignationPermission { get; set; }
        public virtual ICollection<MenuAccess> MenuAccess { get; set; }
        public virtual ICollection<MenuAction> MenuAction { get; set; }
        public virtual ICollection<UserPermission> UserPermission { get; set; }
    }
}
