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

namespace Pros.RSM.Business.Services
{
    public class DailyCollectionService : IDailyCollectionService
    {

        private RSMContext dbContext;
        private long maxExpenseKey = 0;
        private long maxPaymentKey = 0;
        public DailyCollectionService(RSMContext objDB)
        {
            this.dbContext = objDB;
        }
        public DailyCollectionModel CreateDailyCollection(DailyCollectionModel model)
        {
            DailyCollection DailyCollection = new DailyCollection();

            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    long maxKey = dbContext.DailyCollection.Select(p => p.RowKey).DefaultIfEmpty().Max();
                    DailyCollection.RowKey = maxKey + 1;
                    DailyCollection.StaffKey = model.StaffKey;
                    DailyCollection.CollectionDate = model.CollectionDate ?? DateTimeUTC.Now;
                    DailyCollection.Amount = model.Amount;
                    DailyCollection.Remarks = model.Remarks;
                    DailyCollection.ExpenseAmount = model.ExpenseAmount;
                    model.RowKey = DailyCollection.RowKey;
                    CreateDailyCollectionDetail(model);
                    CreateDailyCollectionExpense(model);
                    CreateDailyCollectionPayment(model);
                    dbContext.DailyCollection.Add(DailyCollection);




                    dbContext.SaveChanges();
                    transaction.Commit();

                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                    ActivityLog.CreateActivityLog(MenuConstants.DailyCollection, ActionConstants.Add, DbConstants.LogType.Info, model.RowKey, model.Message);

                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    model.ExceptionMessage = ex.GetBaseException().Message;
                    model.Message = ApplicationResources.FailedToSaveDailyCollection;
                    model.IsSuccessful = false;
                    ActivityLog.CreateActivityLog(MenuConstants.DailyCollection, ActionConstants.Add, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }
        public DailyCollectionModel UpdateDailyCollection(DailyCollectionModel model)
        {
            DailyCollection DailyCollection = new DailyCollection();

            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    DailyCollection = dbContext.DailyCollection.SingleOrDefault(row => row.RowKey == model.RowKey);
                    DailyCollection.StaffKey = model.StaffKey;
                    DailyCollection.CollectionDate = model.CollectionDate ?? DateTimeUTC.Now;
                    DailyCollection.Amount = model.Amount;
                    DailyCollection.Remarks = model.Remarks;
                    DailyCollection.ExpenseAmount = model.ExpenseAmount;
                    UpdateDailyCollectionDetail(model);
                    CreateDailyCollectionDetail(model);
                    UpdateDailyCollectionExpense(model);
                    CreateDailyCollectionExpense(model);
                    UpdateDailyCollectionPayment(model);
                    CreateDailyCollectionPayment(model);

                    dbContext.SaveChanges();
                    transaction.Commit();

                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                    ActivityLog.CreateActivityLog(MenuConstants.DailyCollection, ActionConstants.Add, DbConstants.LogType.Info, model.RowKey, model.Message);

                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    model.ExceptionMessage = ex.GetBaseException().Message;
                    model.Message = ApplicationResources.FailedToSaveDailyCollection;
                    model.IsSuccessful = false;
                    ActivityLog.CreateActivityLog(MenuConstants.DailyCollection, ActionConstants.Add, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }
        public DailyCollectionModel DeleteDailyCollection(DailyCollectionModel model)
        {
            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    DailyCollection DailyCollectionModel = dbContext.DailyCollection.SingleOrDefault(row => row.RowKey == model.RowKey);
                    List<DailyCollectionExpense> DailyCollectionExpenses = dbContext.DailyCollectionExpense.Where(row => row.DailyCollectionKey == model.RowKey).ToList();
                    dbContext.DailyCollectionExpense.RemoveRange(DailyCollectionExpenses);
                    List<DailyCollectionPayment> DailyCollectionPayments = dbContext.DailyCollectionPayment.Where(row => row.DailyCollectionKey == model.RowKey).ToList();
                    dbContext.DailyCollectionPayment.RemoveRange(DailyCollectionPayments);
                    List<DailyCollectionDetail> DailyCollectionDetails = dbContext.DailyCollectionDetail.Where(row => row.DailyCollectionKey == model.RowKey).ToList();

                    foreach (DailyCollectionDetail DailyCollectionDetail in DailyCollectionDetails)
                    {
                        CustomerReceipt receipt = dbContext.CustomerReceipt.SingleOrDefault(row => row.RowKey == DailyCollectionDetail.ReceiptKey);
                        if (receipt != null)
                        {
                            decimal ReceivedAmount = dbContext.DailyCollectionDetail.Where(row => row.ReceiptKey == DailyCollectionDetail.ReceiptKey && row.RowKey != DailyCollectionDetail.RowKey).Select(row => row.AmountReceived).DefaultIfEmpty().Sum();
                            if (ReceivedAmount >= receipt.AmountReceived)
                            {
                                receipt.IsCleared = true;
                            }
                            else
                            {
                                receipt.IsCleared = false;
                            }
                        }
                        dbContext.DailyCollectionDetail.Remove(DailyCollectionDetail);
                    }

                    dbContext.DailyCollection.Remove(DailyCollectionModel);
                    dbContext.SaveChanges();
                    transaction.Commit();
                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                    // ActivityLog.CreateActivityLog(MenuConstants.DailyCollection, ActionConstants.Delete, DbConstants.LogType.Info, model.RowKey, model.Message);


                }
                catch (DbUpdateException ex)
                {
                    transaction.Rollback();
                    if (ex.GetBaseException().Message.ToUpper().Contains(ApplicationResources.ForeignKeyError.ToUpper()))
                    {
                        model.Message = ApplicationResources.CantDeleteDailyCollection;
                        model.IsSuccessful = false;

                        //  ActivityLog.CreateActivityLog(MenuConstants.DailyCollection, ActionConstants.Delete, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                    }
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    model.Message = ApplicationResources.FailedToDeleteDailyCollection;
                    model.IsSuccessful = false;

                    //  ActivityLog.CreateActivityLog(MenuConstants.DailyCollection, ActionConstants.Delete, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }

        public DailyCollectionModel DeleteDailyCollectionDetail(DailyCollectionDetailModel model)
        {
            DailyCollectionModel objViewModel = new DailyCollectionModel();
            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    DailyCollectionDetail DailyCollectionDetailModel = dbContext.DailyCollectionDetail.SingleOrDefault(row => row.RowKey == model.RowKey);
                    dbContext.DailyCollectionDetail.Remove(DailyCollectionDetailModel);
                    dbContext.SaveChanges();
                    transaction.Commit();
                    objViewModel.Message = ApplicationResources.Success;
                    objViewModel.IsSuccessful = true;
                    // ActivityLog.CreateActivityLog(MenuConstants.DailyCollection, ActionConstants.Delete, DbConstants.LogType.Info, model.RowKey, model.Message);


                }
                catch (DbUpdateException ex)
                {
                    transaction.Rollback();
                    if (ex.GetBaseException().Message.ToUpper().Contains(ApplicationResources.ForeignKeyError.ToUpper()))
                    {
                        objViewModel.Message = ApplicationResources.CantDeleteDailyCollectionDetail;
                        objViewModel.IsSuccessful = false;

                        //  ActivityLog.CreateActivityLog(MenuConstants.DailyCollection, ActionConstants.Delete, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                    }
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    objViewModel.Message = ApplicationResources.FailedToDeleteDailyCollectionDetail;
                    objViewModel.IsSuccessful = false;

                    //  ActivityLog.CreateActivityLog(MenuConstants.DailyCollection, ActionConstants.Delete, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return objViewModel;
        }
        private void CreateDailyCollectionDetail(DailyCollectionModel masterModel)
        {
            long maxKey = dbContext.DailyCollectionDetail.Select(p => p.RowKey).DefaultIfEmpty().Max();
            foreach (DailyCollectionDetailModel model in masterModel.DailyCollectionDetails.Where(row => row.RowKey == 0 && row.IsSelected))
            {
                DailyCollectionDetail DailyCollectionDetail = new DailyCollectionDetail();

                DailyCollectionDetail.RowKey = ++maxKey;
                DailyCollectionDetail.DailyCollectionKey = masterModel.RowKey;
                DailyCollectionDetail.ReceiptKey = model.ReceiptKey;
                DailyCollectionDetail.TotalAmount = model.TotalAmount ?? 0;
                DailyCollectionDetail.AmountReceived = model.AmountReceived ?? 0;
                model.RowKey = DailyCollectionDetail.RowKey;

                dbContext.DailyCollectionDetail.Add(DailyCollectionDetail);

                CustomerReceipt receipt = dbContext.CustomerReceipt.SingleOrDefault(row => row.RowKey == model.ReceiptKey);
                if (receipt != null && (model.BalanceAmount ?? 0) == 0)
                {
                    receipt.IsCleared = true;

                }
            }
        }
        private void UpdateDailyCollectionDetail(DailyCollectionModel masterModel)
        {
            foreach (DailyCollectionDetailModel model in masterModel.DailyCollectionDetails.Where(row => row.RowKey != 0))
            {
                DailyCollectionDetail DailyCollectionDetail = dbContext.DailyCollectionDetail.SingleOrDefault(row => row.RowKey == model.RowKey);
                if (model.IsSelected)
                {
                    DailyCollectionDetail.DailyCollectionKey = masterModel.RowKey;
                    DailyCollectionDetail.ReceiptKey = model.ReceiptKey;
                    DailyCollectionDetail.TotalAmount = model.TotalAmount ?? 0;
                    DailyCollectionDetail.AmountReceived = model.AmountReceived ?? 0;
                }
                else
                {
                    dbContext.DailyCollectionDetail.Remove(DailyCollectionDetail);
                    if (!dbContext.DailyCollectionDetail.Any(row => row.DailyCollectionKey == DailyCollectionDetail.DailyCollectionKey && row.RowKey != DailyCollectionDetail.RowKey))
                    {
                        dbContext.DailyCollection.Remove(dbContext.DailyCollection.Where(row => row.RowKey == DailyCollectionDetail.DailyCollectionKey).FirstOrDefault());
                    }
                }
                //UpdateDailyCollectionExpense(model);
                //CreateDailyCollectionExpense(model);
                CustomerReceipt receipt = dbContext.CustomerReceipt.SingleOrDefault(row => row.RowKey == model.ReceiptKey);
                if (receipt != null)
                {
                    decimal ReceivedAmount = dbContext.DailyCollectionDetail.Where(row => row.ReceiptKey == model.ReceiptKey && row.RowKey != model.RowKey).Select(row => row.AmountReceived).DefaultIfEmpty().Sum() + (model.AmountReceived ?? 0);
                    if (ReceivedAmount >= receipt.AmountReceived)
                    {
                        receipt.IsCleared = true;
                    }
                    else
                    {
                        receipt.IsCleared = false;
                    }
                }
            }


        }

        private void CreateDailyCollectionExpense(DailyCollectionModel masterModel)
        {
            if (maxExpenseKey == 0)
            {
                maxExpenseKey = dbContext.DailyCollectionExpense.Select(p => p.RowKey).DefaultIfEmpty().Max();
            }
            foreach (DailyCollectionExpenseModel model in masterModel.DailyCollectionExpenses.Where(row => row.RowKey == 0&&!row.IsPayment && row.IsSelected))

            {
                DailyCollectionExpense DailyCollectionExpense = new DailyCollectionExpense();

                DailyCollectionExpense.RowKey = ++maxExpenseKey;
                DailyCollectionExpense.DailyCollectionKey = masterModel.RowKey;
                DailyCollectionExpense.ExpenseKey = model.ExpenseKey;
                dbContext.DailyCollectionExpense.Add(DailyCollectionExpense);
            }
        }
        private void UpdateDailyCollectionExpense(DailyCollectionModel masterModel)
        {
            foreach (DailyCollectionExpenseModel model in masterModel.DailyCollectionExpenses.Where(row => row.RowKey != 0 && !row.IsPayment && !row.IsSelected))
            {

                DailyCollectionExpense DailyCollectionExpense = dbContext.DailyCollectionExpense.SingleOrDefault(row => row.RowKey == model.RowKey);
                dbContext.DailyCollectionExpense.Remove(DailyCollectionExpense);

            }

        }

        private void CreateDailyCollectionPayment(DailyCollectionModel masterModel)
        {
            if (maxPaymentKey == 0)
            {
                maxPaymentKey = dbContext.DailyCollectionPayment.Select(p => p.RowKey).DefaultIfEmpty().Max();
            }
            foreach (DailyCollectionExpenseModel model in masterModel.DailyCollectionExpenses.Where(row => row.RowKey == 0 && row.IsPayment && row.IsSelected))

            {
                DailyCollectionPayment DailyCollectionPayment = new DailyCollectionPayment();

                DailyCollectionPayment.RowKey = ++maxPaymentKey;
                DailyCollectionPayment.DailyCollectionKey = masterModel.RowKey;
                DailyCollectionPayment.SupplierPaymentKey = model.ExpenseKey;
                dbContext.DailyCollectionPayment.Add(DailyCollectionPayment);
            }
        }
        private void UpdateDailyCollectionPayment(DailyCollectionModel masterModel)
        {
            foreach (DailyCollectionExpenseModel model in masterModel.DailyCollectionExpenses.Where(row => row.RowKey != 0 && row.IsPayment && !row.IsSelected))
            {

                DailyCollectionPayment DailyCollectionPayment = dbContext.DailyCollectionPayment.SingleOrDefault(row => row.RowKey == model.RowKey);
                dbContext.DailyCollectionPayment.Remove(DailyCollectionPayment);

            }

        }


        public List<DailyCollectionModel> GetAllDailyCollection(DailyCollectionModel model)
        {
            try
            {
                var Take = model.PageSize;
                var Skip = (model.PageIndex - 1) * model.PageSize;
                if (model.SortBy != null)
                {
                    model.SortBy = model.SortBy + " " + model.SortOrder;
                }
                List<DailyCollectionModel> lstCollection = new List<DailyCollectionModel>();
                DbParameter TotalRecordsParam = null;
                dbContext.LoadStoredProc("dbo.spDailyCollectionSelect")
                    .WithSqlParam("Type", model.Type)
                     .WithSqlParam("CompanyKey", DbConstants.User.CompanyKey)
      .WithSqlParam("StaffKey", model.StaffKey)
      .WithSqlParam("CustomerKey", model.CustomerKey)
      .WithSqlParam("PageIndex", model.PageIndex)
       .WithSqlParam("PageSize", model.PageSize)
       .WithSqlParam("SortBy", model.SortBy)
      .WithSqlParam("FromDate", (dbParam) =>
      {
          dbParam.DbType = System.Data.DbType.String;
          dbParam.Value = null;
      })
      .WithSqlParam("ToDate", (dbParam) =>
      {
          dbParam.DbType = System.Data.DbType.String;
          dbParam.Value = null;
      }).WithSqlParam("TotalRecords", (dbParam) =>
      {
          dbParam.Direction = System.Data.ParameterDirection.Output;
          dbParam.DbType = System.Data.DbType.Int32;
          TotalRecordsParam = dbParam;
      })

      .ExecuteStoredProc((handler) =>
      {
          lstCollection = handler.ReadToList<DailyCollectionModel>() as List<DailyCollectionModel>;


      });
                model.TotalRecords = Convert.ToInt64((TotalRecordsParam.Value ?? 0));
                return lstCollection;
            }
            catch (Exception)
            {
                return new List<DailyCollectionModel>();
            }


        }

        public DailyCollectionModel GetDailyCollectionById(DailyCollectionModel model)
        {
            try
            {


                if (model.RowKey != 0)
                {



                    model = dbContext.DailyCollection.Where(row => row.RowKey == model.RowKey).Select(row => new DailyCollectionModel
                    {
                        RowKey = row.RowKey,
                        StaffKey = row.StaffKey,
                        StaffName = row.StaffKeyNavigation.StaffName,
                        CollectionDate = row.CollectionDate,
                        Amount = row.Amount,
                        ExpenseAmount = row.ExpenseAmount,

                    }).FirstOrDefault();
                }
                else
                {
                    model = dbContext.StaffDetails.Where(row => row.RowKey == model.StaffKey).Select(row => new DailyCollectionModel
                    {
                        StaffKey = row.RowKey,
                        StaffUserKey = row.Login.Select(x => x.RowKey).FirstOrDefault(),
                        StaffName = row.StaffName
                    }).FirstOrDefault();
                    model.CollectionDate = DateTimeUTC.Now;

                }

                if (model == null)
                {
                    model = new DailyCollectionModel();
                }
                FillDailyCollectionDetails(model);
                FillExpenses(model);
                return model;
            }
            catch (Exception ex)

            {
                ActivityLog.CreateActivityLog(MenuConstants.DailyCollection, ActionConstants.View, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                return new DailyCollectionModel();

            }
        }

        public DailyCollectionDetailModel GetTripDetailById(long id)
        {
            throw new NotImplementedException();
        }
        public void FillDailyCollectionDetails(DailyCollectionModel model)
        {
            model.DailyCollectionDetails = dbContext.DailyCollectionDetail.Where(row => row.DailyCollectionKey == model.RowKey).Select(x => new DailyCollectionDetailModel
            {
                RowKey = x.RowKey,
                ReceiptKey = x.ReceiptKey,
                ReceiptDate = x.ReceiptKeyNavigation.ReceiptDate,
                ReceiptAmount = x.ReceiptKeyNavigation.AmountReceived,
                AmountCollected = dbContext.DailyCollectionDetail.Where(y => y.DailyCollectionKey == x.DailyCollectionKey && y.RowKey != x.RowKey && y.ReceiptKey == x.ReceiptKey).Select(y => y.AmountReceived).DefaultIfEmpty().Sum(),
                AmountReceived = x.AmountReceived,
                CustomerName = x.ReceiptKeyNavigation.CustomerKeyNavigation.CustomerName ?? x.ReceiptKeyNavigation.TripReceipt.Select(y => y.TripKeyNavigation.OneTimeCustomerName).FirstOrDefault(),
                IsSelected = true,
                BattaAmount = x.ReceiptKeyNavigation.StaffBattaPayment.Select(y => y.PaidAmount).DefaultIfEmpty().Sum()

            }).Union(dbContext.CustomerReceipt.Where(row => row.CreatedBy == model.StaffUserKey && row.CustomerKey == (model.CustomerKey ?? row.CustomerKey) && row.IsCleared == false).Select(row => new DailyCollectionDetailModel
            {
                RowKey = 0,
                ReceiptKey = row.RowKey,
                ReceiptDate = row.ReceiptDate,
                AmountCollected = row.DailyCollectionDetail.Where(y => y.ReceiptKey == row.RowKey).Select(x => x.AmountReceived).DefaultIfEmpty().Sum(),
                AmountReceived = null,
                ReceiptAmount = row.AmountReceived,
                CustomerName = row.CustomerKeyNavigation.CustomerName ?? row.TripReceipt.Select(x => x.TripKeyNavigation.OneTimeCustomerName).FirstOrDefault(),
                IsSelected = false,
                BattaAmount = row.StaffBattaPayment.Select(y => y.PaidAmount).DefaultIfEmpty().Sum()
            })).ToList();
            model.DailyCollectionExpenses = model.DailyCollectionExpenses.GroupBy(x => x.ExpenseKey).Select(x => x.First()).ToList();

        }
        public void FillExpenses(DailyCollectionModel model)
        {
            model.DailyCollectionExpenses = dbContext.DailyCollectionExpense.Where(row => row.DailyCollectionKey == model.RowKey).Select(y => new DailyCollectionExpenseModel
            {
                RowKey = y.RowKey,
                ExpenseDate = y.ExpenseKeyNavigation.ExpenseDate,
                ExpenseKey = y.ExpenseKey ?? 0,
                ExpenseName = y.ExpenseKeyNavigation.ExpenseTypeKeyNavigation.ExpenseTypeName,
                Amount = y.ExpenseKeyNavigation.Amount,
                IsPayment = false,
                IsSelected = true
            }).Union(dbContext.Expense.Where(row => row.IsSpentByStaff == true && row.SpentByStaffKey == model.StaffKey && !row.StaffReimbursement.Any() && !row.DailyCollectionExpense.Any()).Select(y => new DailyCollectionExpenseModel
            {
                RowKey = 0,
                ExpenseDate = y.ExpenseDate,
                ExpenseKey = y.RowKey,
                ExpenseName = y.ExpenseTypeKeyNavigation.ExpenseTypeName,
                Amount = y.Amount,
                IsPayment = false,
                IsSelected = false
            })).Union(dbContext.DailyCollectionPayment.Where(row => row.DailyCollectionKey == model.RowKey).Select(y => new DailyCollectionExpenseModel
            {
                RowKey = y.RowKey,
                ExpenseDate = y.SupplierPaymentKeyNavigation.PaymentDate,
                ExpenseKey = y.SupplierPaymentKey,
                ExpenseName = UIResources.SpendTo + UIResources.BlankSpace + string.Join(",", y.SupplierPaymentKeyNavigation.PurchaseInvoicePayment.Select(x => x.Remarks)),
                Amount = y.SupplierPaymentKeyNavigation.AmountPaid,
                IsPayment = true,
                IsSelected = true
            })).Union(dbContext.SupplierPayment.Where(row => row.IsSpentByStaff == true && row.SpentByStaffKey == model.StaffKey && !row.StaffReimbursement.Any() && !row.DailyCollectionPayment.Any()).Select(y => new DailyCollectionExpenseModel
            {
                RowKey = 0,
                ExpenseDate = y.PaymentDate,
                ExpenseKey = y.RowKey,
                ExpenseName = UIResources.SpendTo + UIResources.BlankSpace + string.Join(",", y.PurchaseInvoicePayment.Select(x => x.Remarks)),
                Amount = y.AmountPaid,
                IsPayment = true,
                IsSelected = false
            })).ToList();
            model.DailyCollectionExpenses = model.DailyCollectionExpenses.GroupBy(x => x.ExpenseKey).Select(x => x.First()).ToList();

        }

    }
}
