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
    public class SupplierAccountService : ISupplierAccountService
    {
        private RSMContext dbContext;
        private StaffPaymentModel staffModel;
        public SupplierAccountService(RSMContext objDB)
        {
            this.dbContext = objDB;
            this.staffModel = new StaffPaymentModel();
        }

        public List<SupplierModel> GetAllSupplierAccount(SupplierModel model)
        {
            try
            {
                var Take = model.PageSize;
                var skip = (model.PageIndex - 1) * model.PageSize;


                if (model.SortBy != null)
                {
                    model.SortBy = model.SortBy + " " + model.SortOrder;
                }
                List<SupplierModel> lstSupplier = new List<SupplierModel>();
                DbParameter TotalRecordsParam = null;


                dbContext.LoadStoredProc("dbo.spSupplierSelect")
      .WithSqlParam("CompanyKey", DbConstants.User.CompanyKey)
      .WithSqlParam("SupplierName", model.SupplierName.likeBoth())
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
          lstSupplier = handler.ReadToList<SupplierModel>() as List<SupplierModel>;


      });
                model.TotalRecords = Convert.ToInt64((TotalRecordsParam.Value ?? 0));

                return lstSupplier;
            }
            catch (Exception)
            {
                return new List<SupplierModel>();
            }
        }
        public List<PurchaseInvoiceModel> GetSupplierAccountById(SupplierModel model)
        {
            try
            {

                List<PurchaseInvoiceModel> lstSupplier = new List<PurchaseInvoiceModel>();
                DbParameter OpeningBalanceParam = null;
                DbParameter ClosingBalanceParam = null;


                dbContext.LoadStoredProc("dbo.spSupplierAccounts")
      .WithSqlParam("Supplierkey", model.RowKey)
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
           lstSupplier = handler.ReadToList<PurchaseInvoiceModel>() as List<PurchaseInvoiceModel>;
       });
                model.OpeningBalance = Convert.ToDecimal((OpeningBalanceParam.Value ?? 0));
                model.ClosingBalance = Convert.ToDecimal((ClosingBalanceParam.Value ?? 0));

                return lstSupplier;
            }
            catch (Exception)
            {
                return new List<PurchaseInvoiceModel>();
            }
        }

        public List<SupplierPaymentModel> GetAllSupplierPayment(SupplierModel model)
        {
            try
            {

                var Take = model.PageSize;
                var Skip = (model.PageIndex - 1) * model.PageSize;

                IQueryable<SupplierPaymentModel> lstSupplierPayment = dbContext.SupplierPayment.Where(row => row.SupplierKey == model.RowKey)
                      .Select(row => new SupplierPaymentModel
                      {
                          RowKey = row.RowKey,
                          PaymentDate = row.PaymentDate,
                          AmountPaid = row.AmountPaid,
                          Remarks = row.Remarks,
                          IsReadOnly = row.PurchaseInvoice.Any(),
                          IsEditDisabled = row.SupplierRepaymentAdvanceKeyNavigation.Any()
                      });
                if (model.FromDate != null && model.ToDate != null)
                {
                    lstSupplierPayment = lstSupplierPayment.Where(row => row.PaymentDate >= model.FromDate && row.PaymentDate <= model.ToDate);
                }
                else if (model.FromDate != null)
                {
                    lstSupplierPayment = lstSupplierPayment.Where(row => row.PaymentDate >= model.FromDate);
                }
                else if (model.ToDate != null)
                {
                    lstSupplierPayment = lstSupplierPayment.Where(row => row.PaymentDate <= model.ToDate);
                }
                if (model.SortBy != null)
                {
                    lstSupplierPayment = SortSupplierAccount(lstSupplierPayment, model.SortBy, model.SortOrder);
                }
                model.TotalRecords = lstSupplierPayment.Count();
                return model.PageIndex != 0 ? lstSupplierPayment.Skip(Skip).Take(Take).ToList() : lstSupplierPayment.ToList();
            }
            catch (Exception)
            {
                return new List<SupplierPaymentModel>();
            }
        }


        private IQueryable<SupplierPaymentModel> SortSupplierAccount(IQueryable<SupplierPaymentModel> Query, string SortName, string SortOrder)
        {

            string command = SortOrder == "desc" ? "OrderByDescending" : "OrderBy";
            var type = typeof(SupplierPaymentModel);
            var property = type.GetProperty(SortName);
            var parameter = Expression.Parameter(type, "p");
            var propertyAccess = Expression.MakeMemberAccess(parameter, property);
            var orderByExpression = Expression.Lambda(propertyAccess, parameter);
            var resultExpression = Expression.Call(typeof(Queryable), command, new Type[] { type, property.PropertyType },
                                          Query.Expression, Expression.Quote(orderByExpression));
            return Query.Provider.CreateQuery<SupplierPaymentModel>(resultExpression);

        }

        public SupplierModel GetSupplierDetailById(long? id)
        {
            try
            {


                SupplierModel Supplier = new SupplierModel();


                dbContext.LoadStoredProc("dbo.spSupplierSelect")
      .WithSqlParam("CompanyKey", DbConstants.User.CompanyKey)
      .WithSqlParam("SupplierKey", id)
      .ExecuteStoredProc((handler) =>
      {
          Supplier = handler.ReadToList<SupplierModel>().FirstOrDefault() as SupplierModel;


      });
                if (Supplier == null)
                {
                    Supplier = new SupplierModel { RowKey = id ?? 0 };
                }
                return Supplier;
            }
            catch (Exception)
            {
                return new SupplierModel { RowKey = id ?? 0 };
            }
        }

        #region SupplierPayment
        public SupplierPaymentModel GetSupplierPaymentById(long id, long? SupplierKey)
        {
            try
            {
                var cusPayment = (from cus in dbContext.SupplierPayment.Where(row => row.RowKey == id)
                                  select new SupplierPaymentModel
                                  {
                                      RowKey = cus.RowKey,
                                      SupplierKey = cus.SupplierKey ?? 0,
                                      PaymentDate = cus.PaymentDate,
                                      Remarks = cus.Remarks,
                                      AmountPaid = cus.AmountPaid,
                                      DueAmount = cus.DueAmount,
                                      BalanceAmount = cus.BalanceAmount,
                                      IsDeductionAutomatic = cus.IsDeductionAutomatic ?? false,
                                      AdvanceAdjusted = cus.AdvanceAdjusted,
                                      IsSpentByStaff = cus.IsSpentByStaff ?? false,
                                      SpentByStaffKey = cus.SpentByStaffKey
                                  }).FirstOrDefault();
                if (cusPayment == null)
                {
                    cusPayment = new SupplierPaymentModel
                    {
                        SupplierKey = SupplierKey,
                        PaymentDate = DateTimeUTC.Now,
                        IsDeductionAutomatic = true
                    };
                    if (cusPayment == null)
                    {
                        cusPayment = new SupplierPaymentModel { SupplierKey = SupplierKey };
                    }
                }
                //FillInvoicePayments(cusPayment);
                //FillAdvances(cusPayment);
                return cusPayment;
            }
            catch (Exception)
            {
                return new SupplierPaymentModel();
            }
        }
        public SupplierPaymentModel CreateSupplierPayment(SupplierPaymentModel model)
        {

            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {

                    SupplierPayment supplierPayment = new SupplierPayment();
                    Int64 maxKey = dbContext.SupplierPayment.Select(p => p.RowKey).DefaultIfEmpty().Max();
                    supplierPayment.RowKey = maxKey + 1;
                    supplierPayment.PaymentDate = Convert.ToDateTime(model.PaymentDate);
                    supplierPayment.SupplierKey = model.SupplierKey;
                    supplierPayment.DueAmount = model.DueAmount ?? 0;
                    supplierPayment.AdvanceAdjusted = model.AdvanceAdjusted;
                    supplierPayment.IsDeductionAutomatic = model.IsDeductionAutomatic;
                    supplierPayment.AmountPaid = model.AmountPaid ?? 0;
                    supplierPayment.BalanceAmount = model.BalanceAmount ?? 0;
                    supplierPayment.AdvanceAmount = model.AdvanceAmount;
                    supplierPayment.AdvanceAdjusted = model.AdvanceAdjusted;
                    supplierPayment.IsSpentByStaff = model.IsSpentByStaff;
                    supplierPayment.SpentByStaffKey = model.SpentByStaffKey;
                    supplierPayment.Remarks = model.Remarks;
                    model.RowKey = supplierPayment.RowKey;
                    CreateInvoicePayment(model);
                    CreateOpeningPayment(model);
                    CreateSupplierRepayment(model);


                    dbContext.SupplierPayment.Add(supplierPayment);
                    dbContext.SaveChanges();
                    transaction.Commit();
                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    model.ExceptionMessage = ex.GetBaseException().Message;
                    model.Message = ApplicationResources.FailedToSaveSupplierPayment;
                    model.IsSuccessful = false;
                    ActivityLog.CreateActivityLog(MenuConstants.SupplierAccount, ActionConstants.Add, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }
        public SupplierPaymentModel UpdateSupplierPayment(SupplierPaymentModel model)
        {

            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    SupplierPayment supplierPayment = new SupplierPayment();
                    supplierPayment = dbContext.SupplierPayment.SingleOrDefault(row => row.RowKey == model.RowKey);
                    supplierPayment.PaymentDate = Convert.ToDateTime(model.PaymentDate);
                    supplierPayment.AdvanceAdjusted = model.AdvanceAdjusted;
                    supplierPayment.IsDeductionAutomatic = model.IsDeductionAutomatic;
                    supplierPayment.AmountPaid = model.AmountPaid ?? 0;
                    supplierPayment.BalanceAmount = model.BalanceAmount ?? 0;
                    supplierPayment.AdvanceAmount = model.AdvanceAmount;
                    supplierPayment.AdvanceAdjusted = model.AdvanceAdjusted;
                    supplierPayment.IsSpentByStaff = model.IsSpentByStaff;
                    supplierPayment.SpentByStaffKey = model.SpentByStaffKey;
                    supplierPayment.Remarks = model.Remarks;
                    UpdateInvoicePayment(model);
                    CreateInvoicePayment(model);
                    UpdateOpeningPayment(model);
                    CreateOpeningPayment(model);
                    UpdateSupplierRepayment(model);
                    CreateSupplierRepayment(model);


                    dbContext.SaveChanges();
                    transaction.Commit();
                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    model.ExceptionMessage = ex.GetBaseException().Message;
                    model.Message = ApplicationResources.FailedToSaveSupplierPayment;
                    model.IsSuccessful = false;
                    ActivityLog.CreateActivityLog(MenuConstants.SupplierAccount, ActionConstants.Add, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }
        public SupplierPaymentModel DeleteSupplierPayment(SupplierPaymentModel model)
        {
            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    SupplierPayment SupplierPaymentModel = dbContext.SupplierPayment.SingleOrDefault(row => row.RowKey == model.RowKey);
                    dbContext.PurchaseInvoicePayment.RemoveRange(dbContext.PurchaseInvoicePayment.Where(row => row.SupplierPaymentKey == SupplierPaymentModel.RowKey).ToList());
                    dbContext.OpeningPayment.RemoveRange(dbContext.OpeningPayment.Where(row => row.PaymentKey == SupplierPaymentModel.RowKey).ToList());
                    dbContext.SupplierRepayment.RemoveRange(dbContext.SupplierRepayment.Where(row => row.PaymentKey == SupplierPaymentModel.RowKey).ToList());

                    dbContext.SupplierPayment.Remove(SupplierPaymentModel);

                    dbContext.SaveChanges();
                    transaction.Commit();
                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                    ActivityLog.CreateActivityLog(MenuConstants.SupplierAccount, ActionConstants.Delete, DbConstants.LogType.Info, model.RowKey, model.Message);


                }
                catch (DbUpdateException ex)
                {
                    transaction.Rollback();
                    if (ex.GetBaseException().Message.ToUpper().Contains(ApplicationResources.ForeignKeyError.ToUpper()))
                    {
                        model.Message = ApplicationResources.CantDeleteSupplierPayment;
                        model.IsSuccessful = false;

                        ActivityLog.CreateActivityLog(MenuConstants.SupplierAccount, ActionConstants.Delete, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                    }
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    model.Message = ApplicationResources.FailedToDeleteSupplierPayment;
                    model.IsSuccessful = false;

                    ActivityLog.CreateActivityLog(MenuConstants.SupplierAccount, ActionConstants.Delete, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }


        public void FillInvoicePayments(SupplierPaymentModel model)
        {
            model.PurchaseInvoicePayments = dbContext.PurchaseInvoice.Where(row => row.RowKey == model.PurchaseInvoiceKey && ((row.DueAmount ?? 0) - (row.PurchaseInvoicePayment.Any() ? row.PurchaseInvoicePayment.Select(x => x.PaidAmount + (x.Discount ?? 0)).DefaultIfEmpty().Sum() : 0) > 0))
                .Select(row => new PurchaseInvoicePaymentModel
                {
                    IsOpening = false,
                    RowKey = 0,
                    InvoiceDate = row.InvoiceDate,
                    VoucherNumber = row.VoucherNumber,
                    PurchaseInvoiceKey = row.RowKey,
                    AmountPaid = null,
                    Discount = null,
                    TotalAmount = row.DueAmount,
                    PaidAmount = row.PurchaseInvoicePayment.Select(x => x.PaidAmount + (x.Discount ?? 0)).DefaultIfEmpty().Sum()
                }).Union(dbContext.OpeningPayment.Where(row => row.PaymentKey == model.RowKey)
                                    .Select(row => new PurchaseInvoicePaymentModel
                                    {
                                        IsOpening = true,
                                        RowKey = row.RowKey,
                                        InvoiceDate = row.SupplierOpeningKeyNavigation.OpeningDate,
                                        VoucherNumber = UIResources.OpeningBalance,
                                        PurchaseInvoiceKey = row.SupplierOpeningKey,
                                        AmountPaid = row.PaidAmount,
                                        Discount = row.Discount,
                                        TotalAmount = row.SupplierOpeningKeyNavigation.OpeningBalance,
                                        PaidAmount = row.SupplierOpeningKeyNavigation.OpeningPayment.Where(x => x.RowKey != row.RowKey).Select(x => x.PaidAmount).DefaultIfEmpty().Sum()
                                    }))
                                    .Union(dbContext.SupplierOpening.Where(row => row.SupplierKey == model.SupplierKey && (row.OpeningBalance - (row.OpeningPayment.Any() ? row.OpeningPayment.Select(x => x.PaidAmount + (x.Discount ?? 0)).DefaultIfEmpty().Sum() : 0) > 0))
                                    .Select(row => new PurchaseInvoicePaymentModel
                                    {
                                        IsOpening = true,
                                        RowKey = 0,
                                        InvoiceDate = row.OpeningDate,
                                        VoucherNumber = UIResources.OpeningBalance,
                                        PurchaseInvoiceKey = row.RowKey,
                                        AmountPaid = null,
                                        Discount = null,
                                        TotalAmount = row.OpeningBalance,
                                        PaidAmount = row.OpeningPayment.Select(x => x.PaidAmount + (x.Discount ?? 0)).DefaultIfEmpty().Sum()
                                    })).Union(dbContext.PurchaseInvoicePayment.Where(row => row.SupplierPaymentKey == model.RowKey)
                                    .Select(row => new PurchaseInvoicePaymentModel
                                    {
                                        IsOpening = false,
                                        RowKey = row.RowKey,
                                        InvoiceDate = row.PurchaseInvoiceKeyNavigation.InvoiceDate,
                                        VoucherNumber = row.PurchaseInvoiceKeyNavigation.VoucherNumber,
                                        PurchaseInvoiceKey = row.PurchaseInvoiceKey,
                                        AmountPaid = row.PaidAmount,
                                        Discount = row.Discount,
                                        TotalAmount = row.PurchaseInvoiceKeyNavigation.DueAmount,
                                        PaidAmount = row.PurchaseInvoiceKeyNavigation.PurchaseInvoicePayment.Where(x => x.RowKey != row.RowKey).Select(x => x.PaidAmount + (x.Discount ?? 0)).DefaultIfEmpty().Sum()
                                    }))
                                    .Union(dbContext.PurchaseInvoice.Where(row => row.RowKey != model.PurchaseInvoiceKey && row.InvoiceDate.Value.Date <= model.PaymentDate.Value.Date && row.SupplierKey == model.SupplierKey && ((row.DueAmount ?? 0) - (row.PurchaseInvoicePayment.Any() ? row.PurchaseInvoicePayment.Select(x => x.PaidAmount + (x.Discount ?? 0)).DefaultIfEmpty().Sum() : 0) > 0)).Select(row => new PurchaseInvoicePaymentModel
                                    {
                                        IsOpening = false,
                                        RowKey = 0,
                                        InvoiceDate = row.InvoiceDate,
                                        VoucherNumber = row.VoucherNumber,
                                        PurchaseInvoiceKey = row.RowKey,
                                        AmountPaid = null,
                                        Discount = null,
                                        TotalAmount = row.DueAmount,
                                        PaidAmount = row.PurchaseInvoicePayment.Select(x => x.PaidAmount + (x.Discount ?? 0)).DefaultIfEmpty().Sum()
                                    })).ToList();
            model.PurchaseInvoicePayments = model.PurchaseInvoicePayments.GroupBy(x => new { x.PurchaseInvoiceKey, x.IsOpening }).Select(x => x.OrderByDescending(y => y.RowKey).FirstOrDefault()).ToList();


        }

        public void FillAdvances(SupplierPaymentModel model)
        {
            model.SupplierRepayments = dbContext.SupplierRepayment.Where(row => row.PaymentKey == model.RowKey && row.AdvanceKey == null)
                                    .Select(row => new SupplierRepaymentModel
                                    {
                                        RowKey = row.RowKey,
                                        AdvanceKey = null,
                                        AmountPaid = row.PaidAmount,
                                        TotalAmount = Math.Abs(row.PaymentKeyNavigation.SupplierKeyNavigation.OpeningBalance ?? 0),
                                        PaidAmount = dbContext.SupplierRepayment.Where(x => x.RowKey != row.RowKey && row.AdvanceKey == null && x.PaymentKeyNavigation.SupplierKey == row.PaymentKeyNavigation.SupplierKey).Select(x => x.PaidAmount).DefaultIfEmpty().Sum()
                                    }).Union(dbContext.SupplierOpening.Where(row => row.OpeningBalance < 0 && row.SupplierKey == model.SupplierKey && (Math.Abs(row.OpeningBalance) - (row.OpeningPayment.Any() ? row.OpeningPayment.Select(x => x.PaidAmount).DefaultIfEmpty().Sum() : 0) > 0))
                                    .Select(row => new SupplierRepaymentModel
                                    {
                                        RowKey = 0,
                                        AdvanceKey = null,
                                        AmountPaid = null,
                                        TotalAmount = Math.Abs(row.OpeningBalance),
                                        PaidAmount = dbContext.SupplierRepayment.Where(x => x.AdvanceKey == null && x.PaymentKeyNavigation.SupplierKey == row.SupplierKey).Select(x => x.PaidAmount).DefaultIfEmpty().Sum()
                                    })).Union(dbContext.SupplierRepayment.Where(row => row.PaymentKey == model.RowKey)
                                    .Select(row => new SupplierRepaymentModel
                                    {
                                        RowKey = row.RowKey,
                                        AdvanceKey = row.AdvanceKey,
                                        AmountPaid = row.PaidAmount,
                                        TotalAmount = row.AdvanceKeyNavigation.AdvanceAmount,
                                        PaidAmount = dbContext.SupplierRepayment.Where(x => x.RowKey != row.RowKey && x.AdvanceKey == row.AdvanceKey).Select(x => x.PaidAmount).DefaultIfEmpty().Sum()
                                    })).Union(dbContext.SupplierPayment.Where(row => row.RowKey != model.RowKey && row.PaymentDate.Date <= model.PaymentDate.Value.Date && row.SupplierKey == model.SupplierKey && (row.AdvanceAmount - (dbContext.SupplierRepayment.Any(x => x.AdvanceKey == row.RowKey) ? dbContext.SupplierRepayment.Where(x => x.AdvanceKey == row.RowKey).Select(x => x.PaidAmount).DefaultIfEmpty().Sum() : 0) > 0))
                                    .Select(row => new SupplierRepaymentModel
                                    {
                                        RowKey = 0,
                                        AdvanceKey = row.RowKey,
                                        AmountPaid = null,
                                        TotalAmount = row.AdvanceAmount,
                                        PaidAmount = dbContext.SupplierRepayment.Where(x => x.AdvanceKey == row.RowKey).Select(x => x.PaidAmount).DefaultIfEmpty().Sum()
                                    })).ToList();
            model.SupplierRepayments = model.SupplierRepayments.GroupBy(x => (x.AdvanceKey ?? 0)).Select(x => x.FirstOrDefault()).ToList();
        }


        private void CreateInvoicePayment(SupplierPaymentModel masterModel)
        {
            Int64 maxKey = dbContext.PurchaseInvoicePayment.Select(p => p.RowKey).DefaultIfEmpty().Max();
            foreach (PurchaseInvoicePaymentModel model in masterModel.PurchaseInvoicePayments.Where(x => x.RowKey == 0 && !x.IsOpening && (x.AmountPaid ?? 0) > 0))
            {
                PurchaseInvoicePayment PurchaseInvoicePayment = new PurchaseInvoicePayment();

                PurchaseInvoicePayment.RowKey = ++maxKey;
                PurchaseInvoicePayment.PaymentDate = Convert.ToDateTime(masterModel.PaymentDate);
                PurchaseInvoicePayment.PurchaseInvoiceKey = model.PurchaseInvoiceKey;
                PurchaseInvoicePayment.SupplierPaymentKey = masterModel.RowKey;
                PurchaseInvoicePayment.Discount = model.Discount;
                PurchaseInvoicePayment.PaidAmount = model.AmountPaid ?? 0;
                PurchaseInvoicePayment.Remarks = model.VoucherNumber;
                dbContext.PurchaseInvoicePayment.Add(PurchaseInvoicePayment);

            }
        }
        private void UpdateInvoicePayment(SupplierPaymentModel masterModel)
        {
            foreach (PurchaseInvoicePaymentModel model in masterModel.PurchaseInvoicePayments.Where(x => x.RowKey != 0 && !x.IsOpening))
            {
                PurchaseInvoicePayment PurchaseInvoicePayment = dbContext.PurchaseInvoicePayment.SingleOrDefault(row => row.RowKey == model.RowKey);
                if ((model.AmountPaid ?? 0) == 0)
                {
                    dbContext.PurchaseInvoicePayment.Remove(PurchaseInvoicePayment);
                }
                else
                {
                    PurchaseInvoicePayment.PaymentDate = Convert.ToDateTime(masterModel.PaymentDate);
                    PurchaseInvoicePayment.Discount = model.Discount;
                    PurchaseInvoicePayment.PaidAmount = model.AmountPaid ?? 0;
                    PurchaseInvoicePayment.Remarks = model.VoucherNumber;
                }
            }
        }
        private void CreateOpeningPayment(SupplierPaymentModel masterModel)
        {
            Int64 maxKey = dbContext.OpeningPayment.Select(p => p.RowKey).DefaultIfEmpty().Max();
            foreach (PurchaseInvoicePaymentModel model in masterModel.PurchaseInvoicePayments.Where(x => x.RowKey == 0 && x.IsOpening && (x.AmountPaid ?? 0) > 0))
            {
                OpeningPayment OpeningPayment = new OpeningPayment();

                OpeningPayment.RowKey = ++maxKey;
                OpeningPayment.PaymentDate = Convert.ToDateTime(masterModel.PaymentDate);
                OpeningPayment.PaymentKey = masterModel.RowKey;
                OpeningPayment.SupplierOpeningKey = model.PurchaseInvoiceKey;
                OpeningPayment.Discount = masterModel.Discount;
                OpeningPayment.PaidAmount = model.AmountPaid ?? 0;
                OpeningPayment.Remarks = model.VoucherNumber;
                dbContext.OpeningPayment.Add(OpeningPayment);
            }
        }
        private void UpdateOpeningPayment(SupplierPaymentModel masterModel)
        {
            foreach (PurchaseInvoicePaymentModel model in masterModel.PurchaseInvoicePayments.Where(x => x.RowKey != 0 && x.IsOpening))
            {
                OpeningPayment OpeningPayment = dbContext.OpeningPayment.SingleOrDefault(row => row.RowKey == model.RowKey);
                if ((model.AmountPaid ?? 0) == 0)
                {
                    dbContext.OpeningPayment.Remove(OpeningPayment);
                }
                else
                {
                    OpeningPayment.PaymentDate = Convert.ToDateTime(masterModel.PaymentDate);
                    OpeningPayment.Discount = masterModel.Discount;
                    OpeningPayment.PaidAmount = model.AmountPaid ?? 0;
                    OpeningPayment.Remarks = model.VoucherNumber;
                }
            }
        }

        private void CreateSupplierRepayment(SupplierPaymentModel masterModel)
        {
            Int64 maxKey = dbContext.SupplierRepayment.Select(p => p.RowKey).DefaultIfEmpty().Max();
            foreach (SupplierRepaymentModel model in masterModel.SupplierRepayments.Where(x => x.RowKey == 0 && (x.AmountPaid ?? 0) > 0))
            {
                SupplierRepayment customerRepayment = new SupplierRepayment();

                customerRepayment.RowKey = ++maxKey;
                customerRepayment.PaymentDate = Convert.ToDateTime(masterModel.PaymentDate);
                customerRepayment.AdvanceKey = model.AdvanceKey;
                customerRepayment.PaymentKey = masterModel.RowKey;
                customerRepayment.PaidAmount = model.AmountPaid ?? 0;
                dbContext.SupplierRepayment.Add(customerRepayment);
            }
        }
        private void UpdateSupplierRepayment(SupplierPaymentModel masterModel)
        {
            foreach (SupplierRepaymentModel model in masterModel.SupplierRepayments.Where(x => x.RowKey != 0))
            {
                SupplierRepayment customerRepayment = dbContext.SupplierRepayment.SingleOrDefault(row => row.RowKey == model.RowKey);
                if ((model.AmountPaid ?? 0) == 0)
                {
                    dbContext.SupplierRepayment.Remove(customerRepayment);
                }
                else
                {
                    customerRepayment.PaymentDate = Convert.ToDateTime(masterModel.PaymentDate);
                    customerRepayment.PaidAmount = model.AmountPaid ?? 0;

                }
            }
        }

        #endregion

    }
}
