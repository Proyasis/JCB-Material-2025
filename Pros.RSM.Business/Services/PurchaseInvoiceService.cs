using Microsoft.EntityFrameworkCore;
using Pros.RSM.Business.Interfaces;
using Pros.RSM.Business.Models.ViewModels;
using Pros.RSM.Business.Resources;
using Pros.RSM.Data.DBContext;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace Pros.RSM.Business.Services
{
    public class PurchaseInvoiceService : IPurchaseInvoiceService
    {
        private RSMContext dbContext;

        public PurchaseInvoiceService(RSMContext objDB)
        {
            this.dbContext = objDB;
        }
        public PurchaseInvoiceModel CreatePurchaseInvoice(PurchaseInvoiceModel model)
        {
            PurchaseInvoice Invoice = new PurchaseInvoice();

            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    Int64 maxKey = dbContext.PurchaseInvoice.Select(p => p.RowKey).DefaultIfEmpty().Max();
                    Invoice.RowKey = maxKey + 1;
                    Invoice.InvoiceDate = model.InvoiceDate;
                    Invoice.InvoiceNumber = model.InvoiceNumber;
                    Invoice.SupplierTypeKey = model.SupplierTypeKey;
                    Invoice.SupplierKey = model.SupplierKey;
                    Invoice.OneTimeSupplierName = model.SupplierName;
                    Invoice.OneTimeSupplierPhone = model.SupplierPhone;
                    Invoice.OneTimeSupplierAddress = model.SupplierAddress;
                    Invoice.OneTimeSupplierStateKey = model.SupplierStateKey;
                    Invoice.OneTimeSupplierGstinnumber = model.GSTINNumber;
                    Invoice.InvoiceNumber = model.InvoiceNumber;
                    Invoice.TotalAmount = model.TotalAmount;
                    Invoice.Discount = model.Discount;
                    Invoice.RoundOff = model.RoundOff;
                    Invoice.DueAmount = model.DueAmount;
                    Invoice.TaxRateTypeKey = model.TaxRateTypeKey;
                    Invoice.Remarks = model.Remarks;
                    GenerateVoucherNumber(model, Invoice);
                    model.RowKey = Invoice.RowKey;
                    CreateInvoiceDetail(model);
                    dbContext.PurchaseInvoice.Add(Invoice);
                    model.RowKey = Invoice.RowKey;
                    if ((model.AmountPaid ?? 0) > 0 || (model.Discount ?? 0) > 0)
                    {
                        SupplierPaymentModel paymentModel = new SupplierPaymentModel();
                        paymentModel.SupplierKey = Invoice.SupplierKey;
                        paymentModel.Discount = model.Discount;
                        paymentModel.DueAmount = model.DueAmount;
                        paymentModel.PaymentDate = Invoice.InvoiceDate;
                        paymentModel.AmountPaid = model.AmountPaid;
                        paymentModel.BalanceAmount = (model.DueAmount ?? 0) - (model.AmountPaid ?? 0);
                        paymentModel.IsSpentByStaff = model.IsSpentByStaff;
                        paymentModel.SpentByStaffKey = model.SpentByStaffKey;
                        if (paymentModel.BalanceAmount < 0)
                        {
                            paymentModel.AdvanceAmount = Math.Abs(paymentModel.BalanceAmount ?? 0);
                            paymentModel.BalanceAmount = 0;
                        }
                        paymentModel.Remarks = Invoice.VoucherNumber;
                        Invoice.PaymentKey = CreatePayment(paymentModel, Invoice.RowKey);

                    }


                    dbContext.SaveChanges();
                    transaction.Commit();

                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                    ActivityLog.CreateActivityLog(MenuConstants.PurchaseInvoice, ActionConstants.Add, DbConstants.LogType.Info, model.RowKey, model.Message);

                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    model.ExceptionMessage = ex.GetBaseException().Message;
                    model.Message = ApplicationResources.FailedToSaveInvoice;
                    model.IsSuccessful = false;
                    ActivityLog.CreateActivityLog(MenuConstants.PurchaseInvoice, ActionConstants.Add, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }
        public PurchaseInvoiceModel UpdatePurchaseInvoice(PurchaseInvoiceModel model)
        {
            PurchaseInvoice Invoice = new PurchaseInvoice();

            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    Invoice = dbContext.PurchaseInvoice.SingleOrDefault(row => row.RowKey == model.RowKey);
                    Invoice.InvoiceDate = model.InvoiceDate;
                    Invoice.InvoiceNumber = model.InvoiceNumber;
                    Invoice.SupplierTypeKey = model.SupplierTypeKey;
                    Invoice.SupplierKey = model.SupplierKey;

                    Invoice.InvoiceNumber = model.InvoiceNumber;
                    Invoice.TotalAmount = model.TotalAmount;
                    Invoice.Discount = model.Discount;
                    Invoice.RoundOff = model.RoundOff;
                    Invoice.DueAmount = model.DueAmount;
                    Invoice.TaxRateTypeKey = model.TaxRateTypeKey;
                    Invoice.Remarks = model.Remarks;

                    if (Invoice.SupplierTypeKey == DbConstants.CustomerType.OneTime)
                    {
                        Invoice.OneTimeSupplierName = model.SupplierName;
                        Invoice.OneTimeSupplierPhone = model.SupplierPhone;
                        Invoice.OneTimeSupplierAddress = model.SupplierAddress;
                        Invoice.OneTimeSupplierStateKey = model.SupplierStateKey;
                        Invoice.OneTimeSupplierGstinnumber = model.GSTINNumber;
                        Invoice.SupplierKey = null;
                    }
                    else
                    {
                        if (model.SupplierKey == null)
                        {
                            CreateSupplier(model);
                        }

                        Invoice.SupplierKey = model.SupplierKey;

                    }

                    UpdateInvoiceDetail(model);
                    CreateInvoiceDetail(model);

                    model.RowKey = Invoice.RowKey;

                    if ((model.AmountPaid ?? 0) > 0 || (model.Discount ?? 0) > 0)
                    {
                        SupplierPaymentModel paymentModel = new SupplierPaymentModel();
                        paymentModel.RowKey = Invoice.PaymentKey ?? 0;
                        paymentModel.SupplierKey = Invoice.SupplierKey;
                        paymentModel.Discount = model.Discount;
                        paymentModel.PaymentDate = Invoice.InvoiceDate;
                        paymentModel.DueAmount = model.DueAmount;
                        paymentModel.AmountPaid = model.AmountPaid;
                        paymentModel.BalanceAmount = (model.DueAmount ?? 0) - ((model.TotalPaid ?? 0) + (model.AmountPaid ?? 0));
                        paymentModel.IsSpentByStaff = model.IsSpentByStaff;
                        paymentModel.SpentByStaffKey = model.SpentByStaffKey;
                        if (paymentModel.BalanceAmount < 0)
                        {
                            paymentModel.AdvanceAmount = Math.Abs(paymentModel.BalanceAmount ?? 0);
                            paymentModel.BalanceAmount = 0;
                        }
                        paymentModel.Remarks = Invoice.VoucherNumber;
                        Invoice.PaymentKey = UpdatePayment(paymentModel, Invoice.RowKey);


                    }
                    else
                    {
                        SupplierPayment paymentModel = dbContext.SupplierPayment.SingleOrDefault(row => row.RowKey == Invoice.PaymentKey);
                        if (paymentModel != null)
                        {
                            Invoice.PaymentKey = null;
                            dbContext.PurchaseInvoicePayment.RemoveRange(dbContext.PurchaseInvoicePayment.Where(x => x.SupplierPaymentKey == paymentModel.RowKey));
                            dbContext.SupplierPayment.Remove(paymentModel);
                        }
                    }

                    dbContext.SaveChanges();
                    transaction.Commit();

                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                    ActivityLog.CreateActivityLog(MenuConstants.PurchaseInvoice, ActionConstants.Edit, DbConstants.LogType.Info, model.RowKey, model.Message);

                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    model.ExceptionMessage = ex.GetBaseException().Message;
                    model.Message = ApplicationResources.FailedToSaveInvoice;
                    model.IsSuccessful = false;
                    ActivityLog.CreateActivityLog(MenuConstants.PurchaseInvoice, ActionConstants.Edit, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }
        public PurchaseInvoiceModel DeletePurchaseInvoice(PurchaseInvoiceModel model)
        {
            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    PurchaseInvoice InvoiceModel = dbContext.PurchaseInvoice.SingleOrDefault(row => row.RowKey == model.RowKey);
                    List<PurchaseInvoiceDetail> InvoiceDetails = dbContext.PurchaseInvoiceDetail.Where(row => row.PurchaseInvoiceKey == model.RowKey).ToList();
                    dbContext.PurchaseInvoiceDetail.RemoveRange(InvoiceDetails);
                    SupplierPayment paymentModel = dbContext.SupplierPayment.SingleOrDefault(row => row.RowKey == InvoiceModel.PaymentKey);
                    if (paymentModel != null)
                    {
                        InvoiceModel.PaymentKey = null;
                        dbContext.PurchaseInvoicePayment.RemoveRange(dbContext.PurchaseInvoicePayment.Where(x => x.SupplierPaymentKey == paymentModel.RowKey));
                        dbContext.SupplierPayment.Remove(paymentModel);
                    }
                    dbContext.PurchaseInvoice.Remove(InvoiceModel);
                    dbContext.SaveChanges();
                    transaction.Commit();
                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                    // ActivityLog.CreateActivityLog(MenuConstants.Invoice, ActionConstants.Delete, DbConstants.LogType.Info, model.RowKey, model.Message);


                }
                catch (DbUpdateException ex)
                {
                    transaction.Rollback();
                    if (ex.GetBaseException().Message.ToUpper().Contains(ApplicationResources.ForeignKeyError.ToUpper()))
                    {
                        model.Message = ApplicationResources.CantDeleteInvoice;
                        model.IsSuccessful = false;

                        ActivityLog.CreateActivityLog(MenuConstants.Invoice, ActionConstants.Delete, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                    }
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    model.Message = ApplicationResources.FailedToDeleteInvoice;
                    model.IsSuccessful = false;

                    ActivityLog.CreateActivityLog(MenuConstants.Invoice, ActionConstants.Delete, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }

        public PurchaseInvoiceModel DeletePurchaseInvoiceDetail(PurchaseInvoiceDetailModel model)
        {
            PurchaseInvoiceModel objViewModel = new PurchaseInvoiceModel();

            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    PurchaseInvoiceDetail InvoiceDetail = dbContext.PurchaseInvoiceDetail.SingleOrDefault(row => row.RowKey == model.RowKey);
                    dbContext.PurchaseInvoiceDetail.Remove(InvoiceDetail);

                    dbContext.SaveChanges();
                    transaction.Commit();
                    objViewModel.Message = ApplicationResources.Success;
                    objViewModel.IsSuccessful = true;
                    // ActivityLog.CreateActivityLog(MenuConstants.Invoice, ActionConstants.Delete, DbConstants.LogType.Info, model.RowKey, objViewModel.Message);


                }
                catch (DbUpdateException ex)
                {
                    transaction.Rollback();
                    if (ex.GetBaseException().Message.ToUpper().Contains(ApplicationResources.ForeignKeyError.ToUpper()))
                    {
                        objViewModel.Message = ApplicationResources.CantDeleteInvoice;
                        objViewModel.IsSuccessful = false;

                        ActivityLog.CreateActivityLog(MenuConstants.Invoice, ActionConstants.Delete, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                    }
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    objViewModel.Message = ApplicationResources.FailedToDeleteInvoice;
                    objViewModel.IsSuccessful = false;

                    ActivityLog.CreateActivityLog(MenuConstants.Invoice, ActionConstants.Delete, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return objViewModel;
        }

        public List<PurchaseInvoiceModel> GetAllPurchaseInvoice(PurchaseInvoiceModel model)
        {
            try
            {
                var Take = model.PageSize;
                var Skip = (model.PageIndex - 1) * model.PageSize;


                IQueryable<PurchaseInvoiceModel> lstInvoices = dbContext.PurchaseInvoice.Where(row => row.CompanyKey == DbConstants.User.CompanyKey && row.InvoiceNumber.Contains(model.InvoiceNumber ?? ""))
                        .Select(row => new PurchaseInvoiceModel
                        {
                            RowKey = row.RowKey,
                            VoucherNumber = row.VoucherNumber,
                            InvoiceDate = row.InvoiceDate,
                            SupplierKey = row.SupplierKey,
                            SupplierName = row.SupplierKey != null ? row.SupplierKeyNavigation.SupplierName : row.OneTimeSupplierName,
                            InvoiceNumber = row.InvoiceNumber,
                            ItemCount = row.PurchaseInvoiceDetail.Count,
                            TotalAmount = row.TotalAmount,
                            DueAmount = row.DueAmount - (row.Discount ?? 0),
                            TotalPaid = row.PurchaseInvoicePayment.Select(x => x.PaidAmount).DefaultIfEmpty().Sum()
                        });


                if (model.SortBy != null)
                {
                    SortInvoices(lstInvoices, model.SortBy, model.SortOrder);
                }
                model.TotalRecords = lstInvoices.Count();
                return lstInvoices.Skip(Skip).Take(Take).ToList();
            }
            catch (Exception)
            {
                return new List<PurchaseInvoiceModel>();
            }
        }
        private IQueryable<PurchaseInvoiceModel> SortInvoices(IQueryable<PurchaseInvoiceModel> Query, string SortName, string SortOrder)
        {

            string command = SortOrder == "desc" ? "OrderByDescending" : "OrderBy";
            var type = typeof(PurchaseInvoiceModel);
            var property = type.GetProperty(SortName);
            var parameter = Expression.Parameter(type, "p");
            var propertyAccess = Expression.MakeMemberAccess(parameter, property);
            var orderByExpression = Expression.Lambda(propertyAccess, parameter);
            var resultExpression = Expression.Call(typeof(Queryable), command, new Type[] { type, property.PropertyType },
                                          Query.Expression, Expression.Quote(orderByExpression));
            return Query.Provider.CreateQuery<PurchaseInvoiceModel>(resultExpression);

        }
        public PurchaseInvoiceModel GetPurchaseInvoiceById(long? id)
        {
            try
            {

                PurchaseInvoiceModel model = new PurchaseInvoiceModel();


                model = dbContext.PurchaseInvoice.Where(row => row.RowKey == id).Select(row => new PurchaseInvoiceModel
                {
                    RowKey = row.RowKey,
                    SupplierTypeKey = row.SupplierTypeKey,
                    SupplierKey = row.SupplierKey,
                    InvoiceDate = row.InvoiceDate,
                    InvoiceNumber = row.InvoiceNumber,
                    SupplierName = row.SupplierKey != null ? row.SupplierKeyNavigation.SupplierName : row.OneTimeSupplierName,
                    SupplierPhone = row.SupplierKey != null ? row.SupplierKeyNavigation.MobileNumber : row.OneTimeSupplierPhone,
                    SupplierAddress = row.SupplierKey != null ? row.SupplierKeyNavigation.ContactAddress : row.OneTimeSupplierAddress,
                    SupplierStateKey = row.SupplierKey != null ? row.SupplierKeyNavigation.StateKey : row.OneTimeSupplierStateKey,
                    GSTINNumber = row.SupplierKey != null ? row.SupplierKeyNavigation.Gstinnumber : row.OneTimeSupplierGstinnumber,
                    TotalAmount = row.TotalAmount,
                    Discount = row.Discount,
                    RoundOff = row.RoundOff,
                    DueAmount = row.DueAmount,
                    TaxRateTypeKey = row.TaxRateTypeKey,
                    Remarks = row.Remarks,
                    VoucherNumber = row.VoucherNumber,
                    TotalPaid = row.PurchaseInvoicePayment.Where(x => x.SupplierPaymentKey != row.PaymentKey).Select(x => x.PaidAmount).DefaultIfEmpty().Sum(),
                    AmountPaid = row.PaymentKeyNavigation.AmountPaid,
                    IsReimbursed = row.PaymentKeyNavigation.StaffReimbursement.Any(),
                    IsSpentByStaff = row.PaymentKeyNavigation.IsSpentByStaff ?? false,
                    SpentByStaffKey = row.PaymentKeyNavigation.SpentByStaffKey,
                    PurchaseInvoiceDetails = row.PurchaseInvoiceDetail.Select(x => new PurchaseInvoiceDetailModel
                    {
                        RowKey = x.RowKey,
                        ExpenseTypeKey = x.ExpenseTypeKey,
                        IsVehicleExpense = x.ExpenseTypeKeyNavigation.IsVehicleExpense,
                        VehicleKey = x.VehicleKey,
                        PurchasedUnit = x.PurchasedUnit,
                        UnitOfMeasureKey = x.UnitOfMeasureKey,
                        ExclusiveRate = x.Rate,
                        InclusiveRate = x.RateWithGst,
                        ExclusiveAmount = x.Amount,
                        InclusiveAmount = x.AmountWithGst,
                        CGSTPer = x.Cgstper,
                        CGSTAmount = x.Cgstamount,
                        SGSTPer = x.Sgstper,
                        SGSTAmount = x.Sgstamount,
                        IGSTPer = x.Igstper,
                        IGSTAmount = x.Igstamount,
                        Remarks = x.Remarks

                    }).ToList()
                }).FirstOrDefault();

                if (model == null)
                {
                    model = dbContext.Company.Where(row => row.RowKey == DbConstants.User.CompanyKey).Select(row => new PurchaseInvoiceModel
                    {
                        CompanyStateKey = row.StateKey,
                        SupplierStateKey = row.StateKey,
                        SupplierTypeKey = DbConstants.CustomerType.OneTime

                    }).SingleOrDefault();
                }
                else
                {
                    model.CompanyStateKey = dbContext.Company.Where(row => row.RowKey == DbConstants.User.CompanyKey).Select(row => row.StateKey).SingleOrDefault();
                }
                if (model.PurchaseInvoiceDetails.Count == 0)
                {
                    model.PurchaseInvoiceDetails.Add(new PurchaseInvoiceDetailModel());
                }
                return model;
            }
            catch (Exception ex)

            {
                ActivityLog.CreateActivityLog(MenuConstants.PurchaseInvoice, ActionConstants.View, DbConstants.LogType.Error, id, ex.GetBaseException().Message);
                return new PurchaseInvoiceModel();

            }
        }

        public PurchaseInvoiceDetailModel GetExpenseTypeDetailById(int id)
        {
            return dbContext.ExpenseType.Where(x => x.RowKey == id).Select(x => new PurchaseInvoiceDetailModel
            {
                CGSTPer = x.GstmasterKeyNavigation.Cgstper,
                SGSTPer = x.GstmasterKeyNavigation.Sgstper,
                IGSTPer = x.GstmasterKeyNavigation.Igstper,
                UnitOfMeasureKey = x.DefaultUnitKey,
                IsVehicleExpense = x.IsVehicleExpense
            }).FirstOrDefault();
        }

        public SupplierPaymentModel GetInvoicePayments(long id)
        {
            SupplierPaymentModel model = new SupplierPaymentModel();
            model.PurchaseInvoicePayments = dbContext.PurchaseInvoicePayment.Where(row => row.PurchaseInvoiceKey == id)
                                     .Select(row => new PurchaseInvoicePaymentModel
                                     {
                                         RowKey = row.SupplierPaymentKey,
                                         PaymentDate = row.PaymentDate,
                                         PurchaseInvoiceKey = row.PurchaseInvoiceKey,
                                         AmountPaid = row.PaidAmount != (row.SupplierPaymentKeyNavigation.AmountPaid - (row.SupplierPaymentKeyNavigation.AdvanceAmount ?? 0)) ? row.PaidAmount : row.SupplierPaymentKeyNavigation.AmountPaid,
                                         IsReadOnly = row.SupplierPaymentKeyNavigation.PurchaseInvoice.Any(),
                                         IsEditDisabled = row.SupplierPaymentKeyNavigation.SupplierRepaymentAdvanceKeyNavigation.Any()
                                     }).ToList();

            return model;
        }

        private long CreatePayment(SupplierPaymentModel model, long InvoiceKey)
        {
            SupplierPayment supplierPayment = new SupplierPayment();
            Int64 maxKey = dbContext.SupplierPayment.Select(p => p.RowKey).DefaultIfEmpty().Max();
            supplierPayment.RowKey = maxKey + 1;
            supplierPayment.PaymentDate = Convert.ToDateTime(model.PaymentDate);
            supplierPayment.SupplierKey = model.SupplierKey;
            supplierPayment.DueAmount = model.DueAmount ?? 0;
            supplierPayment.AmountPaid = model.AmountPaid ?? 0;
            supplierPayment.AdvanceAmount = model.AdvanceAmount ?? 0;
            supplierPayment.BalanceAmount = model.BalanceAmount ?? 0;
            supplierPayment.IsSpentByStaff = model.IsSpentByStaff;
            supplierPayment.SpentByStaffKey = model.SpentByStaffKey;
            if ((new List<short> { DbConstants.Designation.Driver, DbConstants.Designation.Operator, DbConstants.Designation.Cleaner }).Contains(DbConstants.User.DesignationKey))
            {
                supplierPayment.IsCleared = false;

            }
            dbContext.SupplierPayment.Add(supplierPayment);
            PurchaseInvoicePayment purchaseInvoicePayment = new PurchaseInvoicePayment();
            maxKey = dbContext.PurchaseInvoicePayment.Select(p => p.RowKey).DefaultIfEmpty().Max();
            purchaseInvoicePayment.RowKey = maxKey + 1;
            purchaseInvoicePayment.PaymentDate = Convert.ToDateTime(model.PaymentDate);
            purchaseInvoicePayment.SupplierPaymentKey = supplierPayment.RowKey;
            purchaseInvoicePayment.PurchaseInvoiceKey = InvoiceKey;
            purchaseInvoicePayment.PaidAmount = (model.AmountPaid ?? 0) > ((model.DueAmount ?? 0) - (model.Discount ?? 0)) && (model.DueAmount ?? 0) > 0 ? ((model.DueAmount ?? 0) - (model.Discount ?? 0)) : (model.AmountPaid ?? 0);
            purchaseInvoicePayment.Discount = model.Discount;

            purchaseInvoicePayment.Remarks = model.Remarks;
            dbContext.PurchaseInvoicePayment.Add(purchaseInvoicePayment);
            return supplierPayment.RowKey;
        }
        private long UpdatePayment(SupplierPaymentModel model, long InvoiceKey)
        {
            SupplierPayment supplierPayment = dbContext.SupplierPayment.FirstOrDefault(row => row.RowKey == model.RowKey);
            if (supplierPayment == null)
            {
                return CreatePayment(model, InvoiceKey);
            }
            else
            {
                supplierPayment.PaymentDate = Convert.ToDateTime(model.PaymentDate);
                supplierPayment.DueAmount = model.DueAmount ?? 0;

                supplierPayment.AmountPaid = model.AmountPaid ?? 0;
                supplierPayment.BalanceAmount = model.BalanceAmount ?? 0;
                supplierPayment.AdvanceAmount = model.AdvanceAmount ?? 0;
                supplierPayment.IsSpentByStaff = model.IsSpentByStaff;
                supplierPayment.SpentByStaffKey = model.SpentByStaffKey;

                PurchaseInvoicePayment purchaseInvoicePayment = dbContext.PurchaseInvoicePayment.FirstOrDefault(row => row.SupplierPaymentKey == model.RowKey);
                purchaseInvoicePayment.PaymentDate = Convert.ToDateTime(model.PaymentDate);
                purchaseInvoicePayment.SupplierPaymentKey = supplierPayment.RowKey;
                purchaseInvoicePayment.PurchaseInvoiceKey = InvoiceKey;
                purchaseInvoicePayment.PaidAmount = (model.AmountPaid ?? 0) > ((model.DueAmount ?? 0) - (model.Discount ?? 0)) && (model.DueAmount ?? 0) > 0 ? ((model.DueAmount ?? 0) - (model.Discount ?? 0)) : (model.AmountPaid ?? 0);
                purchaseInvoicePayment.Discount = model.Discount;
                purchaseInvoicePayment.Remarks = model.Remarks;


                return supplierPayment.RowKey;
            }

        }

        private void CreateSupplier(PurchaseInvoiceModel model)
        {
            Supplier Supplier = new Supplier();
            Int64 maxKey = dbContext.Supplier.Select(p => p.RowKey).DefaultIfEmpty().Max();
            Supplier.RowKey = maxKey + 1;
            Supplier.SupplierName = model.SupplierName;
            Supplier.MobileNumber = model.SupplierPhone;
            Supplier.StateKey = model.SupplierStateKey;
            Supplier.Gstinnumber = model.GSTINNumber;
            Supplier.ContactAddress = model.SupplierAddress;
            Supplier.IsActive = true;
            dbContext.Supplier.Add(Supplier);
            model.SupplierKey = Supplier.RowKey;

        }

        private void CreateInvoiceDetail(PurchaseInvoiceModel masterModel)
        {
            Int64 maxKey = dbContext.PurchaseInvoiceDetail.Select(p => p.RowKey).DefaultIfEmpty().Max();
            foreach (PurchaseInvoiceDetailModel model in masterModel.PurchaseInvoiceDetails.Where(row => row.RowKey == 0))
            {
                PurchaseInvoiceDetail InvoiceDetail = new PurchaseInvoiceDetail();

                InvoiceDetail.RowKey = ++maxKey;
                InvoiceDetail.PurchaseInvoiceKey = masterModel.RowKey;
                InvoiceDetail.ExpenseTypeKey = model.ExpenseTypeKey;
                InvoiceDetail.PurchasedUnit = model.PurchasedUnit;
                InvoiceDetail.UnitOfMeasureKey = model.UnitOfMeasureKey;
                InvoiceDetail.Rate = model.ExclusiveRate;
                InvoiceDetail.RateWithGst = model.InclusiveRate;
                InvoiceDetail.Rate = model.ExclusiveRate;
                InvoiceDetail.RateWithGst = model.InclusiveRate;
                InvoiceDetail.Amount = model.ExclusiveAmount;
                InvoiceDetail.AmountWithGst = model.InclusiveAmount;
                InvoiceDetail.VehicleKey = model.VehicleKey;
                InvoiceDetail.Remarks = model.Remarks;
                if (masterModel.CompanyStateKey != null)
                {
                    if (masterModel.CompanyStateKey == masterModel.SupplierStateKey)
                    {
                        InvoiceDetail.Cgstper = model.CGSTPer;
                        InvoiceDetail.Cgstamount = model.CGSTAmount;
                        InvoiceDetail.Sgstper = model.SGSTPer;
                        InvoiceDetail.Sgstamount = model.SGSTAmount;
                        InvoiceDetail.Igstper = null;
                        InvoiceDetail.Igstamount = null;
                    }
                    else
                    {

                        InvoiceDetail.Cgstper = null;
                        InvoiceDetail.Cgstamount = null;
                        InvoiceDetail.Sgstper = null;
                        InvoiceDetail.Sgstamount = null;
                        InvoiceDetail.Igstper = model.IGSTPer;
                        InvoiceDetail.Igstamount = model.IGSTAmount;
                    }
                }

                dbContext.PurchaseInvoiceDetail.Add(InvoiceDetail);
            }
        }
        private void UpdateInvoiceDetail(PurchaseInvoiceModel masterModel)
        {
            foreach (PurchaseInvoiceDetailModel model in masterModel.PurchaseInvoiceDetails.Where(row => row.RowKey != 0))
            {
                PurchaseInvoiceDetail InvoiceDetail = dbContext.PurchaseInvoiceDetail.SingleOrDefault(row => row.RowKey == model.RowKey);
                InvoiceDetail.PurchaseInvoiceKey = masterModel.RowKey;
                InvoiceDetail.ExpenseTypeKey = model.ExpenseTypeKey;
                InvoiceDetail.PurchasedUnit = model.PurchasedUnit;
                InvoiceDetail.UnitOfMeasureKey = model.UnitOfMeasureKey;
                InvoiceDetail.Rate = model.ExclusiveRate;
                InvoiceDetail.RateWithGst = model.InclusiveRate;
                InvoiceDetail.Rate = model.ExclusiveRate;
                InvoiceDetail.RateWithGst = model.InclusiveRate;
                InvoiceDetail.Amount = model.ExclusiveAmount;
                InvoiceDetail.AmountWithGst = model.InclusiveAmount;
                InvoiceDetail.VehicleKey = model.VehicleKey;
                InvoiceDetail.Remarks = model.Remarks;
                if (masterModel.CompanyStateKey != null)
                {
                    if (masterModel.CompanyStateKey == masterModel.SupplierStateKey)
                    {
                        InvoiceDetail.Cgstper = model.CGSTPer;
                        InvoiceDetail.Cgstamount = model.CGSTAmount;
                        InvoiceDetail.Sgstper = model.SGSTPer;
                        InvoiceDetail.Sgstamount = model.SGSTAmount;
                        InvoiceDetail.Igstper = null;
                        InvoiceDetail.Igstamount = null;
                    }
                    else
                    {

                        InvoiceDetail.Cgstper = null;
                        InvoiceDetail.Cgstamount = null;
                        InvoiceDetail.Sgstper = null;
                        InvoiceDetail.Sgstamount = null;
                        InvoiceDetail.Igstper = model.IGSTPer;
                        InvoiceDetail.Igstamount = model.IGSTAmount;
                    }
                }

            }

        }
        private void GenerateVoucherNumber(PurchaseInvoiceModel model, PurchaseInvoice invoiceModel)
        {
            if (invoiceModel != null)
            {
                long MaxKey = dbContext.PurchaseInvoice.Where(row => row.CompanyKey == DbConstants.User.CompanyKey).Select(p => p.SerialNumber).DefaultIfEmpty().Max(); ;
                AutoNumberConfig config = dbContext.AutoNumberConfig.Where(row => (row.CompanyKey ?? DbConstants.User.CompanyKey) == DbConstants.User.CompanyKey && row.AutoNumberTypeKey == DbConstants.AutoNumberType.Voucher && row.IsActive && row.AutoNumberTypeKeyNavigation.IsActive).OrderByDescending(row => row.CompanyKey ?? 0).FirstOrDefault();

                string TripNumber = "";
                if (config != null)
                {
                    invoiceModel.SerialNumber = MaxKey > 0 ? MaxKey + 1 : (config.StartValue ?? 0) + (MaxKey + 1);
                    TripNumber = (invoiceModel.SerialNumber).ToString("D" + config.LeadZeros.ToString());
                    invoiceModel.VoucherNumber = (config.PrefixText ?? "") + TripNumber + (config.SufixText ?? "");
                }
                else
                {
                    invoiceModel.SerialNumber = MaxKey + 1;
                    invoiceModel.VoucherNumber = invoiceModel.SerialNumber.ToString();

                }
            }
        }
    }
}
