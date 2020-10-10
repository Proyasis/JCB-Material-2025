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
    public class ExpenseTypeService : IExpenseTypeService
    {

        private RSMContext dbContext;

        public ExpenseTypeService(RSMContext objDB)
        {
            this.dbContext = objDB;
        }

        public ExpenseTypeModel CreateExpenseType(ExpenseTypeModel model)
        {
            var ExpenseTypeCheck = dbContext.ExpenseType.Where(row => (row.CompanyKey ?? DbConstants.User.CompanyKey) == DbConstants.User.CompanyKey && row.ExpenseTypeName.ToLower() == model.ExpenseTypeName.ToLower()).ToList();
            ExpenseType ExpenseType = new ExpenseType();



            if (ExpenseTypeCheck.Count != 0)
            {
                model.Message = ApplicationResources.ErrorExpenseTypeExists;
                model.IsSuccessful = false;
                return model;
            }

            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    int maxKey = dbContext.ExpenseType.Select(p => p.RowKey).DefaultIfEmpty().Max();
                    ExpenseType.RowKey = (maxKey + 1);
                    ExpenseType.ExpenseTypeName = model.ExpenseTypeName;
                    ExpenseType.IsActive = model.IsActive;
                    ExpenseType.IsVehicleExpense = model.IsVehicleExpense;
                    ExpenseType.GstmasterKey = model.GSTMasterKey;
                    ExpenseType.DefaultUnitKey = model.DefaultUnitKey;
                    dbContext.ExpenseType.Add(ExpenseType);

                    dbContext.SaveChanges();
                    transaction.Commit();
                    model.RowKey = ExpenseType.RowKey;
                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                    ActivityLog.CreateActivityLog(MenuConstants.Expense, ActionConstants.Add, DbConstants.LogType.Info, model.RowKey, model.Message);

                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    model.ExceptionMessage = ex.GetBaseException().Message;
                    model.Message = ApplicationResources.FailedToSaveExpenseType;
                    model.IsSuccessful = false;
                    ActivityLog.CreateActivityLog(MenuConstants.Expense, ActionConstants.Add, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }

        public ExpenseTypeModel UpdateExpenseType(ExpenseTypeModel model)
        {


            var ExpenseTypeCheck = dbContext.ExpenseType.Where(row => (row.CompanyKey ?? DbConstants.User.CompanyKey) == DbConstants.User.CompanyKey && row.ExpenseTypeName.ToLower() == model.ExpenseTypeName.ToLower() && row.RowKey != model.RowKey).ToList();
            ExpenseType ExpenseType = new ExpenseType();

            if (ExpenseTypeCheck.Count != 0)
            {
                model.Message = ApplicationResources.ErrorExpenseTypeExists;
                model.IsSuccessful = false;
                return model;
            }

            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    ExpenseType = dbContext.ExpenseType.SingleOrDefault(row => row.RowKey == model.RowKey);
                    ExpenseType.ExpenseTypeName = model.ExpenseTypeName;
                    ExpenseType.IsActive = model.IsActive;
                    ExpenseType.IsVehicleExpense = model.IsVehicleExpense;
                    ExpenseType.GstmasterKey = model.GSTMasterKey;
                    ExpenseType.DefaultUnitKey = model.DefaultUnitKey;
                    dbContext.SaveChanges();
                    transaction.Commit();

                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                    ActivityLog.CreateActivityLog(MenuConstants.Expense, ActionConstants.Add, DbConstants.LogType.Info, model.RowKey, model.Message);
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    model.ExceptionMessage = ex.GetBaseException().Message;
                    model.Message = ApplicationResources.FailedToSaveExpenseType;
                    model.IsSuccessful = false;
                    ActivityLog.CreateActivityLog(MenuConstants.Expense, ActionConstants.Add, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }

        public List<ExpenseTypeModel> GetAllExpenseType(string searchText)
        {
            try
            {
                var lstExpenseType = dbContext.ExpenseType.Where(row => (row.CompanyKey ?? DbConstants.User.CompanyKey) == DbConstants.User.CompanyKey && row.ExpenseTypeName.Contains(searchText ?? ""))
                        .Select(row => new ExpenseTypeModel
                        {
                            RowKey = row.RowKey,
                            ExpenseTypeName = row.ExpenseTypeName,
                            CompanyKey = row.CompanyKey,
                            IsActive = row.IsActive
                        }).ToList();

                return lstExpenseType;
            }
            catch (Exception)
            {
                return new List<ExpenseTypeModel>();
            }
        }

        public ExpenseTypeModel GetExpenseTypeById(int? id)
        {
            try
            {
                ExpenseTypeModel model = new ExpenseTypeModel();
                model = dbContext.ExpenseType.Select(row => new ExpenseTypeModel
                {
                    RowKey = row.RowKey,
                    ExpenseTypeName = row.ExpenseTypeName,
                    IsVehicleExpense = row.IsVehicleExpense,
                    IsActive = row.IsActive,
                    GSTMasterKey = row.GstmasterKey,
                    DefaultUnitKey = row.DefaultUnitKey
                }).Where(x => x.RowKey == id).FirstOrDefault();
                if (model == null)
                {
                    model = new ExpenseTypeModel();
                }
                return model;
            }
            catch (Exception)
            {
                // ActivityLog.CreateActivityLog(MenuConstants.ExpenseType, ActionConstants.View, DbConstants.LogType.Error, id, ex.GetBaseException().Message);
                return new ExpenseTypeModel();

            }
        }
        public ExpenseTypeModel DeleteExpenseType(ExpenseTypeModel model)
        {
            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    ExpenseType ExpenseTypeModel = dbContext.ExpenseType.SingleOrDefault(row => row.RowKey == model.RowKey);
                    dbContext.ExpenseType.Remove(ExpenseTypeModel);
                    dbContext.SaveChanges();
                    transaction.Commit();
                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                    // ActivityLog.CreateActivityLog(MenuConstants.ExpenseType, ActionConstants.Delete, DbConstants.LogType.Info, model.RowKey, model.Message);


                }
                catch (DbUpdateException ex)
                {
                    transaction.Rollback();
                    if (ex.GetBaseException().Message.ToUpper().Contains(ApplicationResources.ForeignKeyError.ToUpper()))
                    {
                        model.Message = ApplicationResources.CantDeleteExpenseType;
                        model.IsSuccessful = false;

                        //  ActivityLog.CreateActivityLog(MenuConstants.ExpenseType, ActionConstants.Delete, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                    }
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    model.Message = ApplicationResources.FailedToDeleteExpenseType;
                    model.IsSuccessful = false;

                    //  ActivityLog.CreateActivityLog(MenuConstants.ExpenseType, ActionConstants.Delete, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }
        public ExpenseTypeModel CheckExpenseTypeNameExists(ExpenseTypeModel model)
        {
            if (dbContext.ExpenseType.Where(x => x.ExpenseTypeName.ToLower() == model.ExpenseTypeName.ToLower() && x.RowKey != model.RowKey && (x.CompanyKey ?? DbConstants.User.CompanyKey) == DbConstants.User.CompanyKey).Any())
            {
                model.IsSuccessful = false;
                model.Message = ApplicationResources.ErrorExpenseTypeNameExists;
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
