using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pros.RSM.Business.Models.ViewModels;

namespace Pros.RSM.Business.Interfaces
{
    public interface ISharedService
    {
        //List<SelectListModel> GetBranches();

        List<MenuViewModel> GetMenuByUserId(MenuViewModel model);
      
    }
}
