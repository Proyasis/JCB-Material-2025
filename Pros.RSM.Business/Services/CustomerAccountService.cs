using Microsoft.EntityFrameworkCore;
using Pros.RSM.Business.Extensions;
using Pros.RSM.Business.Interfaces;
using Pros.RSM.Business.Models.Resources;
using Pros.RSM.Business.Models.ViewModels;
using Pros.RSM.Business.Resources;
using Pros.RSM.Data.DBContext;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Linq.Expressions;

namespace Pros.RSM.Business.Services
{

    public class CustomerAccountService : ICustomerAccountService
    {
        private RSMContext dbContext;
        private StaffPaymentModel staffModel;
        public CustomerAccountService(RSMContext objDB)
        {
            this.dbContext = objDB;
            this.staffModel = new StaffPaymentModel();
        }

        public List<CustomerModel> GetAllCustomerAccount(CustomerModel model)
        {
            try
            {
                var Take = model.PageSize;
                var skip = (model.PageIndex - 1) * model.PageSize;


                if (model.SortBy != null)
                {
                    model.SortBy = model.SortBy + " " + model.SortOrder;
                }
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
        public List<TripModel> GetCustomerAccountById(CustomerModel model, long? TripKey)
        {
            try
            {

                List<TripModel> lstCustomer = new List<TripModel>();
                DbParameter OpeningBalanceParam = null;
                DbParameter ClosingBalanceParam = null;


                dbContext.LoadStoredProc("dbo.spCustomerAccounts")
      .WithSqlParam("Customerkey", model.RowKey)
      .WithSqlParam("FromDate", (dbParam) =>
      {
          dbParam.DbType = System.Data.DbType.String;
          dbParam.Value = (model.FromDate != null ? model.FromDate.Value.ToString("yyyy-MM-dd") : null);
      })
      .WithSqlParam("ToDate", (dbParam) =>
      {
          dbParam.DbType = System.Data.DbType.String;
          dbParam.Value = (model.ToDate != null ? model.ToDate.Value.ToString("yyyy-MM-dd") : null);
      }).WithSqlParam("PeriodOnly", model.PeriodOnly)
       .WithSqlParam("filterType", model.FilterTypeKey)
       .WithSqlParam("TripKey", TripKey)
       .WithSqlParam("VehicleKey", model.VehicleKey)
       .WithSqlParam("OpeningBalance", (dbParam) =>
       {
           dbParam.Direction = System.Data.ParameterDirection.Output;
           dbParam.DbType = System.Data.DbType.Decimal;
           dbParam.Precision = 18;
           dbParam.Scale = 3;
           OpeningBalanceParam = dbParam;
       }).WithSqlParam("ClosingBalance", (dbParam) =>
       {
           dbParam.Direction = System.Data.ParameterDirection.Output;
           dbParam.DbType = System.Data.DbType.Decimal;
           dbParam.Precision = 18;
           dbParam.Scale = 3;
           ClosingBalanceParam = dbParam;
       }).ExecuteStoredProc((handler) =>
       {
           lstCustomer = handler.ReadToList<TripModel>() as List<TripModel>;
       });
                model.OpeningBalance = Convert.ToDecimal((OpeningBalanceParam.Value ?? 0));
                model.ClosingBalance = Convert.ToDecimal((ClosingBalanceParam.Value ?? 0));

                return lstCustomer;
            }
            catch (Exception)
            {
                return new List<TripModel>();
            }
        }

        public List<CustomerPaymentModel> GetAllCustomerReceipt(CustomerModel model)
        {
            try
            {

                var Take = model.PageSize;
                var Skip = (model.PageIndex - 1) * model.PageSize;

                IQueryable<CustomerPaymentModel> lstCustomerPayment = dbContext.CustomerReceipt.Where(row => row.CustomerKey == model.RowKey)
                      .Select(row => new CustomerPaymentModel
                      {
                          RowKey = row.RowKey,
                          PaymentDate = row.ReceiptDate,
                          PaidAmount = row.AmountReceived,
                          Remarks = row.Remarks,
                          IsReadOnly = row.Trip.Any(),
                          IsEditDisabled = row.CustomerRepaymentAdvanceKeyNavigation.Any() || row.DailyCollectionDetail.Any()
                      });
                if (model.FromDate != null && model.ToDate != null)
                {
                    lstCustomerPayment = lstCustomerPayment.Where(row => row.PaymentDate >= model.FromDate && row.PaymentDate <= model.ToDate);
                }
                else if (model.FromDate != null)
                {
                    lstCustomerPayment = lstCustomerPayment.Where(row => row.PaymentDate >= model.FromDate);
                }
                else if (model.ToDate != null)
                {
                    lstCustomerPayment = lstCustomerPayment.Where(row => row.PaymentDate <= model.ToDate);
                }
                if (model.SortBy != null)
                {
                    lstCustomerPayment = SortCustomerAccount(lstCustomerPayment, model.SortBy, model.SortOrder);
                }
                model.TotalRecords = lstCustomerPayment.Count();
                return model.PageIndex != 0 ? lstCustomerPayment.Skip(Skip).Take(Take).ToList() : lstCustomerPayment.ToList();
            }
            catch (Exception)
            {
                return new List<CustomerPaymentModel>();
            }
        }

        public List<CustomerPaymentModel> GetAllCustomerPayment(CustomerModel model)
        {
            try
            {

                var Take = model.PageSize;
                var Skip = (model.PageIndex - 1) * model.PageSize;

                IQueryable<CustomerPaymentModel> lstCustomerPayment = dbContext.CustomerPayment.Where(row => row.CustomerKey == model.RowKey)
                      .Select(row => new CustomerPaymentModel
                      {
                          RowKey = row.RowKey,
                          PaymentDate = row.PaymentDate,
                          PaidAmount = row.PaidAmount,
                          Remarks = row.Remarks
                      });
                if (model.FromDate != null && model.ToDate != null)
                {
                    lstCustomerPayment = lstCustomerPayment.Where(row => row.PaymentDate >= model.FromDate && row.PaymentDate <= model.ToDate);
                }
                else if (model.FromDate != null)
                {
                    lstCustomerPayment = lstCustomerPayment.Where(row => row.PaymentDate >= model.FromDate);
                }
                else if (model.ToDate != null)
                {
                    lstCustomerPayment = lstCustomerPayment.Where(row => row.PaymentDate <= model.ToDate);
                }
                if (model.SortBy != null)
                {
                    lstCustomerPayment = SortCustomerAccount(lstCustomerPayment, model.SortBy, model.SortOrder);
                }
                model.TotalRecords = lstCustomerPayment.Count();
                return model.PageIndex != 0 ? lstCustomerPayment.Skip(Skip).Take(Take).ToList() : lstCustomerPayment.ToList();
            }
            catch (Exception)
            {
                return new List<CustomerPaymentModel>();
            }
        }
        private IQueryable<CustomerPaymentModel> SortCustomerAccount(IQueryable<CustomerPaymentModel> Query, string SortName, string SortOrder)
        {

            string command = SortOrder == "desc" ? "OrderByDescending" : "OrderBy";
            var type = typeof(CustomerPaymentModel);
            var property = type.GetProperty(SortName);
            var parameter = Expression.Parameter(type, "p");
            var propertyAccess = Expression.MakeMemberAccess(parameter, property);
            var orderByExpression = Expression.Lambda(propertyAccess, parameter);
            var resultExpression = Expression.Call(typeof(Queryable), command, new Type[] { type, property.PropertyType },
                                          Query.Expression, Expression.Quote(orderByExpression));
            return Query.Provider.CreateQuery<CustomerPaymentModel>(resultExpression);

        }

        public CustomerModel GetCustomerDetailById(long? id)
        {
            try
            {


                CustomerModel Customer = new CustomerModel();


                dbContext.LoadStoredProc("dbo.spCustomerSelect")
      .WithSqlParam("CompanyKey", DbConstants.User.CompanyKey)
      .WithSqlParam("CustomerKey", id)
      .ExecuteStoredProc((handler) =>
      {
          Customer = handler.ReadToList<CustomerModel>().FirstOrDefault() as CustomerModel;


      });
                if (Customer == null)
                {
                    Customer = new CustomerModel { RowKey = id ?? 0 };
                }
                return Customer;
            }
            catch (Exception)
            {
                return new CustomerModel { RowKey = id ?? 0 };
            }
        }

        #region CustomerPayment
        public CustomerPaymentModel GetCustomerPaymentById(long id, long CustomerKey)
        {
            try
            {
                var cusPayment = (from cus in dbContext.CustomerPayment.Where(row => row.RowKey == id)
                                  select new CustomerPaymentModel
                                  {
                                      RowKey = cus.RowKey,
                                      PaymentDate = cus.PaymentDate,
                                      Remarks = cus.Remarks,
                                      PaidAmount = cus.PaidAmount
                                  }).FirstOrDefault();
                if (cusPayment == null)
                {
                    cusPayment = new CustomerPaymentModel
                    {
                        CustomerKey = CustomerKey,
                        PaymentDate = DateTimeUTC.Now

                    };

                }

                return cusPayment;
            }
            catch (Exception)
            {
                return new CustomerPaymentModel();
            }
        }
        public CustomerPaymentModel CreateCustomerPayment(CustomerPaymentModel model)
        {

            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {

                    CustomerPayment customerPayment = new CustomerPayment();
                    Int64 maxKey = dbContext.CustomerPayment.Select(p => p.RowKey).DefaultIfEmpty().Max();
                    customerPayment.RowKey = maxKey + 1;
                    customerPayment.PaymentDate = Convert.ToDateTime(model.PaymentDate);
                    customerPayment.CustomerKey = model.CustomerKey;
                    customerPayment.PaidAmount = model.PaidAmount ?? 0;
                    customerPayment.Remarks = model.Remarks;
                    dbContext.CustomerPayment.Add(customerPayment);
                    dbContext.SaveChanges();
                    transaction.Commit();
                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    model.ExceptionMessage = ex.GetBaseException().Message;
                    model.Message = ApplicationResources.FailedToSaveCustomerPayment;
                    model.IsSuccessful = false;
                    ActivityLog.CreateActivityLog(MenuConstants.CustomerAccount, ActionConstants.Add, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }
        public CustomerPaymentModel UpdateCustomerPayment(CustomerPaymentModel model)
        {

            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    CustomerPayment customerPayment = new CustomerPayment();
                    customerPayment = dbContext.CustomerPayment.SingleOrDefault(row => row.RowKey == model.RowKey);
                    customerPayment.PaymentDate = Convert.ToDateTime(model.PaymentDate);
                    customerPayment.PaidAmount = model.PaidAmount ?? 0;
                    customerPayment.Remarks = model.Remarks;
                    dbContext.SaveChanges();
                    transaction.Commit();
                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    model.ExceptionMessage = ex.GetBaseException().Message;
                    model.Message = ApplicationResources.FailedToSaveCustomerPayment;
                    model.IsSuccessful = false;
                    ActivityLog.CreateActivityLog(MenuConstants.CustomerAccount, ActionConstants.Add, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }
        public CustomerPaymentModel DeleteCustomerPayment(CustomerPaymentModel model)
        {
            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    CustomerPayment CustomerPaymentModel = dbContext.CustomerPayment.SingleOrDefault(row => row.RowKey == model.RowKey);
                    dbContext.CustomerPayment.Remove(CustomerPaymentModel);
                    dbContext.SaveChanges();
                    transaction.Commit();
                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                    ActivityLog.CreateActivityLog(MenuConstants.CustomerAccount, ActionConstants.Delete, DbConstants.LogType.Info, model.RowKey, model.Message);


                }
                catch (DbUpdateException ex)
                {
                    transaction.Rollback();
                    if (ex.GetBaseException().Message.ToUpper().Contains(ApplicationResources.ForeignKeyError.ToUpper()))
                    {
                        model.Message = ApplicationResources.CantDeleteCustomerPayment;
                        model.IsSuccessful = false;

                        ActivityLog.CreateActivityLog(MenuConstants.CustomerAccount, ActionConstants.Delete, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                    }
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    model.Message = ApplicationResources.FailedToDeleteCustomerPayment;
                    model.IsSuccessful = false;

                    ActivityLog.CreateActivityLog(MenuConstants.CustomerAccount, ActionConstants.Delete, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }
        #endregion
        #region CustomerReceipt
        public CustomerReceiptModel GetCustomerReceiptById(long id, long? CustomerKey)
        {
            try
            {
                var cusPayment = (from cus in dbContext.CustomerReceipt.Where(row => row.RowKey == id)
                                  select new CustomerReceiptModel
                                  {
                                      RowKey = cus.RowKey,
                                      CustomerKey = cus.CustomerKey ?? 0,
                                      ReceiptDate = cus.ReceiptDate,
                                      Remarks = cus.Remarks,
                                      AmountReceived = cus.AmountReceived,
                                      DueAmount = cus.DueAmount + (cus.CustomerOldBalance ?? 0),
                                      BalanceAmount = cus.BalanceAmount,
                                      IsDeductionAutomatic = cus.IsDeductionAutomatic ?? false,
                                      AdvanceAdjusted = cus.AdvanceAdjusted,
                                      CustomerOldBalance = cus.CustomerOldBalance
                                  }).FirstOrDefault();
                if (cusPayment == null)
                {
                    cusPayment = new CustomerReceiptModel
                    {
                        CustomerKey = CustomerKey,
                        ReceiptDate = DateTimeUTC.Now,
                        IsDeductionAutomatic = true
                    };
                    if (cusPayment == null)
                    {
                        cusPayment = new CustomerReceiptModel { CustomerKey = CustomerKey };
                    }
                }
                //FillTripReceipts(cusPayment);
                //FillAdvances(cusPayment);
                return cusPayment;
            }
            catch (Exception)
            {
                return new CustomerReceiptModel();
            }
        }
        public CustomerReceiptModel CreateCustomerReceipt(CustomerReceiptModel model)
        {

            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {

                    CustomerReceipt customerReceipt = new CustomerReceipt();
                    Int64 maxKey = dbContext.CustomerReceipt.Select(p => p.RowKey).DefaultIfEmpty().Max();
                    customerReceipt.RowKey = maxKey + 1;
                    customerReceipt.ReceiptDate = Convert.ToDateTime(model.ReceiptDate);
                    customerReceipt.CustomerKey = model.CustomerKey;
                    customerReceipt.DueAmount = model.DueAmount ?? 0;
                    customerReceipt.AdvanceAdjusted = model.AdvanceAdjusted;
                    customerReceipt.IsDeductionAutomatic = model.IsDeductionAutomatic;
                    customerReceipt.AmountReceived = model.AmountReceived ?? 0;
                    customerReceipt.BalanceAmount = model.BalanceAmount ?? 0;
                    customerReceipt.AdvanceAmount = model.AdvanceAmount;
                    customerReceipt.AdvanceAdjusted = model.AdvanceAdjusted;
                    customerReceipt.CustomerOldBalance = model.CustomerOldBalance;
                    customerReceipt.Remarks = model.Remarks;
                    model.RowKey = customerReceipt.RowKey;
                    CreateTripReceipt(model);
                    CreateOpeningReceipt(model);
                    CreateCustomerRepayment(model);

                    if ((new List<short> { DbConstants.Designation.Driver, DbConstants.Designation.Operator, DbConstants.Designation.Cleaner }).Contains(DbConstants.User.DesignationKey))
                    {
                        customerReceipt.IsCleared = false;
                        staffModel.RowKey = model.RowKey;
                        staffModel.PaymentDate = model.ReceiptDate;
                        UpdateStaffBatta(staffModel);
                    }

                    dbContext.CustomerReceipt.Add(customerReceipt);
                    dbContext.SaveChanges();
                    transaction.Commit();
                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    model.ExceptionMessage = ex.GetBaseException().Message;
                    model.Message = ApplicationResources.FailedToSaveCustomerReceipt;
                    model.IsSuccessful = false;
                    ActivityLog.CreateActivityLog(MenuConstants.CustomerAccount, ActionConstants.Add, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }
        public CustomerReceiptModel UpdateCustomerReceipt(CustomerReceiptModel model)
        {

            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    CustomerReceipt customerReceipt = new CustomerReceipt();
                    customerReceipt = dbContext.CustomerReceipt.SingleOrDefault(row => row.RowKey == model.RowKey);
                    customerReceipt.ReceiptDate = Convert.ToDateTime(model.ReceiptDate);
                    customerReceipt.AdvanceAdjusted = model.AdvanceAdjusted;
                    customerReceipt.IsDeductionAutomatic = model.IsDeductionAutomatic;
                    customerReceipt.AmountReceived = model.AmountReceived ?? 0;
                    customerReceipt.BalanceAmount = model.BalanceAmount ?? 0;
                    customerReceipt.AdvanceAmount = model.AdvanceAmount;
                    customerReceipt.AdvanceAdjusted = model.AdvanceAdjusted;
                    customerReceipt.CustomerOldBalance = model.CustomerOldBalance;
                    customerReceipt.Remarks = model.Remarks;
                    UpdateTripReceipt(model);
                    CreateTripReceipt(model);
                    UpdateOpeningReceipt(model);
                    CreateOpeningReceipt(model);
                    UpdateCustomerRepayment(model);
                    CreateCustomerRepayment(model);

                    if (customerReceipt.IsCleared == false)
                    {
                        staffModel.PaymentDate = model.ReceiptDate;
                        staffModel.RowKey = model.RowKey;
                        UpdateStaffBatta(staffModel);
                    }
                    dbContext.SaveChanges();
                    transaction.Commit();
                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    model.ExceptionMessage = ex.GetBaseException().Message;
                    model.Message = ApplicationResources.FailedToSaveCustomerReceipt;
                    model.IsSuccessful = false;
                    ActivityLog.CreateActivityLog(MenuConstants.CustomerAccount, ActionConstants.Add, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }
        public CustomerReceiptModel DeleteCustomerReceipt(CustomerReceiptModel model)
        {
            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    CustomerReceipt CustomerReceiptModel = dbContext.CustomerReceipt.SingleOrDefault(row => row.RowKey == model.RowKey);
                    dbContext.TripReceipt.RemoveRange(dbContext.TripReceipt.Where(row => row.ReceiptKey == CustomerReceiptModel.RowKey).ToList());
                    dbContext.OpeningReceipt.RemoveRange(dbContext.OpeningReceipt.Where(row => row.ReceiptKey == CustomerReceiptModel.RowKey).ToList());
                    dbContext.CustomerRepayment.RemoveRange(dbContext.CustomerRepayment.Where(row => row.ReceiptKey == CustomerReceiptModel.RowKey).ToList());
                    dbContext.StaffBattaPayment.RemoveRange(dbContext.StaffBattaPayment.Where(row => row.ReceiptKey == CustomerReceiptModel.RowKey).ToList());

                    dbContext.CustomerReceipt.Remove(CustomerReceiptModel);

                    dbContext.SaveChanges();
                    transaction.Commit();
                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                    ActivityLog.CreateActivityLog(MenuConstants.CustomerAccount, ActionConstants.Delete, DbConstants.LogType.Info, model.RowKey, model.Message);


                }
                catch (DbUpdateException ex)
                {
                    transaction.Rollback();
                    if (ex.GetBaseException().Message.ToUpper().Contains(ApplicationResources.ForeignKeyError.ToUpper()))
                    {
                        model.Message = ApplicationResources.CantDeleteCustomerReceipt;
                        model.IsSuccessful = false;

                        ActivityLog.CreateActivityLog(MenuConstants.CustomerAccount, ActionConstants.Delete, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                    }
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    model.Message = ApplicationResources.FailedToDeleteCustomerReceipt;
                    model.IsSuccessful = false;

                    ActivityLog.CreateActivityLog(MenuConstants.CustomerAccount, ActionConstants.Delete, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }

        private StaffPaymentModel CalculateStaffBatta(Trip trip, CustomerReceiptModel model)
        {
            StaffPaymentModel staffModel = new StaffPaymentModel();
            staffModel.RowKey = model.RowKey;
            decimal AmountReceived = (model.AmountReceived ?? 0);
            if ((model.AmountReceived ?? 0) > 0)
            {

                decimal DriverBattDue = (trip.DriverBatta ?? 0) - (dbContext.StaffBattaPayment.Any(x => x.TripKey == trip.RowKey && x.StaffKey == trip.DriverKey) ? dbContext.StaffBattaPayment.Where(x => x.TripKey == trip.RowKey && x.StaffKey == trip.DriverKey).Select(x => x.PaidAmount).DefaultIfEmpty().Sum() : 0);
                if (DriverBattDue > 0)
                {
                    decimal BattaAmount = (AmountReceived - DriverBattDue);
                    BattaAmount = BattaAmount >= 0 ? DriverBattDue : AmountReceived;
                    AmountReceived = AmountReceived - BattaAmount;
                    if (BattaAmount > 0)
                    {
                        staffModel.StaffPayments.Add(new StaffRepaymentModel
                        {
                            RowKey = 0,
                            PaymentDate = model.ReceiptDate,
                            StaffAdvanceKey = trip.RowKey,
                            StaffKey = trip.DriverKey,
                            AmountReceived = BattaAmount,
                            StaffTransactionTypeName = trip.TripNumber + ApplicationResources.BlankSpace + UIResources.BattaAmount
                        });
                    }
                }
                if (AmountReceived > 0)
                {
                    decimal CleanerBattDue = (trip.CleanerBatta ?? 0) - (dbContext.StaffBattaPayment.Any(x => x.TripKey == trip.RowKey && x.StaffKey == trip.CleanerKey) ? dbContext.StaffBattaPayment.Where(x => x.TripKey == trip.RowKey && x.StaffKey == trip.CleanerKey).Select(x => x.PaidAmount).DefaultIfEmpty().Sum() : 0);
                    if (CleanerBattDue > 0)
                    {
                        decimal BattaAmount = AmountReceived - CleanerBattDue;
                        BattaAmount = BattaAmount >= 0 ? (trip.CleanerBatta ?? 0) : AmountReceived;
                        AmountReceived = AmountReceived - BattaAmount;
                        if (BattaAmount > 0)
                        {
                            staffModel.StaffPayments.Add(new StaffRepaymentModel
                            {
                                RowKey = 0,
                                PaymentDate = model.ReceiptDate,
                                StaffAdvanceKey = trip.RowKey,
                                StaffKey = trip.CleanerKey ?? 0,
                                AmountReceived = BattaAmount,
                                StaffTransactionTypeName = trip.TripNumber + ApplicationResources.BlankSpace + UIResources.BattaAmount
                            });
                        }
                    }
                }
            }
            return staffModel;
        }

        private void UpdateStaffBatta(StaffPaymentModel masterModel)
        {
            Int64 maxKey = dbContext.StaffBattaPayment.Select(p => p.RowKey).DefaultIfEmpty().Max();

            foreach (StaffRepaymentModel model in masterModel.StaffPayments)
            {
                StaffBattaPayment StaffBattaPayment = dbContext.StaffBattaPayment.SingleOrDefault(row => row.ReceiptKey == masterModel.RowKey && row.StaffKey == model.StaffKey);
                if (StaffBattaPayment != null)
                {
                    if ((model.AmountReceived ?? 0) == 0)
                    {
                        dbContext.StaffBattaPayment.Remove(StaffBattaPayment);
                    }
                    else
                    {
                        StaffBattaPayment.PaymentDate = Convert.ToDateTime(masterModel.PaymentDate);

                        StaffBattaPayment.PaidAmount = model.AmountReceived ?? 0;
                        StaffBattaPayment.Remarks = model.StaffTransactionTypeName;
                    }
                }
                else
                {

                    StaffBattaPayment = new StaffBattaPayment();

                    StaffBattaPayment.RowKey = ++maxKey;
                    StaffBattaPayment.PaymentDate = Convert.ToDateTime(masterModel.PaymentDate);
                    StaffBattaPayment.TripKey = model.StaffAdvanceKey;
                    StaffBattaPayment.ReceiptKey = masterModel.RowKey;
                    StaffBattaPayment.StaffKey = model.StaffKey;
                    StaffBattaPayment.PaidAmount = model.AmountReceived ?? 0;
                    StaffBattaPayment.Remarks = model.StaffTransactionTypeName;
                    dbContext.StaffBattaPayment.Add(StaffBattaPayment);
                }
            }
        }

        private void CreateTripReceipt(CustomerReceiptModel masterModel)
        {
            Int64 maxKey = dbContext.TripReceipt.Select(p => p.RowKey).DefaultIfEmpty().Max();
            foreach (TripReceiptModel model in masterModel.TripReceipts.Where(x => x.RowKey == 0 && !x.IsOpening && (x.AmountReceived ?? 0) > 0))
            {
                TripReceipt TripReceipt = new TripReceipt();

                TripReceipt.RowKey = ++maxKey;
                TripReceipt.ReceiptDate = Convert.ToDateTime(masterModel.ReceiptDate);
                TripReceipt.TripKey = model.TripKey;
                TripReceipt.ReceiptKey = masterModel.RowKey;
                TripReceipt.Discount = model.Discount;
                TripReceipt.ReceivedAmount = model.AmountReceived ?? 0;
                TripReceipt.Remarks = model.TripNumber;
                dbContext.TripReceipt.Add(TripReceipt);

                Trip trip = dbContext.Trip.SingleOrDefault(x => x.RowKey == model.TripKey);
                staffModel.StaffPayments.AddRange(CalculateStaffBatta(trip, masterModel).StaffPayments);
            }
        }
        private void UpdateTripReceipt(CustomerReceiptModel masterModel)
        {
            foreach (TripReceiptModel model in masterModel.TripReceipts.Where(x => x.RowKey != 0 && !x.IsOpening))
            {
                TripReceipt TripReceipt = dbContext.TripReceipt.SingleOrDefault(row => row.RowKey == model.RowKey);
                if ((model.AmountReceived ?? 0) == 0)
                {
                    dbContext.TripReceipt.Remove(TripReceipt);
                }
                else
                {
                    TripReceipt.ReceiptDate = Convert.ToDateTime(masterModel.ReceiptDate);
                    TripReceipt.Discount = model.Discount;
                    TripReceipt.ReceivedAmount = model.AmountReceived ?? 0;
                    TripReceipt.Remarks = model.TripNumber;
                }
                Trip trip = dbContext.Trip.SingleOrDefault(x => x.RowKey == model.TripKey);
                if (trip != null)
                    staffModel.StaffPayments.AddRange(CalculateStaffBatta(trip, masterModel).StaffPayments);
            }
        }
        private void CreateOpeningReceipt(CustomerReceiptModel masterModel)
        {
            Int64 maxKey = dbContext.OpeningReceipt.Select(p => p.RowKey).DefaultIfEmpty().Max();
            foreach (TripReceiptModel model in masterModel.TripReceipts.Where(x => x.RowKey == 0 && x.IsOpening && (x.AmountReceived ?? 0) > 0))
            {
                OpeningReceipt OpeningReceipt = new OpeningReceipt();

                OpeningReceipt.RowKey = ++maxKey;
                OpeningReceipt.ReceiptDate = Convert.ToDateTime(masterModel.ReceiptDate);
                OpeningReceipt.ReceiptKey = masterModel.RowKey;
                OpeningReceipt.CustomerOpeningKey = model.TripKey;
                OpeningReceipt.Discount = masterModel.Discount;
                OpeningReceipt.ReceivedAmount = model.AmountReceived ?? 0;
                OpeningReceipt.Remarks = model.TripNumber;
                dbContext.OpeningReceipt.Add(OpeningReceipt);
            }
        }
        private void UpdateOpeningReceipt(CustomerReceiptModel masterModel)
        {
            foreach (TripReceiptModel model in masterModel.TripReceipts.Where(x => x.RowKey != 0 && x.IsOpening))
            {
                OpeningReceipt OpeningReceipt = dbContext.OpeningReceipt.SingleOrDefault(row => row.RowKey == model.RowKey);
                if ((model.AmountReceived ?? 0) == 0)
                {
                    dbContext.OpeningReceipt.Remove(OpeningReceipt);
                }
                else
                {
                    OpeningReceipt.ReceiptDate = Convert.ToDateTime(masterModel.ReceiptDate);
                    OpeningReceipt.Discount = masterModel.Discount;
                    OpeningReceipt.ReceivedAmount = model.AmountReceived ?? 0;
                    OpeningReceipt.Remarks = model.TripNumber;
                }
            }
        }

        private void CreateCustomerRepayment(CustomerReceiptModel masterModel)
        {
            Int64 maxKey = dbContext.CustomerRepayment.Select(p => p.RowKey).DefaultIfEmpty().Max();
            foreach (CustomerRepaymentModel model in masterModel.CustomerRepayments.Where(x => x.RowKey == 0 && (x.AmountReceived ?? 0) > 0))
            {
                CustomerRepayment customerRepayment = new CustomerRepayment();

                customerRepayment.RowKey = ++maxKey;
                customerRepayment.PaymentDate = Convert.ToDateTime(masterModel.ReceiptDate);
                customerRepayment.AdvanceKey = model.AdvanceKey;
                customerRepayment.ReceiptKey = masterModel.RowKey;
                customerRepayment.PaidAmount = model.AmountReceived ?? 0;
                dbContext.CustomerRepayment.Add(customerRepayment);
            }
        }
        private void UpdateCustomerRepayment(CustomerReceiptModel masterModel)
        {
            foreach (CustomerRepaymentModel model in masterModel.CustomerRepayments.Where(x => x.RowKey != 0))
            {
                CustomerRepayment customerRepayment = dbContext.CustomerRepayment.SingleOrDefault(row => row.RowKey == model.RowKey);
                if ((model.AmountReceived ?? 0) == 0)
                {
                    dbContext.CustomerRepayment.Remove(customerRepayment);
                }
                else
                {
                    customerRepayment.PaymentDate = Convert.ToDateTime(masterModel.ReceiptDate);
                    customerRepayment.PaidAmount = model.AmountReceived ?? 0;

                }
            }
        }

        public void FillTripReceipts(CustomerReceiptModel model)
        {
            model.TripReceipts = dbContext.Trip.Where(row => row.RowKey == model.TripKey && row.TripStatusKey == DbConstants.TripStatus.Finished && ((row.DueAmount ?? 0) - (row.TripReceipt.Any() ? row.TripReceipt.Select(x => x.ReceivedAmount + (x.Discount ?? 0)).DefaultIfEmpty().Sum() : 0) > 0))
                .Select(row => new TripReceiptModel
                {
                    IsOpening = false,
                    RowKey = 0,
                    TripDate = row.TripDate,
                    TripNumber = row.TripNumber,
                    TripKey = row.RowKey,
                    AmountReceived = null,
                    Discount = null,
                    TotalAmount = row.DueAmount,
                    PaidAmount = row.TripReceipt.Select(x => x.ReceivedAmount + (x.Discount ?? 0)).DefaultIfEmpty().Sum()
                }).Union(dbContext.OpeningReceipt.Where(row => row.ReceiptKey == model.RowKey)
                                    .Select(row => new TripReceiptModel
                                    {
                                        IsOpening = true,
                                        RowKey = row.RowKey,
                                        TripDate = row.CustomerOpeningKeyNavigation.OpeningDate,
                                        TripNumber = UIResources.OpeningBalance,
                                        TripKey = row.CustomerOpeningKey,
                                        AmountReceived = row.ReceivedAmount,
                                        Discount = row.Discount,
                                        TotalAmount = row.CustomerOpeningKeyNavigation.OpeningBalance,
                                        PaidAmount = row.CustomerOpeningKeyNavigation.OpeningReceipt.Where(x => x.RowKey != row.RowKey).Select(x => x.ReceivedAmount).DefaultIfEmpty().Sum()
                                    }))
                                    .Union(dbContext.CustomerOpening.Where(row => row.CustomerKey == model.CustomerKey && (row.OpeningBalance - (row.OpeningReceipt.Any() ? row.OpeningReceipt.Select(x => x.ReceivedAmount + (x.Discount ?? 0)).DefaultIfEmpty().Sum() : 0) > 0))
                                    .Select(row => new TripReceiptModel
                                    {
                                        IsOpening = true,
                                        RowKey = 0,
                                        TripDate = row.OpeningDate,
                                        TripNumber = UIResources.OpeningBalance,
                                        TripKey = row.RowKey,
                                        AmountReceived = null,
                                        Discount = null,
                                        TotalAmount = row.OpeningBalance,
                                        PaidAmount = row.OpeningReceipt.Select(x => x.ReceivedAmount + (x.Discount ?? 0)).DefaultIfEmpty().Sum()
                                    })).Union(dbContext.TripReceipt.Where(row => row.ReceiptKey == model.RowKey)
                                    .Select(row => new TripReceiptModel
                                    {
                                        IsOpening = false,
                                        RowKey = row.RowKey,
                                        TripDate = row.TripKeyNavigation.TripDate,
                                        TripNumber = row.TripKeyNavigation.TripNumber,
                                        TripKey = row.TripKey,
                                        AmountReceived = row.ReceivedAmount,
                                        Discount = row.Discount,
                                        TotalAmount = row.TripKeyNavigation.DueAmount,
                                        PaidAmount = row.TripKeyNavigation.TripReceipt.Where(x => x.RowKey != row.RowKey).Select(x => x.ReceivedAmount + (x.Discount ?? 0)).DefaultIfEmpty().Sum()
                                    }))
                                    .Union(dbContext.Trip.Where(row => row.RowKey != model.TripKey && row.TripStatusKey == DbConstants.TripStatus.Finished && row.EndDate.Value.Date <= model.ReceiptDate.Value.Date && row.CustomerKey == (model.CustomerKey ?? 0) && ((row.DueAmount ?? 0) - (row.TripReceipt.Any() ? row.TripReceipt.Select(x => x.ReceivedAmount + (x.Discount ?? 0)).DefaultIfEmpty().Sum() : 0) > 0)).Select(row => new TripReceiptModel
                                    {
                                        IsOpening = false,
                                        RowKey = 0,
                                        TripDate = row.TripDate,
                                        TripNumber = row.TripNumber,
                                        TripKey = row.RowKey,
                                        AmountReceived = null,
                                        Discount = null,
                                        TotalAmount = row.DueAmount,
                                        PaidAmount = row.TripReceipt.Select(x => x.ReceivedAmount + (x.Discount ?? 0)).DefaultIfEmpty().Sum()
                                    })).ToList();
            model.TripReceipts = model.TripReceipts.GroupBy(x => new { x.TripKey, x.IsOpening }).Select(x => x.OrderByDescending(y => y.RowKey).FirstOrDefault()).ToList();


        }

        public void FillAdvances(CustomerReceiptModel model)
        {
            model.CustomerRepayments = dbContext.CustomerRepayment.Where(row => row.ReceiptKey == model.RowKey && row.AdvanceKey == null)
                                    .Select(row => new CustomerRepaymentModel
                                    {
                                        RowKey = row.RowKey,
                                        AdvanceKey = null,
                                        AmountReceived = row.PaidAmount,
                                        TotalAmount = Math.Abs(row.ReceiptKeyNavigation.CustomerKeyNavigation.OpeningBalance ?? 0),
                                        PaidAmount = dbContext.CustomerRepayment.Where(x => x.RowKey != row.RowKey && x.ReceiptKeyNavigation.CustomerKey == row.ReceiptKeyNavigation.CustomerKey && row.AdvanceKey == null).Select(x => x.PaidAmount).DefaultIfEmpty().Sum()
                                    }).Union(dbContext.CustomerOpening.Where(row => row.OpeningBalance < 0 && row.CustomerKey == model.CustomerKey && (Math.Abs(row.OpeningBalance) - (row.OpeningReceipt.Any() ? row.OpeningReceipt.Select(x => x.ReceivedAmount).DefaultIfEmpty().Sum() : 0) > 0))
                                    .Select(row => new CustomerRepaymentModel
                                    {
                                        RowKey = 0,
                                        AdvanceKey = null,
                                        AmountReceived = null,
                                        TotalAmount = Math.Abs(row.OpeningBalance),
                                        PaidAmount = dbContext.CustomerRepayment.Where(x => x.AdvanceKey == null && x.ReceiptKeyNavigation.CustomerKey == row.CustomerKey).Select(x => x.PaidAmount).DefaultIfEmpty().Sum()
                                    })).Union(dbContext.CustomerRepayment.Where(row => row.ReceiptKey == model.RowKey)
                                    .Select(row => new CustomerRepaymentModel
                                    {
                                        RowKey = row.RowKey,
                                        AdvanceKey = row.AdvanceKey,
                                        AmountReceived = row.PaidAmount,
                                        TotalAmount = row.AdvanceKeyNavigation.AdvanceAmount,
                                        PaidAmount = dbContext.CustomerRepayment.Where(x => x.RowKey != row.RowKey && x.AdvanceKey == row.AdvanceKey).Select(x => x.PaidAmount).DefaultIfEmpty().Sum()
                                    })).Union(dbContext.CustomerReceipt.Where(row => row.RowKey != model.RowKey && row.ReceiptDate.Date <= model.ReceiptDate.Value.Date && row.CustomerKey == model.CustomerKey && (row.AdvanceAmount - (dbContext.CustomerRepayment.Any(x => x.AdvanceKey == row.RowKey) ? dbContext.CustomerRepayment.Where(x => x.AdvanceKey == row.RowKey).Select(x => x.PaidAmount).DefaultIfEmpty().Sum() : 0) > 0))
                                    .Select(row => new CustomerRepaymentModel
                                    {
                                        RowKey = 0,
                                        AdvanceKey = row.RowKey,
                                        AmountReceived = null,
                                        TotalAmount = row.AdvanceAmount,
                                        PaidAmount = dbContext.CustomerRepayment.Where(x => x.AdvanceKey == row.RowKey).Select(x => x.PaidAmount).DefaultIfEmpty().Sum()
                                    })).ToList();
            model.CustomerRepayments = model.CustomerRepayments.GroupBy(x => (x.AdvanceKey ?? 0)).Select(x => x.FirstOrDefault()).ToList();
        }
        #endregion
    }
}
