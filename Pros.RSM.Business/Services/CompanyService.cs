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
    public class CompanyService : ICompanyService
    {
        private RSMContext dbContext;

        public CompanyService(RSMContext objDB)
        {
            this.dbContext = objDB;
        }

        public CompanyModel CreateCompany(CompanyModel model)
        {
            Company Company = new Company();


            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    short maxKey = dbContext.Company.Select(p => p.RowKey).DefaultIfEmpty().Max();
                    Company.RowKey = Convert.ToInt16(maxKey + 1);
                    Company.CompanyName = model.CompanyName;
                    Company.Address = model.Address;
                    Company.PhoneNumber1 = model.PhoneNumber1;
                    Company.PhoneNumber2 = model.PhoneNumber2;
                    Company.EmailId = model.EmailId;
                    Company.WebSite = model.WebSite;
                    Company.Gstinnumber = model.GSTINNumber;
                    Company.StateKey = model.StateKey;
                    Company.BaseWorkingDays = model.BaseWorkingDays;
                    Company.OpeningBalance = model.OpeningBalance;
                    Company.ActivationKey = model.ActivationKey;
                    Company.IsActive = model.IsActive;

                    model.RowKey = Company.RowKey;
                    if (model.LoginId != null)
                    {
                        CreateLogin(model);
                    }
                    dbContext.Company.Add(Company);

                    dbContext.SaveChanges();
                    transaction.Commit();
                    model.RowKey = Company.RowKey;
                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                    ActivityLog.CreateActivityLog(MenuConstants.Company, ActionConstants.Add, DbConstants.LogType.Info, model.RowKey, model.Message);

                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    model.ExceptionMessage = ex.GetBaseException().Message;
                    model.Message = ApplicationResources.FailedToSaveCompany;
                    model.IsSuccessful = false;
                    ActivityLog.CreateActivityLog(MenuConstants.Company, ActionConstants.Add, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }

        public CompanyModel UpdateCompany(CompanyModel model)
        {


            Company Company = new Company();



            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    Company = dbContext.Company.SingleOrDefault(row => row.RowKey == model.RowKey);

                    Company.CompanyName = model.CompanyName;
                    Company.Address = model.Address;
                    Company.PhoneNumber1 = model.PhoneNumber1;
                    Company.PhoneNumber2 = model.PhoneNumber2;
                    Company.EmailId = model.EmailId;
                    Company.WebSite = model.WebSite;
                    Company.Gstinnumber = model.GSTINNumber;
                    Company.StateKey = model.StateKey;
                    Company.BaseWorkingDays = model.BaseWorkingDays;
                    Company.OpeningBalance = model.OpeningBalance;
                    Company.IsActive = model.IsActive;
                    Company.ActivationKey = model.ActivationKey;

                    if (model.LoginId != null)
                    {
                        UpdateLogin(model);
                    }
                    dbContext.SaveChanges();
                    transaction.Commit();

                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                    ActivityLog.CreateActivityLog(MenuConstants.Company, ActionConstants.Add, DbConstants.LogType.Info, model.RowKey, model.Message);
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    model.ExceptionMessage = ex.GetBaseException().Message;
                    model.Message = ApplicationResources.FailedToSaveCompany;
                    model.IsSuccessful = false;
                    ActivityLog.CreateActivityLog(MenuConstants.Company, ActionConstants.Add, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }

        public List<CompanyModel> GetAllCompany(string searchText)
        {
            try
            {
                var lstCompany = dbContext.Company.Where(row => row.CompanyName.Contains(searchText ?? ""))
                        .Select(row => new CompanyModel
                        {
                            RowKey = row.RowKey,
                            CompanyName = row.CompanyName,
                            Address = row.Address,
                            PhoneNumber1 = row.PhoneNumber1,
                            PhoneNumber2 = row.PhoneNumber2,
                            EmailId = row.EmailId,
                            WebSite = row.WebSite,
                            GSTINNumber = row.Gstinnumber,
                            StateName = row.StateKeyNavigation.StateName,
                            BaseWorkingDays = row.BaseWorkingDays,
                            OpeningBalance = row.OpeningBalance,
                            IsActive = row.IsActive,
                            ActivationKey = row.ActivationKey
                        }).ToList();

                return lstCompany;
            }
            catch (Exception)
            {
                return new List<CompanyModel>();
            }
        }

        public CompanyModel GetCompanyById(int? id)
        {
            try
            {
                CompanyModel model = new CompanyModel();
                model = dbContext.Company.Select(row => new CompanyModel
                {
                    RowKey = row.RowKey,
                    CompanyName = row.CompanyName,
                    Address = row.Address,
                    PhoneNumber1 = row.PhoneNumber1,
                    PhoneNumber2 = row.PhoneNumber2,
                    EmailId = row.EmailId,
                    WebSite = row.WebSite,
                    GSTINNumber = row.Gstinnumber,
                    StateKey = row.StateKey,
                    BaseWorkingDays = row.BaseWorkingDays,
                    OpeningBalance = row.OpeningBalance,
                    IsActive = row.IsActive,
                    ActivationKey = row.ActivationKey,
                    CompanyLogo=row.CompanyLogo,
                }).Where(x => x.RowKey == id).FirstOrDefault();
                if (model == null)
                {
                    model = new CompanyModel();
                }
                return model;
            }
            catch (Exception ex)
            {
                ActivityLog.CreateActivityLog(MenuConstants.Company, ActionConstants.View, DbConstants.LogType.Error, id, ex.GetBaseException().Message);
                return new CompanyModel();

            }
        }
        public CompanyModel DeleteCompany(CompanyModel model)
        {
            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    Company CompanyModel = dbContext.Company.SingleOrDefault(row => row.RowKey == model.RowKey);
                    dbContext.Company.Remove(CompanyModel);
                    dbContext.SaveChanges();
                    transaction.Commit();
                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                    // ActivityLog.CreateActivityLog(MenuConstants.Company, ActionConstants.Delete, DbConstants.LogType.Info, model.RowKey, model.Message);


                }
                catch (DbUpdateException ex)
                {
                    transaction.Rollback();
                    if (ex.GetBaseException().Message.ToUpper().Contains(ApplicationResources.ForeignKeyError.ToUpper()))
                    {
                        model.Message = ApplicationResources.CantDeleteCompany;
                        model.IsSuccessful = false;

                        //  ActivityLog.CreateActivityLog(MenuConstants.Company, ActionConstants.Delete, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                    }
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    model.Message = ApplicationResources.FailedToDeleteCompany;
                    model.IsSuccessful = false;

                    //  ActivityLog.CreateActivityLog(MenuConstants.Company, ActionConstants.Delete, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }

        private void CreateLogin(CompanyModel model)
        {
            Login loginModel = new Login();
            Int32 maxKey = dbContext.Login.Select(m => m.RowKey).DefaultIfEmpty().Max();

            loginModel.RowKey = ++maxKey;
            loginModel.CompanyKey = model.RowKey;
            loginModel.AppUserName = model.CompanyName;
            loginModel.PhoneNo = model.PhoneNumber1;
            loginModel.EmailId = model.EmailId;
            loginModel.LoginId = model.LoginId;
            loginModel.Password = SecurityManagement.Encrypt(model.LoginId);
            loginModel.IsActive = model.IsActive;
            loginModel.RoleKey = DbConstants.Role.Admin;
            dbContext.Login.Add(loginModel);

        }
        public void UpdateLogin(CompanyModel model)
        {

            Login loginModel = dbContext.Login.SingleOrDefault(row => row.CompanyKey == model.RowKey && row.StaffDetailsKey == null);
            byte[] OldPassword = SecurityManagement.Encrypt(loginModel.LoginId);

            if (loginModel == null)
            {
                CreateLogin(model);
            }
            else
            {
                loginModel.AppUserName = model.CompanyName;
                loginModel.LoginId = model.LoginId;
                loginModel.PhoneNo = model.PhoneNumber1;
                loginModel.EmailId = model.EmailId;
                if (dbContext.Login.Any(row => row.Password.Equals(loginModel.Password) && row.StaffDetailsKey == model.RowKey))
                {
                    loginModel.Password = SecurityManagement.Encrypt(model.LoginId);
                }

                loginModel.IsActive = model.IsActive;
            }
        }
    }
}
