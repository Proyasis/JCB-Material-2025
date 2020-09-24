using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pros.RSM.Business.Models.ViewModels
{
    public class MenuViewModel : BaseModel
    {
        public MenuViewModel()
        {
            MenuDetails = new List<MenuDetailViewModel>();
        }
        public int RowKey { get; set; }
        public string MenuTypeName { get; set; }
        public string IconClassName { get; set; }

        public List<MenuDetailViewModel> MenuDetails { get; set; }
    }
    public class MenuDetailViewModel
    {
        public string MenuCode { get; set; }
        public string MenuName { get; set; }
        public string ActionName { get; set; }
        public string ControllerName { get; set; }
        public string OptionalParameter { get; set; }
        public string IconClassName { get; set; }

    }
}
