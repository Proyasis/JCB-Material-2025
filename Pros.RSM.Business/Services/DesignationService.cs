using Microsoft.EntityFrameworkCore;
using Pros.RSM.Business.Interfaces;
using Pros.RSM.Business.Models.ViewModels;
using Pros.RSM.Business.Resources;
using Pros.RSM.Data.DBContext;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Pros.RSM.Business.Services
{
    public class DesignationService : IDesignationService
    {

        private RSMContext dbContext;

        public DesignationService(RSMContext objDB)
        {
            this.dbContext = objDB;
        }


        public DesignationModel CreateDesignation(DesignationModel model)
        {
            var DesignationCheck = dbContext.Designation.Where(row => (row.CompanyKey ?? DbConstants.User.CompanyKey) == DbConstants.User.CompanyKey && row.DesignationName.ToLower() == model.DesignationName.ToLower()).ToList();
            Designation Designation = new Designation();



            if (DesignationCheck.Count != 0)
            {
                model.Message = ApplicationResources.ErrorDesignationExists;
                model.IsSuccessful = false;
                return model;
            }

            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    byte maxKey = dbContext.Designation.Select(p => p.RowKey).DefaultIfEmpty().Max();
                    Designation.RowKey = Convert.ToByte(maxKey + 1);
                    Designation.DesignationName = model.DesignationName;
                    Designation.IsActive = model.IsActive;
                    Designation.CreatedBy = 1; // TO DO - This value should be from model
                    Designation.CreatedDate = DateTime.UtcNow; // TO DO - UtcNow is correct nor not??
                    dbContext.Designation.Add(Designation);

                    dbContext.SaveChanges();
                    transaction.Commit();
                    model.RowKey = Designation.RowKey;
                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                    ActivityLog.CreateActivityLog(MenuConstants.Vehicle, ActionConstants.Add, DbConstants.LogType.Info, model.RowKey, model.Message);

                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    model.ExceptionMessage = ex.GetBaseException().Message;
                    model.Message = ApplicationResources.FailedToSaveDesignation;
                    model.IsSuccessful = false;
                    ActivityLog.CreateActivityLog(MenuConstants.Vehicle, ActionConstants.Add, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }


        public DesignationModel UpdateDesignation(DesignationModel model)
        {


            var DesignationCheck = dbContext.Designation.Where(row => row.DesignationName.ToLower() == model.DesignationName.ToLower() && row.RowKey != model.RowKey).ToList();
            Designation Designation = new Designation();

            if (DesignationCheck.Count != 0)
            {
                model.Message = ApplicationResources.ErrorDesignationExists;
                model.IsSuccessful = false;
                return model;
            }

            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    Designation = dbContext.Designation.SingleOrDefault(row => row.RowKey == model.RowKey);
                    Designation.DesignationName = model.DesignationName;
                    Designation.IsActive = model.IsActive;
                    Designation.ModifiedBy = 1; // TO DO - This value should be from model
                    Designation.ModifiedDate = DateTime.UtcNow; // TO DO - UtcNow is correct nor not??
                    dbContext.SaveChanges();
                    transaction.Commit();

                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                    ActivityLog.CreateActivityLog(MenuConstants.Designation, ActionConstants.Add, DbConstants.LogType.Info, model.RowKey, model.Message);
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    model.ExceptionMessage = ex.GetBaseException().Message;
                    model.Message = ApplicationResources.FailedToSaveDesignation;
                    model.IsSuccessful = false;
                    ActivityLog.CreateActivityLog(MenuConstants.Designation, ActionConstants.Add, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }


        public List<DesignationModel> GetAllDesignation(string searchText)
        {
            try
            {
                var DesignationList = dbContext.Designation.Where(row => (row.CompanyKey ?? DbConstants.User.CompanyKey) == DbConstants.User.CompanyKey && row.DesignationName.Contains(searchText ?? ""))
                                      .Select(row => new DesignationModel
                                      {
                                          RowKey = row.RowKey,
                                          DesignationName = row.DesignationName,
                                          CompanyKey = row.CompanyKey,
                                          // IsActiveText = p.IsActive == true ? ApplicationResources.Yes : ApplicationResources.No
                                          IsActive = row.IsActive
                                      }).ToList();
                return DesignationList;
            }
            catch (Exception)
            {
                //  ActivityLog.CreateActivityLog(MenuConstants.Designation, ActionConstants.View, DbConstants.LogType.Error, null, ex.GetBaseException().Message);
                return new List<DesignationModel>();

            }
        }

        public DesignationModel GetDesignationById(int? id)
        {
            try
            {
                DesignationModel model = new DesignationModel();
                model = dbContext.Designation.Select(row => new DesignationModel
                {
                    RowKey = row.RowKey,
                    DesignationName = row.DesignationName,
                    IsActive = row.IsActive
                }).Where(x => x.RowKey == id).FirstOrDefault();
                if (model == null)
                {
                    model = new DesignationModel();
                }
                return model;
            }
            catch (Exception)
            {
                // ActivityLog.CreateActivityLog(MenuConstants.Designation, ActionConstants.View, DbConstants.LogType.Error, id, ex.GetBaseException().Message);
                return new DesignationModel();

            }
        }
        public DesignationModel DeleteDesignation(DesignationModel model)
        {
            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    Designation DesignationModel = dbContext.Designation.SingleOrDefault(row => row.RowKey == model.RowKey);
                    dbContext.DesignationPermission.RemoveRange(dbContext.DesignationPermission.Where(row => row.DesignationKey == DesignationModel.RowKey).ToList());
                    dbContext.Designation.Remove(DesignationModel);
                    dbContext.SaveChanges();
                    transaction.Commit();
                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                    // ActivityLog.CreateActivityLog(MenuConstants.Designation, ActionConstants.Delete, DbConstants.LogType.Info, model.RowKey, model.Message);


                }
                catch (DbUpdateException ex)
                {
                    transaction.Rollback();
                    if (ex.GetBaseException().Message.ToUpper().Contains(ApplicationResources.ForeignKeyError.ToUpper()))
                    {
                        model.Message = ApplicationResources.CantDeleteDesignation;
                        model.IsSuccessful = false;

                        //  ActivityLog.CreateActivityLog(MenuConstants.Designation, ActionConstants.Delete, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                    }
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    model.Message = ApplicationResources.FailedToDeleteDesignation;
                    model.IsSuccessful = false;

                    //  ActivityLog.CreateActivityLog(MenuConstants.Designation, ActionConstants.Delete, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }
        public DesignationModel CheckDesignationNameExists(DesignationModel model)
        {
            if (dbContext.Designation.Where(x => x.DesignationName.ToLower() == model.DesignationName.ToLower() && x.RowKey != model.RowKey && x.CompanyKey == DbConstants.User.CompanyKey).Any())
            {
                model.IsSuccessful = false;
                model.Message = ApplicationResources.ErrorDesignationNameExists;
            }
            else
            {
                model.IsSuccessful = true;
                model.Message = "";
            }
            return model;
        }

        #region DesignationPermission

        public StaffUserPermissionViewModel GetDesignationPermissionsById(byte DesignationKey)
        {
            try
            {
                StaffUserPermissionViewModel model = new StaffUserPermissionViewModel();
                string[] TaxMenus = { MenuConstants.Invoice, MenuConstants.GSTFiling };
                model.UserPermissions =
                    (from M in dbContext.Menu.Where(row => (!row.CompanyMenu.Any(x => x.IsActive) || row.CompanyMenu.Any(x => x.IsActive && x.CompanyKey == DbConstants.User.CompanyKey)) && (!row.CompanyMenu.Any(x => !x.IsActive && x.CompanyKey == DbConstants.User.CompanyKey)) && (DbConstants.User.IsGSTIN || (!DbConstants.User.IsGSTIN && !TaxMenus.Contains(row.MenuCode))))
                     select new UserPermissionViewModel
                     {
                         RowKey = null,
                         //MenTypeKey=M.MenuTypeKey,
                         //MenuTypeName=M.MenuType.MenuTypeName,
                         MenuKey = M.RowKey,
                         MenuName = M.MenuName,
                         ActionKey = null,
                         ActionName = null,
                         IsActive = false,
                         DisplayOrder = M.DisplayOrder,
                         MenuTypeDisplayOrder = M.MenuTypeKeyNavigation.DisplayOrder
                     }).Union(from MA in dbContext.MenuAction.Where(row => (!row.MenuKeyNavigation.CompanyMenu.Any(x => x.IsActive) || row.MenuKeyNavigation.CompanyMenu.Any(x => x.IsActive && x.CompanyKey == DbConstants.User.CompanyKey)) && (!row.MenuKeyNavigation.CompanyMenu.Any(x => !x.IsActive && x.CompanyKey == DbConstants.User.CompanyKey)) &&( DbConstants.User.IsGSTIN || (!DbConstants.User.IsGSTIN && !TaxMenus.Contains(row.MenuKeyNavigation.MenuCode))))
                              join UP in dbContext.DesignationPermission.Where(x => x.DesignationKey == DesignationKey && x.CompanyKey == DbConstants.User.CompanyKey)
                              on new { MA.MenuKey, MA.ActionKey } equals new { MenuKey = UP.MenuKey ?? 0, ActionKey = UP.ActionKey ?? 0 }
                              into UPL
                              from UP in UPL.DefaultIfEmpty()
                              select new UserPermissionViewModel
                              {
                                  RowKey = UP.RowKey,
                                  //MenTypeKey=UP.MenuTypeKey,
                                  //MenuTypeName=M.MenuType.MenuTypeName,
                                  MenuKey = UP.RowKey != null ? UP.MenuKey : MA.MenuKey,
                                  MenuName = MA.MenuKeyNavigation.MenuName,
                                  ActionKey = UP.RowKey != null ? UP.ActionKey : MA.ActionKey,
                                  ActionName = MA.ActionKeyNavigation.ActionName,
                                  IsActive = UP.IsActive,
                                  DisplayOrder = 0,
                                  MenuTypeDisplayOrder = 0
                              }).OrderBy(x => x.MenuTypeDisplayOrder).ThenBy(x => x.DisplayOrder).ToList();
                FillActions(model);
                FillMenus(model);
                return model;
            }
            catch (Exception ex)
            {
                ActivityLog.CreateActivityLog(MenuConstants.StaffDetails, ActionConstants.Edit, DbConstants.LogType.Error, DesignationKey, ex.GetBaseException().Message);
                return new StaffUserPermissionViewModel();
            }
        }

        public StaffUserPermissionViewModel UpdateDesignationUserPermission(StaffUserPermissionViewModel model)
        {
            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    FillActions(model);
                    FillMenus(model);
                    StaffDetails StaffDetailsModel = new StaffDetails();

                    CreateUserPermission(model.UserPermissions.Where(row => row.RowKey == null).ToList(), model.DesignationKey);
                    UpdateUserPermission(model.UserPermissions.Where(row => row.RowKey != null).ToList());
                    dbContext.SaveChanges();
                    transaction.Commit();
                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                    ActivityLog.CreateActivityLog(MenuConstants.StaffDetails, ActionConstants.Edit, DbConstants.LogType.Info, model.StaffDetailsKey, model.Message);
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    model.Message = ApplicationResources.FailedToSaveStaffUserPermission;
                    model.IsSuccessful = false;
                    ActivityLog.CreateActivityLog(MenuConstants.StaffDetails, ActionConstants.Edit, DbConstants.LogType.Error, model.StaffDetailsKey, ex.GetBaseException().Message);
                }

            }
            return model;
        }

        private void CreateUserPermission(List<UserPermissionViewModel> modelList, byte DesignationKey)
        {
            Int64 maxKey = dbContext.DesignationPermission.Select(p => p.RowKey).DefaultIfEmpty().Max();
            foreach (UserPermissionViewModel model in modelList)
            {

                DesignationPermission userPermissionModel = new DesignationPermission();
                userPermissionModel.RowKey = Convert.ToInt32(maxKey + 1);
                userPermissionModel.CompanyKey = DbConstants.User.CompanyKey;
                userPermissionModel.DesignationKey = DesignationKey;
                userPermissionModel.MenuKey = model.MenuKey;
                userPermissionModel.ActionKey = model.ActionKey;
                userPermissionModel.IsActive = model.IsActive ?? false;
                dbContext.DesignationPermission.Add(userPermissionModel);
                maxKey++;

            }

        }
        private void UpdateUserPermission(List<UserPermissionViewModel> modelList)
        {
            foreach (UserPermissionViewModel model in modelList)
            {

                DesignationPermission userPermissionModel = new DesignationPermission();
                userPermissionModel = dbContext.DesignationPermission.SingleOrDefault(row => row.RowKey == model.RowKey);
                userPermissionModel.MenuKey = model.MenuKey;
                userPermissionModel.ActionKey = model.ActionKey;
                userPermissionModel.IsActive = model.IsActive ?? false;
            }
        }

        private void FillActions(StaffUserPermissionViewModel model)
        {
            model.Actions = dbContext.Action.Where(row => row.IsActive).Select(row => new SelectListModel
            {
                RowKey = row.RowKey,
                Text = row.ActionName
            }).ToList();
        }
        private void FillMenus(StaffUserPermissionViewModel model)
        {
            model.Menus = dbContext.Menu.Where(row => row.IsActive && (!row.CompanyMenu.Any(x => x.IsActive) || row.CompanyMenu.Any(x => x.IsActive && x.CompanyKey == DbConstants.User.CompanyKey)) && (!row.CompanyMenu.Any(x => !x.IsActive && x.CompanyKey == DbConstants.User.CompanyKey)) && row.MenuTypeKeyNavigation.IsActive).OrderBy(x => x.MenuTypeKeyNavigation.DisplayOrder).ThenBy(x => x.DisplayOrder).Select(row => new SelectListModel
            {
                RowKey = row.RowKey,
                Text = row.MenuName
            }).ToList();
        }

        #endregion


    }
}
