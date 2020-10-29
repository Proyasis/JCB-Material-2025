using Pros.RSM.Business.Models.ViewModels;
using System.Collections.Generic;

namespace Pros.RSM.Business.Interfaces
{
    public interface ISharedService
    {
        //List<SelectListModel> GetBranches();

        List<MenuViewModel> GetMenuByUserId(MenuViewModel model);
        bool CheckCompanyMenu(string MenuCode);
    }
}
