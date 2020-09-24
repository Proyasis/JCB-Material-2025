using Pros.RSM.Business.Interfaces;
using Pros.RSM.Business.Resources;
using Pros.RSM.Business.Models.ViewModels;
using Pros.RSM.Data.DBContext;
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Pros.RSM.Business.Services
{
    public class ExpenseService : IExpenseService
    {
        private RSMContext dbContext;

        public ExpenseService(RSMContext objDB)
        {
            this.dbContext = objDB;
        }

        public ExpenseModel CreateExpense(ExpenseModel model)
        {
            //var ExpenseCheck = dbContext.Expense.Where(row => row.ExpenseName.ToLower() == model.ExpenseName.ToLower()).ToList();
            Expense Expense = new Expense();



            //if (ExpenseCheck.Count != 0)
            //{
            //    model.Message = ApplicationResources.ErrorExpenseExists;
            //    model.IsSuccessful = false;
            //    return model;
            //}

            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    Int64 maxKey = dbContext.Expense.Select(p => p.RowKey).DefaultIfEmpty().Max();
                    Expense.RowKey = maxKey + 1;
                    //Expense.ExpenseName = model.ExpenseName;
                    Expense.ExpenseDate = Convert.ToDateTime(model.ExpenseDate);

                    Expense.ExpenseTypeKey = model.ExpenseTypeKey;
                    Expense.SpentByStaffKey = model.SpentByStaffKey;
                    Expense.IsSpentByStaff = model.IsSpentByStaff;
                    Expense.Amount = model.Amount ?? 0;
                    Expense.Remarks = model.Remarks;
                    Expense.VehicleKey = model.VehicleKey;
                    Expense.TripKey = model.TripKey;
                    // Expense.CreatedBy = 1; // TO DO - This value should be from model
                    // Expense.CreatedDate = DateTime.UtcNow; // TO DO - UtcNow is correct nor not??
                    dbContext.Expense.Add(Expense);

                    dbContext.SaveChanges();
                    transaction.Commit();
                    model.RowKey = Expense.RowKey;
                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                    ActivityLog.CreateActivityLog(MenuConstants.Expense, ActionConstants.Add, DbConstants.LogType.Info, model.RowKey, model.Message);

                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    model.ExceptionMessage = ex.GetBaseException().Message;
                    model.Message = ApplicationResources.FailedToSaveExpense;
                    model.IsSuccessful = false;
                    ActivityLog.CreateActivityLog(MenuConstants.Expense, ActionConstants.Add, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }

        public ExpenseModel UpdateExpense(ExpenseModel model)
        {


            //var ExpenseCheck = dbContext.Expense.Where(row => row.ExpenseName.ToLower() == model.ExpenseName.ToLower() && row.RowKey != model.RowKey).ToList();
            Expense Expense = new Expense();

            //if (ExpenseCheck.Count != 0)
            //{
            //    model.Message = ApplicationResources.ErrorExpenseExists;
            //    model.IsSuccessful = false;
            //    return model;
            //}

            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    Expense = dbContext.Expense.SingleOrDefault(row => row.RowKey == model.RowKey);
                    //Expense.ExpenseName = model.ExpenseName;
                    Expense.ExpenseDate = Convert.ToDateTime(model.ExpenseDate);
                    Expense.ExpenseTypeKey = model.ExpenseTypeKey;
                    Expense.SpentByStaffKey = model.SpentByStaffKey;
                    Expense.IsSpentByStaff = model.IsSpentByStaff;
                    Expense.Amount = model.Amount ?? 0;
                    Expense.Remarks = model.Remarks;
                    Expense.VehicleKey = model.VehicleKey;
                    Expense.TripKey = model.TripKey;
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
                    model.Message = ApplicationResources.FailedToSaveExpense;
                    model.IsSuccessful = false;
                    ActivityLog.CreateActivityLog(MenuConstants.Expense, ActionConstants.Add, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }

        public List<ExpenseModel> GetAllExpense(ExpenseModel model)
        {
            try
            {
                var Take = model.PageSize;
                var Skip = (model.PageIndex - 1) * model.PageSize;


                IQueryable<ExpenseModel> lstExpense = dbContext.Expense.Where(row => row.CompanyKey == DbConstants.User.CompanyKey && row.ExpenseTypeKeyNavigation.ExpenseTypeName.Contains(model.ExpenseTypeName ?? ""))
                        .Select(row => new ExpenseModel
                        {
                            RowKey = row.RowKey,
                            //ExpenseName = row.ExpenseName,
                            TripKey = row.TripKey,
                            ExpenseDate = row.ExpenseDate,
                            ExpenseTypeKey = row.ExpenseTypeKey,
                            ExpenseTypeName = row.ExpenseTypeKeyNavigation.ExpenseTypeName,
                            SpentByStaffKey = row.SpentByStaffKey,
                            SpentByStaffName = row.SpentByStaffKeyNavigation.StaffName,
                            VehicleName = row.VehicleKeyNavigation.VehicleName + ApplicationResources.BlankSpace + row.VehicleKeyNavigation.RegistrationNumber,
                            Amount = row.Amount,
                            Remarks = row.Remarks
                        });
                if (model.ExpenseTypeKey != 0)
                {
                    lstExpense = lstExpense.Where(row => row.ExpenseTypeKey == model.ExpenseTypeKey);
                }
                if (model.SpentByStaffKey != 0)
                {
                    lstExpense = lstExpense.Where(row => row.SpentByStaffKey == model.SpentByStaffKey);
                }
                if (model.SortBy != null)
                {
                    lstExpense = SortExpenses(lstExpense, model.SortBy, model.SortOrder);
                }
                model.TotalRecords = lstExpense.Count();
                return lstExpense.Skip(Skip).Take(Take).ToList();
            }
            catch (Exception ex)
            {
                return new List<ExpenseModel>();
            }
        }

        private IQueryable<ExpenseModel> SortExpenses(IQueryable<ExpenseModel> Query, string SortName, string SortOrder)
        {

            string command = SortOrder == "desc" ? "OrderByDescending" : "OrderBy";
            var type = typeof(ExpenseModel);
            var property = type.GetProperty(SortName);
            var parameter = Expression.Parameter(type, "p");
            var propertyAccess = Expression.MakeMemberAccess(parameter, property);
            var orderByExpression = Expression.Lambda(propertyAccess, parameter);
            var resultExpression = Expression.Call(typeof(Queryable), command, new Type[] { type, property.PropertyType },
                                          Query.Expression, Expression.Quote(orderByExpression));
            return Query.Provider.CreateQuery<ExpenseModel>(resultExpression);

        }

        public List<ExpenseModel> GetSelectedExpenses(byte expenseTypeKey)
        {
            try
            {
                var lstExpense = dbContext.Expense.Where(r => r.ExpenseTypeKey == expenseTypeKey)
                        .Select(row => new ExpenseModel
                        {
                            RowKey = row.RowKey,
                            //ExpenseName = row.ExpenseName,
                            ExpenseDate = row.ExpenseDate,
                            ExpenseTypeKey = row.ExpenseTypeKey,
                            ExpenseTypeName = row.ExpenseTypeKeyNavigation.ExpenseTypeName,
                            SpentByStaffKey = row.SpentByStaffKey,
                            SpentByStaffName = row.SpentByStaffKeyNavigation.StaffName,
                            Amount = row.Amount,
                            Remarks = row.Remarks
                        }).ToList();

                return lstExpense;
            }
            catch (Exception ex)
            {
                return new List<ExpenseModel>();
            }
        }

        public ExpenseModel GetExpenseById(long? id)
        {
            try
            {

                ExpenseModel model = new ExpenseModel();


                model = dbContext.Expense.Select(row => new ExpenseModel
                {

                    RowKey = row.RowKey,
                    //ExpenseName = row.ExpenseName,
                    TripKey = row.TripKey,
                    ExpenseDate = row.ExpenseDate,
                    ExpenseTypeKey = row.ExpenseTypeKey,
                    SpentByStaffKey = row.SpentByStaffKey,
                    IsSpentByStaff = row.IsSpentByStaff ?? false,
                    IsVehicleExpense = row.ExpenseTypeKeyNavigation.IsVehicleExpense,
                    VehicleKey = row.VehicleKey,
                    Amount = row.Amount,
                    Remarks = row.Remarks,
                    IsReimbursed = row.StaffReimbursement.Any()

                }).Where(x => x.RowKey == id).FirstOrDefault();

                if (model == null)
                {
                    model = new ExpenseModel { ExpenseDate = DateTimeUTC.Now };

                }

                // selectListService.FillSpentBySaffKeysType(model);
                return model;
            }
            catch (Exception ex)

            {
                // ActivityLog.CreateActivityLog(MenuConstants.Expense, ActionConstants.View, DbConstants.LogType.Error, id, ex.GetBaseException().Message);
                return new ExpenseModel();

            }
        }

        public ExpenseModel DeleteExpense(ExpenseModel model)
        {
            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    Expense ExpenseModel = dbContext.Expense.SingleOrDefault(row => row.RowKey == model.RowKey);
                    dbContext.Expense.Remove(ExpenseModel);
                    dbContext.SaveChanges();
                    transaction.Commit();
                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                    // ActivityLog.CreateActivityLog(MenuConstants.Expense, ActionConstants.Delete, DbConstants.LogType.Info, model.RowKey, model.Message);


                }
                catch (DbUpdateException ex)
                {
                    transaction.Rollback();
                    if (ex.GetBaseException().Message.ToUpper().Contains(ApplicationResources.ForeignKeyError.ToUpper()))
                    {
                        model.Message = ApplicationResources.CantDeleteExpense;
                        model.IsSuccessful = false;

                        //  ActivityLog.CreateActivityLog(MenuConstants.Expense, ActionConstants.Delete, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                    }
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    model.Message = ApplicationResources.FailedToDeleteExpense;
                    model.IsSuccessful = false;

                    //  ActivityLog.CreateActivityLog(MenuConstants.Expense, ActionConstants.Delete, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }

        public ExpenseModel CheckExpenseNameExists(ExpenseModel model)
        {
            //if (dbContext.Expense.Where(x => x.ExpenseName.ToLower() == model.ExpenseName.ToLower() && x.RowKey != model.RowKey).Any())
            //{
            //    model.IsSuccessful = false;
            //    model.Message = ApplicationResources.ErrorExpenseNameExists;
            //}
            //else
            //{
            //    model.IsSuccessful = true;
            //    model.Message = "";
            //}
            return model;
        }

        public ExpenseTypeModel GetExpenseTypeDetailById(byte id)
        {
            try
            {

                ExpenseTypeModel model = new ExpenseTypeModel();


                model.IsVehicleExpense = dbContext.ExpenseType.Where(x => x.IsVehicleExpense && x.RowKey == id).Any();


                return model;
            }
            catch (Exception ex)

            {
                return new ExpenseTypeModel();

            }
        }

        //private void FillExpenseTypes(ExpenseModel model)
        //{
        //    model.ExpenseTypes = dbContext.ExpenseType.Select(row => new SelectListModel
        //    {
        //        RowKey = row.RowKey,
        //        Text = row.ExpenseTypeName
        //    }).ToList();
        //}

        //private void FillSpentByStaffs(ExpenseModel model)
        //{
        //    model.SpentByStaffKeys = dbContext.StaffDetails.Select(row => new SelectListModel
        //    {
        //        RowKey = row.RowKey,
        //        Text = row.FirstName + " " + row.LastName
        //    }).ToList();
        //}

    }
}
