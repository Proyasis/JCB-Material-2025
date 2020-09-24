using Microsoft.AspNetCore.Mvc;
using Pros.RSM.Business.Interfaces;
using Pros.RSM.Business.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Pros.RSM.UI.ViewComponents
{
    public class MenuListViewComponent : ViewComponent
    {
        private ISharedService sharedService;

        public MenuListViewComponent(ISharedService objSharedService)
        {
            this.sharedService = objSharedService;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            MenuViewModel model = new MenuViewModel();
            List<MenuViewModel> modelList = new List<MenuViewModel>();
            modelList = sharedService.GetMenuByUserId(model);
            return  View(modelList);
        }
    }
}
