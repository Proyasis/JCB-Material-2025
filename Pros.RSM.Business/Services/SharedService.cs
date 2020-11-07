using Pros.RSM.Business.Interfaces;
using Pros.RSM.Business.Models.ViewModels;
using Pros.RSM.Data.DBContext;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Pros.RSM.Business.Services
{
    public class SharedService : ISharedService
    {
        private RSMContext dbContext;

        public SharedService(RSMContext objDB)
        {
            this.dbContext = objDB;
        }
        //public List<SelectListModel> GetBranches()
        //{

        //    return (dbContext.Branches.Select(row => new SelectListModel
        //    {
        //        RowKey = row.RowKey,
        //        Text = row.BranchName
        //    }).ToList());

        //}

        public List<MenuViewModel> GetMenuByUserId(MenuViewModel model)
        {
            string[] TaxMenus = { MenuConstants.Invoice, MenuConstants.GSTFiling };
            string[] NonMenuCodes = { MenuConstants.ChangePassword };
            List<MenuViewModel> menuList = new List<MenuViewModel>();
            if (DbConstants.User.RoleKey != DbConstants.Role.Admin)
            {
                int? StaffDetailKey = dbContext.Login.Where(row => row.RowKey == DbConstants.User.UserKey).Select(row => row.StaffDetailsKey).FirstOrDefault();
                menuList = dbContext.MenuType.Where(row => row.IsActive).OrderBy(row => row.DisplayOrder).Select(row => new MenuViewModel
                {
                    RowKey = row.RowKey,
                    MenuTypeName = row.MenuTypeName,
                    IconClassName = row.IconClassName,
                    MenuDetails = dbContext.UserPermission.Where(M => M.IsActive && (!M.MenuKeyNavigation.CompanyMenu.Any(x => x.IsActive) || M.MenuKeyNavigation.CompanyMenu.Any(x => x.CompanyKey == DbConstants.User.CompanyKey)) && (!M.MenuKeyNavigation.CompanyMenu.Any(x => !x.IsActive && x.CompanyKey == DbConstants.User.CompanyKey)) && M.MenuKeyNavigation.IsActive && M.MenuKeyNavigation.MenuTypeKeyNavigation.IsActive && M.MenuKeyNavigation.MenuTypeKey == row.RowKey && M.StaffDetailsKey == StaffDetailKey && M.ActionKey == 1 && !NonMenuCodes.Contains(M.MenuKeyNavigation.MenuCode)
                    && (DbConstants.User.IsGSTIN || (!DbConstants.User.IsGSTIN && !TaxMenus.Contains(M.MenuKeyNavigation.MenuCode)))
                    ).OrderBy(M => M.MenuKeyNavigation.DisplayOrder).Select(M => new MenuDetailViewModel
                    {
                        MenuName = M.MenuKeyNavigation.MenuName,
                        MenuCode = M.MenuKeyNavigation.MenuCode,
                        ActionName = M.MenuKeyNavigation.ActionName,
                        ControllerName = M.MenuKeyNavigation.ControllerName,
                        OptionalParameter = M.MenuKeyNavigation.OptionalParameter,
                        IconClassName = M.MenuKeyNavigation.IconClassName

                    }).ToList()

                }).ToList();
                foreach (var item in menuList)
                {
                    if (item.MenuDetails.Count == 0)
                    {
                        item.MenuDetails = dbContext.DesignationPermission.Where(M => M.CompanyKey == DbConstants.User.CompanyKey && M.IsActive && (!M.MenuKeyNavigation.CompanyMenu.Any(x => x.IsActive) || M.MenuKeyNavigation.CompanyMenu.Any(x => x.IsActive && x.CompanyKey == DbConstants.User.CompanyKey)) && (!M.MenuKeyNavigation.CompanyMenu.Any(x => !x.IsActive && x.CompanyKey == DbConstants.User.CompanyKey)) && M.MenuKeyNavigation.IsActive && M.MenuKeyNavigation.MenuTypeKeyNavigation.IsActive && M.MenuKeyNavigation.MenuTypeKey == item.RowKey && M.DesignationKey == DbConstants.User.DesignationKey && M.ActionKey == 1 && !NonMenuCodes.Contains(M.MenuKeyNavigation.MenuCode)
                      && (DbConstants.User.IsGSTIN || (!DbConstants.User.IsGSTIN && !TaxMenus.Contains(M.MenuKeyNavigation.MenuCode)))
                    ).OrderBy(M => M.MenuKeyNavigation.DisplayOrder).Select(M => new MenuDetailViewModel
                    {
                        MenuName = M.MenuKeyNavigation.MenuName,
                        MenuCode = M.MenuKeyNavigation.MenuCode,
                        ActionName = M.MenuKeyNavigation.ActionName,
                        ControllerName = M.MenuKeyNavigation.ControllerName,
                        OptionalParameter = M.MenuKeyNavigation.OptionalParameter,
                        IconClassName = M.MenuKeyNavigation.IconClassName

                    }).ToList();
                    }
                }
            }
            else
            {
                menuList = dbContext.MenuType.Where(row => row.IsActive).OrderBy(row => row.DisplayOrder).Select(row => new MenuViewModel
                {
                    RowKey = row.RowKey,
                    MenuTypeName = row.MenuTypeName,
                    IconClassName = row.IconClassName,
                    MenuDetails = dbContext.MenuAction.Where(M => M.IsActive && (!M.MenuKeyNavigation.CompanyMenu.Any(x => x.IsActive) || M.MenuKeyNavigation.CompanyMenu.Any(x => x.IsActive && x.CompanyKey == DbConstants.User.CompanyKey)) && (!M.MenuKeyNavigation.CompanyMenu.Any(x => !x.IsActive && x.CompanyKey == DbConstants.User.CompanyKey)) && M.MenuKeyNavigation.IsActive && M.MenuKeyNavigation.MenuTypeKeyNavigation.IsActive && M.MenuKeyNavigation.MenuTypeKey == row.RowKey && M.ActionKey == 1 && !NonMenuCodes.Contains(M.MenuKeyNavigation.MenuCode)
                        && (DbConstants.User.IsGSTIN || (!DbConstants.User.IsGSTIN && !TaxMenus.Contains(M.MenuKeyNavigation.MenuCode)))
                    ).OrderBy(M => M.MenuKeyNavigation.DisplayOrder).Select(M => new MenuDetailViewModel
                    {
                        MenuName = M.MenuKeyNavigation.MenuName,
                        MenuCode = M.MenuKeyNavigation.MenuCode,
                        ActionName = M.MenuKeyNavigation.ActionName,
                        ControllerName = M.MenuKeyNavigation.ControllerName,
                        OptionalParameter = M.MenuKeyNavigation.OptionalParameter,
                        IconClassName = M.MenuKeyNavigation.IconClassName

                    }).ToList()
                }).ToList();

            }
            return menuList;
        }

        public bool CheckCompanyMenu(string MenuCode)
        {
            return (!dbContext.CompanyMenu.Any(x => x.MenuKeyNavigation.MenuCode == MenuCode && x.IsActive) || dbContext.CompanyMenu.Any(x => x.MenuKeyNavigation.MenuCode == MenuCode && x.CompanyKey == DbConstants.User.CompanyKey && x.IsActive)) && !dbContext.CompanyMenu.Any(x => x.MenuKeyNavigation.MenuCode == MenuCode && x.CompanyKey == DbConstants.User.CompanyKey && !x.IsActive);
        }


    }
}
