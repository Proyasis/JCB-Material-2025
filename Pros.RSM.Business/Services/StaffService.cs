using Microsoft.EntityFrameworkCore;
using Pros.RSM.Business.Common;
using Pros.RSM.Business.Interfaces;
using Pros.RSM.Business.Models.ViewModels;
using Pros.RSM.Business.Resources;
using Pros.RSM.Data.DBContext;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Pros.RSM.Business.Services
{
    public class StaffService : IStaffService
    {
        private RSMContext dbContext;

        public StaffService(RSMContext objDB)
        {
            this.dbContext = objDB;
        }

        public StaffDetailModel CreateStaff(StaffDetailModel model)
        {
            //var StaffCheck = dbContext.StaffDetails.Where(row => row.StaffName.ToLower() == model.StaffName.ToLower() && row.LoginId == model.LoginId).ToList();
            StaffDetails staffModel = new StaffDetails();

            ////FillDropDowns(model);
            //if (StaffCheck.Count != 0)
            //{
            //    model.Message = ApplicationResources.ErrorStaffExists;
            //    model.IsSuccessful = false;
            //    return model;
            //}
            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {

                    Int32 maxKey = dbContext.StaffDetails.Select(m => m.RowKey).DefaultIfEmpty().Max();

                    staffModel.RowKey = Convert.ToInt32(maxKey + 1);
                    staffModel.StaffName = model.StaffName;
                    //staffModel.MiddleName = model.MiddleName;
                    //staffModel.LastName = model.LastName;
                    staffModel.DesignationKey = model.DesignationKey;
                    staffModel.EmailId = model.EmailAddress;
                    staffModel.PhoneNo = model.Phone1;
                    staffModel.PhoneNo2 = model.Phone2;
                    //staffModel.BloodGroupKey = model.BloodGroupKey;
                    staffModel.Password = SecurityManagement.Encrypt(model.Phone1);
                    //staffModel.Gender = model.Gender ? Convert.ToByte(1) : Convert.ToByte(2);
                    staffModel.Gender = model.Gender;
                    staffModel.PermanentAddress = model.PermanentAddress;
                    staffModel.PresentAddress = model.PermanentAddress;
                    //staffModel.LocationKey = model.LocationKey;
                    //staffModel.DateOfBirth = model.DateOfBirth;
                    staffModel.LoginId = model.LoginId;
                    staffModel.IsActive = model.IsActive;
                    staffModel.SalaryAmount = model.SalaryAmount;
                    staffModel.SalaryTypeKey = model.SalaryTypeKey;
                    CreateWageType(model.StaffDetailWages.Where(row => row.RowKey == 0 && (row.WageTypeKey ?? 0) != 0).ToList(), staffModel.RowKey);

                    //if (model.AppUserImageFile != null)
                    //{
                    //    string Extension = Path.GetExtension(model.AppUserImageFile.FileName);
                    //    string FileName = model.RoleKey.ToString() + '_' + model.AppUserName + Extension;
                    //    model.Image = FileName;
                    //    staffDetailsModel.Image = FileName;
                    //}
                    dbContext.StaffDetails.Add(staffModel);
                    model.RowKey = staffModel.RowKey;
                    if (model.LoginId != null)
                    {
                        CreateLogin(model);
                    }
                    dbContext.SaveChanges();
                    transaction.Commit();
                    model.RowKey = staffModel.RowKey;
                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                    ActivityLog.CreateActivityLog(MenuConstants.StaffDetails, ActionConstants.Add, DbConstants.LogType.Info, model.RowKey, model.Message);
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    model.ExceptionMessage = ex.GetBaseException().Message;
                    model.Message = ApplicationResources.FailedToSaveStaffDetails;
                    model.IsSuccessful = false;
                    ActivityLog.CreateActivityLog(MenuConstants.StaffDetails, ActionConstants.Add, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }

        public StaffDetailModel UpdateStaff(StaffDetailModel model)
        {

            //FillSiteTypes(model);

            //var StaffCheck = dbContext.StaffDetails.Where(row => row.LoginId.ToLower() == model.LoginId.ToLower() && row.RowKey != model.RowKey).ToList();
            StaffDetails staffModel = new StaffDetails();

            //if (StaffCheck.Count != 0)
            //{
            //    model.Message = ApplicationResources.ErrorStaffExists;
            //    model.IsSuccessful = false;
            //    return model;
            //}

            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    staffModel = dbContext.StaffDetails.SingleOrDefault(row => row.RowKey == model.RowKey);
                    byte[] OldPassword = SecurityManagement.Encrypt(staffModel.PhoneNo);

                    staffModel.StaffName = model.StaffName;
                    //staffModel.MiddleName = model.MiddleName;
                    //staffModel.LastName = model.LastName;
                    staffModel.DesignationKey = model.DesignationKey;
                    staffModel.EmailId = model.EmailAddress;
                    staffModel.PhoneNo = model.Phone1;
                    staffModel.PhoneNo2 = model.Phone2;
                    //staffModel.BloodGroupKey = model.BloodGroupKey;
                    staffModel.Password = SecurityManagement.Encrypt(model.Phone1);
                    //staffDetailsModel.Gender = model.Gender ? Convert.ToByte(1) : Convert.ToByte(2);
                    staffModel.Gender = model.Gender;
                    staffModel.PermanentAddress = model.PermanentAddress;
                    staffModel.PresentAddress = model.PermanentAddress;
                    //staffModel.LocationKey = model.LocationKey;
                    //staffModel.DateOfBirth = model.DateOfBirth;
                    staffModel.LoginId = model.LoginId;
                    staffModel.IsActive = model.IsActive;
                    staffModel.SalaryAmount = model.SalaryAmount;

                    if (staffModel.SalaryTypeKey != model.SalaryTypeKey)
                    {
                        dbContext.StaffDetailsWage.RemoveRange(dbContext.StaffDetailsWage.Where(row => row.StaffKey == staffModel.RowKey).ToList());
                    }

                    staffModel.SalaryTypeKey = model.SalaryTypeKey;

                    UpdateWageType(model.StaffDetailWages.Where(row => row.RowKey != 0 && (row.WageTypeKey ?? 0) != 0).ToList());
                    CreateWageType(model.StaffDetailWages.Where(row => row.RowKey == 0 && (row.WageTypeKey ?? 0) != 0).ToList(), staffModel.RowKey);

                    if (model.LoginId != null)
                    {
                        UpdateLogin(model, OldPassword);
                    }
                    //Site.ModifiedBy = 1; // TO DO - This value should be from model
                    // Site.ModifiedDate = DateTime.UtcNow; // TO DO - UtcNow is correct nor not??
                    //CreateLogin(model);
                    dbContext.SaveChanges();
                    transaction.Commit();

                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                    ActivityLog.CreateActivityLog(MenuConstants.StaffDetails, ActionConstants.Edit, DbConstants.LogType.Info, model.RowKey, model.Message);
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    model.ExceptionMessage = ex.GetBaseException().Message;
                    model.Message = ApplicationResources.FailedToSaveStaffDetails;
                    model.IsSuccessful = false;
                    ActivityLog.CreateActivityLog(MenuConstants.StaffDetails, ActionConstants.Edit, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }

        private void CreateWageType(List<StaffDetailWageModel> modelList, int StaffKey)
        {
            Int64 maxKey = dbContext.StaffDetailsWage.Select(p => p.RowKey).DefaultIfEmpty().Max();
            foreach (StaffDetailWageModel model in modelList)
            {
                StaffDetailsWage staffDetailsWage = new StaffDetailsWage();

                staffDetailsWage.RowKey = ++maxKey;
                staffDetailsWage.StaffKey = StaffKey;
                staffDetailsWage.WageTypeKey = model.WageTypeKey ?? 0;
                staffDetailsWage.Amount = model.WageAmount ?? 0;
                dbContext.StaffDetailsWage.Add(staffDetailsWage);
            }
        }
        private void UpdateWageType(List<StaffDetailWageModel> modelList)
        {
            foreach (StaffDetailWageModel model in modelList)
            {
                StaffDetailsWage staffDetailsWage = dbContext.StaffDetailsWage.SingleOrDefault(row => row.RowKey == model.RowKey);
                staffDetailsWage.WageTypeKey = model.WageTypeKey ?? 0;
                staffDetailsWage.Amount = model.WageAmount ?? 0;
            }
        }



        public List<StaffDetailModel> GetAllStaff(string searchText, byte DesignationKey)
        {
            try
            {
                IQueryable<StaffDetailModel> lstStaff = dbContext.StaffDetails.Where(r => r.CompanyKey == DbConstants.User.CompanyKey)
                        .Select(row => new StaffDetailModel
                        {
                            RowKey = row.RowKey,
                            StaffName = row.StaffName,
                            //LastName = row.LastName,
                            DesignationKey = row.DesignationKey,
                            DesignationName = row.DesignationKeyNavigation.DesignationName,
                            Phone1 = row.PhoneNo,
                            IsActive = row.IsActive,
                            LoginActive = row.Login.Any(x => x.StaffDetailsKey == row.RowKey && x.IsActive)
                        });
                if (searchText != null)
                {
                    lstStaff = lstStaff.Where(row => row.StaffName.Contains(searchText));
                }
                if (DesignationKey != 0)
                {
                    lstStaff = lstStaff.Where(row => row.DesignationKey == DesignationKey);
                }

                return lstStaff.ToList();
            }
            catch (Exception)
            {
                return new List<StaffDetailModel>();
            }
        }

        public List<DesigationWiseStaffModel> GetStaffByDesignation(byte designationKey)
        {
            try
            {
                var lstStaff = dbContext.StaffDetails.Where(r => r.DesignationKey == designationKey)
                        .Select(row => new DesigationWiseStaffModel
                        {
                            RowKey = row.RowKey,
                            FirstName = row.StaffName,

                            DesignationKey = row.DesignationKey,
                            IsActive = row.IsActive
                        }).ToList();

                return lstStaff;
            }
            catch (Exception)
            {
                return new List<DesigationWiseStaffModel>();
            }
        }
        public StaffDetailModel GetStaffById(int? id)
        {
            try
            {

                StaffDetailModel model = new StaffDetailModel();


                model = dbContext.StaffDetails.Select(row => new StaffDetailModel
                {
                    RowKey = row.RowKey,

                    StaffName = row.StaffName,
                    //staffDetailsModel.MiddleName = model.MiddleName;
                    //staffDetailsModel.LastName = model.LastName;
                    EmailAddress = row.EmailId,
                    Phone1 = row.PhoneNo,
                    Phone2 = row.PhoneNo2,
                    //staffDetailsModel.Gender = model.Gender ? Convert.ToByte(1) : Convert.ToByte(2);
                    Gender = row.Gender,
                    PermanentAddress = row.PermanentAddress,
                    PresentAddress = row.PermanentAddress,
                    LoginId = row.LoginId,
                    DesignationKey = row.DesignationKey,
                    IsActive = row.IsActive,
                    SalaryTypeKey = row.SalaryTypeKey ?? 0,
                    SalaryAmount = row.SalaryAmount,
                    LoginActive = row.Login.Any(x => x.StaffDetailsKey == row.RowKey && x.IsActive),
                    StaffDetailWages = row.StaffDetailsWage.Select(x => new StaffDetailWageModel
                    {
                        RowKey = x.RowKey,
                        WageTypeKey = x.WageTypeKey,
                        WageAmount = x.Amount
                    }).ToList()
                }).Where(x => x.RowKey == id).FirstOrDefault();

                if (model == null)
                {
                    model = new StaffDetailModel { LoginActive = true };
                }
                if (model.StaffDetailWages.Count == 0)
                {
                    model.StaffDetailWages.Add(new StaffDetailWageModel());
                }
                return model;
            }
            catch (Exception ex)

            {
                ActivityLog.CreateActivityLog(MenuConstants.StaffDetails, ActionConstants.View, DbConstants.LogType.Error, id, ex.GetBaseException().Message);
                return new StaffDetailModel();

            }
        }

        public StaffDetailModel DeleteStaff(StaffDetailModel model)
        {
            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    StaffDetails StaffDetailViewModel = dbContext.StaffDetails.SingleOrDefault(row => row.RowKey == model.RowKey);
                    Login LoginModel = dbContext.Login.SingleOrDefault(row => row.StaffDetailsKey == model.RowKey);
                    if (LoginModel != null)
                        dbContext.Login.Remove(LoginModel);

                    dbContext.StaffOpening.RemoveRange(dbContext.StaffOpening.Where(row => row.StaffKey == StaffDetailViewModel.RowKey).ToList());
                    dbContext.UserPermission.RemoveRange(dbContext.UserPermission.Where(row => row.StaffDetailsKey == StaffDetailViewModel.RowKey).ToList());
                    dbContext.StaffDetailsWage.RemoveRange(dbContext.StaffDetailsWage.Where(row => row.StaffKey == StaffDetailViewModel.RowKey).ToList());
                    dbContext.StaffDetails.Remove(StaffDetailViewModel);
                    dbContext.SaveChanges();
                    transaction.Commit();
                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                    ActivityLog.CreateActivityLog(MenuConstants.StaffDetails, ActionConstants.Delete, DbConstants.LogType.Info, model.RowKey, model.Message);


                }
                catch (DbUpdateException ex)
                {
                    transaction.Rollback();
                    if (ex.GetBaseException().Message.ToUpper().Contains(ApplicationResources.ForeignKeyError.ToUpper()))
                    {
                        model.Message = ApplicationResources.CantDeleteStaff;
                        model.IsSuccessful = false;

                        ActivityLog.CreateActivityLog(MenuConstants.StaffDetails, ActionConstants.Delete, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                    }
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    model.Message = ApplicationResources.FailedToDeleteStaff;
                    model.IsSuccessful = false;

                    ActivityLog.CreateActivityLog(MenuConstants.StaffDetails, ActionConstants.Delete, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }

        public StaffDetailModel DeleteStaffWage(StaffDetailWageModel model)
        {
            StaffDetailModel objViewModel = new StaffDetailModel();
            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    StaffDetailsWage StaffDetailsWage = dbContext.StaffDetailsWage.SingleOrDefault(row => row.RowKey == model.RowKey);
                    dbContext.StaffDetailsWage.Remove(StaffDetailsWage);
                    dbContext.SaveChanges();
                    transaction.Commit();
                    objViewModel.Message = ApplicationResources.Success;
                    objViewModel.IsSuccessful = true;
                    ActivityLog.CreateActivityLog(MenuConstants.StaffDetails, ActionConstants.Delete, DbConstants.LogType.Info, model.RowKey, objViewModel.Message);


                }
                catch (DbUpdateException ex)
                {
                    transaction.Rollback();
                    if (ex.GetBaseException().Message.ToUpper().Contains(ApplicationResources.ForeignKeyError.ToUpper()))
                    {
                        objViewModel.Message = ApplicationResources.CantDeleteWageType;
                        objViewModel.IsSuccessful = false;

                        ActivityLog.CreateActivityLog(MenuConstants.StaffDetails, ActionConstants.Delete, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                    }
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    objViewModel.Message = ApplicationResources.FailedToDeleteWageType;
                    objViewModel.IsSuccessful = false;

                    ActivityLog.CreateActivityLog(MenuConstants.StaffDetails, ActionConstants.Delete, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return objViewModel;
        }

        public StaffDetailModel CheckStaffDetailsNameExists(StaffDetailModel model)
        {
            if (dbContext.StaffDetails.Where(x => x.StaffName.ToLower() == model.StaffName.ToLower() && x.RowKey != model.RowKey && x.CompanyKey == DbConstants.User.CompanyKey).Any())
            {
                model.IsSuccessful = false;
                model.Message = ApplicationResources.ErrorStaffNameExists;
            }
            else
            {
                model.IsSuccessful = true;
                model.Message = "";
            }
            return model;
        }

        public StaffDetailModel CheckStaffLoginIdExists(StaffDetailModel model)
        {
            if (dbContext.Login.Where(x => x.LoginId.ToLower() == model.LoginId.ToLower() && x.StaffDetailsKey != model.RowKey && (AppSettings.Mode == DbConstants.AppMode.Demo || ((x.CompanyKey ?? DbConstants.User.CompanyKey) == DbConstants.User.CompanyKey))).Any())
            {
                model.IsSuccessful = false;
                model.Message = ApplicationResources.ErrorStaffNameExists;
            }
            else
            {
                model.IsSuccessful = true;
                model.Message = "";
            }
            return model;
        }

        private void CreateLogin(StaffDetailModel model)
        {
            Login loginModel = new Login();
            Int32 maxKey = dbContext.Login.Select(m => m.RowKey).DefaultIfEmpty().Max();

            loginModel.RowKey = ++maxKey;
            loginModel.AppUserName = model.StaffName;
            loginModel.PhoneNo = model.Phone1;
            loginModel.EmailId = model.EmailAddress;
            loginModel.LoginId = model.LoginId;
            loginModel.Password = SecurityManagement.Encrypt(model.Phone1);
            loginModel.IsActive = model.LoginActive;
            loginModel.RoleKey = DbConstants.Role.Staff;
            loginModel.StaffDetailsKey = model.RowKey;
            loginModel.CompanyKey = DbConstants.User.CompanyKey;
            dbContext.Login.Add(loginModel);

        }
        public void UpdateLogin(StaffDetailModel model, byte[] OldPassowd)
        {

            Login loginModel = dbContext.Login.SingleOrDefault(row => row.StaffDetailsKey == model.RowKey);
            if (loginModel == null)
            {
                CreateLogin(model);
            }
            else
            {
                loginModel.AppUserName = model.StaffName;
                loginModel.LoginId = model.LoginId;
                loginModel.PhoneNo = model.Phone1;
                loginModel.EmailId = model.EmailAddress;
                if (dbContext.Login.Any(row => row.Password.Equals(loginModel.Password) && row.StaffDetailsKey == model.RowKey))
                {
                    loginModel.Password = SecurityManagement.Encrypt(model.Phone1);
                }

                loginModel.IsActive = model.LoginActive;
            }
        }

        #region UserPermission
        public UserPermissionViewModel CheckUserPermission(UserPermissionViewModel model)
        {
            SharedService sharedService = new SharedService(dbContext);
            if (DbConstants.User.UserKey == DbConstants.AdminUserKey)
            {
                model.IsSuccessful = true;
                return model;
            }
            else if (sharedService.CheckCompanyMenu(model.MenuCode))
            {
                if (DbConstants.User.RoleKey != DbConstants.Role.Admin)
                {



                    Login Login = dbContext.Login.Where(row => row.RowKey == DbConstants.User.UserKey && row.StaffDetailsKey != null).FirstOrDefault();


                    if (Login != null)
                    {
                        if (!dbContext.UserPermission.Where(row => row.MenuKeyNavigation.MenuCode == model.MenuCode && row.ActionKeyNavigation.ActionCode == model.ActionCode && (!row.MenuKeyNavigation.CompanyMenu.Any(x => x.IsActive) || row.MenuKeyNavigation.CompanyMenu.Any(x => x.IsActive && x.CompanyKey == DbConstants.User.CompanyKey)) && (!row.MenuKeyNavigation.CompanyMenu.Any(x => !x.IsActive && x.CompanyKey == DbConstants.User.CompanyKey)) && row.StaffDetailsKey == Login.StaffDetailsKey && row.IsActive).Any())
                        {
                            StaffDetails Staff = dbContext.StaffDetails.Where(row => row.RowKey == Login.StaffDetailsKey).FirstOrDefault();
                            if (Staff != null && !dbContext.DesignationPermission.Where(row => row.CompanyKey == DbConstants.User.CompanyKey && row.MenuKeyNavigation.MenuCode == model.MenuCode && (!row.MenuKeyNavigation.CompanyMenu.Any(x => x.IsActive) || row.MenuKeyNavigation.CompanyMenu.Any(x => x.IsActive && x.CompanyKey == DbConstants.User.CompanyKey)) && (!row.MenuKeyNavigation.CompanyMenu.Any(x => !x.IsActive && x.CompanyKey == DbConstants.User.CompanyKey)) && row.ActionKeyNavigation.ActionCode == model.ActionCode && row.DesignationKey == Staff.DesignationKey && row.IsActive).Any())
                            {
                                model = dbContext.MenuAction.Where(row => row.MenuKeyNavigation.MenuCode == model.MenuCode && row.ActionKeyNavigation.ActionCode == model.ActionCode && (!row.MenuKeyNavigation.CompanyMenu.Any(x => x.IsActive) || row.MenuKeyNavigation.CompanyMenu.Any(x => x.IsActive && x.CompanyKey == DbConstants.User.CompanyKey)) && (!row.MenuKeyNavigation.CompanyMenu.Any(x => !x.IsActive && x.CompanyKey == DbConstants.User.CompanyKey))).Select(row => new UserPermissionViewModel
                                {
                                    MenuName = row.MenuKeyNavigation.MenuName,
                                    ActionName = row.ActionKeyNavigation.ActionName

                                }).FirstOrDefault();
                                if (model == null)
                                {
                                    model = new UserPermissionViewModel();
                                }
                                model.IsSuccessful = false;
                            }
                            else
                            {
                                model.IsSuccessful = true;
                            }


                        }
                        else
                        {
                            model.IsSuccessful = true;
                        }
                    }
                    else
                    {
                        model.IsSuccessful = true;
                    }
                }
                else
                {
                    model.IsSuccessful = true;
                }
            }
            else
            {
                model.IsSuccessful = false;
            }
            return model;
        }

        public StaffUserPermissionViewModel GetUserPermissionsById(int StaffDetailsKey)
        {
            try
            {
                StaffUserPermissionViewModel model = new StaffUserPermissionViewModel();
                StaffDetails employee = dbContext.StaffDetails.SingleOrDefault(row => row.RowKey == StaffDetailsKey);
                string[] TaxMenus = { MenuConstants.Invoice, MenuConstants.GSTFiling };
                model.UserPermissions =
                    (from M in dbContext.Menu.Where(row => (!row.CompanyMenu.Any(x => x.IsActive) || row.CompanyMenu.Any(x => x.IsActive && x.CompanyKey == DbConstants.User.CompanyKey)) && (!row.CompanyMenu.Any(x => !x.IsActive && x.CompanyKey == DbConstants.User.CompanyKey)) && (DbConstants.User.IsGSTIN || (!DbConstants.User.IsGSTIN && !TaxMenus.Contains(row.MenuCode))))
                     select new UserPermissionViewModel
                     {
                         RowKey = null,
                         //MenuTypeKey = M.MenuTypeKey,
                         //MenuTypeName=M.MenuType.MenuTypeName,
                         MenuKey = M.RowKey,
                         MenuName = M.MenuName,
                         ActionKey = null,
                         ActionName = null,
                         IsActive = false,
                         DisplayOrder = M.DisplayOrder,
                         MenuTypeDisplayOrder = M.MenuTypeKeyNavigation.DisplayOrder
                     }).Union(from MA in dbContext.MenuAction.Where(row => (!row.MenuKeyNavigation.CompanyMenu.Any(x => x.IsActive) || row.MenuKeyNavigation.CompanyMenu.Any(x => x.IsActive && x.CompanyKey == DbConstants.User.CompanyKey)) && (!row.MenuKeyNavigation.CompanyMenu.Any(x => !x.IsActive && x.CompanyKey == DbConstants.User.CompanyKey)) && (DbConstants.User.IsGSTIN || (!DbConstants.User.IsGSTIN && !TaxMenus.Contains(row.MenuKeyNavigation.MenuCode))))
                              join UP in dbContext.UserPermission.Where(x => x.StaffDetailsKey == StaffDetailsKey)
                              on new { MA.MenuKey, MA.ActionKey } equals new { MenuKey = UP.MenuKey ?? 0, ActionKey = UP.ActionKey ?? 0 }
                              into UPL
                              from UP in UPL.DefaultIfEmpty()
                              select new UserPermissionViewModel
                              {
                                  RowKey = UP.RowKey,
                                  //MenuTypeKey = UP.RowKey != null ? UP.MenuKeyNavigation.MenuTypeKey : MA.MenuKeyNavigation.MenuTypeKey,
                                  //MenuTypeName=M.MenuType.MenuTypeName,
                                  MenuKey = UP.RowKey != null ? UP.MenuKey : MA.MenuKey,
                                  MenuName = MA.MenuKeyNavigation.MenuName,
                                  ActionKey = UP.RowKey != null ? UP.ActionKey : MA.ActionKey,
                                  ActionName = MA.ActionKeyNavigation.ActionName,
                                  IsActive = UP.IsActive != null ? UP.IsActive : dbContext.DesignationPermission.Any(x => x.MenuKey == MA.MenuKey && x.ActionKey == MA.ActionKey && x.CompanyKey == DbConstants.User.CompanyKey && x.DesignationKey == employee.DesignationKey && x.IsActive),
                                  DisplayOrder = 0,
                                  MenuTypeDisplayOrder = 0
                              }).OrderBy(x => x.MenuTypeDisplayOrder).ThenBy(x => x.DisplayOrder).ToList();
                FillActions(model);
                FillMenus(model);
                return model;
            }
            catch (Exception ex)
            {
                ActivityLog.CreateActivityLog(MenuConstants.StaffDetails, ActionConstants.Edit, DbConstants.LogType.Error, StaffDetailsKey, ex.GetBaseException().Message);
                return new StaffUserPermissionViewModel();
            }
        }

        public StaffUserPermissionViewModel UpdateEmployeeUserPermission(StaffUserPermissionViewModel model)
        {
            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    FillActions(model);
                    FillMenus(model);
                    StaffDetails StaffDetailsModel = new StaffDetails();

                    CreateUserPermission(model.UserPermissions.Where(row => row.RowKey == null).ToList(), model.StaffDetailsKey);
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

        public bool CheckUserLoginLimit(int RowKey)
        {
            return dbContext.Company.Any(x => x.RowKey == DbConstants.User.CompanyKey && (x.LoginLimit == null || (x.LoginLimit ?? 0) > x.Login.Where(y => y.StaffDetailsKey != null && y.StaffDetailsKey != RowKey).Count()));
        }

        private void CreateUserPermission(List<UserPermissionViewModel> modelList, int StaffDetailsKey)
        {
            Int64 maxKey = dbContext.UserPermission.Select(p => p.RowKey).DefaultIfEmpty().Max();
            foreach (UserPermissionViewModel model in modelList)
            {

                UserPermission userPermissionModel = new UserPermission();
                userPermissionModel.RowKey = Convert.ToInt64(maxKey + 1);
                userPermissionModel.StaffDetailsKey = StaffDetailsKey;
                userPermissionModel.MenuKey = model.MenuKey;
                userPermissionModel.ActionKey = model.ActionKey;
                userPermissionModel.IsActive = model.IsActive ?? false;

                dbContext.UserPermission.Add(userPermissionModel);
                maxKey++;

            }

        }
        private void UpdateUserPermission(List<UserPermissionViewModel> modelList)
        {
            foreach (UserPermissionViewModel model in modelList)
            {

                UserPermission userPermissionModel = new UserPermission();
                userPermissionModel = dbContext.UserPermission.SingleOrDefault(row => row.RowKey == model.RowKey);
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


        //private void FillVehicleTypes(VehicleModel model)
        //{
        //    model.VehicleTypes = dbContext.VehicleType.Select(row => new SelectListModel
        //    {
        //        RowKey = row.RowKey,
        //        Text = row.VehicleTypeName
        //    }).ToList();
        //}

        //private void FillVehicleSubTypes(VehicleModel model)
        //{
        //    model.VehicleSubTypes = dbContext.VehicleSubType.Select(row => new SelectListModel
        //    {
        //        RowKey = row.RowKey,
        //        Text = row.VehicleSubTypeName
        //    }).ToList();
        //}

    }
}
