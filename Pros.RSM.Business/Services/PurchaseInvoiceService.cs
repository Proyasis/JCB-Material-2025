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
            throw new NotImplementedException();
        }

        public PurchaseInvoiceModel DeletePurchaseInvoiceDetail(PurchaseInvoiceDetailModel model)
        {
            throw new NotImplementedException();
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
                            SupplierName = row.SupplierKeyNavigation.SupplierName,
                            InvoiceNumber = row.InvoiceNumber,
                            ItemCount = row.PurchaseInvoiceDetail.Count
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
                    PurchaseInvoiceDetails = row.PurchaseInvoiceDetail.Select(x => new PurchaseInvoiceDetailModel
                    {
                        RowKey = x.RowKey,
                        ExpenseTypeKey = x.ExpenseTypeKey,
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
            }).FirstOrDefault();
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
            foreach (PurchaseInvoiceDetailModel model in masterModel.PurchaseInvoiceDetails.Where(row => row.RowKey != 0))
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
                long MaxKey = dbContext.Trip.Where(row => row.CompanyKey == DbConstants.User.CompanyKey).Select(p => p.TripSerialNumber ?? 0).DefaultIfEmpty().Max(); ;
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
