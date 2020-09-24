using Pros.RSM.Business.Interfaces;
using Pros.RSM.Business.Resources;
using Pros.RSM.Business.Models.ViewModels;
using Pros.RSM.Data.DBContext;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Pros.RSM.Business.Services
{
    public class CustomerTypeService : ICustomerTypeService
    {

        private RSMContext dbContext;

        public CustomerTypeService(RSMContext objDB)
        {
            this.dbContext = objDB;
        }

        public CustomerTypeModel CreateCustomerType(CustomerTypeModel model)
        {
            var CustomerTypeCheck = dbContext.CustomerType.Where(row => row.CustomerTypeName.ToLower() == model.CustomerTypeName.ToLower()).ToList();
            CustomerType CustomerType = new CustomerType();

            

            if (CustomerTypeCheck.Count != 0)
            {
                model.Message = ApplicationResources.ErrorCustomerTypeExists;
                model.IsSuccessful = false;
                return model;
            }

            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    byte maxKey = dbContext.CustomerType.Select(p => p.RowKey).DefaultIfEmpty().Max();
                    CustomerType.RowKey = Convert.ToByte(maxKey + 1);
                    CustomerType.CustomerTypeName = model.CustomerTypeName;
                    CustomerType.IsActive = model.IsActive;
                    CustomerType.CreatedBy = 1; // TO DO - This value should be from model
                    CustomerType.CreatedDate = DateTime.UtcNow; // TO DO - UtcNow is correct nor not??
                    dbContext.CustomerType.Add(CustomerType);

                    dbContext.SaveChanges();
                    transaction.Commit();
                    model.RowKey = CustomerType.RowKey;
                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                    ActivityLog.CreateActivityLog(MenuConstants.Customer, ActionConstants.Add, DbConstants.LogType.Info, model.RowKey, model.Message);

                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    model.ExceptionMessage = ex.GetBaseException().Message;
                    model.Message = ApplicationResources.FailedToSaveCustomerType;
                    model.IsSuccessful = false;
                    ActivityLog.CreateActivityLog(MenuConstants.Customer, ActionConstants.Add, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }

        public CustomerTypeModel UpdateCustomerType(CustomerTypeModel model)
        {
            

            var CustomerTypeCheck = dbContext.CustomerType.Where(row => row.CustomerTypeName.ToLower() == model.CustomerTypeName.ToLower() && row.RowKey != model.RowKey).ToList();
            CustomerType CustomerType = new CustomerType();

            if (CustomerTypeCheck.Count != 0)
            {
                model.Message = ApplicationResources.ErrorCustomerTypeExists;
                model.IsSuccessful = false;
                return model;
            }

            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    CustomerType = dbContext.CustomerType.SingleOrDefault(row => row.RowKey == model.RowKey);
                    CustomerType.CustomerTypeName = model.CustomerTypeName;
                    CustomerType.IsActive = model.IsActive;
                    CustomerType.ModifiedBy = 1; // TO DO - This value should be from model
                    CustomerType.ModifiedDate = DateTime.UtcNow; // TO DO - UtcNow is correct nor not??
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
                    model.Message = ApplicationResources.FailedToSaveCustomerType;
                    model.IsSuccessful = false;
                    ActivityLog.CreateActivityLog(MenuConstants.Customer, ActionConstants.Add, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }

        public List<CustomerTypeModel> GetAllCustomerType(string searchText)
        {
            try
            {
                var lstCustomerType = dbContext.CustomerType.Where(row => row.CustomerTypeName.Contains(searchText ?? ""))
                        .Select(row => new CustomerTypeModel
                        {
                            RowKey = row.RowKey,
                            CustomerTypeName = row.CustomerTypeName,
                            IsActive = row.IsActive
                        }).ToList();

                return lstCustomerType;
            }
            catch (Exception ex)
            {
                return new List<CustomerTypeModel>();
            }
        }

        public CustomerTypeModel GetCustomerTypeById(int? id)
        {
            try
            {
                CustomerTypeModel model = new CustomerTypeModel();
                model = dbContext.CustomerType.Select(row => new CustomerTypeModel
                {
                    RowKey = row.RowKey,
                    CustomerTypeName = row.CustomerTypeName,
                    IsActive = row.IsActive
                }).Where(x => x.RowKey == id).FirstOrDefault();
                if (model == null)
                {
                    model = new CustomerTypeModel();
                }
                return model;
            }
            catch (Exception ex)
            {
                // ActivityLog.CreateActivityLog(MenuConstants.CustomerType, ActionConstants.View, DbConstants.LogType.Error, id, ex.GetBaseException().Message);
                return new CustomerTypeModel();

            }
        }
        public CustomerTypeModel DeleteCustomerType(CustomerTypeModel model)
        {
            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    CustomerType CustomerTypeModel = dbContext.CustomerType.SingleOrDefault(row => row.RowKey == model.RowKey);
                    dbContext.CustomerType.Remove(CustomerTypeModel);
                    dbContext.SaveChanges();
                    transaction.Commit();
                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                    // ActivityLog.CreateActivityLog(MenuConstants.CustomerType, ActionConstants.Delete, DbConstants.LogType.Info, model.RowKey, model.Message);


                }
                catch (DbUpdateException ex)
                {
                    transaction.Rollback();
                    if (ex.GetBaseException().Message.ToUpper().Contains(ApplicationResources.ForeignKeyError.ToUpper()))
                    {
                        model.Message = ApplicationResources.CantDeleteCustomerType;
                        model.IsSuccessful = false;

                        //  ActivityLog.CreateActivityLog(MenuConstants.CustomerType, ActionConstants.Delete, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                    }
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    model.Message = ApplicationResources.FailedToDeleteCustomerType;
                    model.IsSuccessful = false;

                    //  ActivityLog.CreateActivityLog(MenuConstants.CustomerType, ActionConstants.Delete, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }
        public CustomerTypeModel CheckCustomerTypeNameExists(CustomerTypeModel model)
        {
            if (dbContext.CustomerType.Where(x => x.CustomerTypeName.ToLower() == model.CustomerTypeName.ToLower() && x.RowKey != model.RowKey).Any())
            {
                model.IsSuccessful = false;
                model.Message = ApplicationResources.ErrorCustomerTypeNameExists;
            }
            else
            {
                model.IsSuccessful = true;
                model.Message = "";
            }
            return model;
        }


    }
}
