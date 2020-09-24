using Pros.RSM.Business.Models.ViewModels;
using Pros.RSM.Business.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using Pros.RSM.Data.DBContext;
using System.Linq;
using Pros.RSM.Business.Resources;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace Pros.RSM.Business.Services
{
    public class InvoiceMasterService : IInvoiceMasterService
    {
        private RSMContext dbContext;

        public InvoiceMasterService(RSMContext objDB)
        {
            this.dbContext = objDB;
        }
        public InvoiceModel CreateInvoice(InvoiceModel model)
        {
            InvoiceMaster Invoice = new InvoiceMaster();

            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    Int64 maxKey = dbContext.InvoiceMaster.Select(p => p.RowKey).DefaultIfEmpty().Max();
                    Invoice.RowKey = maxKey + 1;
                    Invoice.InvoiceDate = model.InvoiceDate ?? DateTimeUTC.Now;
                    Invoice.CustomerKey = model.CustomerKey;
                    List<long> TripKeys = model.InvoiceDetails.Select(row => row.TripKey).ToList();
                    List<Trip> Trips = dbContext.Trip.Where(row => TripKeys.Contains(row.RowKey)).ToList();
                    GenerateInvoice(model);

                    Invoice.InvoiceNumber = model.InvoiceNumber;

                    model.RowKey = Invoice.RowKey;

                    CreateInvoiceDetail(model);
                    dbContext.InvoiceMaster.Add(Invoice);
                    model.RowKey = Invoice.RowKey;



                    dbContext.SaveChanges();
                    transaction.Commit();

                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                    ActivityLog.CreateActivityLog(MenuConstants.Invoice, ActionConstants.Add, DbConstants.LogType.Info, model.RowKey, model.Message);

                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    model.ExceptionMessage = ex.GetBaseException().Message;
                    model.Message = ApplicationResources.FailedToSaveInvoice;
                    model.IsSuccessful = false;
                    ActivityLog.CreateActivityLog(MenuConstants.Invoice, ActionConstants.Add, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }
        public InvoiceModel UpdateInvoice(InvoiceModel model)
        {

            InvoiceMaster Invoice = new InvoiceMaster();

            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    Invoice = dbContext.InvoiceMaster.SingleOrDefault(row => row.RowKey == model.RowKey);
                    Invoice.InvoiceDate = model.InvoiceDate ?? DateTimeUTC.Now;
                    Invoice.CustomerKey = model.CustomerKey;
                    List<long> TripKeys = model.InvoiceDetails.Select(row => row.TripKey).ToList();
                    List<Trip> Trips = dbContext.Trip.Where(row => TripKeys.Contains(row.RowKey)).ToList();
                    Invoice.InvoiceNumber = model.InvoiceNumber;
                    UpdateInvoiceDetail(model);
                    CreateInvoiceDetail(model);

                    model.RowKey = Invoice.RowKey;



                    dbContext.SaveChanges();
                    transaction.Commit();

                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                    ActivityLog.CreateActivityLog(MenuConstants.Invoice, ActionConstants.Edit, DbConstants.LogType.Info, model.RowKey, model.Message);

                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    model.ExceptionMessage = ex.GetBaseException().Message;
                    model.Message = ApplicationResources.FailedToSaveInvoice;
                    model.IsSuccessful = false;
                    ActivityLog.CreateActivityLog(MenuConstants.Invoice, ActionConstants.Edit, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }

        public List<InvoiceModel> GetAllInvoice(InvoiceModel model)
        {
            try
            {
                var Take = model.PageSize;
                var Skip = (model.PageIndex - 1) * model.PageSize;


                IQueryable<InvoiceModel> lstExpense = dbContext.InvoiceMaster.Where(row => row.CompanyKey == DbConstants.User.CompanyKey && row.InvoiceNumber.Contains(model.InvoiceNumber ?? ""))
                        .Select(row => new InvoiceModel
                        {
                            RowKey = row.RowKey,
                            InvoiceDate = row.InvoiceDate,
                            CustomerKey = row.CustomerKey,
                            CustomerName = row.CustomerKeyNavigation.CustomerName,
                            InvoiceNumber = row.InvoiceNumber,
                            ItemCount = row.InvoiceDetail.Count
                        });
                if (model.CustomerKey != 0)
                {
                    lstExpense = lstExpense.Where(row => row.CustomerKey == model.CustomerKey);
                }

                if (model.SortBy != null)
                {
                    SortExpenses(lstExpense, model.SortBy, model.SortOrder);
                }
                model.TotalRecords = lstExpense.Count();
                return lstExpense.Skip(Skip).Take(Take).ToList();
            }
            catch (Exception ex)
            {
                return new List<InvoiceModel>();
            }
        }
        private IQueryable<InvoiceModel> SortExpenses(IQueryable<InvoiceModel> Query, string SortName, string SortOrder)
        {

            string command = SortOrder == "desc" ? "OrderByDescending" : "OrderBy";
            var type = typeof(InvoiceModel);
            var property = type.GetProperty(SortName);
            var parameter = Expression.Parameter(type, "p");
            var propertyAccess = Expression.MakeMemberAccess(parameter, property);
            var orderByExpression = Expression.Lambda(propertyAccess, parameter);
            var resultExpression = Expression.Call(typeof(Queryable), command, new Type[] { type, property.PropertyType },
                                          Query.Expression, Expression.Quote(orderByExpression));
            return Query.Provider.CreateQuery<InvoiceModel>(resultExpression);

        }

        public InvoiceModel GetInvoiceById(long? id)
        {
            try
            {

                InvoiceModel model = new InvoiceModel();


                model = dbContext.InvoiceMaster.Where(row => row.RowKey == id).Select(row => new InvoiceModel
                {
                    RowKey = row.RowKey,
                    CustomerKey = row.CustomerKey,
                    InvoiceDate = row.InvoiceDate,
                    InvoiceNumber = row.InvoiceNumber,
                    InvoiceDetails = row.InvoiceDetail.Select(x => new InvoiceDetailModel
                    {
                        RowKey = x.RowKey,
                        TripKey = x.TripKey,
                        TaxableAmount = x.TripKeyNavigation.RentTotal,
                        GSTAmount = (x.TripKeyNavigation.Cgstamount ?? 0) + (x.TripKeyNavigation.Sgstamount ?? 0) + (x.TripKeyNavigation.Igstamount ?? 0)
                    }).ToList()
                }).FirstOrDefault();

                if (model == null)
                {
                    model = new InvoiceModel();
                }
                if (model.InvoiceDetails.Count == 0)
                {
                    model.InvoiceDetails.Add(new InvoiceDetailModel());
                }
                return model;
            }
            catch (Exception ex)

            {
                ActivityLog.CreateActivityLog(MenuConstants.Invoice, ActionConstants.View, DbConstants.LogType.Error, id, ex.GetBaseException().Message);
                return new InvoiceModel();

            }
        }



        public InvoiceModel DeleteInvoice(InvoiceModel model)
        {
            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    InvoiceMaster InvoiceModel = dbContext.InvoiceMaster.SingleOrDefault(row => row.RowKey == model.RowKey);
                    List<InvoiceDetail> InvoiceDetails = dbContext.InvoiceDetail.Where(row => row.InvoiceKey == model.RowKey).ToList();
                    foreach (InvoiceDetail InvoiceDetail in InvoiceDetails)
                    {
                        Trip oldTrip = dbContext.Trip.SingleOrDefault(row => row.RowKey == InvoiceDetail.TripKey);
                        if (oldTrip != null)
                        {
                            oldTrip.InvoiceNumber = null;
                            oldTrip.SerialNumber = null;
                            oldTrip.InvoiceDate = null;
                        }

                        dbContext.InvoiceDetail.Remove(InvoiceDetail);
                    }
                    dbContext.InvoiceMaster.Remove(InvoiceModel);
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

                        //  ActivityLog.CreateActivityLog(MenuConstants.Invoice, ActionConstants.Delete, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                    }
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    model.Message = ApplicationResources.FailedToDeleteInvoice;
                    model.IsSuccessful = false;

                    //  ActivityLog.CreateActivityLog(MenuConstants.Invoice, ActionConstants.Delete, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }
        public InvoiceModel DeleteInvoiceDetail(InvoiceDetailModel model)
        {
            InvoiceModel objViewModel = new InvoiceModel();

            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    InvoiceDetail InvoiceDetail = dbContext.InvoiceDetail.SingleOrDefault(row => row.RowKey == model.RowKey);


                    Trip oldTrip = dbContext.Trip.SingleOrDefault(row => row.RowKey == InvoiceDetail.TripKey);
                    if (oldTrip != null)
                    {
                        oldTrip.InvoiceNumber = null;
                        oldTrip.SerialNumber = null;
                        oldTrip.InvoiceDate = null;
                    }

                    dbContext.InvoiceDetail.Remove(InvoiceDetail);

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

                        //  ActivityLog.CreateActivityLog(MenuConstants.Invoice, ActionConstants.Delete, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                    }
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    objViewModel.Message = ApplicationResources.FailedToDeleteInvoice;
                    objViewModel.IsSuccessful = false;

                    //  ActivityLog.CreateActivityLog(MenuConstants.Invoice, ActionConstants.Delete, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return objViewModel;
        }

        public InvoiceDetailModel GetTripDetailById(long id)
        {
            return dbContext.Trip.Where(row => row.RowKey == id).Select(row => new InvoiceDetailModel
            {
                TaxableAmount = row.RentAmount,
                GSTAmount = (row.Cgstamount ?? 0) + (row.Sgstamount ?? 0) + (row.Igstamount ?? 0)

            }).FirstOrDefault();
        }




        private void CreateInvoiceDetail(InvoiceModel masterModel)
        {
            Int64 maxKey = dbContext.InvoiceDetail.Select(p => p.RowKey).DefaultIfEmpty().Max();
            foreach (InvoiceDetailModel model in masterModel.InvoiceDetails.Where(row => row.RowKey == 0))
            {
                InvoiceDetail InvoiceDetail = new InvoiceDetail();

                InvoiceDetail.RowKey = ++maxKey;
                InvoiceDetail.InvoiceKey = masterModel.RowKey;
                InvoiceDetail.TripKey = model.TripKey;

                Trip trip = dbContext.Trip.SingleOrDefault(row => row.RowKey == model.TripKey);
                if (trip != null)
                {
                    trip.InvoiceNumber = masterModel.InvoiceNumber;
                    trip.SerialNumber = masterModel.SerialNumber;
                    trip.InvoiceDate = masterModel.InvoiceDate;
                }


                dbContext.InvoiceDetail.Add(InvoiceDetail);
            }
        }
        private void UpdateInvoiceDetail(InvoiceModel masterModel)
        {
            foreach (InvoiceDetailModel model in masterModel.InvoiceDetails.Where(row => row.RowKey != 0))
            {
                InvoiceDetail InvoiceDetail = dbContext.InvoiceDetail.SingleOrDefault(row => row.RowKey == model.RowKey);
                long OldTripKey = InvoiceDetail.TripKey;
                InvoiceDetail.TripKey = model.TripKey;
                Trip trip = dbContext.Trip.SingleOrDefault(row => row.RowKey == model.TripKey);
                if (trip != null)
                {
                    trip.InvoiceNumber = masterModel.InvoiceNumber;
                    trip.SerialNumber = masterModel.SerialNumber;
                    trip.InvoiceDate = masterModel.InvoiceDate;
                }
                //Trip oldTrip = dbContext.Trip.SingleOrDefault(row => row.RowKey == OldTripKey);
                //if (oldTrip != null)
                //{
                //    oldTrip.InvoiceNumber = null;
                //    oldTrip.SerialNumber = null;
                //    oldTrip.InvoiceDate = null;
                //}
            }

        }
        private void GenerateInvoice(InvoiceModel model)
        {
            var CompanyStateKey = dbContext.Company.Where(row => row.RowKey == DbConstants.User.CompanyKey).Select(row => row.StateKey).SingleOrDefault();

            string GSTNumber = dbContext.Customer.Where(row => row.RowKey == model.CustomerKey).Select(row => row.Gstinnumber).SingleOrDefault();
            if (model.InvoiceDetails.Count > 0)
            {
                bool IsB2B = (GSTNumber ?? "") != "";


                long MaxKey = dbContext.Trip.Where(row => row.CompanyKey == DbConstants.User.CompanyKey && (row.CustomerKeyNavigation.Gstinnumber) != null).Select(p => p.SerialNumber ?? 0).DefaultIfEmpty().Max();




                AutoNumberConfig config = dbContext.AutoNumberConfig.Where(row => (row.CompanyKey ?? DbConstants.User.CompanyKey) == DbConstants.User.CompanyKey && row.AutoNumberTypeKey == DbConstants.AutoNumberType.B2B && row.IsActive && row.AutoNumberTypeKeyNavigation.IsActive).OrderByDescending(row => row.CompanyKey ?? 0).FirstOrDefault();
                long SerialNumber = 0;
                string InvoiceNumber = "";
                if (config != null)
                {
                    SerialNumber = MaxKey > 0 ? MaxKey + 1 : (config.StartValue ?? 0) + (MaxKey + 1);
                    InvoiceNumber = SerialNumber.ToString("D" + config.LeadZeros.ToString());
                    InvoiceNumber = (config.PrefixText ?? "") + InvoiceNumber + (config.SufixText ?? "");
                }
                else
                {
                    SerialNumber = MaxKey + 1;
                    InvoiceNumber = SerialNumber.ToString();

                }
                model.InvoiceNumber = InvoiceNumber;
                model.SerialNumber = SerialNumber;

            }
        }
    }
}
