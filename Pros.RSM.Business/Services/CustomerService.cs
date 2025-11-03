using Pros.RSM.Business.Interfaces;
using Pros.RSM.Business.Resources;
using Pros.RSM.Business.Models.ViewModels;
using Pros.RSM.Data.DBContext;
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using System.Data.Common;
using System.Threading.Tasks;
using Pros.RSM.Business.Extensions;

namespace Pros.RSM.Business.Services
{
    public class CustomerService : ICustomerService
    {
        private RSMContext dbContext;

        public CustomerService(RSMContext objDB)
        {
            this.dbContext = objDB;
        }

        #region Customer
        public CustomerModel CreateCustomer(CustomerModel model)
        {
            Customer Customer = new Customer();

            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    Int64 maxKey = dbContext.Customer.Select(p => p.RowKey).DefaultIfEmpty().Max();
                    Customer.RowKey = maxKey + 1;
                    Customer.CustomerName = model.CustomerName;
                    Customer.CustomerTypeKey = model.CustomerTypeKey;
                    Customer.MobileNumber = model.MobileNumber;
                    Customer.ContactAddress = model.ContactAddress;
                    Customer.StateKey = model.StateKey;
                    Customer.Gstinnumber = model.GSTINNumber;
                    Customer.ContactAddress = model.ContactAddress;
                    Customer.IsActive = model.IsActive;
                    Customer.OpeningBalance = model.OpeningBalance;
                    dbContext.Customer.Add(Customer);
                    model.RowKey = Customer.RowKey;

                    if (model.OpeningBalance != null)
                        CreateOpeningBalance(model);

                    dbContext.SaveChanges();
                    transaction.Commit();

                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                    ActivityLog.CreateActivityLog(MenuConstants.Customer, ActionConstants.Add, DbConstants.LogType.Info, model.RowKey, model.Message);

                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    model.ExceptionMessage = ex.GetBaseException().Message;
                    model.Message = ApplicationResources.FailedToSaveCustomer;
                    model.IsSuccessful = false;
                    ActivityLog.CreateActivityLog(MenuConstants.Customer, ActionConstants.Add, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }

        public CustomerModel UpdateCustomer(CustomerModel model)
        {
            //FillCustomerTypes(model);

            var CustomerCheck = dbContext.Customer.Where(row => row.CustomerName.ToLower() == model.CustomerName.ToLower() && row.RowKey != model.RowKey).ToList();
            Customer Customer = new Customer();

            //if (CustomerCheck.Count != 0)
            //{
            //    model.Message = ApplicationResources.ErrorCustomerExists;
            //    model.IsSuccessful = false;
            //    return model;
            //}

            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    Customer = dbContext.Customer.SingleOrDefault(row => row.RowKey == model.RowKey);
                    decimal OldOpeningBalance = Customer.OpeningBalance ?? 0;
                    Customer.CustomerName = model.CustomerName;
                    Customer.CustomerTypeKey = model.CustomerTypeKey;
                    Customer.MobileNumber = model.MobileNumber;
                    Customer.ContactAddress = model.ContactAddress;
                    Customer.StateKey = model.StateKey;
                    Customer.Gstinnumber = model.GSTINNumber;
                    Customer.IsActive = model.IsActive;
                    Customer.OpeningBalance = model.OpeningBalance;
                    model.CreatedDate = Customer.CreatedDate;

                    if ((model.OpeningBalance ?? 0) != OldOpeningBalance)
                        UpdateOpeningBalance(model);

                    dbContext.SaveChanges();
                    transaction.Commit();

                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                    ActivityLog.CreateActivityLog(MenuConstants.Customer, ActionConstants.Add, DbConstants.LogType.Info, model.RowKey, model.Message);
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    model.ExceptionMessage = ex.GetBaseException().Message;
                    model.Message = ApplicationResources.FailedToSaveCustomer;
                    model.IsSuccessful = false;
                    ActivityLog.CreateActivityLog(MenuConstants.Customer, ActionConstants.Add, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }

        public List<CustomerModel> GetAllCustomer(CustomerModel model)
        {
            try
            {
                //    IQueryable<CustomerModel> lstCustomer = dbContext.Customer
                //            .Select(row => new CustomerModel
                //            {
                //                RowKey = row.RowKey,
                //                CustomerName = row.CustomerName,
                //                CustomerTypeKey = row.CustomerTypeKey,
                //                MobileNumber = row.MobileNumber,
                //                ContactAddress = row.ContactAddress,
                //                IsActive = row.IsActive
                //            });
                //    if (CustomerType != 0)
                //    {
                //        lstCustomer = lstCustomer.Where(row => row.CustomerTypeKey == CustomerType);
                //    }
                //    if (searchText != null)
                //    {
                //        lstCustomer = lstCustomer.Where(row => row.CustomerName.Contains(searchText) || row.MobileNumber.Contains(searchText));
                //    }
                var Take = model.PageSize;
                var skip = (model.PageIndex - 1) * model.PageSize;


                if (model.SortBy != null)
                {
                    model.SortBy = model.SortBy + " " + model.SortOrder;
                }
                model.CustomerName = model.CustomerName.likeBoth();
                List<CustomerModel> lstCustomer = new List<CustomerModel>();
                DbParameter TotalRecordsParam = null;


                dbContext.LoadStoredProc("dbo.spCustomerSelect")
      .WithSqlParam("CompanyKey", DbConstants.User.CompanyKey)
      .WithSqlParam("CustomerName", model.CustomerName.likeBoth())
      .WithSqlParam("IsBalanceDue", model.isBalanceDue)
      .WithSqlParam("FromDate", (dbParam) =>
       {
           dbParam.DbType = System.Data.DbType.String;
           dbParam.Value = null;
       })
      .WithSqlParam("ToDate", (dbParam) =>
        {
            dbParam.DbType = System.Data.DbType.String;
            dbParam.Value = null;
        })
       .WithSqlParam("PageIndex", model.PageIndex)
        .WithSqlParam("PageSize", model.PageSize)
         .WithSqlParam("SortBy", model.SortBy)
          .WithSqlParam("SiteKey", model.SiteKey)
      .WithSqlParam("TotalRecords", (dbParam) =>
       {
           dbParam.Direction = System.Data.ParameterDirection.Output;
           dbParam.DbType = System.Data.DbType.Int32;
           TotalRecordsParam = dbParam;
       })
      .ExecuteStoredProc((handler) =>
      {
          lstCustomer = handler.ReadToList<CustomerModel>() as List<CustomerModel>;


      });
                model.TotalRecords = Convert.ToInt64((TotalRecordsParam.Value ?? 0));

                return lstCustomer;
            }
            catch (Exception ex)
            {
                return new List<CustomerModel>();
            }
        }

        public List<CustomerModel> GetSelectedCustomer(byte customerTypeKey)
        {
            try
            {
                var lstCustomer = dbContext.Customer.Where(r => r.CustomerTypeKey == customerTypeKey)
                        .Select(row => new CustomerModel
                        {
                            RowKey = row.RowKey,
                            CustomerName = row.CustomerName,
                            CustomerTypeKey = row.CustomerTypeKey,
                            MobileNumber = row.MobileNumber,
                            ContactAddress = row.ContactAddress,
                            StateKey = row.StateKey,
                            GSTINNumber = row.Gstinnumber,
                            IsActive = row.IsActive
                        }).ToList();

                return lstCustomer;
            }
            catch (Exception ex)
            {
                return new List<CustomerModel>();
            }
        }
        public CustomerModel GetCustomerById(long? id)
        {
            try
            {

                CustomerModel model = new CustomerModel();


                model = dbContext.Customer.Select(row => new CustomerModel
                {
                    RowKey = row.RowKey,
                    // CustomerSubTypeKey = row.CustomerSubTypeKey,
                    CustomerName = row.CustomerName,
                    CustomerTypeKey = row.CustomerTypeKey,
                    MobileNumber = row.MobileNumber,
                    GSTINNumber = row.Gstinnumber,
                    StateKey = row.StateKey,
                    StateName=row.StateKeyNavigation.StateName,
                    ContactAddress = row.ContactAddress,
                    OpeningBalance = row.OpeningBalance,
                    IsActive = row.IsActive
                }).Where(x => x.RowKey == id).FirstOrDefault();

                if (model == null)
                {
                    model = dbContext.Company.Where(row => row.RowKey == DbConstants.User.CompanyKey).Select(row => new CustomerModel
                    {

                        StateKey = row.StateKey

                    }).SingleOrDefault();
                }

                return model;
            }
            catch (Exception ex)

            {
                ActivityLog.CreateActivityLog(MenuConstants.Customer, ActionConstants.View, DbConstants.LogType.Error, id, ex.GetBaseException().Message);
                return new CustomerModel();

            }
        }

        public CustomerModel DeleteCustomer(CustomerModel model)
        {
            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    Customer CustomerModel = dbContext.Customer.SingleOrDefault(row => row.RowKey == model.RowKey);
                    CustomerOpening CustomerOpeningModel = dbContext.CustomerOpening.FirstOrDefault(row => row.CustomerKey == model.RowKey);
                    if (CustomerOpeningModel != null)
                        dbContext.CustomerOpening.Remove(CustomerOpeningModel);
                    dbContext.Site.RemoveRange(dbContext.Site.Where(x=>x.CustomerKey==CustomerModel.RowKey));
                    dbContext.Customer.Remove(CustomerModel);
                    dbContext.SaveChanges();
                    transaction.Commit();
                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                    ActivityLog.CreateActivityLog(MenuConstants.Customer, ActionConstants.Delete, DbConstants.LogType.Info, model.RowKey, model.Message);


                }
                catch (DbUpdateException ex)
                {
                    transaction.Rollback();
                    if (ex.GetBaseException().Message.ToUpper().Contains(ApplicationResources.ForeignKeyError.ToUpper()))
                    {
                        model.Message = ApplicationResources.CantDeleteCustomer;
                        model.IsSuccessful = false;

                        ActivityLog.CreateActivityLog(MenuConstants.Customer, ActionConstants.Delete, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                    }
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    model.Message = ApplicationResources.FailedToDeleteCustomer;
                    model.IsSuccessful = false;

                    ActivityLog.CreateActivityLog(MenuConstants.Customer, ActionConstants.Delete, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }

        public CustomerModel CheckMobileNumberExists(CustomerModel model)
        {
            if (dbContext.Customer.Where(x => x.MobileNumber == model.MobileNumber && x.RowKey != model.RowKey && x.CompanyKey == DbConstants.User.CompanyKey).Any())
            {
                model.IsSuccessful = false;
                model.Message = ApplicationResources.ErrorCustomerNameExists;
            }
            else
            {
                model.IsSuccessful = true;
                model.Message = "";
            }
            return model;
        }

        private void CreateOpeningBalance(CustomerModel model)
        {
            CustomerOpening CustomerOpening = new CustomerOpening();
            Int64 maxKey = dbContext.CustomerOpening.Select(p => p.RowKey).DefaultIfEmpty().Max();
            CustomerOpening.RowKey = maxKey + 1;
            CustomerOpening.CustomerKey = model.RowKey;
            CustomerOpening.OpeningBalance = model.OpeningBalance ?? 0;
            CustomerOpening.OpeningDate = model.CreatedDate ?? DateTimeUTC.Now;
            dbContext.CustomerOpening.Add(CustomerOpening);


        }

        private void UpdateOpeningBalance(CustomerModel model)
        {
            CustomerOpening CustomerOpening = new CustomerOpening();
            CustomerOpening = dbContext.CustomerOpening.Where(row => row.CustomerKey == model.RowKey).FirstOrDefault();
            if (CustomerOpening != null)
            {
                CustomerOpening.OpeningBalance = model.OpeningBalance ?? 0;
            }
            else
            {
                CreateOpeningBalance(model);
            }

        }




        #endregion

    }
}
