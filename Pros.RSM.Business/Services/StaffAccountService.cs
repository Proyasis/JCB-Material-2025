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
    public class StaffAccountService : IStaffAccountService
    {
        private RSMContext dbContext;

        public StaffAccountService(RSMContext objDB)
        {
            this.dbContext = objDB;
        }

        public List<StaffDetailModel> GetAllStaffAccount(StaffDetailModel model)
        {
            try
            {
                var Take = model.PageSize;
                var skip = (model.PageIndex - 1) * model.PageSize;


                if (model.SortBy != null)
                {
                    model.SortBy = model.SortBy + " " + model.SortOrder;
                }
                List<StaffDetailModel> lstStaff = new List<StaffDetailModel>();
                DbParameter TotalRecordsParam = null;


                dbContext.LoadStoredProc("dbo.spStaffSelect")
      .WithSqlParam("CompanyKey", DbConstants.User.CompanyKey)
      .WithSqlParam("StaffName", model.StaffName.likeBoth())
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
          lstStaff = handler.ReadToList<StaffDetailModel>() as List<StaffDetailModel>;


      });
                model.TotalRecords = Convert.ToInt64((TotalRecordsParam.Value ?? 0));

                return lstStaff;
            }
            catch (Exception)
            {
                return new List<StaffDetailModel>();
            }
        }

        public List<StaffSalaryModel> GetStaffAccountById(StaffDetailModel model)
        {
            try
            {

                List<StaffSalaryModel> lstStaff = new List<StaffSalaryModel>();
                DbParameter OpeningBalanceParam = null;
                DbParameter ClosingBalanceParam = null;


                dbContext.LoadStoredProc("dbo.spStaffAccounts")
      .WithSqlParam("Staffkey", model.RowKey)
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
           lstStaff = handler.ReadToList<StaffSalaryModel>() as List<StaffSalaryModel>;
       });
                model.OpeningBalance = Convert.ToDecimal((OpeningBalanceParam.Value ?? 0));
                model.ClosingBalance = Convert.ToDecimal((ClosingBalanceParam.Value ?? 0));

                return lstStaff;
            }
            catch (Exception)
            {
                return new List<StaffSalaryModel>();
            }
        }

        public List<StaffPaymentModel> GetAllStaffReceipt(StaffDetailModel model)
        {
            try
            {

                var Take = model.PageSize;
                var Skip = (model.PageIndex - 1) * model.PageSize;

                IQueryable<StaffPaymentModel> lstStaffPayment = dbContext.StaffReceipt.Where(row => row.StaffKey == model.RowKey)
                      .Select(row => new StaffPaymentModel
                      {
                          RowKey = row.RowKey,
                          PaymentDate = row.ReceiptDate,
                          StaffKey = row.StaffKey,
                          AmountPaid = row.AmountReceived,
                          Remarks = row.Remarks
                      });
                if (model.RowKey != 0)
                {
                    lstStaffPayment = lstStaffPayment.Where(row => row.StaffKey == model.RowKey);
                }
                if (model.FromDate != null && model.ToDate != null)
                {
                    lstStaffPayment = lstStaffPayment.Where(row => row.PaymentDate >= model.FromDate && row.PaymentDate <= model.ToDate);
                }
                else if (model.FromDate != null)
                {
                    lstStaffPayment = lstStaffPayment.Where(row => row.PaymentDate >= model.FromDate);
                }
                else if (model.ToDate != null)
                {
                    lstStaffPayment = lstStaffPayment.Where(row => row.PaymentDate <= model.ToDate);
                }
                if (model.SortBy != null)
                {
                    lstStaffPayment = SortStaffAccount(lstStaffPayment, model.SortBy, model.SortOrder);
                }
                model.TotalRecords = lstStaffPayment.Count();
                return model.PageIndex != 0 ? lstStaffPayment.Skip(Skip).Take(Take).ToList() : lstStaffPayment.ToList();
            }
            catch (Exception)
            {
                return new List<StaffPaymentModel>();
            }
        }

        public List<StaffPaymentModel> GetAllStaffPayment(StaffDetailModel model)
        {
            try
            {

                var Take = model.PageSize;
                var Skip = (model.PageIndex - 1) * model.PageSize;

                IQueryable<StaffPaymentModel> lstStaffPayment = dbContext.StaffPayment.Where(row => row.StaffKey == model.RowKey)
                      .Select(row => new StaffPaymentModel
                      {
                          RowKey = row.RowKey,
                          PaymentDate = row.PaymentDate,
                          AmountPaid = row.PaidAmount,
                          Remarks = row.Remarks
                      });
                if (model.FromDate != null && model.ToDate != null)
                {
                    lstStaffPayment = lstStaffPayment.Where(row => row.PaymentDate >= model.FromDate && row.PaymentDate <= model.ToDate);
                }
                else if (model.FromDate != null)
                {
                    lstStaffPayment = lstStaffPayment.Where(row => row.PaymentDate >= model.FromDate);
                }
                else if (model.ToDate != null)
                {
                    lstStaffPayment = lstStaffPayment.Where(row => row.PaymentDate <= model.ToDate);
                }
                if (model.SortBy != null)
                {
                    lstStaffPayment = SortStaffAccount(lstStaffPayment, model.SortBy, model.SortOrder);
                }
                model.TotalRecords = lstStaffPayment.Count();
                return model.PageIndex != 0 ? lstStaffPayment.Skip(Skip).Take(Take).ToList() : lstStaffPayment.ToList();
            }
            catch (Exception)
            {
                return new List<StaffPaymentModel>();
            }
        }

        public List<StaffPaymentModel> GetAllStaffAdvance(StaffDetailModel model)
        {
            try
            {

                var Take = model.PageSize;
                var Skip = (model.PageIndex - 1) * model.PageSize;

                IQueryable<StaffPaymentModel> lstStaffPayment = dbContext.StaffAdvance
                      .Select(row => new StaffPaymentModel
                      {
                          RowKey = row.RowKey,
                          StaffKey = row.StaffKey,
                          PaymentDate = row.PaymentDate,
                          AmountPaid = row.AdvanceAmount,
                          Remarks = row.Remarks
                      });
                if (model.RowKey != 0)
                {
                    lstStaffPayment = lstStaffPayment.Where(row => row.StaffKey == model.RowKey);
                }
                if (model.FromDate != null && model.ToDate != null)
                {
                    lstStaffPayment = lstStaffPayment.Where(row => row.PaymentDate >= model.FromDate && row.PaymentDate <= model.ToDate);
                }
                else if (model.FromDate != null)
                {
                    lstStaffPayment = lstStaffPayment.Where(row => row.PaymentDate >= model.FromDate);
                }
                else if (model.ToDate != null)
                {
                    lstStaffPayment = lstStaffPayment.Where(row => row.PaymentDate <= model.ToDate);
                }
                if (model.SortBy != null)
                {
                    SortStaffAccount(lstStaffPayment, model.SortBy, model.SortOrder);
                }
                model.TotalRecords = lstStaffPayment.Count();
                return model.PageIndex != 0 ? lstStaffPayment.Skip(Skip).Take(Take).ToList() : lstStaffPayment.ToList();
            }
            catch (Exception)
            {
                return new List<StaffPaymentModel>();
            }
        }
        private IQueryable<StaffPaymentModel> SortStaffAccount(IQueryable<StaffPaymentModel> Query, string SortName, string SortOrder)
        {

            string command = SortOrder == "desc" ? "OrderByDescending" : "OrderBy";
            var type = typeof(StaffPaymentModel);
            var property = type.GetProperty(SortName);
            var parameter = Expression.Parameter(type, "p");
            var propertyAccess = Expression.MakeMemberAccess(parameter, property);
            var orderByExpression = Expression.Lambda(propertyAccess, parameter);
            var resultExpression = Expression.Call(typeof(Queryable), command, new Type[] { type, property.PropertyType },
                                          Query.Expression, Expression.Quote(orderByExpression));
            return Query.Provider.CreateQuery<StaffPaymentModel>(resultExpression);

        }
        public StaffDetailModel GetStaffDetailById(int? id)
        {
            try
            {


                StaffDetailModel Staff = new StaffDetailModel();


                dbContext.LoadStoredProc("dbo.spStaffSelect")
      .WithSqlParam("CompanyKey", DbConstants.User.CompanyKey)
      .WithSqlParam("StaffKey", id)
      .ExecuteStoredProc((handler) =>
      {
          Staff = handler.ReadToList<StaffDetailModel>().FirstOrDefault() as StaffDetailModel;


      });
                if (Staff == null)
                {
                    Staff = new StaffDetailModel { RowKey = id ?? 0 };
                }
                return Staff;
            }
            catch (Exception)
            {
                return new StaffDetailModel { RowKey = id ?? 0 };
            }
        }
        #region StaffAdvance
        public StaffAdvanceModel GetStaffAdvanceById(long id, int StaffKey)
        {

            try
            {
                var stAdvance = (from cus in dbContext.StaffAdvance.Where(row => row.RowKey == id)
                                 select new StaffAdvanceModel
                                 {
                                     RowKey = cus.RowKey,
                                     PaymentDate = cus.PaymentDate,
                                     Remarks = cus.Remarks,
                                     PaidAmount = cus.AdvanceAmount
                                 }).FirstOrDefault();
                if (stAdvance == null)
                {
                    stAdvance = new StaffAdvanceModel
                    {
                        StaffKey = StaffKey,
                        PaymentDate = DateTimeUTC.Now

                    };

                }

                return stAdvance;
            }
            catch (Exception)
            {
                return new StaffAdvanceModel();
            }
        }
        public StaffAdvanceModel CreateStaffAdvance(StaffAdvanceModel model)
        {
            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {

                    StaffAdvance StaffAdvance = new StaffAdvance();
                    Int64 maxKey = dbContext.StaffAdvance.Select(p => p.RowKey).DefaultIfEmpty().Max();
                    StaffAdvance.RowKey = maxKey + 1;
                    StaffAdvance.PaymentDate = Convert.ToDateTime(model.PaymentDate);
                    StaffAdvance.StaffKey = model.StaffKey;
                    StaffAdvance.AdvanceAmount = model.PaidAmount ?? 0;
                    StaffAdvance.Remarks = model.Remarks;
                    dbContext.StaffAdvance.Add(StaffAdvance);
                    dbContext.SaveChanges();
                    transaction.Commit();
                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    model.ExceptionMessage = ex.GetBaseException().Message;
                    model.Message = ApplicationResources.FailedToSaveStaffAdvance;
                    model.IsSuccessful = false;
                    ActivityLog.CreateActivityLog(MenuConstants.StaffAccount, ActionConstants.Add, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }
            return model;
        }
        public StaffAdvanceModel UpdateStaffAdvance(StaffAdvanceModel model)
        {
            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    StaffAdvance StaffAdvance = new StaffAdvance();
                    StaffAdvance = dbContext.StaffAdvance.SingleOrDefault(row => row.RowKey == model.RowKey);
                    StaffAdvance.PaymentDate = Convert.ToDateTime(model.PaymentDate);
                    StaffAdvance.AdvanceAmount = model.PaidAmount ?? 0;
                    StaffAdvance.Remarks = model.Remarks;

                    dbContext.SaveChanges();
                    transaction.Commit();
                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    model.ExceptionMessage = ex.GetBaseException().Message;
                    model.Message = ApplicationResources.FailedToSaveStaffAdvance;
                    model.IsSuccessful = false;
                    ActivityLog.CreateActivityLog(MenuConstants.StaffAccount, ActionConstants.Edit, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }
        public StaffAdvanceModel DeleteStaffAdvance(StaffAdvanceModel model)
        {
            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    StaffAdvance StaffAdvanceModel = dbContext.StaffAdvance.SingleOrDefault(row => row.RowKey == model.RowKey);
                    dbContext.StaffAdvance.Remove(StaffAdvanceModel);
                    dbContext.SaveChanges();
                    transaction.Commit();
                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                    ActivityLog.CreateActivityLog(MenuConstants.StaffAccount, ActionConstants.Delete, DbConstants.LogType.Info, model.RowKey, model.Message);


                }
                catch (DbUpdateException ex)
                {
                    transaction.Rollback();
                    if (ex.GetBaseException().Message.ToUpper().Contains(ApplicationResources.ForeignKeyError.ToUpper()))
                    {
                        model.Message = ApplicationResources.CantDeleteStaffAdvance;
                        model.IsSuccessful = false;

                        ActivityLog.CreateActivityLog(MenuConstants.StaffAccount, ActionConstants.Delete, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                    }
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    model.Message = ApplicationResources.FailedToDeleteStaffAdvance;
                    model.IsSuccessful = false;

                    ActivityLog.CreateActivityLog(MenuConstants.StaffAccount, ActionConstants.Delete, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }
        #endregion
        #region StaffReceipt
        public StaffReceiptModel GetStaffReceiptById(long id, int StaffKey)
        {
            StaffReceiptModel stPayment = new StaffReceiptModel();
            try
            {
                stPayment = (from st in dbContext.StaffReceipt.Where(row => row.RowKey == id)
                             select new StaffReceiptModel
                             {
                                 RowKey = st.RowKey,
                                 ReceiptDate = st.ReceiptDate,
                                 Remarks = st.Remarks,
                                 AmountReceived = st.AmountReceived,
                                 IsAdvanceAutomatic = st.IsAdvanceAutomatic ?? false
                             }).FirstOrDefault();
                if (stPayment == null)
                {
                    stPayment = new StaffReceiptModel
                    {
                        StaffKey = StaffKey,
                        ReceiptDate = DateTimeUTC.Now,
                        IsAdvanceAutomatic = true
                    };

                }
                FillStaffRepayment(stPayment);
                return stPayment;
            }
            catch (Exception)
            {
                return new StaffReceiptModel();
            }
        }
        public StaffReceiptModel CreateStaffReceipt(StaffReceiptModel model)
        {
            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {

                    StaffReceipt StaffReceipt = new StaffReceipt();
                    Int64 maxKey = dbContext.StaffReceipt.Select(p => p.RowKey).DefaultIfEmpty().Max();
                    StaffReceipt.RowKey = ++maxKey;
                    StaffReceipt.StaffKey = model.StaffKey;
                    StaffReceipt.ReceiptDate = Convert.ToDateTime(model.ReceiptDate);
                    StaffReceipt.AmountReceived = model.AmountReceived ?? 0;
                    StaffReceipt.IsAdvanceAutomatic = model.IsAdvanceAutomatic;
                    StaffReceipt.Remarks = model.Remarks;
                    model.RowKey = StaffReceipt.RowKey;
                    CreateStaffRepayment(model);
                    dbContext.StaffReceipt.Add(StaffReceipt);
                    dbContext.SaveChanges();
                    transaction.Commit();
                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    model.ExceptionMessage = ex.GetBaseException().Message;
                    model.Message = ApplicationResources.FailedToSaveStaffReceipt;
                    model.IsSuccessful = false;
                    ActivityLog.CreateActivityLog(MenuConstants.StaffAccount, ActionConstants.Add, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }
        public StaffReceiptModel UpdateStaffReceipt(StaffReceiptModel model)
        {
            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    StaffReceipt StaffReceipt = new StaffReceipt();
                    StaffReceipt = dbContext.StaffReceipt.SingleOrDefault(row => row.RowKey == model.RowKey);
                    StaffReceipt.ReceiptDate = Convert.ToDateTime(model.ReceiptDate);
                    StaffReceipt.AmountReceived = model.AmountReceived ?? 0;
                    StaffReceipt.Remarks = model.Remarks;
                    StaffReceipt.IsAdvanceAutomatic = model.IsAdvanceAutomatic;
                    UpdateStaffRepayment(model);
                    CreateStaffRepayment(model);


                    dbContext.SaveChanges();
                    transaction.Commit();
                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    model.ExceptionMessage = ex.GetBaseException().Message;
                    model.Message = ApplicationResources.FailedToSaveStaffReceipt;
                    model.IsSuccessful = false;
                    ActivityLog.CreateActivityLog(MenuConstants.StaffAccount, ActionConstants.Edit, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }
        public StaffReceiptModel DeleteStaffReceipt(StaffReceiptModel model)
        {
            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    StaffReceipt StaffReceiptModel = dbContext.StaffReceipt.SingleOrDefault(row => row.RowKey == model.RowKey);
                    dbContext.StaffRepayment.RemoveRange(dbContext.StaffRepayment.Where(row => row.StaffReceiptKey == StaffReceiptModel.RowKey).ToList());
                    dbContext.StaffReceipt.Remove(StaffReceiptModel);
                    dbContext.SaveChanges();
                    transaction.Commit();
                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                    ActivityLog.CreateActivityLog(MenuConstants.StaffAccount, ActionConstants.Delete, DbConstants.LogType.Info, model.RowKey, model.Message);


                }
                catch (DbUpdateException ex)
                {
                    transaction.Rollback();
                    if (ex.GetBaseException().Message.ToUpper().Contains(ApplicationResources.ForeignKeyError.ToUpper()))
                    {
                        model.Message = ApplicationResources.CantDeleteStaffReceipt;
                        model.IsSuccessful = false;

                        ActivityLog.CreateActivityLog(MenuConstants.StaffAccount, ActionConstants.Delete, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                    }
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    model.Message = ApplicationResources.FailedToDeleteStaffReceipt;
                    model.IsSuccessful = false;

                    ActivityLog.CreateActivityLog(MenuConstants.StaffAccount, ActionConstants.Delete, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }
        private void CreateStaffRepayment(StaffReceiptModel masterModel)
        {
            Int64 maxKey = dbContext.StaffRepayment.Select(p => p.RowKey).DefaultIfEmpty().Max();
            foreach (StaffRepaymentModel model in masterModel.StaffRepayments.Where(x => x.RowKey == 0 && (x.AmountReceived ?? 0) > 0))
            {
                StaffRepayment StaffRepayment = new StaffRepayment();

                StaffRepayment.RowKey = ++maxKey;
                StaffRepayment.ReceiptDate = Convert.ToDateTime(masterModel.ReceiptDate);
                StaffRepayment.StaffAdvanceKey = model.StaffAdvanceKey;
                StaffRepayment.StaffReceiptKey = masterModel.RowKey;
                StaffRepayment.ReceivedAmount = model.AmountReceived ?? 0;
                dbContext.StaffRepayment.Add(StaffRepayment);
            }
        }
        private void UpdateStaffRepayment(StaffReceiptModel masterModel)
        {
            foreach (StaffRepaymentModel model in masterModel.StaffRepayments.Where(x => x.RowKey != 0))
            {
                StaffRepayment StaffRepayment = dbContext.StaffRepayment.SingleOrDefault(row => row.RowKey == model.RowKey);
                if ((model.AmountReceived ?? 0) == 0)
                {
                    dbContext.StaffRepayment.Remove(StaffRepayment);
                }
                else
                {
                    StaffRepayment.ReceiptDate = Convert.ToDateTime(masterModel.ReceiptDate);
                    StaffRepayment.ReceivedAmount = model.AmountReceived ?? 0;
                }
            }
        }


        private void FillStaffRepayment(StaffReceiptModel model)
        {
            model.StaffRepayments = dbContext.StaffRepayment.Where(row => row.StaffReceiptKey == model.RowKey)
                                    .Select(row => new StaffRepaymentModel
                                    {
                                        RowKey = row.RowKey,
                                        PaymentDate = row.StaffAdvanceKeyNavigation.PaymentDate,
                                        StaffAdvanceKey = row.StaffAdvanceKey,
                                        AmountReceived = row.ReceivedAmount,
                                        TotalAmount = row.StaffAdvanceKeyNavigation.AdvanceAmount,
                                        PaidAmount = row.StaffAdvanceKeyNavigation.StaffRepayment.Where(x => x.RowKey != row.RowKey).Select(x => x.ReceivedAmount).DefaultIfEmpty().Sum()
                                    }).Union(dbContext.StaffAdvance.Where(row => row.StaffKey == model.StaffKey && (row.AdvanceAmount - (row.StaffRepayment.Any() ? row.StaffRepayment.Select(x => x.ReceivedAmount).DefaultIfEmpty().Sum() : 0) > 0)).Select(row => new StaffRepaymentModel
                                    {
                                        RowKey = 0,
                                        StaffAdvanceKey = row.RowKey,
                                        PaymentDate = row.PaymentDate,
                                        AmountReceived = null,
                                        TotalAmount = row.AdvanceAmount,
                                        PaidAmount = row.StaffRepayment.Select(x => x.ReceivedAmount).DefaultIfEmpty().Sum()
                                    })).ToList();
            model.StaffRepayments = model.StaffRepayments.GroupBy(x => x.StaffAdvanceKey).Select(x => x.First()).ToList();
        }
        #endregion
        #region StaffPayment
        public StaffPaymentModel GetStaffPaymentById(long id, int StaffKey)
        {
            StaffPaymentModel stPayment = new StaffPaymentModel();
            try
            {
                stPayment = (from st in dbContext.StaffPayment.Where(row => row.RowKey == id)
                             select new StaffPaymentModel
                             {
                                 RowKey = st.RowKey,
                                 StaffKey = st.StaffKey,
                                 PaymentDate = st.PaymentDate,
                                 Remarks = st.Remarks,
                                 AmountPaid = st.PaidAmount,
                                 IsAdvanceAutomatic = st.IsPaymentAutomatic ?? false
                             }).FirstOrDefault();
                if (stPayment == null)
                {
                    stPayment = new StaffPaymentModel
                    {
                        StaffKey = StaffKey,
                        PaymentDate = DateTimeUTC.Now,
                        IsAdvanceAutomatic = true
                    };

                }
                FillStaffPaymentDetails(stPayment);
                return stPayment;
            }
            catch (Exception)
            {
                return new StaffPaymentModel();
            }
        }
        public StaffPaymentModel CreateStaffPayment(StaffPaymentModel model)
        {
            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {

                    StaffPayment StaffPayment = new StaffPayment();
                    Int64 maxKey = dbContext.StaffPayment.Select(p => p.RowKey).DefaultIfEmpty().Max();
                    StaffPayment.RowKey = ++maxKey;
                    StaffPayment.StaffKey = model.StaffKey;
                    StaffPayment.PaymentDate = Convert.ToDateTime(model.PaymentDate);
                    StaffPayment.PaidAmount = model.AmountPaid ?? 0;
                    StaffPayment.IsPaymentAutomatic = model.IsAdvanceAutomatic;
                    StaffPayment.Remarks = model.Remarks;
                    model.RowKey = StaffPayment.RowKey;
                    CreateStaffPaymentDetail(model);
                    CreateStaffBatta(model);
                    CreateStaffReimburse(model);

                    dbContext.StaffPayment.Add(StaffPayment);
                    dbContext.SaveChanges();
                    transaction.Commit();
                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    model.ExceptionMessage = ex.GetBaseException().Message;
                    model.Message = ApplicationResources.FailedToSaveStaffPayment;
                    model.IsSuccessful = false;
                    ActivityLog.CreateActivityLog(MenuConstants.StaffAccount, ActionConstants.Add, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }
        public StaffPaymentModel UpdateStaffPayment(StaffPaymentModel model)
        {
            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    StaffPayment StaffPayment = new StaffPayment();
                    StaffPayment = dbContext.StaffPayment.SingleOrDefault(row => row.RowKey == model.RowKey);
                    StaffPayment.IsPaymentAutomatic = model.IsAdvanceAutomatic;
                    StaffPayment.PaymentDate = Convert.ToDateTime(model.PaymentDate);
                    StaffPayment.PaidAmount = model.AmountPaid ?? 0;
                    StaffPayment.Remarks = model.Remarks;

                    UpdateStaffPaymentDetail(model);
                    CreateStaffPaymentDetail(model);
                    UpdateStaffReimburse(model);
                    CreateStaffReimburse(model);
                    UpdateStaffBatta(model);
                    CreateStaffBatta(model);

                    dbContext.SaveChanges();
                    transaction.Commit();
                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    model.ExceptionMessage = ex.GetBaseException().Message;
                    model.Message = ApplicationResources.FailedToSaveStaffPayment;
                    model.IsSuccessful = false;
                    ActivityLog.CreateActivityLog(MenuConstants.StaffAccount, ActionConstants.Edit, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }
        public StaffPaymentModel DeleteStaffPayment(StaffPaymentModel model)
        {
            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    StaffPayment StaffPaymentModel = dbContext.StaffPayment.SingleOrDefault(row => row.RowKey == model.RowKey);
                    dbContext.SalaryPayment.RemoveRange(dbContext.SalaryPayment.Where(row => row.StaffPaymentKey == StaffPaymentModel.RowKey).ToList());
                    dbContext.StaffBattaPayment.RemoveRange(dbContext.StaffBattaPayment.Where(row => row.StaffPaymentKey == StaffPaymentModel.RowKey).ToList());
                    dbContext.StaffReimbursement.RemoveRange(dbContext.StaffReimbursement.Where(row => row.StaffPaymentKey == StaffPaymentModel.RowKey).ToList());


                    dbContext.StaffPayment.Remove(StaffPaymentModel);

                    dbContext.SaveChanges();
                    transaction.Commit();
                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                    ActivityLog.CreateActivityLog(MenuConstants.StaffAccount, ActionConstants.Delete, DbConstants.LogType.Info, model.RowKey, model.Message);


                }
                catch (DbUpdateException ex)
                {
                    transaction.Rollback();
                    if (ex.GetBaseException().Message.ToUpper().Contains(ApplicationResources.ForeignKeyError.ToUpper()))
                    {
                        model.Message = ApplicationResources.CantDeleteStaffPayment;
                        model.IsSuccessful = false;

                        ActivityLog.CreateActivityLog(MenuConstants.StaffAccount, ActionConstants.Delete, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                    }
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    model.Message = ApplicationResources.FailedToDeleteStaffPayment;
                    model.IsSuccessful = false;

                    ActivityLog.CreateActivityLog(MenuConstants.StaffAccount, ActionConstants.Delete, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }
        private void CreateStaffPaymentDetail(StaffPaymentModel masterModel)
        {
            Int64 maxKey = dbContext.SalaryPayment.Select(p => p.RowKey).DefaultIfEmpty().Max();
            foreach (StaffRepaymentModel model in masterModel.StaffPayments.Where(x => x.RowKey == 0 && (x.AmountReceived ?? 0) > 0 && x.StaffTransactionTypeKey == DbConstants.StaffPaymentType.SalaryDue))
            {
                SalaryPayment SalaryPayment = new SalaryPayment();

                SalaryPayment.RowKey = ++maxKey;
                SalaryPayment.PaymentDate = Convert.ToDateTime(masterModel.PaymentDate);
                SalaryPayment.StaffSalaryKey = model.StaffAdvanceKey;
                SalaryPayment.StaffPaymentKey = masterModel.RowKey;
                SalaryPayment.PaidAmount = model.AmountReceived ?? 0;
                SalaryPayment.Remarks = model.StaffTransactionTypeName;
                dbContext.SalaryPayment.Add(SalaryPayment);
            }
        }
        private void UpdateStaffPaymentDetail(StaffPaymentModel masterModel)
        {
            foreach (StaffRepaymentModel model in masterModel.StaffPayments.Where(x => x.RowKey != 0 && x.StaffTransactionTypeKey == DbConstants.StaffPaymentType.SalaryDue))
            {
                SalaryPayment SalaryPayment = dbContext.SalaryPayment.SingleOrDefault(row => row.RowKey == model.RowKey);
                if ((model.AmountReceived ?? 0) == 0)
                {
                    dbContext.SalaryPayment.Remove(SalaryPayment);
                }
                else
                {
                    SalaryPayment.PaymentDate = Convert.ToDateTime(masterModel.PaymentDate);
                    SalaryPayment.PaidAmount = model.AmountReceived ?? 0;
                    SalaryPayment.Remarks = model.StaffTransactionTypeName;
                }
            }
        }
        private void CreateStaffBatta(StaffPaymentModel masterModel)
        {
            Int64 maxKey = dbContext.StaffBattaPayment.Select(p => p.RowKey).DefaultIfEmpty().Max();
            foreach (StaffRepaymentModel model in masterModel.StaffPayments.Where(x => x.RowKey == 0 && (x.AmountReceived ?? 0) > 0 && x.StaffTransactionTypeKey == DbConstants.StaffPaymentType.Batta))
            {
                StaffBattaPayment StaffBattaPayment = new StaffBattaPayment();

                StaffBattaPayment.RowKey = ++maxKey;
                StaffBattaPayment.PaymentDate = Convert.ToDateTime(masterModel.PaymentDate);
                StaffBattaPayment.TripKey = model.StaffAdvanceKey;
                StaffBattaPayment.StaffPaymentKey = masterModel.RowKey;
                StaffBattaPayment.StaffKey = masterModel.StaffKey;
                StaffBattaPayment.PaidAmount = model.AmountReceived ?? 0;
                StaffBattaPayment.Remarks = model.StaffTransactionTypeName;
                dbContext.StaffBattaPayment.Add(StaffBattaPayment);
            }
        }
        private void UpdateStaffBatta(StaffPaymentModel masterModel)
        {
            foreach (StaffRepaymentModel model in masterModel.StaffPayments.Where(x => x.RowKey != 0 && x.StaffTransactionTypeKey == DbConstants.StaffPaymentType.Batta))
            {
                StaffBattaPayment StaffBattaPayment = dbContext.StaffBattaPayment.SingleOrDefault(row => row.RowKey == model.RowKey);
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
        }

        private void CreateStaffReimburse(StaffPaymentModel masterModel)
        {
            Int64 maxKey = dbContext.StaffReimbursement.Select(p => p.RowKey).DefaultIfEmpty().Max();
            foreach (StaffRepaymentModel model in masterModel.StaffPayments.Where(x => x.RowKey == 0 && (x.AmountReceived ?? 0) > 0 && (new byte[] { DbConstants.StaffPaymentType.Reimbursement, DbConstants.StaffPaymentType.PaymentReimbursement }).Contains(x.StaffTransactionTypeKey)))
            {
                StaffReimbursement StaffReimbursement = new StaffReimbursement();

                StaffReimbursement.RowKey = ++maxKey;
                StaffReimbursement.ReimburseDate = Convert.ToDateTime(masterModel.PaymentDate);
                if (model.StaffTransactionTypeKey == DbConstants.StaffPaymentType.Reimbursement)
                {
                    StaffReimbursement.ExpenseKey = model.StaffAdvanceKey;
                }
                else
                {
                    StaffReimbursement.SupplierPaymentKey = model.StaffAdvanceKey;
                }
                StaffReimbursement.StaffPaymentKey = masterModel.RowKey;
                StaffReimbursement.ReimburseAmount = model.AmountReceived ?? 0;
                StaffReimbursement.Remarks = model.StaffTransactionTypeName;
                dbContext.StaffReimbursement.Add(StaffReimbursement);
            }
        }
        private void UpdateStaffReimburse(StaffPaymentModel masterModel)
        {
            foreach (StaffRepaymentModel model in masterModel.StaffPayments.Where(x => x.RowKey != 0 && (new byte[] { DbConstants.StaffPaymentType.Reimbursement, DbConstants.StaffPaymentType.PaymentReimbursement }).Contains(x.StaffTransactionTypeKey)))
            {
                StaffReimbursement StaffReimbursement = dbContext.StaffReimbursement.SingleOrDefault(row => row.RowKey == model.RowKey);
                if ((model.AmountReceived ?? 0) == 0)
                {
                    dbContext.StaffReimbursement.Remove(StaffReimbursement);
                }
                else
                {
                    StaffReimbursement.ReimburseDate = Convert.ToDateTime(masterModel.PaymentDate);
                    StaffReimbursement.ReimburseAmount = model.AmountReceived ?? 0;
                    StaffReimbursement.Remarks = model.StaffTransactionTypeName;
                }
            }
        }
        private void FillStaffPaymentDetails(StaffPaymentModel model)
        {

            short DesignationKey = dbContext.StaffDetails.Where(row => row.RowKey == model.StaffKey).Select(row => row.DesignationKey ?? 0).FirstOrDefault();
            bool IsDriver = DesignationKey == DbConstants.Designation.Driver || DesignationKey == DbConstants.Designation.Operator;
            model.StaffPayments = dbContext.SalaryPayment.Where(row => row.StaffPaymentKey == model.RowKey)
                                    .Select(row => new StaffRepaymentModel
                                    {
                                        RowKey = row.RowKey,
                                        StaffTransactionTypeKey = DbConstants.StaffPaymentType.SalaryDue,
                                        StaffTransactionTypeName = (row.StaffSalaryKeyNavigation.SalaryTypeKey == DbConstants.SalaryType.Salary ? row.StaffSalaryKeyNavigation.FromDate.Value.ToString("MMM yyyy") : (row.StaffSalaryKeyNavigation.FromDate == row.StaffSalaryKeyNavigation.ToDate ? row.StaffSalaryKeyNavigation.FromDate.Value.ToString("dd/MM/yyyy") : (row.StaffSalaryKeyNavigation.FromDate.Value.ToString("dd/MM/yyyy") + UIResources.Hyphen + row.StaffSalaryKeyNavigation.ToDate.Value.ToString("dd/MM/yyyy")))) + ApplicationResources.BlankSpace + UIResources.SalaryDue,
                                        PaymentDate = row.StaffSalaryKeyNavigation.PaymentDate,
                                        StaffAdvanceKey = row.StaffSalaryKey,
                                        AmountReceived = row.PaidAmount,
                                        TotalAmount = row.StaffSalaryKeyNavigation.TotalSalary,
                                        PaidAmount = row.StaffSalaryKeyNavigation.SalaryPayment.Where(x => x.RowKey != row.RowKey).Select(x => x.PaidAmount).DefaultIfEmpty().Sum(),
                                        CreatedDate = row.CreatedDate,
                                        DisplayOrder = 1
                                    }).Union(dbContext.StaffSalary.Where(row => row.StaffKey == model.StaffKey && (row.TotalSalary - (row.SalaryPayment.Any() ? row.SalaryPayment.Select(x => x.PaidAmount).DefaultIfEmpty().Sum() : 0) > 0)).Select(row => new StaffRepaymentModel
                                    {
                                        RowKey = 0,
                                        StaffTransactionTypeKey = DbConstants.StaffPaymentType.SalaryDue,
                                        StaffTransactionTypeName = (row.SalaryTypeKey == DbConstants.SalaryType.Salary ? row.FromDate.Value.ToString("MMM yyyy") : (row.FromDate == row.ToDate ? row.FromDate.Value.ToString("dd/MM/yyyy") : (row.FromDate.Value.ToString("dd/MM/yyyy") + UIResources.Hyphen + row.ToDate.Value.ToString("dd/MM/yyyy")))) + ApplicationResources.BlankSpace + UIResources.SalaryDue,
                                        StaffAdvanceKey = row.RowKey,
                                        PaymentDate = row.PaymentDate,
                                        AmountReceived = null,
                                        TotalAmount = row.TotalSalary,
                                        PaidAmount = row.SalaryPayment.Select(x => x.PaidAmount).DefaultIfEmpty().Sum(),
                                        CreatedDate = row.CreatedDate,
                                        DisplayOrder = 2
                                    })).Union(dbContext.StaffBattaPayment.Where(row => row.StaffPaymentKey == model.RowKey)
                                    .Select(row => new StaffRepaymentModel
                                    {
                                        RowKey = row.RowKey,
                                        StaffTransactionTypeKey = DbConstants.StaffPaymentType.Batta,
                                        StaffTransactionTypeName = row.TripKeyNavigation.TripNumber + ApplicationResources.BlankSpace + UIResources.BattaAmount,
                                        PaymentDate = row.TripKeyNavigation.TripDate,
                                        StaffAdvanceKey = row.TripKey,
                                        AmountReceived = row.PaidAmount,
                                        TotalAmount = (IsDriver ? row.TripKeyNavigation.DriverBatta : row.TripKeyNavigation.CleanerBatta),
                                        PaidAmount = row.TripKeyNavigation.StaffBattaPayment.Where(x => x.RowKey != row.RowKey && x.StaffKey == model.StaffKey).Select(x => x.PaidAmount).DefaultIfEmpty().Sum(),
                                        CreatedDate = row.CreatedDate,
                                        DisplayOrder = 1
                                    })).Union(dbContext.Trip.Where(row => (IsDriver ? row.IsDriverBattaClear == false : row.IsCleanerBattaClear == false) && (IsDriver ? row.DriverKey : row.CleanerKey) == model.StaffKey && ((IsDriver ? row.DriverBatta : row.CleanerBatta) - (row.StaffBattaPayment.Any() ? row.StaffBattaPayment.Select(x => x.PaidAmount).DefaultIfEmpty().Sum() : 0) > 0) && row.EndDate != null && row.EndDate.Value.Date <= (model.PaymentDate ?? row.EndDate.Value.Date)).Select(row => new StaffRepaymentModel
                                    {
                                        RowKey = 0,
                                        StaffTransactionTypeKey = DbConstants.StaffPaymentType.Batta,
                                        StaffTransactionTypeName = row.TripNumber + ApplicationResources.BlankSpace + UIResources.BattaAmount,
                                        PaymentDate = row.TripDate,
                                        StaffAdvanceKey = row.RowKey,
                                        AmountReceived = null,
                                        TotalAmount = (IsDriver ? row.DriverBatta : row.CleanerBatta),
                                        PaidAmount = row.StaffBattaPayment.Where(x => x.StaffKey == model.StaffKey).Select(x => x.PaidAmount).DefaultIfEmpty().Sum(),
                                        CreatedDate = row.CreatedDate,
                                        DisplayOrder = 2
                                    })).Union(dbContext.StaffReimbursement.Where(row => row.StaffPaymentKey == model.RowKey && row.ExpenseKey != null)
                                    .Select(row => new StaffRepaymentModel
                                    {
                                        RowKey = row.RowKey,
                                        StaffTransactionTypeKey = DbConstants.StaffPaymentType.Reimbursement,
                                        StaffTransactionTypeName = row.ExpenseKeyNavigation.ExpenseTypeKeyNavigation.ExpenseTypeName + ApplicationResources.BlankSpace + UIResources.Reimburse,
                                        PaymentDate = row.ExpenseKeyNavigation.ExpenseDate,
                                        StaffAdvanceKey = row.ExpenseKey,
                                        AmountReceived = row.ReimburseAmount,
                                        TotalAmount = row.ExpenseKeyNavigation.Amount,
                                        PaidAmount = row.ExpenseKeyNavigation.StaffReimbursement.Where(x => x.RowKey != row.RowKey).Select(x => x.ReimburseAmount).DefaultIfEmpty().Sum(),
                                        CreatedDate = row.CreatedDate,
                                        DisplayOrder = 1
                                    })).Union(dbContext.Expense.Where(row => row.IsSpentByStaff == true && row.SpentByStaffKey == model.StaffKey && !row.DailyCollectionExpense.Any() && (row.Amount - (row.StaffReimbursement.Any() ? row.StaffReimbursement.Select(x => x.ReimburseAmount).DefaultIfEmpty().Sum() : 0) > 0) && row.ExpenseDate.Date <= (model.PaymentDate ?? row.ExpenseDate.Date)).Select(row => new StaffRepaymentModel
                                    {
                                        RowKey = 0,
                                        StaffTransactionTypeKey = DbConstants.StaffPaymentType.Reimbursement,
                                        StaffTransactionTypeName = row.ExpenseTypeKeyNavigation.ExpenseTypeName + ApplicationResources.BlankSpace + UIResources.Reimburse,
                                        PaymentDate = row.ExpenseDate,
                                        StaffAdvanceKey = row.RowKey,
                                        AmountReceived = null,
                                        TotalAmount = row.Amount,
                                        PaidAmount = row.StaffReimbursement.Select(x => x.ReimburseAmount).DefaultIfEmpty().Sum(),
                                        CreatedDate = row.CreatedDate,
                                        DisplayOrder = 2
                                    })).Union(dbContext.StaffReimbursement.Where(row => row.StaffPaymentKey == model.RowKey && row.SupplierPaymentKey != null)
                                    .Select(row => new StaffRepaymentModel
                                    {
                                        RowKey = row.RowKey,
                                        StaffTransactionTypeKey = DbConstants.StaffPaymentType.PaymentReimbursement,
                                        StaffTransactionTypeName = UIResources.Supplier + ApplicationResources.BlankSpace + UIResources.Payment + ApplicationResources.BlankSpace + UIResources.Reimburse,
                                        PaymentDate = row.StaffPaymentKeyNavigation.PaymentDate,
                                        StaffAdvanceKey = row.StaffPaymentKey ?? 0,
                                        AmountReceived = row.ReimburseAmount,
                                        TotalAmount = row.StaffPaymentKeyNavigation.PaidAmount,
                                        PaidAmount = row.SupplierPaymentKeyNavigation.StaffReimbursement.Where(x => x.RowKey != row.RowKey).Select(x => x.ReimburseAmount).DefaultIfEmpty().Sum(),
                                        CreatedDate = row.CreatedDate,
                                        DisplayOrder = 1
                                    })).Union(dbContext.SupplierPayment.Where(row => row.IsSpentByStaff == true && row.SpentByStaffKey == model.StaffKey && !row.DailyCollectionPayment.Any() && (row.AmountPaid - (row.StaffReimbursement.Any() ? row.StaffReimbursement.Select(x => x.ReimburseAmount).DefaultIfEmpty().Sum() : 0) > 0) && row.PaymentDate.Date <= (model.PaymentDate ?? row.PaymentDate.Date)).Select(row => new StaffRepaymentModel
                                    {
                                        RowKey = 0,
                                        StaffTransactionTypeKey = DbConstants.StaffPaymentType.PaymentReimbursement,
                                        StaffTransactionTypeName = UIResources.Supplier + ApplicationResources.BlankSpace + UIResources.Payment + ApplicationResources.BlankSpace + UIResources.Reimburse,
                                        PaymentDate = row.PaymentDate,
                                        StaffAdvanceKey = row.RowKey,
                                        AmountReceived = null,
                                        TotalAmount = row.AmountPaid,
                                        PaidAmount = row.StaffReimbursement.Select(x => x.ReimburseAmount).DefaultIfEmpty().Sum(),
                                        CreatedDate = row.CreatedDate,
                                        DisplayOrder = 2
                                    })).ToList();
            model.StaffPayments = model.StaffPayments.OrderBy(x => x.DisplayOrder).GroupBy(x => new { x.StaffTransactionTypeKey, x.StaffAdvanceKey }).Select(x => x.First()).ToList();
        }
        #endregion
        #region StaffSalary
        public StaffSalaryModel CreateStaffSalary(StaffSalaryModel model)
        {
            if (dbContext.StaffSalary.Where(row => row.StaffKey == model.StaffKey && ((row.FromDate.Value.Date <= (model.FromDate ?? DateTimeUTC.Now).Date && row.ToDate.Value.Date >= (model.FromDate ?? DateTimeUTC.Now).Date) || (row.FromDate.Value.Date <= (model.ToDate ?? DateTimeUTC.Now).Date && row.ToDate.Value.Date >= (model.ToDate ?? DateTimeUTC.Now).Date))).Any())
            {
                model.Message = ApplicationResources.ErrorSalaryMonthExists;
                model.IsSuccessful = false;
                return model;
            }

            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {

                    StaffSalary StaffSalary = new StaffSalary();
                    Int64 maxKey = dbContext.StaffSalary.Select(p => p.RowKey).DefaultIfEmpty().Max();
                    StaffSalary.RowKey = maxKey + 1;
                    StaffSalary.SalaryTypeKey = model.SalaryTypeKey;
                    StaffSalary.SalaryMonth = (byte)model.FromDate.Value.Month;
                    StaffSalary.SalaryYear = (short)model.FromDate.Value.Year;
                    StaffSalary.FromDate = model.FromDate;
                    StaffSalary.ToDate = model.ToDate;
                    StaffSalary.StaffKey = model.StaffKey;
                    StaffSalary.MonthlySalary = model.MonthlySalary ?? 0;
                    StaffSalary.TotalWorkingDays = model.TotalWorkingDays;
                    StaffSalary.NoOfDaysWorked = model.NoOfDaysWorked ?? 0;
                    StaffSalary.TotalSalary = model.TotalSalary ?? 0;
                    StaffSalary.NetSalary = model.NetSalary;
                    StaffSalary.PaidAmount = model.PaidAmount ?? 0;
                    StaffSalary.PaymentDate = model.PaymentDate;
                    StaffSalary.OverTimeHours = model.OverTimeHours;
                    StaffSalary.OverTimeRate = model.OverTimeRate;
                    StaffSalary.OverTimeAmount = model.OverTimeAmount;
                    StaffSalary.NoOfDaysWorked = model.NoOfDaysWorked ?? 0;
                    StaffSalary.IsApproved = true;
                    StaffSalary.StaffOldAmount = model.StaffOldAmount ?? 0;
                    StaffSalary.BattaPaid = model.BattaPaid;
                    StaffSalary.AdvanceDeducted = model.AdvanceDeducted;
                    StaffSalary.ReimubrsePaid = model.ReimbursePaid;
                    StaffSalary.LossOfPay = model.LossOfPayAmount;
                    StaffSalary.RoundOff = model.RoundOff;
                    StaffSalary.Remarks = model.Remarks;



                    model.RowKey = StaffSalary.RowKey;
                    CreateStaffWageDetail(model.StaffWageDetails.Where(row => row.RowKey == 0).ToList(), StaffSalary.RowKey);
                    CreateStaffSalaryAdvance(model);
                    CreateStaffSalaryBatta(model);
                    CreateStaffSalaryReimburse(model);
                    CreateStaffSalaryOther(model.OtherAmounts.Where(row => row.RowKey == 0 && row.OtherAmountTypeKey != null).ToList(), StaffSalary.RowKey);
                    if ((model.PaidAmount ?? 0) > 0)
                    {
                        StaffAdvanceModel paymenentModel = new StaffAdvanceModel();
                        paymenentModel.StaffKey = StaffSalary.StaffKey ?? 0;
                        paymenentModel.PaidAmount = model.PaidAmount;
                        paymenentModel.PaymentDate = StaffSalary.PaymentDate;
                        StaffSalary.StaffPaymentKey = CreatePayment(paymenentModel, StaffSalary.RowKey);

                    }
                    dbContext.StaffSalary.Add(StaffSalary);
                    dbContext.SaveChanges();
                    transaction.Commit();
                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    model.ExceptionMessage = ex.GetBaseException().Message;
                    model.Message = ApplicationResources.FailedToSaveStaffSalary;
                    model.IsSuccessful = false;
                    ActivityLog.CreateActivityLog(MenuConstants.StaffSalary, ActionConstants.Add, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }
        public StaffSalaryModel UpdateStaffSalary(StaffSalaryModel model)
        {
            if (dbContext.StaffSalary.Where(row => row.StaffKey == model.StaffKey && ((row.FromDate.Value.Date <= (model.FromDate ?? DateTimeUTC.Now).Date && row.ToDate.Value.Date >= (model.FromDate ?? DateTimeUTC.Now).Date) || (row.FromDate.Value.Date <= (model.ToDate ?? DateTimeUTC.Now).Date && row.ToDate.Value.Date >= (model.ToDate ?? DateTimeUTC.Now).Date))).Any())
            {
                model.Message = ApplicationResources.ErrorSalaryMonthExists;
                model.IsSuccessful = false;
                return model;
            }
            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {


                    StaffSalary StaffSalary = dbContext.StaffSalary.SingleOrDefault(row => row.RowKey == model.RowKey);
                    StaffSalary.SalaryTypeKey = model.SalaryTypeKey;
                    StaffSalary.SalaryMonth = (byte)model.FromDate.Value.Month;
                    StaffSalary.SalaryYear = (short)model.FromDate.Value.Year;
                    StaffSalary.FromDate = model.FromDate;
                    StaffSalary.ToDate = model.ToDate;
                    StaffSalary.StaffKey = model.StaffKey;
                    StaffSalary.MonthlySalary = model.MonthlySalary ?? 0;
                    StaffSalary.TotalWorkingDays = model.TotalWorkingDays;
                    StaffSalary.NoOfDaysWorked = model.NoOfDaysWorked ?? 0;
                    StaffSalary.NetSalary = model.NetSalary;
                    StaffSalary.TotalSalary = model.TotalSalary ?? 0;
                    StaffSalary.PaidAmount = model.PaidAmount ?? 0;
                    StaffSalary.PaymentDate = model.PaymentDate;
                    StaffSalary.OverTimeHours = model.OverTimeHours;
                    StaffSalary.OverTimeRate = model.OverTimeRate;
                    StaffSalary.OverTimeAmount = model.OverTimeAmount;
                    StaffSalary.NoOfDaysWorked = model.NoOfDaysWorked ?? 0;
                    StaffSalary.Remarks = model.Remarks;
                    StaffSalary.StaffOldAmount = model.StaffOldAmount ?? 0;
                    StaffSalary.BattaPaid = model.BattaPaid;
                    StaffSalary.AdvanceDeducted = model.AdvanceDeducted;
                    StaffSalary.ReimubrsePaid = model.ReimbursePaid;
                    StaffSalary.LossOfPay = model.LossOfPayAmount;
                    StaffSalary.RoundOff = model.RoundOff;

                    UpdateStaffWageDetail(model.StaffWageDetails.Where(row => row.RowKey != 0).ToList());
                    UpdateStaffSalaryAdvance(model);
                    UpdateStaffSalaryBatta(model);
                    UpdateStaffSalaryReimburse(model);
                    UpdateStaffSalaryOther(model.OtherAmounts.Where(row => row.RowKey != 0 && row.OtherAmountTypeKey != null).ToList());
                    CreateStaffWageDetail(model.StaffWageDetails.Where(row => row.RowKey == 0).ToList(), StaffSalary.RowKey);
                    CreateStaffSalaryAdvance(model);
                    CreateStaffSalaryBatta(model);
                    CreateStaffSalaryReimburse(model);
                    CreateStaffSalaryOther(model.OtherAmounts.Where(row => row.RowKey == 0 && row.OtherAmountTypeKey != null).ToList(), StaffSalary.RowKey);
                    if ((model.PaidAmount ?? 0) > 0)
                    {
                        StaffAdvanceModel paymenentModel = new StaffAdvanceModel();
                        paymenentModel.RowKey = StaffSalary.StaffPaymentKey ?? 0;
                        paymenentModel.StaffKey = StaffSalary.StaffKey ?? 0;
                        paymenentModel.PaidAmount = model.PaidAmount;
                        paymenentModel.PaymentDate = StaffSalary.PaymentDate;
                        StaffSalary.StaffPaymentKey = UpdatePayment(paymenentModel, StaffSalary.RowKey);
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
                    model.Message = ApplicationResources.FailedToSaveStaffSalary;
                    model.IsSuccessful = false;
                    ActivityLog.CreateActivityLog(MenuConstants.StaffSalary, ActionConstants.Edit, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }
        public StaffSalaryModel DeleteStaffSalary(StaffSalaryModel model)
        {
            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    StaffSalary StaffSalaryModel = dbContext.StaffSalary.SingleOrDefault(row => row.RowKey == model.RowKey);
                    dbContext.StaffWageDetail.RemoveRange(dbContext.StaffWageDetail.Where(row => row.StaffSalaryKey == StaffSalaryModel.RowKey).ToList());
                    dbContext.StaffSalaryOther.RemoveRange(dbContext.StaffSalaryOther.Where(row => row.StaffSalaryKey == StaffSalaryModel.RowKey).ToList());
                    dbContext.StaffBattaPayment.RemoveRange(dbContext.StaffBattaPayment.Where(row => row.StaffSalaryKey == StaffSalaryModel.RowKey).ToList());
                    dbContext.StaffReimbursement.RemoveRange(dbContext.StaffReimbursement.Where(row => row.StaffSalaryKey == StaffSalaryModel.RowKey).ToList());
                    dbContext.StaffRepayment.RemoveRange(dbContext.StaffRepayment.Where(row => row.StaffSalaryKey == StaffSalaryModel.RowKey).ToList());
                    dbContext.SalaryPayment.RemoveRange(dbContext.SalaryPayment.Where(row => row.StaffPaymentKey == StaffSalaryModel.StaffPaymentKey).ToList());
                    dbContext.StaffPayment.RemoveRange(dbContext.StaffPayment.Where(row => row.RowKey == StaffSalaryModel.StaffPaymentKey).ToList());


                    dbContext.StaffSalary.Remove(StaffSalaryModel);
                    dbContext.SaveChanges();
                    transaction.Commit();
                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                    ActivityLog.CreateActivityLog(MenuConstants.StaffSalary, ActionConstants.Delete, DbConstants.LogType.Info, model.RowKey, model.Message);


                }
                catch (DbUpdateException ex)
                {
                    transaction.Rollback();
                    if (ex.GetBaseException().Message.ToUpper().Contains(ApplicationResources.ForeignKeyError.ToUpper()))
                    {
                        model.Message = ApplicationResources.CantDeleteStaffSalary;
                        model.IsSuccessful = false;

                        ActivityLog.CreateActivityLog(MenuConstants.StaffSalary, ActionConstants.Delete, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                    }
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    model.Message = ApplicationResources.FailedToDeleteStaffSalary;
                    model.IsSuccessful = false;

                    ActivityLog.CreateActivityLog(MenuConstants.StaffAccount, ActionConstants.Delete, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }
        public StaffSalaryModel DeleteStaffSalaryOther(StaffOtherModel model)
        {
            StaffSalaryModel objViewModel = new StaffSalaryModel();
            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    StaffSalaryOther StaffSalaryOtherModel = dbContext.StaffSalaryOther.SingleOrDefault(row => row.RowKey == model.RowKey);
                    dbContext.StaffSalaryOther.Remove(StaffSalaryOtherModel);
                    dbContext.SaveChanges();
                    transaction.Commit();
                    objViewModel.Message = ApplicationResources.Success;
                    objViewModel.IsSuccessful = true;
                    ActivityLog.CreateActivityLog(MenuConstants.StaffSalary, ActionConstants.Delete, DbConstants.LogType.Info, model.RowKey, objViewModel.Message);


                }
                catch (DbUpdateException ex)
                {
                    transaction.Rollback();
                    if (ex.GetBaseException().Message.ToUpper().Contains(ApplicationResources.ForeignKeyError.ToUpper()))
                    {
                        objViewModel.Message = ApplicationResources.CantDeleteStaffOther;
                        objViewModel.IsSuccessful = false;

                        ActivityLog.CreateActivityLog(MenuConstants.StaffSalary, ActionConstants.Delete, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                    }
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    objViewModel.Message = ApplicationResources.FailedToDeleteStaffOther;
                    objViewModel.IsSuccessful = false;

                    ActivityLog.CreateActivityLog(MenuConstants.StaffSalary, ActionConstants.Delete, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return objViewModel;
        }
        public StaffSalaryModel DeleteStaffWageDetail(StaffWageDetailModel model)
        {
            StaffSalaryModel objViewModel = new StaffSalaryModel();
            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    StaffWageDetail StaffWageDetailModel = dbContext.StaffWageDetail.SingleOrDefault(row => row.RowKey == model.RowKey);
                    dbContext.StaffWageDetail.Remove(StaffWageDetailModel);
                    dbContext.SaveChanges();
                    transaction.Commit();
                    objViewModel.Message = ApplicationResources.Success;
                    objViewModel.IsSuccessful = true;
                    ActivityLog.CreateActivityLog(MenuConstants.StaffWage, ActionConstants.Delete, DbConstants.LogType.Info, model.RowKey, objViewModel.Message);


                }
                catch (DbUpdateException ex)
                {
                    transaction.Rollback();
                    if (ex.GetBaseException().Message.ToUpper().Contains(ApplicationResources.ForeignKeyError.ToUpper()))
                    {
                        objViewModel.Message = ApplicationResources.CantDeleteStaffWageDetail;
                        objViewModel.IsSuccessful = false;

                        ActivityLog.CreateActivityLog(MenuConstants.StaffWage, ActionConstants.Delete, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                    }
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    objViewModel.Message = ApplicationResources.FailedToDeleteStaffWageDetail;
                    objViewModel.IsSuccessful = false;

                    ActivityLog.CreateActivityLog(MenuConstants.StaffAccount, ActionConstants.Delete, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return objViewModel;
        }
        private void CreateStaffSalaryAdvance(StaffSalaryModel masterModel)
        {
            Int64 maxKey = dbContext.StaffRepayment.Select(p => p.RowKey).DefaultIfEmpty().Max();
            foreach (StaffRepaymentModel model in masterModel.StaffAdvanceRepayments.Where(x => x.RowKey == 0 && (x.AmountReceived ?? 0) > 0))
            {
                StaffRepayment StaffRepayment = new StaffRepayment();

                StaffRepayment.RowKey = ++maxKey;
                StaffRepayment.ReceiptDate = Convert.ToDateTime(masterModel.PaymentDate);
                StaffRepayment.StaffAdvanceKey = model.StaffAdvanceKey;
                StaffRepayment.StaffSalaryKey = masterModel.RowKey;
                StaffRepayment.ReceivedAmount = model.AmountReceived ?? 0;
                dbContext.StaffRepayment.Add(StaffRepayment);
            }
        }
        private void UpdateStaffSalaryAdvance(StaffSalaryModel masterModel)
        {
            foreach (StaffRepaymentModel model in masterModel.StaffAdvanceRepayments.Where(x => x.RowKey != 0))
            {
                StaffRepayment StaffRepayment = dbContext.StaffRepayment.SingleOrDefault(row => row.RowKey == model.RowKey);
                if ((model.AmountReceived ?? 0) == 0)
                {
                    dbContext.StaffRepayment.Remove(StaffRepayment);
                }
                else
                {
                    StaffRepayment.ReceiptDate = Convert.ToDateTime(masterModel.PaymentDate);
                    StaffRepayment.ReceivedAmount = model.AmountReceived ?? 0;
                }
            }
        }

        private void CreateStaffSalaryBatta(StaffSalaryModel masterModel)
        {
            Int64 maxKey = dbContext.StaffBattaPayment.Select(p => p.RowKey).DefaultIfEmpty().Max();
            foreach (StaffBattaPaymentModel model in masterModel.StaffBattaPayments.Where(x => x.RowKey == 0 && (x.AmountPaid ?? 0) > 0))
            {
                StaffBattaPayment StaffBattaPayment = new StaffBattaPayment();

                StaffBattaPayment.RowKey = ++maxKey;
                StaffBattaPayment.PaymentDate = Convert.ToDateTime(masterModel.PaymentDate);
                StaffBattaPayment.StaffKey = masterModel.StaffKey;
                StaffBattaPayment.TripKey = model.TripKey;
                StaffBattaPayment.StaffSalaryKey = masterModel.RowKey;
                StaffBattaPayment.PaidAmount = model.AmountPaid ?? 0;
                dbContext.StaffBattaPayment.Add(StaffBattaPayment);
            }
        }
        private void UpdateStaffSalaryBatta(StaffSalaryModel masterModel)
        {
            foreach (StaffBattaPaymentModel model in masterModel.StaffBattaPayments.Where(x => x.RowKey != 0))
            {
                StaffBattaPayment StaffBattaPayment = dbContext.StaffBattaPayment.SingleOrDefault(row => row.RowKey == model.RowKey);
                if ((model.AmountPaid ?? 0) == 0)
                {
                    dbContext.StaffBattaPayment.Remove(StaffBattaPayment);
                }
                else
                {
                    StaffBattaPayment.PaymentDate = Convert.ToDateTime(masterModel.PaymentDate);

                    StaffBattaPayment.PaidAmount = model.AmountPaid ?? 0;
                }
            }
        }

        private void CreateStaffSalaryReimburse(StaffSalaryModel masterModel)
        {
            Int64 maxKey = dbContext.StaffReimbursement.Select(p => p.RowKey).DefaultIfEmpty().Max();
            foreach (StaffReimbursementModel model in masterModel.StaffReimbursements.Where(x => x.RowKey == 0 && (x.AmountPaid ?? 0) > 0))
            {
                StaffReimbursement StaffReimbursement = new StaffReimbursement();

                StaffReimbursement.RowKey = ++maxKey;
                StaffReimbursement.ReimburseDate = Convert.ToDateTime(masterModel.PaymentDate);
                if (model.IsPayment)
                {
                    StaffReimbursement.SupplierPaymentKey = model.ExpenseKey;
                }
                else
                {
                    StaffReimbursement.ExpenseKey = model.ExpenseKey;
                }
                StaffReimbursement.StaffSalaryKey = masterModel.RowKey;
                StaffReimbursement.ReimburseAmount = model.AmountPaid ?? 0;
                dbContext.StaffReimbursement.Add(StaffReimbursement);
            }
        }
        private void UpdateStaffSalaryReimburse(StaffSalaryModel masterModel)
        {
            foreach (StaffReimbursementModel model in masterModel.StaffReimbursements.Where(x => x.RowKey != 0))
            {
                StaffReimbursement StaffReimbursement = dbContext.StaffReimbursement.SingleOrDefault(row => row.RowKey == model.RowKey);
                if ((model.AmountPaid ?? 0) == 0)
                {
                    dbContext.StaffReimbursement.Remove(StaffReimbursement);
                }
                else
                {
                    StaffReimbursement.ReimburseDate = Convert.ToDateTime(masterModel.PaymentDate);
                    StaffReimbursement.ReimburseAmount = model.AmountPaid ?? 0;
                }
            }
        }

        private void CreateStaffWageDetail(List<StaffWageDetailModel> modelList, long StaffSalaryKey)
        {
            Int64 maxKey = dbContext.StaffWageDetail.Select(p => p.RowKey).DefaultIfEmpty().Max();
            foreach (StaffWageDetailModel model in modelList)
            {
                StaffWageDetail staffWageDetail = new StaffWageDetail();

                staffWageDetail.RowKey = ++maxKey;
                staffWageDetail.StaffSalaryKey = StaffSalaryKey;
                staffWageDetail.WageTypeKey = model.WageTypeKey;
                staffWageDetail.WageUnit = model.WageUnit ?? 0;
                staffWageDetail.BasicWage = model.BasicWage ?? 0;
                staffWageDetail.TotalWage = model.TotalWage ?? 0;
                dbContext.StaffWageDetail.Add(staffWageDetail);
            }
        }
        private void UpdateStaffWageDetail(List<StaffWageDetailModel> modelList)
        {
            foreach (StaffWageDetailModel model in modelList)
            {
                StaffWageDetail staffWageDetail = dbContext.StaffWageDetail.SingleOrDefault(row => row.RowKey == model.RowKey);
                staffWageDetail.WageTypeKey = model.WageTypeKey;
                staffWageDetail.WageUnit = model.WageUnit ?? 0;
                staffWageDetail.BasicWage = model.BasicWage ?? 0;
                staffWageDetail.TotalWage = model.TotalWage ?? 0;
            }
        }


        private long CreatePayment(StaffAdvanceModel model, long SalaryKey)
        {
            StaffPayment staffPayment = new StaffPayment();
            Int64 maxKey = dbContext.StaffPayment.Select(p => p.RowKey).DefaultIfEmpty().Max();
            staffPayment.RowKey = maxKey + 1;
            staffPayment.PaymentDate = Convert.ToDateTime(model.PaymentDate);
            staffPayment.StaffKey = model.StaffKey;
            staffPayment.PaidAmount = model.PaidAmount ?? 0;
            dbContext.StaffPayment.Add(staffPayment);
            SalaryPayment salaryPayment = new SalaryPayment();
            maxKey = dbContext.SalaryPayment.Select(p => p.RowKey).DefaultIfEmpty().Max();
            salaryPayment.RowKey = maxKey + 1;
            salaryPayment.PaymentDate = Convert.ToDateTime(model.PaymentDate);
            salaryPayment.StaffPaymentKey = staffPayment.RowKey;
            salaryPayment.StaffSalaryKey = SalaryKey;
            salaryPayment.PaidAmount = model.PaidAmount ?? 0;
            dbContext.SalaryPayment.Add(salaryPayment);

            return staffPayment.RowKey;
        }
        private long UpdatePayment(StaffAdvanceModel model, long TripKey)
        {
            StaffPayment staffPayment = dbContext.StaffPayment.FirstOrDefault(row => row.RowKey == model.RowKey);
            if (staffPayment == null)
            {
                return CreatePayment(model, TripKey);
            }
            else
            {
                staffPayment.PaymentDate = Convert.ToDateTime(model.PaymentDate);
                staffPayment.PaidAmount = model.PaidAmount ?? 0;

                SalaryPayment salaryPayment = dbContext.SalaryPayment.FirstOrDefault(row => row.StaffPaymentKey == model.RowKey);
                salaryPayment.PaymentDate = Convert.ToDateTime(model.PaymentDate);
                salaryPayment.PaidAmount = model.PaidAmount ?? 0;
                return staffPayment.RowKey;
            }

        }

        public List<StaffSalaryModel> GetAllStaffSalary(StaffSalaryModel model)
        {
            try
            {
                var Take = model.PageSize;
                var Skip = (model.PageIndex - 1) * model.PageSize;
                DateTime FromDate = new DateTime();
                DateTime ToDate = new DateTime();
                if (model.SalaryTypeKey == DbConstants.SalaryType.Salary)
                {
                    FromDate = new DateTime(model.SalaryYearKey ?? 0, model.SalaryMonthKey ?? 0, 1);
                    ToDate = new DateTime(model.SalaryYearKey ?? 0, model.SalaryMonthKey ?? 0, DateTime.DaysInMonth(model.SalaryYearKey ?? 0, model.SalaryMonthKey ?? 0));
                }
                else
                {
                    FromDate = model.FromDate?? new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1);
                    ToDate = model.ToDate ?? DateTime.UtcNow.AddMonths(1).AddDays(-1);
                }


                IQueryable<StaffSalaryModel> lstSalary = dbContext.StaffSalary.Where(row => row.StaffKeyNavigation.CompanyKey == DbConstants.User.CompanyKey && row.FromDate.Value.Date >= FromDate.Date && row.ToDate.Value.Date <= ToDate.Date)
                        .Select(row => new StaffSalaryModel
                        {
                            RowKey = row.RowKey,
                            FromDate = row.FromDate,
                            ToDate = row.SalaryTypeKey == DbConstants.SalaryType.Wage ? row.ToDate : null,
                            SalaryYearKey = row.SalaryYear,
                            StaffKey = row.StaffKey ?? 0,
                            StaffName = row.StaffKeyNavigation.StaffName,
                            TotalWorkingDays = row.TotalWorkingDays,
                            NoOfDaysWorked = row.NoOfDaysWorked,
                            MonthlySalary = row.MonthlySalary,
                            TotalSalary = row.TotalSalary,
                            PaidAmount = row.PaidAmount,
                            PaymentDate = row.PaymentDate,
                            BattaPaid = row.BattaPaid,
                            ReimbursePaid = row.ReimubrsePaid,
                            LossOfPayAmount = row.LossOfPay,
                            AdvanceDeducted = row.AdvanceDeducted,
                            TotalEarnings = row.MonthlySalary + (row.BattaPaid ?? 0) + (row.ReimubrsePaid ?? 0) + (row.StaffSalaryOther.Where(x => x.OtherAmountTypeKeyNavigation.IsAddition).Any() ? row.StaffSalaryOther.Where(x => x.OtherAmountTypeKeyNavigation.IsAddition).Select(x => x.Amount).DefaultIfEmpty().Sum() : 0),
                            TotalDeductions = row.MonthlySalary + (row.AdvanceDeducted ?? 0) + (row.LossOfPay ?? 0) + (row.StaffSalaryOther.Where(x => !x.OtherAmountTypeKeyNavigation.IsAddition).Any() ? row.StaffSalaryOther.Where(x => !x.OtherAmountTypeKeyNavigation.IsAddition).Select(x => x.Amount).DefaultIfEmpty().Sum() : 0),
                            Remarks = row.Remarks,
                            SalaryTypeKey = row.SalaryTypeKey,
                        });

                if (model.StaffKey != 0)
                {
                    lstSalary = lstSalary.Where(row => row.StaffKey == model.StaffKey);
                }
                if (model.SalaryTypeKey != 0)
                {
                    lstSalary = lstSalary.Where(row => row.SalaryTypeKey == model.SalaryTypeKey);
                }

                if (model.SortBy != null)
                {
                    SortExpenses(lstSalary, model.SortBy, model.SortOrder);
                }
                model.TotalRecords = lstSalary.Count();
                return lstSalary.Skip(Skip).Take(Take).ToList();
            }
            catch (Exception ex)
            {
                return new List<StaffSalaryModel>();
            }
        }
        private IQueryable<StaffSalaryModel> SortExpenses(IQueryable<StaffSalaryModel> Query, string SortName, string SortOrder)
        {

            string command = SortOrder == "desc" ? "OrderByDescending" : "OrderBy";
            var type = typeof(StaffSalaryModel);
            var property = type.GetProperty(SortName);
            var parameter = Expression.Parameter(type, "p");
            var propertyAccess = Expression.MakeMemberAccess(parameter, property);
            var orderByExpression = Expression.Lambda(propertyAccess, parameter);
            var resultExpression = Expression.Call(typeof(Queryable), command, new Type[] { type, property.PropertyType },
                                          Query.Expression, Expression.Quote(orderByExpression));
            return Query.Provider.CreateQuery<StaffSalaryModel>(resultExpression);

        }
        public StaffSalaryModel GetStaffSalaryById(long id)
        {
            try
            {
                var salaryPayment = (from sl in dbContext.StaffSalary.Where(row => row.RowKey == id)
                                     select new StaffSalaryModel
                                     {
                                         RowKey = sl.RowKey,
                                         SalaryMonthKey = sl.SalaryMonth,
                                         StaffDesignationKey = sl.StaffKeyNavigation.DesignationKey ?? 0,
                                         SalaryTypeKey = sl.SalaryTypeKey,
                                         SalaryYearKey = sl.SalaryYear,
                                         FromDate = sl.FromDate,
                                         ToDate = sl.ToDate,
                                         StaffKey = sl.StaffKey ?? 0,
                                         TotalWorkingDays = sl.TotalWorkingDays,
                                         NoOfDaysWorked = sl.NoOfDaysWorked,
                                         OverTimeAmount = sl.OverTimeAmount,
                                         OverTimeHours = sl.OverTimeHours,
                                         OverTimeRate = sl.OverTimeRate,
                                         TotalSalary = sl.TotalSalary,
                                         RoundOff = sl.RoundOff,
                                         NetSalary = sl.NetSalary,
                                         PaidAmount = sl.PaidAmount,
                                         PaymentDate = sl.PaymentDate,
                                         Remarks = sl.Remarks,
                                         MonthlySalary = sl.MonthlySalary,
                                         StaffOldAmount = sl.StaffOldAmount,
                                         BattaPaid = sl.BattaPaid,
                                         ReimbursePaid = sl.ReimubrsePaid,
                                         AdvanceDeducted = sl.AdvanceDeducted,
                                         LossOfPayAmount = sl.LossOfPay,
                                         TotalPaid = sl.SalaryPayment.Where(x => x.StaffPaymentKey != sl.StaffPaymentKey).Select(x => x.PaidAmount).DefaultIfEmpty().Sum(),
                                         OtherEarnings = sl.StaffSalaryOther.Where(x => x.OtherAmountTypeKeyNavigation.IsAddition).Select(x => new StaffOtherModel
                                         {
                                             RowKey = x.RowKey,
                                             OtherAmountTypeKey = x.OtherAmountTypeKey,
                                             OtherAmount = x.Amount,
                                             IsAddition = x.OtherAmountTypeKeyNavigation.IsAddition
                                         }).ToList(),
                                         OtherDeductions = sl.StaffSalaryOther.Where(x => !x.OtherAmountTypeKeyNavigation.IsAddition).Select(x => new StaffOtherModel
                                         {
                                             RowKey = x.RowKey,
                                             OtherAmountTypeKey = x.OtherAmountTypeKey,
                                             OtherAmount = x.Amount,
                                             IsAddition = x.OtherAmountTypeKeyNavigation.IsAddition
                                         }).ToList()
                                     }).FirstOrDefault();
                if (salaryPayment == null)
                {
                    salaryPayment = new StaffSalaryModel();


                }
                if (salaryPayment.OtherAmounts.Count == 0)
                {
                    salaryPayment.OtherAmounts.Add(new StaffOtherModel());
                }

                return salaryPayment;
            }
            catch (Exception)
            {
                return new StaffSalaryModel();
            }
        }

        public void FillSalaryDetails(StaffSalaryModel model)
        {
            try
            {
                StaffDetails staffDetails = dbContext.StaffDetails.SingleOrDefault(row => row.RowKey == model.StaffKey);
                if (staffDetails != null)
                {
                    model.StaffDesignationKey = staffDetails.DesignationKey ?? 0;
                    model.SalaryTypeKey = staffDetails.SalaryTypeKey ?? 0;
                    if (model.MonthlySalary == null && staffDetails.SalaryTypeKey == DbConstants.SalaryType.Salary)
                    {
                        StaffWageDetailModel lstWage = GetWageTypeDetailById(model.FromDate, model.ToDate, model.StaffKey, DbConstants.WageType.Day);
                        if (lstWage != null)
                        {
                            model.MonthlySalary = lstWage.BasicWage;
                        }

                    }
                    FillStaffAdvanceRepayments(model);

                    FillStaffBattaPayments(model);
                    FillStaffReimbursements(model);
                    if (model.OtherEarnings.Count == 0)
                    {
                        model.OtherEarnings.Add(new StaffOtherModel());
                    }
                    if (model.OtherDeductions.Count == 0)
                    {
                        model.OtherDeductions.Add(new StaffOtherModel());
                    }
                    if (model.BattaPaid == null)
                        model.BattaPaid = model.StaffBattaPayments.Select(x => x.DueAmount ?? 0).DefaultIfEmpty().Sum();
                    if (model.AdvanceDeducted == null)
                        model.AdvanceDeducted = model.StaffAdvanceRepayments.Select(x => x.DueAmount ?? 0).DefaultIfEmpty().Sum();
                    if (model.ReimbursePaid == null)
                        model.ReimbursePaid = model.StaffReimbursements.Select(x => x.DueAmount ?? 0).DefaultIfEmpty().Sum();
                    model.BaseWorkingDays = dbContext.Company.Where(row => row.RowKey == DbConstants.User.CompanyKey).Select(row => row.BaseWorkingDays).FirstOrDefault();

                    model.StaffWageDetails = dbContext.StaffWageDetail.Where(row => row.StaffSalaryKey == model.RowKey).Select(x => new StaffWageDetailModel
                    {
                        RowKey = x.RowKey,
                        WageTypeKey = x.WageTypeKey,
                        BasicWage = x.BasicWage,
                        WageUnit = x.WageUnit,
                        TotalWage = x.TotalWage
                    }).ToList();
                    if (model.StaffWageDetails.Count == 0)
                    {
                        model.StaffWageDetails.Add(new StaffWageDetailModel());
                    }
                    if (model.BaseWorkingDays == null && model.SalaryMonth != null)
                    {
                        model.BaseWorkingDays = DateTime.DaysInMonth(model.SalaryMonth.Value.Year, model.SalaryMonth.Value.Month);
                    }
                    if (model.TotalWorkingDays == null)
                    {

                        model.TotalWorkingDays = model.BaseWorkingDays;
                    }

                }
            }
            catch (Exception)
            {
                model = new StaffSalaryModel();
            }
        }
        public void FillStaffAdvanceRepayments(StaffSalaryModel model)
        {
            model.StaffAdvanceRepayments = dbContext.StaffRepayment.Where(row => row.StaffSalaryKey == model.RowKey)
                                    .Select(row => new StaffRepaymentModel
                                    {
                                        RowKey = row.RowKey,
                                        PaymentDate = row.StaffAdvanceKeyNavigation.PaymentDate,
                                        StaffAdvanceKey = row.StaffAdvanceKey,
                                        AmountReceived = row.ReceivedAmount,
                                        TotalAmount = row.StaffAdvanceKeyNavigation.AdvanceAmount,
                                        PaidAmount = row.StaffAdvanceKeyNavigation.StaffRepayment.Where(x => x.RowKey != row.RowKey).Select(x => x.ReceivedAmount).DefaultIfEmpty().Sum()
                                    }).Union(dbContext.StaffAdvance.Where(row => row.StaffKey == model.StaffKey && (row.AdvanceAmount - (row.StaffRepayment.Any() ? row.StaffRepayment.Select(x => x.ReceivedAmount).DefaultIfEmpty().Sum() : 0) > 0) && row.PaymentDate.Date <= (model.ToDate ?? row.PaymentDate.Date)).Select(row => new StaffRepaymentModel
                                    {
                                        RowKey = 0,
                                        StaffAdvanceKey = row.RowKey,
                                        PaymentDate = row.PaymentDate,
                                        AmountReceived = null,
                                        TotalAmount = row.AdvanceAmount,
                                        PaidAmount = row.StaffRepayment.Select(x => x.ReceivedAmount).DefaultIfEmpty().Sum()
                                    })).ToList();
            model.StaffAdvanceRepayments = model.StaffAdvanceRepayments.GroupBy(x => x.StaffAdvanceKey).Select(x => x.First()).ToList();

        }
        public void FillStaffBattaPayments(StaffSalaryModel model)
        {
            bool IsDriver = model.StaffDesignationKey == DbConstants.Designation.Driver || model.StaffDesignationKey == DbConstants.Designation.Operator;
            model.StaffBattaPayments = dbContext.StaffBattaPayment.Where(row => row.StaffSalaryKey == model.RowKey)
                                    .Select(row => new StaffBattaPaymentModel
                                    {
                                        RowKey = row.RowKey,
                                        PaymentDate = row.TripKeyNavigation.TripDate,
                                        TripNumber = row.TripKeyNavigation.TripNumber,
                                        TripKey = row.TripKey,
                                        AmountPaid = row.PaidAmount,
                                        TotalAmount = (IsDriver ? row.TripKeyNavigation.DriverBatta : row.TripKeyNavigation.CleanerBatta),
                                        PaidAmount = row.TripKeyNavigation.StaffBattaPayment.Where(x => x.RowKey != row.RowKey && x.StaffKey == model.StaffKey).Select(x => x.PaidAmount).DefaultIfEmpty().Sum()
                                    }).Union(dbContext.Trip.Where(row => (IsDriver ? row.IsDriverBattaClear == false : row.IsCleanerBattaClear == false) && (IsDriver ? row.DriverKey : row.CleanerKey) == model.StaffKey && ((IsDriver ? row.DriverBatta : row.CleanerBatta) - (row.StaffBattaPayment.Any() ? row.StaffBattaPayment.Select(x => x.PaidAmount).DefaultIfEmpty().Sum() : 0) > 0) && row.EndDate != null && row.EndDate.Value.Date <= (model.ToDate ?? row.EndDate.Value.Date)).Select(row => new StaffBattaPaymentModel
                                    {
                                        RowKey = 0,
                                        PaymentDate = row.TripDate,
                                        TripNumber = row.TripNumber,
                                        TripKey = row.RowKey,
                                        AmountPaid = null,
                                        TotalAmount = (IsDriver ? row.DriverBatta : row.CleanerBatta),
                                        PaidAmount = row.StaffBattaPayment.Where(x => x.StaffKey == model.StaffKey).Select(x => x.PaidAmount).DefaultIfEmpty().Sum()
                                    })).ToList();
            model.StaffBattaPayments = model.StaffBattaPayments.GroupBy(x => x.TripKey).Select(x => x.First()).ToList();

        }
        public void FillStaffReimbursements(StaffSalaryModel model)
        {
            bool IsDriver = model.StaffDesignationKey == DbConstants.Designation.Driver || model.StaffDesignationKey == DbConstants.Designation.Operator;
            model.StaffReimbursements = dbContext.StaffReimbursement.Where(row => row.StaffSalaryKey == model.RowKey && row.ExpenseKey != null)
                                    .Select(row => new StaffReimbursementModel
                                    {
                                        RowKey = row.RowKey,
                                        PaymentDate = row.ExpenseKeyNavigation.ExpenseDate,
                                        ExpenseKey = row.ExpenseKey,
                                        ExpenseTypeName = row.ExpenseKeyNavigation.ExpenseTypeKeyNavigation.ExpenseTypeName,
                                        AmountPaid = row.ReimburseAmount,
                                        TotalAmount = row.ExpenseKeyNavigation.Amount,
                                        IsPayment = false,
                                        PaidAmount = row.ExpenseKeyNavigation.StaffReimbursement.Where(x => x.RowKey != row.RowKey).Select(x => x.ReimburseAmount).DefaultIfEmpty().Sum()
                                    }).Union(dbContext.Expense.Where(row => row.IsSpentByStaff == true && row.SpentByStaffKey == model.StaffKey && !row.DailyCollectionExpense.Any() && (row.Amount - (row.StaffReimbursement.Any() ? row.StaffReimbursement.Select(x => x.ReimburseAmount).DefaultIfEmpty().Sum() : 0) > 0) && row.ExpenseDate.Date <= (model.ToDate ?? row.ExpenseDate.Date)).Select(row => new StaffReimbursementModel
                                    {
                                        RowKey = 0,
                                        PaymentDate = row.ExpenseDate,
                                        ExpenseKey = row.RowKey,
                                        ExpenseTypeName = row.ExpenseTypeKeyNavigation.ExpenseTypeName,
                                        AmountPaid = null,
                                        TotalAmount = row.Amount,
                                        IsPayment = false,
                                        PaidAmount = row.StaffReimbursement.Select(x => x.ReimburseAmount).DefaultIfEmpty().Sum()
                                    })).Union(dbContext.StaffReimbursement.Where(row => row.StaffSalaryKey == model.RowKey && row.StaffPaymentKey != null)
                                    .Select(row => new StaffReimbursementModel
                                    {
                                        RowKey = row.RowKey,
                                        PaymentDate = row.ExpenseKeyNavigation.ExpenseDate,
                                        ExpenseKey = row.StaffPaymentKey ?? 0,
                                        ExpenseTypeName = row.ExpenseKeyNavigation.ExpenseTypeKeyNavigation.ExpenseTypeName,
                                        AmountPaid = row.ReimburseAmount,
                                        TotalAmount = row.ExpenseKeyNavigation.Amount,
                                        IsPayment = true,
                                        PaidAmount = row.ExpenseKeyNavigation.StaffReimbursement.Where(x => x.RowKey != row.RowKey).Select(x => x.ReimburseAmount).DefaultIfEmpty().Sum()
                                    })).Union(dbContext.SupplierPayment.Where(row => row.IsSpentByStaff == true && row.SpentByStaffKey == model.StaffKey && !row.DailyCollectionPayment.Any() && (row.AmountPaid - (row.StaffReimbursement.Any() ? row.StaffReimbursement.Select(x => x.ReimburseAmount).DefaultIfEmpty().Sum() : 0) > 0) && row.PaymentDate.Date <= (model.ToDate ?? row.PaymentDate.Date)).Select(row => new StaffReimbursementModel
                                    {
                                        RowKey = 0,
                                        PaymentDate = row.PaymentDate,
                                        ExpenseKey = row.RowKey,
                                        ExpenseTypeName = UIResources.Supplier + ApplicationResources.BlankSpace + UIResources.Payment + ApplicationResources.BlankSpace + UIResources.Reimburse,
                                        AmountPaid = null,
                                        TotalAmount = row.AmountPaid,
                                        IsPayment = true,
                                        PaidAmount = row.StaffReimbursement.Select(x => x.ReimburseAmount).DefaultIfEmpty().Sum()
                                    })).ToList();
            model.StaffReimbursements = model.StaffReimbursements.GroupBy(x => new { x.ExpenseKey, x.IsPayment }).Select(x => x.First()).ToList();

        }
        public List<StaffWageDetailModel> GetStaffSalaryDetailsById(long id)
        {
            try
            {
                var WagePayment = dbContext.StaffWageDetail.Where(x => x.StaffSalaryKey == id).Select(x => new StaffWageDetailModel
                {

                    WageTypeName = x.WageTypeKeyNavigation.WageTypeCode,
                    WageUnit = x.WageUnit,
                    BasicWage = x.BasicWage,
                    TotalWage = x.TotalWage,
                    IsAddition = true
                }).Union(dbContext.StaffSalaryOther.Where(x => x.StaffSalaryKey == id).Select(x => new StaffWageDetailModel
                {
                    WageTypeName = x.OtherAmountTypeKeyNavigation.OtherAmountTypeName,
                    WageUnit = null,
                    BasicWage = null,
                    TotalWage = x.Amount,
                    IsAddition = x.OtherAmountTypeKeyNavigation.IsAddition
                })).ToList();


                return WagePayment;
            }
            catch (Exception)
            {
                return new List<StaffWageDetailModel>();
            }
        }
        private void CreateStaffSalaryOther(List<StaffOtherModel> modelList, long StaffSalaryKey)
        {
            Int64 maxKey = dbContext.StaffSalaryOther.Select(p => p.RowKey).DefaultIfEmpty().Max();
            foreach (StaffOtherModel model in modelList)
            {
                StaffSalaryOther staffSalaryOther = new StaffSalaryOther();

                staffSalaryOther.RowKey = ++maxKey;
                staffSalaryOther.StaffSalaryKey = StaffSalaryKey;
                staffSalaryOther.OtherAmountTypeKey = model.OtherAmountTypeKey ?? 0;
                staffSalaryOther.Amount = model.OtherAmount ?? 0;
                dbContext.StaffSalaryOther.Add(staffSalaryOther);
            }
        }
        private void UpdateStaffSalaryOther(List<StaffOtherModel> modelList)
        {
            foreach (StaffOtherModel model in modelList)
            {
                StaffSalaryOther staffSalaryOther = dbContext.StaffSalaryOther.SingleOrDefault(row => row.RowKey == model.RowKey);
                staffSalaryOther.OtherAmountTypeKey = model.OtherAmountTypeKey ?? 0;
                staffSalaryOther.Amount = model.OtherAmount ?? 0;
            }
        }
        public StaffWageDetailModel GetWageTypeDetailById(DateTime? FromDate, DateTime? ToDate, int StaffKey, byte WageTypeKey)
        {
            try
            {

                StaffWageDetailModel lstWage = new StaffWageDetailModel();


                dbContext.LoadStoredProc("dbo.spStaffWageSelect")
                    .WithSqlParam("StaffKey", StaffKey)
        .WithSqlParam("FromDate", (dbParam) =>
        {
            dbParam.DbType = System.Data.DbType.String;
            dbParam.Value = (FromDate != null ? FromDate.Value.ToString("yyyy-MM-dd") : null);
        })
        .WithSqlParam("ToDate", (dbParam) =>
        {
            dbParam.DbType = System.Data.DbType.String;
            dbParam.Value = (ToDate != null ? ToDate.Value.ToString("yyyy-MM-dd") : null);
        }).WithSqlParam("WageTypeKey", WageTypeKey)
        .ExecuteStoredProc((handler) =>
        {
            lstWage = handler.ReadToList<StaffWageDetailModel>().FirstOrDefault() as StaffWageDetailModel;
        });


                return lstWage;
            }
            catch (Exception)
            {
                return new StaffWageDetailModel();
            }
        }

        public bool CheckOtherAmountTypeIsAddtion(int RowKey)
        {
            return dbContext.OtherAmountType.Any(row => row.IsAddition && row.RowKey == RowKey);
        }

        #endregion
        //#region StaffWage
        //public StaffWageModel CreateStaffWage(StaffWageModel model)
        //{
        //    if (dbContext.StaffWage.Where(row => row.StaffKey == model.StaffKey && ((row.FromDate.Date <= (model.FromDate ?? DateTimeUTC.Now).Date && row.ToDate.Date >= (model.FromDate ?? DateTimeUTC.Now).Date) || (row.FromDate.Date <= (model.ToDate ?? DateTimeUTC.Now).Date && row.ToDate.Date >= (model.ToDate ?? DateTimeUTC.Now).Date))).Any())
        //    {
        //        model.Message = ApplicationResources.ErrorWageDateExists;
        //        model.IsSuccessful = false;
        //        return model;
        //    }

        //    using (var transaction = dbContext.Database.BeginTransaction())
        //    {
        //        try
        //        {

        //            StaffWage StaffWage = new StaffWage();
        //            Int64 maxKey = dbContext.StaffWage.Select(p => p.RowKey).DefaultIfEmpty().Max();
        //            StaffWage.RowKey = maxKey + 1;
        //            StaffWage.FromDate = model.FromDate ?? DateTimeUTC.Now;
        //            StaffWage.ToDate = model.ToDate ?? DateTimeUTC.Now;
        //            StaffWage.StaffKey = model.StaffKey;
        //            StaffWage.TotalWage = model.TotalWage ?? 0;
        //            StaffWage.PaidAmount = model.PaidAmount ?? 0;
        //            StaffWage.PaymentDate = model.PaymentDate;
        //            StaffWage.OverTimeHours = model.OverTimeHours;
        //            StaffWage.OverTimeRate = model.OverTimeRate;
        //            StaffWage.OverTimeAmount = model.OverTimeAmount;
        //            StaffWage.Remarks = model.Remarks;
        //            StaffWage.StaffOldAmount = model.StaffOldAmount ?? 0;
        //            StaffWage.BattaAmount = model.BattaPaid;
        //            CreateStaffWageDetail(model.StaffWageDetails.Where(row => row.RowKey == 0).ToList(), StaffWage.RowKey);
        //            CreateStaffWageOther(model.OtherAmounts.Where(row => row.RowKey == 0 && row.OtherAmountTypeKey != null).ToList(), StaffWage.RowKey);
        //            StaffWage.IsApproved = true;
        //            StaffWage.Remarks = model.Remarks;
        //            dbContext.StaffWage.Add(StaffWage);
        //            dbContext.SaveChanges();
        //            transaction.Commit();
        //            model.Message = ApplicationResources.Success;
        //            model.IsSuccessful = true;
        //        }
        //        catch (Exception ex)
        //        {
        //            transaction.Rollback();
        //            model.ExceptionMessage = ex.GetBaseException().Message;
        //            model.Message = ApplicationResources.FailedToSaveStaffWage;
        //            model.IsSuccessful = false;
        //            ActivityLog.CreateActivityLog(MenuConstants.StaffWage, ActionConstants.Add, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
        //        }
        //    }

        //    return model;
        //}
        //public StaffWageModel UpdateStaffWage(StaffWageModel model)
        //{
        //    if (dbContext.StaffWage.Where(row => row.RowKey != model.RowKey && ((row.FromDate.Date >= (model.FromDate ?? DateTimeUTC.Now).Date && row.ToDate.Date <= (model.FromDate ?? DateTimeUTC.Now).Date) || (row.FromDate.Date >= (model.ToDate ?? DateTimeUTC.Now).Date && row.ToDate.Date <= (model.ToDate ?? DateTimeUTC.Now).Date))).Any())
        //    {
        //        model.Message = ApplicationResources.ErrorWageDateExists;
        //        model.IsSuccessful = false;
        //        return model;
        //    }

        //    using (var transaction = dbContext.Database.BeginTransaction())
        //    {
        //        try
        //        {

        //            StaffWage StaffWage = dbContext.StaffWage.SingleOrDefault(row => row.RowKey == model.RowKey);
        //            StaffWage.FromDate = model.FromDate ?? DateTimeUTC.Now;
        //            StaffWage.ToDate = model.ToDate ?? DateTimeUTC.Now;
        //            StaffWage.TotalWage = model.TotalWage ?? 0;
        //            StaffWage.PaidAmount = model.PaidAmount ?? 0;
        //            StaffWage.PaymentDate = model.PaymentDate;
        //            StaffWage.OverTimeHours = model.OverTimeHours;
        //            StaffWage.OverTimeRate = model.OverTimeRate;
        //            StaffWage.OverTimeAmount = model.OverTimeAmount;
        //            StaffWage.Remarks = model.Remarks;
        //            StaffWage.StaffOldAmount = model.StaffOldAmount ?? 0;
        //            StaffWage.BattaAmount = model.BattaPaid;
        //            UpdateStaffWageDetail(model.StaffWageDetails.Where(row => row.RowKey != 0).ToList());
        //            UpdateStaffWageOther(model.OtherAmounts.Where(row => row.RowKey != 0 && row.OtherAmountTypeKey != null).ToList());

        //            CreateStaffWageDetail(model.StaffWageDetails.Where(row => row.RowKey == 0).ToList(), StaffWage.RowKey);
        //            CreateStaffWageOther(model.OtherAmounts.Where(row => row.RowKey == 0 && row.OtherAmountTypeKey != null).ToList(), StaffWage.RowKey);
        //            dbContext.SaveChanges();
        //            transaction.Commit();
        //            model.Message = ApplicationResources.Success;
        //            model.IsSuccessful = true;
        //        }
        //        catch (Exception ex)
        //        {
        //            transaction.Rollback();
        //            model.ExceptionMessage = ex.GetBaseException().Message;
        //            model.Message = ApplicationResources.FailedToSaveStaffWage;
        //            model.IsSuccessful = false;
        //            ActivityLog.CreateActivityLog(MenuConstants.StaffWage, ActionConstants.Edit, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
        //        }
        //    }

        //    return model;
        //}
        //public StaffWageModel DeleteStaffWage(StaffWageModel model)
        //{
        //    using (var transaction = dbContext.Database.BeginTransaction())
        //    {
        //        try
        //        {
        //            StaffWage StaffWageModel = dbContext.StaffWage.SingleOrDefault(row => row.RowKey == model.RowKey);
        //            dbContext.StaffWageOther.RemoveRange(dbContext.StaffWageOther.Where(row => row.StaffWageKey == model.RowKey).ToList());
        //            dbContext.StaffWageDetail.RemoveRange(dbContext.StaffWageDetail.Where(row => row.StaffWageKey == model.RowKey).ToList());
        //            dbContext.StaffWage.Remove(StaffWageModel);
        //            dbContext.SaveChanges();
        //            transaction.Commit();
        //            model.Message = ApplicationResources.Success;
        //            model.IsSuccessful = true;
        //            ActivityLog.CreateActivityLog(MenuConstants.StaffWage, ActionConstants.Delete, DbConstants.LogType.Info, model.RowKey, model.Message);


        //        }
        //        catch (DbUpdateException ex)
        //        {
        //            transaction.Rollback();
        //            if (ex.GetBaseException().Message.ToUpper().Contains(ApplicationResources.ForeignKeyError.ToUpper()))
        //            {
        //                model.Message = ApplicationResources.CantDeleteStaffWage;
        //                model.IsSuccessful = false;

        //                ActivityLog.CreateActivityLog(MenuConstants.StaffWage, ActionConstants.Delete, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            transaction.Rollback();
        //            model.Message = ApplicationResources.FailedToDeleteStaffWage;
        //            model.IsSuccessful = false;

        //            ActivityLog.CreateActivityLog(MenuConstants.StaffAccount, ActionConstants.Delete, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
        //        }
        //    }

        //    return model;
        //}
        //public StaffWageModel DeleteStaffWageDetail(StaffWageDetailModel model)
        //{
        //    StaffWageModel objViewModel = new StaffWageModel();
        //    using (var transaction = dbContext.Database.BeginTransaction())
        //    {
        //        try
        //        {
        //            StaffWageDetail StaffWageDetailModel = dbContext.StaffWageDetail.SingleOrDefault(row => row.RowKey == model.RowKey);
        //            dbContext.StaffWageDetail.Remove(StaffWageDetailModel);
        //            dbContext.SaveChanges();
        //            transaction.Commit();
        //            objViewModel.Message = ApplicationResources.Success;
        //            objViewModel.IsSuccessful = true;
        //            ActivityLog.CreateActivityLog(MenuConstants.StaffWage, ActionConstants.Delete, DbConstants.LogType.Info, model.RowKey, objViewModel.Message);


        //        }
        //        catch (DbUpdateException ex)
        //        {
        //            transaction.Rollback();
        //            if (ex.GetBaseException().Message.ToUpper().Contains(ApplicationResources.ForeignKeyError.ToUpper()))
        //            {
        //                objViewModel.Message = ApplicationResources.CantDeleteStaffWageDetail;
        //                objViewModel.IsSuccessful = false;

        //                ActivityLog.CreateActivityLog(MenuConstants.StaffWage, ActionConstants.Delete, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            transaction.Rollback();
        //            objViewModel.Message = ApplicationResources.FailedToDeleteStaffWageDetail;
        //            objViewModel.IsSuccessful = false;

        //            ActivityLog.CreateActivityLog(MenuConstants.StaffAccount, ActionConstants.Delete, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
        //        }
        //    }

        //    return objViewModel;
        //}
        //public StaffWageModel DeleteStaffWageOther(StaffOtherModel model)
        //{
        //    StaffWageModel objViewModel = new StaffWageModel();
        //    using (var transaction = dbContext.Database.BeginTransaction())
        //    {
        //        try
        //        {
        //            StaffWageOther StaffWageOtherModel = dbContext.StaffWageOther.SingleOrDefault(row => row.RowKey == model.RowKey);
        //            dbContext.StaffWageOther.Remove(StaffWageOtherModel);
        //            dbContext.SaveChanges();
        //            transaction.Commit();
        //            objViewModel.Message = ApplicationResources.Success;
        //            objViewModel.IsSuccessful = true;
        //            ActivityLog.CreateActivityLog(MenuConstants.StaffWage, ActionConstants.Delete, DbConstants.LogType.Info, model.RowKey, objViewModel.Message);


        //        }
        //        catch (DbUpdateException ex)
        //        {
        //            transaction.Rollback();
        //            if (ex.GetBaseException().Message.ToUpper().Contains(ApplicationResources.ForeignKeyError.ToUpper()))
        //            {
        //                objViewModel.Message = ApplicationResources.CantDeleteStaffOther;
        //                objViewModel.IsSuccessful = false;

        //                ActivityLog.CreateActivityLog(MenuConstants.StaffWage, ActionConstants.Delete, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            transaction.Rollback();
        //            objViewModel.Message = ApplicationResources.FailedToDeleteStaffOther;
        //            objViewModel.IsSuccessful = false;

        //            ActivityLog.CreateActivityLog(MenuConstants.StaffAccount, ActionConstants.Delete, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
        //        }
        //    }

        //    return objViewModel;
        //}
        //public List<StaffWageModel> GetAllStaffWage(StaffWageModel model)
        //{
        //    try
        //    {
        //        var Take = model.PageSize;
        //        var Skip = (model.PageIndex - 1) * model.PageSize;


        //        IQueryable<StaffWageModel> lstWage = dbContext.StaffWage.Where(row => row.StaffKeyNavigation.CompanyKey == DbConstants.User.CompanyKey)
        //                .Select(row => new StaffWageModel
        //                {
        //                    RowKey = row.RowKey,
        //                    FromDate = row.FromDate,
        //                    ToDate = row.ToDate,
        //                    StaffKey = row.StaffKey,
        //                    StaffName = row.StaffKeyNavigation.StaffName,
        //                    TotalWage = row.TotalWage,
        //                    PaidAmount = row.PaidAmount,
        //                    PaymentDate = row.PaymentDate,
        //                    BattaPaid = row.BattaAmount,
        //                    Remarks = row.Remarks
        //                });

        //        if (model.FromDate != null && model.ToDate != null)
        //        {
        //            lstWage = lstWage.Where(row => (row.FromDate ?? DateTimeUTC.Now).Date >= (model.FromDate ?? DateTimeUTC.Now).Date && (row.ToDate ?? DateTimeUTC.Now).Date <= (model.ToDate ?? DateTimeUTC.Now).Date);
        //        }
        //        else if (model.FromDate != null)
        //        {
        //            lstWage = lstWage.Where(row => (row.FromDate ?? DateTimeUTC.Now).Date >= (model.FromDate ?? DateTimeUTC.Now).Date);
        //        }
        //        else if (model.ToDate != null)
        //        {
        //            lstWage = lstWage.Where(row => (row.ToDate ?? DateTimeUTC.Now).Date <= (model.ToDate ?? DateTimeUTC.Now).Date);
        //        }



        //        if (model.StaffKey != 0)
        //        {
        //            lstWage = lstWage.Where(row => row.StaffKey == model.StaffKey);
        //        }

        //        if (model.SortBy != null)
        //        {
        //            SortExpenses(lstWage, model.SortBy, model.SortOrder);
        //        }
        //        model.TotalRecords = lstWage.Count();
        //        return model.PageIndex != 0 ? lstWage.Skip(Skip).Take(Take).ToList() : lstWage.ToList();
        //    }
        //    catch (Exception ex)
        //    {
        //        return new List<StaffWageModel>();
        //    }
        //}
        //private IQueryable<StaffWageModel> SortExpenses(IQueryable<StaffWageModel> Query, string SortName, string SortOrder)
        //{

        //    string command = SortOrder == "desc" ? "OrderByDescending" : "OrderBy";
        //    var type = typeof(StaffWageModel);
        //    var property = type.GetProperty(SortName);
        //    var parameter = Expression.Parameter(type, "p");
        //    var propertyAccess = Expression.MakeMemberAccess(parameter, property);
        //    var orderByExpression = Expression.Lambda(propertyAccess, parameter);
        //    var resultExpression = Expression.Call(typeof(Queryable), command, new Type[] { type, property.PropertyType },
        //                                  Query.Expression, Expression.Quote(orderByExpression));
        //    return Query.Provider.CreateQuery<StaffWageModel>(resultExpression);

        //}

        //public List<StaffWageDetailModel> GetStaffWageDetailsById(long id)
        //{
        //    try
        //    {
        //        var WagePayment = dbContext.StaffWageDetail.Where(x => x.StaffWageKey == id).Select(x => new StaffWageDetailModel
        //        {
        //            RowKey = x.RowKey,
        //            WageTypeName = x.WageTypeKeyNavigation.WageTypeCode,
        //            BasicWage = x.BasicWage,
        //            WageUnit = x.WageUnit,
        //            TotalWage = x.TotalWage,
        //            IsAddition = true
        //        }).Union(dbContext.StaffWageOther.Where(x => x.StaffWageKey == id).Select(x => new StaffWageDetailModel
        //        {
        //            RowKey = x.RowKey,
        //            WageTypeName = x.OtherAmountTypeKeyNavigation.OtherAmountTypeName,
        //            BasicWage = null,
        //            WageUnit = null,
        //            TotalWage = x.Amount,
        //            IsAddition = x.OtherAmountTypeKeyNavigation.IsAddition
        //        })).ToList();


        //        return WagePayment;
        //    }
        //    catch (Exception ex)
        //    {
        //        return new List<StaffWageDetailModel>();
        //    }
        //}
        //public StaffWageModel GetStaffWageById(long id)
        //{
        //    try
        //    {
        //        var WagePayment = (from sl in dbContext.StaffWage.Where(row => row.RowKey == id)
        //                           select new StaffWageModel
        //                           {
        //                               RowKey = sl.RowKey,
        //                               FromDate = sl.FromDate,
        //                               ToDate = sl.ToDate,
        //                               StaffKey = sl.StaffKey,
        //                               OverTimeAmount = sl.OverTimeAmount,
        //                               OverTimeHours = sl.OverTimeHours,
        //                               OverTimeRate = sl.OverTimeRate,
        //                               TotalWage = sl.TotalWage,
        //                               PaidAmount = sl.PaidAmount,
        //                               PaymentDate = sl.PaymentDate,
        //                               Remarks = sl.Remarks,
        //                               StaffOldAmount = sl.StaffOldAmount,
        //                               BattaPaid = sl.BattaAmount,
        //                               StaffWageDetails = sl.StaffWageDetail.Select(x => new StaffWageDetailModel
        //                               {
        //                                   RowKey = x.RowKey,
        //                                   WageTypeKey = x.WageTypeKey,
        //                                   BasicWage = x.BasicWage,
        //                                   WageUnit = x.WageUnit,
        //                                   TotalWage = x.TotalWage
        //                               }).ToList(),
        //                               OtherAmounts = sl.StaffWageOther.Select(x => new StaffOtherModel
        //                               {
        //                                   RowKey = x.RowKey,
        //                                   OtherAmountTypeKey = x.OtherAmountTypeKey,
        //                                   OtherAmount = x.Amount,
        //                                   IsAddition = x.OtherAmountTypeKeyNavigation.IsAddition
        //                               }).ToList()
        //                           }).FirstOrDefault();
        //        if (WagePayment == null)
        //        {
        //            WagePayment = new StaffWageModel();


        //        }
        //        if (WagePayment.OtherAmounts.Count == 0)
        //        {
        //            WagePayment.OtherAmounts.Add(new StaffOtherModel());
        //        }
        //        if (WagePayment.StaffWageDetails.Count == 0)
        //        {
        //            WagePayment.StaffWageDetails.Add(new StaffWageDetailModel());
        //        }
        //        return WagePayment;
        //    }
        //    catch (Exception ex)
        //    {
        //        return new StaffWageModel();
        //    }
        //}
        //private void CreateStaffWageDetail(List<StaffWageDetailModel> modelList, long StaffWageKey)
        //{
        //    Int64 maxKey = dbContext.StaffWageDetail.Select(p => p.RowKey).DefaultIfEmpty().Max();
        //    foreach (StaffWageDetailModel model in modelList)
        //    {
        //        StaffWageDetail staffWageDetail = new StaffWageDetail();

        //        staffWageDetail.RowKey = ++maxKey;
        //        staffWageDetail.StaffWageKey = StaffWageKey;
        //        staffWageDetail.WageTypeKey = model.WageTypeKey;
        //        staffWageDetail.WageUnit = model.WageUnit ?? 0;
        //        staffWageDetail.BasicWage = model.BasicWage ?? 0;
        //        staffWageDetail.TotalWage = model.TotalWage ?? 0;
        //        dbContext.StaffWageDetail.Add(staffWageDetail);
        //    }
        //}
        //private void UpdateStaffWageDetail(List<StaffWageDetailModel> modelList)
        //{
        //    foreach (StaffWageDetailModel model in modelList)
        //    {
        //        StaffWageDetail staffWageDetail = dbContext.StaffWageDetail.SingleOrDefault(row => row.RowKey == model.RowKey);
        //        staffWageDetail.WageTypeKey = model.WageTypeKey;
        //        staffWageDetail.WageUnit = model.WageUnit ?? 0;
        //        staffWageDetail.BasicWage = model.BasicWage ?? 0;
        //        staffWageDetail.TotalWage = model.TotalWage ?? 0;
        //    }
        //}

        //private void CreateStaffWageOther(List<StaffOtherModel> modelList, long StaffWageKey)
        //{
        //    Int64 maxKey = dbContext.StaffWageOther.Select(p => p.RowKey).DefaultIfEmpty().Max();
        //    foreach (StaffOtherModel model in modelList)
        //    {
        //        StaffWageOther staffWageOther = new StaffWageOther();

        //        staffWageOther.RowKey = ++maxKey;
        //        staffWageOther.StaffWageKey = StaffWageKey;
        //        staffWageOther.OtherAmountTypeKey = model.OtherAmountTypeKey ?? 0;
        //        staffWageOther.Amount = model.OtherAmount ?? 0;
        //        dbContext.StaffWageOther.Add(staffWageOther);
        //    }
        //}
        //private void UpdateStaffWageOther(List<StaffOtherModel> modelList)
        //{
        //    foreach (StaffOtherModel model in modelList)
        //    {
        //        StaffWageOther staffWageOther = dbContext.StaffWageOther.SingleOrDefault(row => row.RowKey == model.RowKey);
        //        staffWageOther.OtherAmountTypeKey = model.OtherAmountTypeKey ?? 0;
        //        staffWageOther.Amount = model.OtherAmount ?? 0;
        //    }
        //}

        //public StaffWageDetailModel GetWageTypeDetailById(DateTime? FromDate, DateTime? ToDate, int StaffKey, byte WageTypeKey)
        //{
        //    try
        //    {

        //        StaffWageDetailModel lstWage = new StaffWageDetailModel();


        //        dbContext.LoadStoredProc("dbo.spStaffWageSelect")
        //            .WithSqlParam("StaffKey", StaffKey)
        //.WithSqlParam("FromDate", (dbParam) =>
        //{
        //    dbParam.DbType = System.Data.DbType.String;
        //    dbParam.Value = (FromDate != null ? FromDate.Value.ToString("yyyy-MM-dd") : null);
        //})
        //.WithSqlParam("ToDate", (dbParam) =>
        //{
        //    dbParam.DbType = System.Data.DbType.String;
        //    dbParam.Value = (ToDate != null ? ToDate.Value.ToString("yyyy-MM-dd") : null);
        //}).WithSqlParam("WageTypeKey", WageTypeKey)
        //.ExecuteStoredProc((handler) =>
        //{
        //    lstWage = handler.ReadToList<StaffWageDetailModel>().FirstOrDefault() as StaffWageDetailModel;
        //});


        //        return lstWage;
        //    }
        //    catch (Exception ex)
        //    {
        //        return new StaffWageDetailModel();
        //    }
        //}

        //public bool CheckOtherAmountTypeIsAddtion(int RowKey)
        //{
        //    return dbContext.OtherAmountType.Any(row => row.IsAddition && row.RowKey == RowKey);
        //}


        //#endregion











    }
}
