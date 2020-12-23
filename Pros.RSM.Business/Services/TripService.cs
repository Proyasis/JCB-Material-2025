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
    public class TripService : ITripService
    {
        private RSMContext dbContext;

        public TripService(RSMContext objDB)
        {
            this.dbContext = objDB;
        }

        public List<TripModel> GetAllTrip(TripModel model)
        {
            try
            {
                var Take = model.PageSize;
                var Skip = (model.PageIndex - 1) * model.PageSize;
                //IQueryable<TripModel> lstTrip = (from trip in dbContext.Trip.Where(row => row.CompanyKey == DbConstants.User.CompanyKey && (row.SiteKeyNavigation.SiteName.Contains(model.SiteName ?? "")
                //               || row.SiteKeyNavigation.SiteAddress.Contains(model.SiteName ?? "")
                //               || row.CustomerKeyNavigation.CustomerName.Contains(model.SiteName ?? "")
                //               || row.CustomerKeyNavigation.MobileNumber.Contains(model.SiteName ?? "")
                //               || row.OneTimeCustomerName.Contains(model.SiteName ?? "")
                //               || row.OneTimeCustomerAddress.Contains(model.SiteName ?? "")
                //                || row.OneTimeCustomerPhone.Contains(model.SiteName ?? "")))
                //                                 join driver in dbContext.StaffDetails on trip.DriverKey equals driver.RowKey into trip_driver
                //                                 from driver in trip_driver.DefaultIfEmpty()
                //                                 join cleaner in dbContext.StaffDetails on trip.CleanerKey equals cleaner.RowKey into trip_cleaner
                //                                 from cleaner in trip_cleaner.DefaultIfEmpty()
                //                                 select new TripModel
                //                                 {
                //                                     RowKey = trip.RowKey,
                //                                     //TripName = trip.TripName,
                //                                     TripDate = trip.TripDate,
                //                                     VehicleKey = trip.VehicleKey,
                //                                     DriverKey = trip.DriverKey,
                //                                     CleanerKey = trip.CleanerKey,
                //                                     CustomerTypeKey = trip.CustomerTypeKey,
                //                                     CustomerKey = trip.CustomerKey,
                //                                     CustomerName = trip.OneTimeCustomerName,
                //                                     CustomerPhone = trip.OneTimeCustomerPhone,
                //                                     CustomerAddress = trip.OneTimeCustomerAddress,
                //                                     SiteKey = trip.SiteKey,
                //                                     StartDate = trip.StartDate,
                //                                     EndDate = trip.EndDate,
                //                                     MeterStart = trip.MeterStart ?? 0,
                //                                     MeterEnd = trip.MeterEnd,
                //                                     OtherChargeKey = trip.OtherChargeKey,
                //                                     OtherChargeName = trip.OtherChargeKeyNavigation.OtherChargeCode,
                //                                     OtherChargeUnit = trip.RentUnit,
                //                                     RentAmount = trip.RentAmount,
                //                                     DueAmount = trip.DueAmount,
                //                                     AdditionalAmount = trip.AdditionalAmount,
                //                                     //AmountReceived = trip.CustomerReceipt.Select(x => x.AmountReceived).DefaultIfEmpty().Sum(),
                //                                     DriverBatta = trip.DriverBatta,
                //                                     CleanerBatta = trip.CleanerBatta,
                //                                     OtherCharges = trip.OtherCharges,
                //                                     Remarks = trip.Remarks,
                //                                     VehicleName = trip.VehicleKeyNavigation.VehicleName,
                //                                     DriverName = driver.StaffName,
                //                                     CleanerName = cleaner.StaffName,
                //                                     CustomerTypeName = trip.CustomerTypeKeyNavigation.CustomerTypeName,
                //                                     SiteName = trip.SiteKeyNavigation.SiteName,
                //                                     TripStatusKey = trip.TripStatusKey,
                //                                     TripStatusName = trip.TripStatusKeyNavigation.TripStatusName
                //                                 });
                //if ((new List<short> { DbConstants.Designation.Driver, DbConstants.Designation.Cleaner }).Contains(DbConstants.User.RoleKey))
                //{
                //    lstTrip = lstTrip.Where(row => row.DriverKey == DbConstants.User.StaffKey || row.CleanerKey == DbConstants.User.StaffKey);
                //}
                //model.NotStartedCount = lstTrip.Where(row => row.TripStatusKey == DbConstants.TripStatus.Pending).Count();
                //model.StartedCount = lstTrip.Where(row => row.TripStatusKey == DbConstants.TripStatus.Started).Count();
                //model.FinishedCount = lstTrip.Where(row => row.TripStatusKey == DbConstants.TripStatus.Finished).Count();

                //if (model.TripStatusKey != 0)
                //{
                //    lstTrip = lstTrip.Where(row => row.TripStatusKey == model.TripStatusKey);
                //}
                //if (model.SortBy != "")
                //{

                //    lstTrip = SortApplications(lstTrip, model.SortBy, model.SortOrder);

                //}

                List<TripModel> lstTrip = new List<TripModel>();
                DbParameter TotalCountParam = null;
                DbParameter StartedCountParam = null;
                DbParameter TodayCountParam = null;
                DbParameter TomorrowCountParam = null;
                DbParameter UpcomingCountParam = null;
                DbParameter PendingCountParam = null;
                DbParameter HistoryCountParam = null;

                string FromDate = model.FromDate != null ? model.FromDate.Value.ToString("yyyy-MM-dd") : null;
                string ToDate = model.ToDate != null ? model.ToDate.Value.ToString("yyyy-MM-dd") : null;
                dbContext.LoadStoredProc("dbo.spTripSelect")
                    .WithSqlParam("@CompanyKey", DbConstants.User.CompanyKey)
                    .WithSqlParam("@CustomerName", model.CustomerName.likeBoth())
                    .WithSqlParam("@VehicleKey", model.VehicleKey)
                    .WithSqlParam("@DriverKey", model.DriverKey)
                    .WithSqlParam("@CleanerKey", model.CleanerKey)
                    .WithSqlParam("@TripScheduleStatusKey", model.TripScheduleStatusKey)
                    .WithSqlParam("@FromDate", FromDate)
                    .WithSqlParam("@ToDate", ToDate)
                    .WithSqlParam("@IsDueOnly", model.IsDueOnly)
                    .WithSqlParam("@DateToday", DateTimeUTC.Now.ToString("yyyy-MM-dd"))
                    .WithSqlParam("@DateTomorrow", DateTimeUTC.Tomorrow.ToString("yyyy-MM-dd"))
                    .WithSqlParam("@startIndex", model.PageIndex)
                    .WithSqlParam("@pageSize", model.PageSize)
                    .WithSqlParam("@TotalCount", (dbParam) =>
{
    dbParam.Direction = System.Data.ParameterDirection.Output;
    dbParam.DbType = System.Data.DbType.Int64;
    TotalCountParam = dbParam;
})
.WithSqlParam("@StartedCount", (dbParam) =>
{
    dbParam.Direction = System.Data.ParameterDirection.Output;
    dbParam.DbType = System.Data.DbType.Int64;
    StartedCountParam = dbParam;
})
.WithSqlParam("@TodayCount", (dbParam) =>
{
    dbParam.Direction = System.Data.ParameterDirection.Output;
    dbParam.DbType = System.Data.DbType.Int64;
    TodayCountParam = dbParam;
})
.WithSqlParam("@TomorrowCount", (dbParam) =>
{
    dbParam.Direction = System.Data.ParameterDirection.Output;
    dbParam.DbType = System.Data.DbType.Int64;
    TomorrowCountParam = dbParam;
})
.WithSqlParam("@UpcomingCount", (dbParam) =>
{
    dbParam.Direction = System.Data.ParameterDirection.Output;
    dbParam.DbType = System.Data.DbType.Int64;
    UpcomingCountParam = dbParam;
})
.WithSqlParam("@PendingCount", (dbParam) =>
{
    dbParam.Direction = System.Data.ParameterDirection.Output;
    dbParam.DbType = System.Data.DbType.Int64;
    PendingCountParam = dbParam;
})
.WithSqlParam("@HistoryCount", (dbParam) =>
{
    dbParam.Direction = System.Data.ParameterDirection.Output;
    dbParam.DbType = System.Data.DbType.Int64;
    HistoryCountParam = dbParam;
})
.ExecuteStoredProc((handler) =>
       {
           lstTrip = handler.ReadToList<TripModel>() as List<TripModel>;
       });
                model.StartedCount = Convert.ToInt64((StartedCountParam.Value ?? 0));
                model.TodayCount = Convert.ToInt64((TodayCountParam.Value ?? 0));
                model.TomorrowCount = Convert.ToInt64((TomorrowCountParam.Value ?? 0));
                model.UpcomingCount = Convert.ToInt64((UpcomingCountParam.Value ?? 0));
                model.PendingCount = Convert.ToInt64((PendingCountParam.Value ?? 0));
                model.HistoryCount = Convert.ToInt64((HistoryCountParam.Value ?? 0));
                model.TotalRecords = Convert.ToInt64((TotalCountParam.Value ?? 0));

                return lstTrip;
            }
            catch (Exception)
            {
                return new List<TripModel>();
            }
        }
        private IQueryable<TripModel> SortTrips(IQueryable<TripModel> Query, string SortName, string SortOrder)
        {

            string command = SortOrder == "desc" ? "OrderByDescending" : "OrderBy";
            var type = typeof(TripModel);
            var property = type.GetProperty(SortName);
            var parameter = Expression.Parameter(type, "p");
            var propertyAccess = Expression.MakeMemberAccess(parameter, property);
            var orderByExpression = Expression.Lambda(propertyAccess, parameter);
            var resultExpression = Expression.Call(typeof(Queryable), command, new Type[] { type, property.PropertyType },
                                          Query.Expression, Expression.Quote(orderByExpression));
            return Query.Provider.CreateQuery<TripModel>(resultExpression);

        }

        public CustomerReceiptModel GetTripReceipts(long id)
        {
            CustomerReceiptModel model = new CustomerReceiptModel();
            model.TripReceipts = dbContext.TripReceipt.Where(row => row.TripKey == id)
                                     .Select(row => new TripReceiptModel
                                     {
                                         RowKey = row.ReceiptKey ?? 0,
                                         ReceiptDate = row.ReceiptDate,
                                         TripKey = row.TripKey,
                                         AmountReceived = row.ReceivedAmount != (row.ReceiptKeyNavigation.AmountReceived - (row.ReceiptKeyNavigation.AdvanceAmount ?? 0)) ? row.ReceivedAmount : row.ReceiptKeyNavigation.AmountReceived,
                                         IsReadOnly = row.ReceiptKeyNavigation.Trip.Any(),
                                         IsEditDisabled = row.ReceiptKeyNavigation.CustomerRepaymentAdvanceKeyNavigation.Any() || row.ReceiptKeyNavigation.DailyCollectionDetail.Any()
                                     }).ToList();

            return model;
        }

        public TripModel GetTripById(long id)
        {
            try
            {
                var Trip = (from trip in dbContext.Trip.Where(row => row.RowKey == id)
                            select new TripModel
                            {
                                RowKey = trip.RowKey,
                                //TripName = trip.TripName,
                                TripNumber = trip.TripNumber,
                                TripDate = trip.TripDate,
                                InvoiceDate = trip.InvoiceDate,
                                InvoiceNumber = trip.InvoiceNumber,
                                VehicleTypeKey = trip.VehicleKeyNavigation.VehicleTypeKey,
                                //VehicleSubTypeKey = trip.VehicleKeyNavigation.VehicleSubTypeKey,
                                VehicleKey = trip.VehicleKey,
                                DriverKey = trip.DriverKey,
                                DriverName = trip.DriverKeyNavigation.StaffName,
                                CleanerKey = trip.CleanerKey,
                                CleanerName = trip.CleanerKeyNavigation.StaffName,
                                CustomerTypeKey = trip.CustomerTypeKey,
                                CustomerKey = trip.CustomerKey,
                                CustomerName = trip.CustomerKey != null ? trip.CustomerKeyNavigation.CustomerName : trip.OneTimeCustomerName,
                                CustomerPhone = trip.CustomerKey != null ? trip.CustomerKeyNavigation.MobileNumber : trip.OneTimeCustomerPhone,
                                CustomerAddress = trip.CustomerKey != null ? trip.CustomerKeyNavigation.ContactAddress : trip.OneTimeCustomerAddress,
                                CustomerStateKey = trip.CustomerKey != null ? trip.CustomerKeyNavigation.StateKey : trip.OneTimeCustomerStateKey,
                                GSTINNumber = trip.CustomerKey != null ? trip.CustomerKeyNavigation.Gstinnumber : trip.OneTimeCustomerGstinnumber,
                                CustomerOldBalance = trip.ReceiptKeyNavigation.CustomerOldBalance,
                                SiteKey = trip.SiteKey,
                                SiteName = trip.SiteKey != null ? trip.SiteKeyNavigation.SiteName : trip.OneTimeCustomerSiteName,
                                SiteAddress = trip.SiteKeyNavigation.SiteAddress,
                                StartDate = trip.StartDate,
                                EndDate = trip.EndDate,
                                MeterStart = trip.MeterStart ?? 0,
                                MeterEnd = trip.MeterEnd,
                                RentTypeKey = trip.RentTypeKey,
                                RentTypeUnit = trip.RentUnit,
                                RentAmount = trip.RentAmount,
                                RentWithGSTAmount = trip.RentWithGst,
                                RentTotal = trip.RentTotal,
                                RentWithGSTTotal = trip.RentWithGsttotal,
                                SGSTPer = trip.Sgstper,
                                SGSTAmount = trip.Sgstamount,
                                CGSTPer = trip.Cgstper,
                                CGSTAmount = trip.Cgstamount,
                                IGSTPer = trip.Igstper,
                                IGSTAmount = trip.Igstamount,
                                CessPer = trip.CessPer,
                                CessAmount = trip.CessAmount,
                                TaxRateTypeKey = trip.TaxRateTypeKey ?? 0,
                                AdditionalAmount = trip.AdditionalAmount,
                                TotalAmount = trip.TotalAmount,
                                RoundOff = trip.RoundOff,
                                DueAmount = trip.DueAmount,
                                IsBattaIncluded = trip.IsBattaIncluded ?? false,
                                DriverBatta = trip.DriverBatta,
                                DriverBattaUnit = trip.DriverBattaUnit,
                                DriverBattaTypeKey = trip.DriverBattaTypeKey,
                                CleanerBatta = trip.CleanerBatta,
                                CleanerBattaUnit = trip.CleanerBattaUnit,
                                CleanerBattaTypeKey = trip.CleanerBattaTypeKey,
                                IsAllocated = trip.IsAllocated ?? true,
                                GSTMasterKey=trip.GstmasterKey,
                                //IsDriverBattaClear = trip.IsDriverBattaClear ?? false,
                                //IsCleanerBattaClear = trip.IsCleanerBattaClear ?? false,
                                TotalReceived = trip.TripReceipt.Where(x => x.ReceiptKey != trip.ReceiptKey).Select(x => x.ReceivedAmount).DefaultIfEmpty().Sum(),
                                OtherCharges = trip.TripOtherCharge.Select(x => new TripOtherChargeModel
                                {
                                    RowKey = x.RowKey,
                                    OtherChargeKey = x.OtherChargeKey,
                                    OtherChargeAmount = x.Amount
                                }).ToList(),
                                TripExpenses = trip.Expense.Select(x => new ExpenseModel
                                {

                                    RowKey = x.RowKey,
                                    TripKey = x.TripKey,
                                    ExpenseDate = x.ExpenseDate,
                                    ExpenseTypeKey = x.ExpenseTypeKey,
                                    SpentByStaffKey = x.SpentByStaffKey,
                                    IsSpentByStaff = x.IsSpentByStaff ?? false,
                                    IsVehicleExpense = x.ExpenseTypeKeyNavigation.IsVehicleExpense,
                                    VehicleKey = x.VehicleKey,
                                    Amount = x.Amount,
                                    Remarks = x.Remarks,
                                    IsReimbursed = x.StaffReimbursement.Any()
                                }).ToList(),
                                Remarks = trip.Remarks,
                                TripStatusKey = trip.TripStatusKey,
                                AmountReceived = trip.ReceiptKeyNavigation.AmountReceived,
                                AmountCreatedBy = trip.ReceiptKeyNavigation.CreatedBy,
                                Discount = trip.Discount,
                                ShowMeterReading = trip.VehicleKeyNavigation.VehicleTypeKeyNavigation.ShowMeterReading,
                                IsAmountDisabled = trip.ReceiptKeyNavigation.DailyCollectionDetail.Any(),
                                ReceiptKey = trip.ReceiptKey
                            }).FirstOrDefault();
                if (Trip == null)
                {
                    Trip = dbContext.Company.Where(row => row.RowKey == DbConstants.User.CompanyKey).Select(row => new TripModel
                    {
                        TripStatusKey = DbConstants.TripStatus.Pending,
                        CompanyStateKey = row.StateKey,
                        CustomerStateKey = row.StateKey,
                        CompanyGSTIN = row.Gstinnumber

                    }).SingleOrDefault();
                    Trip.CustomerTypeKey = DbConstants.CustomerType.OneTime;
                }
                Trip.CompanyStateKey = Trip.CompanyStateKey == null ? dbContext.Company.Where(row => row.RowKey == DbConstants.User.CompanyKey).Select(row => row.StateKey).SingleOrDefault() : Trip.CompanyStateKey;
                Trip.CompanyGSTIN = Trip.CompanyGSTIN == null ? dbContext.Company.Where(row => row.RowKey == DbConstants.User.CompanyKey).Select(row => row.Gstinnumber).SingleOrDefault() : Trip.CompanyGSTIN;

                Trip.StartDate = Trip.RowKey != 0 && Trip.TripStatusKey == DbConstants.TripStatus.Pending && Trip.StartDate == null ? (Trip.TripDate != null ? Trip.TripDate.Value.Date.Add(DateTimeUTC.Now.TimeOfDay) : DateTimeUTC.Now) : Trip.StartDate;
                Trip.EndDate = Trip.RowKey != 0 && Trip.TripStatusKey == DbConstants.TripStatus.Started && Trip.EndDate == null ? DateTimeUTC.Now : Trip.EndDate;

                if (Trip.OtherCharges.Count == 0)
                {
                    Trip.OtherCharges.Add(new TripOtherChargeModel());
                }
                if (Trip.TripExpenses.Count == 0)
                {
                    Trip.TripExpenses.Add(new ExpenseModel
                    {
                        ExpenseDate = (Trip.EndDate ?? Trip.StartDate) ?? Trip.TripDate
                    });
                }
                return Trip;
            }
            catch (Exception)
            {
                return new TripModel();
            }
        }

        public TripModel CreateTrip(TripModel model)
        {

            Trip trip = new Trip();

            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    Int64 maxKey = dbContext.Trip.Select(p => p.RowKey).DefaultIfEmpty().Max();
                    trip.RowKey = ++maxKey;
                    //trip.TripName = model.TripName;
                    trip.TripDate = model.TripDate;
                    trip.VehicleKey = model.VehicleKey;
                    trip.DriverKey = model.DriverKey;
                    trip.CleanerKey = model.CleanerKey;
                    trip.CustomerTypeKey = model.CustomerTypeKey;

                    trip.StartDate = model.StartDate;
                    trip.EndDate = model.EndDate;
                    trip.MeterStart = model.MeterStart;
                    trip.MeterEnd = model.MeterEnd;
                    trip.RentTypeKey = model.RentTypeKey;
                    trip.RentUnit = model.RentTypeUnit;
                    trip.RentAmount = model.RentAmount;
                    trip.RentWithGst = model.RentWithGSTAmount;
                    trip.RentTotal = model.RentTotal;
                    trip.RentWithGsttotal = model.RentWithGSTTotal;
                    trip.AdditionalAmount = model.AdditionalAmount;
                    trip.DriverBatta = model.DriverBatta;
                    trip.DriverBattaUnit = model.DriverBattaUnit;
                    trip.DriverBattaTypeKey = model.DriverBattaTypeKey;
                    trip.CleanerBatta = model.CleanerBatta;
                    trip.CleanerBattaUnit = model.CleanerBattaUnit;
                    trip.CleanerBattaTypeKey = model.CleanerBattaTypeKey;
                    //trip.OtherCharges = model.OtherCharges;
                    trip.TotalAmount = model.TotalAmount;
                    trip.DueAmount = model.DueAmount;
                    trip.RoundOff = model.RoundOff;
                    trip.Remarks = model.Remarks;
                    trip.Discount = model.Discount;
                    trip.TaxRateTypeKey = model.TaxRateTypeKey;
                    trip.IsDriverBattaClear = false;
                    trip.IsCleanerBattaClear = false;
                    trip.IsBattaIncluded = model.IsBattaIncluded;
                    trip.IsAllocated = model.IsAllocated;
                    trip.GstmasterKey = model.GSTMasterKey;
                    if (model.CompanyStateKey != null)
                    {
                        if (model.CompanyStateKey == model.CustomerStateKey)
                        {
                            trip.Cgstper = model.CGSTPer;
                            trip.Cgstamount = model.CGSTAmount;
                            trip.Sgstper = model.SGSTPer;
                            trip.Sgstamount = model.SGSTAmount;
                            trip.CessPer = model.CessPer;
                            trip.CessAmount = model.CessAmount;
                            trip.Igstper = null;
                            trip.Igstamount = null;
                        }
                        else
                        {

                            trip.Cgstper = null;
                            trip.Cgstamount = null;
                            trip.Sgstper = null;
                            trip.Sgstamount = null;
                            trip.CessPer = null;
                            trip.CessAmount = null;
                            trip.Igstper = model.IGSTPer;
                            trip.Igstamount = model.IGSTAmount;
                        }
                    }
                    trip.TripStatusKey = model.TripStatusKey;
                    if (trip.CustomerTypeKey == DbConstants.CustomerType.OneTime)
                    {
                        trip.OneTimeCustomerName = model.CustomerName;
                        trip.OneTimeCustomerPhone = model.CustomerPhone;
                        trip.OneTimeCustomerAddress = model.CustomerAddress;
                        trip.OneTimeCustomerGstinnumber = model.GSTINNumber;
                        trip.OneTimeCustomerStateKey = model.CustomerStateKey;
                        trip.OneTimeCustomerSiteName = model.SiteName;
                        trip.CustomerKey = null;
                        trip.SiteKey = null;
                    }
                    else
                    {
                        if (model.CustomerKey == null)
                        {
                            CreateCustomer(model);
                        }
                        if (model.SiteKey == null)
                        {
                            CreateSite(model);
                        }
                        trip.CustomerKey = model.CustomerKey;
                        trip.SiteKey = model.SiteKey;
                    }


                    CreateOtherCharge(model.OtherCharges.Where(row => row.RowKey == 0 && row.OtherChargeKey != null).ToList(), trip.RowKey);
                    CreateTripExpense(model.TripExpenses.Where(row => row.RowKey == 0 && row.ExpenseTypeKey != 0).ToList(), trip.RowKey);
                    GenerateTripNumber(model, trip);
                    if ((model.AmountReceived ?? 0) > 0 || (model.Discount ?? 0) > 0)
                    {
                        CustomerReceiptModel receiptModel = new CustomerReceiptModel();
                        receiptModel.CustomerKey = trip.CustomerKey;
                        receiptModel.Discount = model.Discount;
                        receiptModel.DueAmount = model.DueAmount;
                        receiptModel.ReceiptDate = trip.TripDate.Value.Date > DateTimeUTC.Now.Date ? DateTimeUTC.Now : trip.TripDate;
                        receiptModel.AmountReceived = model.AmountReceived;
                        receiptModel.BalanceAmount = (model.DueAmount ?? 0) - (model.AmountReceived ?? 0);
                        if (receiptModel.BalanceAmount < 0)
                        {
                            receiptModel.AdvanceAmount = Math.Abs(receiptModel.BalanceAmount ?? 0);
                            receiptModel.BalanceAmount = 0;
                        }
                        receiptModel.Remarks = trip.TripNumber;
                        trip.ReceiptKey = CreatePayment(receiptModel, trip.RowKey);

                    }

                    dbContext.Trip.Add(trip);
                    dbContext.SaveChanges();
                    transaction.Commit();
                    model.RowKey = trip.RowKey;
                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                    ActivityLog.CreateActivityLog(MenuConstants.Trip, ActionConstants.Add, DbConstants.LogType.Info, model.RowKey, model.Message);

                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    model.ExceptionMessage = ex.GetBaseException().Message;
                    model.Message = ApplicationResources.FailedToSaveTrip;
                    model.IsSuccessful = false;
                    ActivityLog.CreateActivityLog(MenuConstants.Trip, ActionConstants.Add, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }

        public TripModel UpdateTrip(TripModel model)
        {

            Trip trip = new Trip();

            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    trip = dbContext.Trip.SingleOrDefault(row => row.RowKey == model.RowKey);
                    //trip.TripName = model.TripName;
                    var OldTaxRateTypeKey = trip.TaxRateTypeKey;
                    var OldCustomerTypeKey = trip.CustomerTypeKey;
                    trip.TripDate = model.TripDate;
                    trip.VehicleKey = model.VehicleKey;
                    trip.DriverKey = model.DriverKey;
                    trip.CleanerKey = model.CleanerKey;
                    trip.CustomerTypeKey = model.CustomerTypeKey;
                    trip.CustomerKey = model.CustomerKey;
                    trip.SiteKey = model.SiteKey;
                    trip.StartDate = model.StartDate;
                    trip.EndDate = model.EndDate;
                    trip.MeterStart = model.MeterStart;
                    trip.MeterEnd = model.MeterEnd;
                    trip.RentTypeKey = model.RentTypeKey;
                    trip.RentUnit = model.RentTypeUnit;
                    trip.RentAmount = model.RentAmount;
                    trip.RentWithGst = model.RentWithGSTAmount;
                    trip.RentTotal = model.RentTotal;
                    trip.RentWithGsttotal = model.RentWithGSTTotal;
                    trip.AdditionalAmount = model.AdditionalAmount;
                    trip.DriverBatta = model.DriverBatta;
                    trip.DriverBattaUnit = model.DriverBattaUnit;
                    trip.DriverBattaTypeKey = model.DriverBattaTypeKey;
                    trip.CleanerBatta = model.CleanerBatta;
                    trip.CleanerBattaUnit = model.CleanerBattaUnit;
                    trip.CleanerBattaTypeKey = model.CleanerBattaTypeKey;
                    //trip.OtherCharges = model.OtherCharges;
                    trip.TotalAmount = model.TotalAmount;
                    trip.DueAmount = model.DueAmount;
                    trip.Discount = model.Discount;
                    trip.RoundOff = model.RoundOff;
                    var OldDiscount = trip.Discount;
                    trip.Discount = model.Discount;
                    trip.Remarks = model.Remarks;
                    trip.TaxRateTypeKey = model.TaxRateTypeKey;
                    trip.IsDriverBattaClear = false;
                    trip.IsCleanerBattaClear = false;
                    trip.IsBattaIncluded = model.IsBattaIncluded;
                    trip.GstmasterKey = model.GSTMasterKey;
                    if (model.CompanyStateKey != null)
                    {
                        if (model.CompanyStateKey == model.CustomerStateKey)
                        {
                            trip.Cgstper = model.CGSTPer;
                            trip.Cgstamount = model.CGSTAmount;
                            trip.Sgstper = model.SGSTPer;
                            trip.Sgstamount = model.SGSTAmount;
                            trip.CessPer = model.CessPer;
                            trip.CessAmount = model.CessAmount;
                            trip.Igstper = null;
                            trip.Igstamount = null;
                        }
                        else
                        {

                            trip.Cgstper = null;
                            trip.Cgstamount = null;
                            trip.Sgstper = null;
                            trip.Sgstamount = null;
                            trip.CessPer = null;
                            trip.CessAmount = null;
                            trip.Igstper = model.IGSTPer;
                            trip.Igstamount = model.IGSTAmount;
                        }
                    }
                    if (trip.CustomerTypeKey == DbConstants.CustomerType.OneTime)
                    {
                        trip.OneTimeCustomerName = model.CustomerName;
                        trip.OneTimeCustomerPhone = model.CustomerPhone;
                        trip.OneTimeCustomerAddress = model.CustomerAddress;
                        trip.OneTimeCustomerGstinnumber = model.GSTINNumber;
                        trip.OneTimeCustomerStateKey = model.CustomerStateKey;
                        trip.OneTimeCustomerSiteName = model.SiteName;
                        trip.CustomerKey = null;
                        trip.SiteKey = null;
                    }
                    else
                    {
                        if (model.CustomerKey == null)
                        {
                            CreateCustomer(model);
                        }
                        if (model.SiteKey == null)
                        {
                            CreateSite(model);
                        }
                        trip.CustomerKey = model.CustomerKey;
                        trip.SiteKey = model.SiteKey;
                    }
                    if (OldCustomerTypeKey != trip.CustomerTypeKey)
                    {
                        List<CustomerReceipt> tripReceipts = dbContext.TripReceipt.Where(x => x.TripKey == trip.RowKey).Select(x => x.ReceiptKeyNavigation).ToList();
                        tripReceipts.ForEach(tripReceipt => tripReceipt.CustomerKey = trip.CustomerKey);
                    }

                    UpdateOtherCharge(model.OtherCharges.Where(row => row.RowKey != 0 && row.OtherChargeKey != null).ToList());
                    CreateOtherCharge(model.OtherCharges.Where(row => row.RowKey == 0 && row.OtherChargeKey != null).ToList(), trip.RowKey);

                    UpdateTripExpense(model.TripExpenses.Where(row => row.RowKey != 0 && row.ExpenseTypeKey != 0).ToList());
                    CreateTripExpense(model.TripExpenses.Where(row => row.RowKey == 0 && row.ExpenseTypeKey != 0).ToList(), trip.RowKey);


                    if ((model.GSTINNumber ?? "") == "" && (model.CompanyGSTIN ?? "") != "" && model.TaxRateTypeKey != DbConstants.TaxRateType.NoTax && OldTaxRateTypeKey == DbConstants.TaxRateType.NoTax)
                    {
                        model.InvoiceDate = DateTimeUTC.Now;
                        GenerateInvoice(model, trip);
                    }
                    else if (model.TaxRateTypeKey == DbConstants.TaxRateType.NoTax)
                    {
                        trip.InvoiceDate = null;
                        trip.InvoiceNumber = null;
                    }
                    if ((model.AmountReceived ?? 0) > 0 || (model.Discount ?? 0) > 0)
                    {
                        CustomerReceiptModel receiptModel = new CustomerReceiptModel();
                        receiptModel.RowKey = trip.ReceiptKey ?? 0;
                        receiptModel.CustomerKey = trip.CustomerKey;
                        receiptModel.Discount = model.Discount;
                        receiptModel.ReceiptDate = trip.TripDate.Value.Date > DateTimeUTC.Now.Date ? DateTimeUTC.Now : trip.TripDate;

                        receiptModel.DueAmount = model.IsAllocated == false ? model.DueAmount ?? 0 : 0;
                        receiptModel.AmountReceived = model.AmountReceived;
                        receiptModel.BalanceAmount = (model.DueAmount ?? 0) - ((model.TotalReceived ?? 0) + (model.AmountReceived ?? 0));
                        if (receiptModel.BalanceAmount < 0)
                        {
                            receiptModel.AdvanceAmount = Math.Abs(receiptModel.BalanceAmount ?? 0);
                            receiptModel.BalanceAmount = 0;
                        }
                        receiptModel.Remarks = trip.TripNumber;
                        trip.ReceiptKey = UpdatePayment(receiptModel, trip.RowKey);


                    }
                    else
                    {
                        CustomerReceipt receiptModel = dbContext.CustomerReceipt.SingleOrDefault(row => row.RowKey == trip.ReceiptKey);
                        if (receiptModel != null)
                        {
                            trip.ReceiptKey = null;
                            dbContext.TripReceipt.RemoveRange(dbContext.TripReceipt.Where(x => x.ReceiptKey == receiptModel.RowKey));
                            dbContext.CustomerReceipt.Remove(receiptModel);
                        }
                    }
                    dbContext.SaveChanges();
                    transaction.Commit();

                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                    ActivityLog.CreateActivityLog(MenuConstants.Trip, ActionConstants.Add, DbConstants.LogType.Info, model.RowKey, model.Message);
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    model.ExceptionMessage = ex.GetBaseException().Message;
                    model.Message = ApplicationResources.FailedToSaveTrip;
                    model.IsSuccessful = false;
                    ActivityLog.CreateActivityLog(MenuConstants.Trip, ActionConstants.Add, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }
        public TripModel DeleteTrip(TripModel model)
        {
            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    Trip TripModel = dbContext.Trip.SingleOrDefault(row => row.RowKey == model.RowKey);
                    dbContext.TripOtherCharge.RemoveRange(dbContext.TripOtherCharge.Where(row => row.TripKey == TripModel.RowKey).ToList());
                    dbContext.Expense.RemoveRange(dbContext.Expense.Where(row => row.TripKey == TripModel.RowKey).ToList());

                    CustomerReceipt receiptModel = dbContext.CustomerReceipt.SingleOrDefault(row => row.RowKey == TripModel.ReceiptKey);
                    if (receiptModel != null)
                    {
                        dbContext.TripReceipt.RemoveRange(dbContext.TripReceipt.Where(x => x.ReceiptKey == receiptModel.RowKey));
                        dbContext.StaffBattaPayment.RemoveRange(dbContext.StaffBattaPayment.Where(x => x.ReceiptKey == receiptModel.RowKey));
                        dbContext.CustomerRepayment.RemoveRange(dbContext.CustomerRepayment.Where(x => x.ReceiptKey == receiptModel.RowKey));
                        dbContext.CustomerReceipt.Remove(receiptModel);
                    }

                    dbContext.Trip.Remove(TripModel);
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
                        model.Message = ApplicationResources.CantDeleteTrip;
                        model.IsSuccessful = false;

                        //  ActivityLog.CreateActivityLog(MenuConstants.Expense, ActionConstants.Delete, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                    }
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    model.Message = ApplicationResources.FailedToDeleteTrip;
                    model.IsSuccessful = false;

                    //  ActivityLog.CreateActivityLog(MenuConstants.Expense, ActionConstants.Delete, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }
        public TripModel StartTrip(TripModel model)
        {

            Trip trip = new Trip();

            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    trip = dbContext.Trip.SingleOrDefault(row => row.RowKey == model.RowKey);

                    trip.MeterStart = model.MeterStart;
                    trip.StartDate = model.StartDate;
                    trip.RentTypeKey = model.RentTypeKey;
                    trip.TripStatusKey = DbConstants.TripStatus.Started;
                    dbContext.SaveChanges();
                    transaction.Commit();

                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                    ActivityLog.CreateActivityLog(MenuConstants.Trip, ActionConstants.Add, DbConstants.LogType.Info, model.RowKey, model.Message);
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    model.ExceptionMessage = ex.GetBaseException().Message;
                    model.Message = ApplicationResources.FailedToSaveTrip;
                    model.IsSuccessful = false;
                    ActivityLog.CreateActivityLog(MenuConstants.Trip, ActionConstants.Add, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }
        public TripModel FinishTrip(TripModel model)
        {

            Trip trip = new Trip();

            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    trip = dbContext.Trip.SingleOrDefault(row => row.RowKey == model.RowKey);

                    trip.EndDate = model.EndDate;
                    trip.MeterEnd = model.MeterEnd;
                    trip.RentTypeKey = model.RentTypeKey;
                    trip.RentUnit = model.RentTypeUnit;
                    trip.RentAmount = model.RentAmount;
                    trip.RentWithGst = model.RentWithGSTAmount;
                    trip.RentTotal = model.RentTotal;
                    trip.RentWithGsttotal = model.RentWithGSTTotal;
                    trip.AdditionalAmount = model.AdditionalAmount;
                    trip.DriverBatta = model.DriverBatta;
                    trip.DriverBattaUnit = model.DriverBattaUnit;
                    trip.DriverBattaTypeKey = model.DriverBattaTypeKey;
                    trip.CleanerBatta = model.CleanerBatta;
                    trip.CleanerBattaUnit = model.CleanerBattaUnit;
                    trip.CleanerBattaTypeKey = model.CleanerBattaTypeKey;
                    //trip.OtherCharges = model.OtherCharges;
                    trip.TotalAmount = model.TotalAmount;
                    trip.DueAmount = model.DueAmount;
                    trip.Discount = model.Discount;
                    trip.RoundOff = model.RoundOff;
                    trip.Discount = model.Discount;
                    trip.Remarks = model.Remarks;
                    trip.TaxRateTypeKey = model.TaxRateTypeKey;
                    trip.IsDriverBattaClear = false;
                    trip.IsCleanerBattaClear = false;
                    trip.IsBattaIncluded = model.IsBattaIncluded;
                    if (model.CompanyStateKey != null)
                    {
                        if (model.CompanyStateKey == model.CompanyStateKey)
                        {
                            trip.Cgstper = model.CGSTPer;
                            trip.Cgstamount = model.CGSTAmount;
                            trip.Sgstper = model.SGSTPer;
                            trip.Sgstamount = model.SGSTAmount;
                            trip.CessPer = model.CessPer;
                            trip.CessAmount = model.CessAmount;
                            trip.Igstper = null;
                            trip.Igstamount = null;
                        }
                        else
                        {

                            trip.Cgstper = null;
                            trip.Cgstamount = null;
                            trip.Sgstper = null;
                            trip.Sgstamount = null;
                            trip.CessPer = null;
                            trip.CessAmount = null;
                            trip.Igstper = model.IGSTPer;
                            trip.Igstamount = model.IGSTAmount;
                        }
                    }
                    trip.TripStatusKey = DbConstants.TripStatus.Finished;
                    UpdateOtherCharge(model.OtherCharges.Where(row => row.RowKey != 0 && row.OtherChargeKey != null).ToList());
                    CreateOtherCharge(model.OtherCharges.Where(row => row.RowKey == 0 && row.OtherChargeKey != null).ToList(), trip.RowKey);
                    UpdateTripExpense(model.TripExpenses.Where(row => row.RowKey != 0 && row.ExpenseTypeKey != 0).ToList());
                    CreateTripExpense(model.TripExpenses.Where(row => row.RowKey == 0 && row.ExpenseTypeKey != 0).ToList(), trip.RowKey);

                    if ((model.AmountReceived ?? 0) > 0 || (model.Discount ?? 0) > 0)
                    {
                        CustomerReceiptModel receiptModel = new CustomerReceiptModel();
                        receiptModel.RowKey = trip.ReceiptKey ?? 0;
                        receiptModel.CustomerKey = trip.CustomerKey;
                        receiptModel.Discount = model.Discount;
                        receiptModel.ReceiptDate = model.EndDate;
                        receiptModel.DueAmount = model.DueAmount;
                        receiptModel.AmountReceived = model.AmountReceived;
                        receiptModel.BalanceAmount = (model.DueAmount ?? 0) - ((model.TotalReceived ?? 0) + (model.AmountReceived ?? 0));
                        if (receiptModel.BalanceAmount < 0)
                        {
                            receiptModel.AdvanceAmount = Math.Abs(receiptModel.BalanceAmount ?? 0);
                            receiptModel.BalanceAmount = 0;
                        }
                        receiptModel.Remarks = trip.TripNumber;
                        receiptModel.RowKey = CreatePayment(receiptModel, trip.RowKey);
                        if (trip.ReceiptKey != null)
                        {
                            receiptModel.AmountReceived = dbContext.CustomerReceipt.Where(x => x.RowKey == trip.ReceiptKey).Select(x => x.AmountReceived).FirstOrDefault();
                            CreateCustomerRepayment(receiptModel, trip.ReceiptKey ?? 0);
                        }
                        if ((new List<short> { DbConstants.Designation.Driver, DbConstants.Designation.Operator, DbConstants.Designation.Cleaner }).Contains(DbConstants.User.DesignationKey))
                        {
                            StaffPaymentModel staffModel = new StaffPaymentModel();
                            staffModel = CalculateStaffBatta(trip, receiptModel);
                            staffModel.RowKey = receiptModel.RowKey;
                            staffModel.PaymentDate = receiptModel.ReceiptDate;
                            UpdateStaffBatta(staffModel);
                        }
                    }
                    else if (trip.ReceiptKey != null)
                    {
                        CustomerReceipt customerReceipt = dbContext.CustomerReceipt.SingleOrDefault(x => x.RowKey == trip.ReceiptKey);
                        if (customerReceipt != null)
                        {
                            CustomerReceiptModel receiptModel = new CustomerReceiptModel();
                            receiptModel.RowKey = trip.ReceiptKey ?? 0;
                            receiptModel.CustomerKey = trip.CustomerKey;
                            receiptModel.Discount = model.Discount;
                            receiptModel.ReceiptDate = model.EndDate;
                            receiptModel.DueAmount = (model.DueAmount ?? 0) - (dbContext.TripReceipt.Any(x => x.TripKey == trip.RowKey && x.ReceiptKey != trip.ReceiptKey) ? dbContext.TripReceipt.Where(x => x.TripKey == trip.RowKey).Select(x => (x.Discount ?? 0) + x.ReceivedAmount).DefaultIfEmpty().Sum() : 0);
                            receiptModel.AmountReceived = customerReceipt.AmountReceived;
                            receiptModel.BalanceAmount = (model.DueAmount ?? 0) - (customerReceipt.TripReceipt.Select(x => x.Discount ?? 0).DefaultIfEmpty().Sum()) - (customerReceipt.AmountReceived);
                            if (receiptModel.BalanceAmount < 0)
                            {
                                receiptModel.AdvanceAmount = Math.Abs(receiptModel.BalanceAmount ?? 0);
                                receiptModel.BalanceAmount = 0;
                            }

                            UpdatePayment(receiptModel, trip.RowKey);

                        }

                    }

                    if ((model.GSTINNumber ?? "") == "" && (model.CompanyGSTIN ?? "") != "" && model.TaxRateTypeKey != DbConstants.TaxRateType.NoTax)
                    {
                        model.InvoiceDate = DateTimeUTC.Now;
                        GenerateInvoice(model, trip);
                    }
                    dbContext.SaveChanges();
                    transaction.Commit();

                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                    ActivityLog.CreateActivityLog(MenuConstants.Trip, ActionConstants.Add, DbConstants.LogType.Info, model.RowKey, model.Message);
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    model.ExceptionMessage = ex.GetBaseException().Message;
                    model.Message = ApplicationResources.FailedToSaveTrip;
                    model.IsSuccessful = false;
                    ActivityLog.CreateActivityLog(MenuConstants.Trip, ActionConstants.Add, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }
        public void GetVehicleDetailById(TripModel model)
        {
            Vehicle vehicle = dbContext.Vehicle.SingleOrDefault(row => row.RowKey == model.VehicleKey);
            if (vehicle != null)
            {
                if (model.MeterStart == 0)
                {
                    model.MeterStart = dbContext.Trip.Where(row => row.VehicleKey == model.VehicleKey).OrderByDescending(x => (x.MeterEnd ?? 0)).Select(x => x.MeterEnd ?? 0).FirstOrDefault();
                }

                model.RentTypeKey = vehicle.RentTypeKey;
                model.ShowMeterReading = dbContext.VehicleType.Where(row => row.RowKey == vehicle.VehicleTypeKey).Select(row => row.ShowMeterReading).FirstOrDefault();
                model.GSTMasterKey = dbContext.VehicleType.Where(row => row.RowKey == vehicle.VehicleTypeKey).Select(row => row.GstmasterKey).FirstOrDefault();
                if (model.RentAmount == null)
                    GetVehicleRentById(model);

                GetExistingTripById(model);
            }

        }

        public void GetVehicleRentById(TripModel model)
        {
            TripModel vehicleDetail = new TripModel();
            dbContext.LoadStoredProc("dbo.spGetVehicleRent")
                .WithSqlParam("CompanyKey", DbConstants.User.CompanyKey)
                .WithSqlParam("CustomerKey", model.CustomerKey)
                .WithSqlParam("VehicleKey", model.VehicleKey)
                .WithSqlParam("RentTypeUnit", model.RentTypeUnit)
     .ExecuteStoredProc((handler) =>
      {
          vehicleDetail = handler.ReadToList<TripModel>().FirstOrDefault() as TripModel;
          if (vehicleDetail != null)
          {
              model.RentAmount = vehicleDetail.RentAmount;
              model.RentWithGSTAmount = vehicleDetail.RentWithGSTAmount;
              model.IsMinimum = vehicleDetail.IsMinimum;
          }

      });
        }
        private void CreateCustomer(TripModel model)
        {
            Customer Customer = new Customer();
            Int64 maxKey = dbContext.Customer.Select(p => p.RowKey).DefaultIfEmpty().Max();
            Customer.RowKey = maxKey + 1;
            Customer.CustomerName = model.CustomerName;
            Customer.CustomerTypeKey = model.CustomerTypeKey;
            Customer.MobileNumber = model.CustomerPhone;
            Customer.StateKey = model.CustomerStateKey;
            Customer.Gstinnumber = model.GSTINNumber;
            Customer.ContactAddress = model.CustomerAddress;
            Customer.IsActive = true;
            dbContext.Customer.Add(Customer);
            model.CustomerKey = Customer.RowKey;
            if (model.SiteKey == null)
            {
                CreateSite(model);
            }
        }
        private void CreateSite(TripModel model)
        {
            Site Site = new Site();
            Int64 maxKey = dbContext.Site.Select(p => p.RowKey).DefaultIfEmpty().Max();
            Site.RowKey = maxKey + 1;
            Site.SiteName = model.SiteName;
            Site.SiteAddress = model.SiteAddress;
            Site.CustomerKey = model.CustomerKey ?? 0;
            Site.IsActive = true;
            dbContext.Site.Add(Site);
            model.SiteKey = Site.RowKey;
        }
        private void CreateOtherCharge(List<TripOtherChargeModel> modelList, long TripKey)
        {
            Int64 maxKey = dbContext.TripOtherCharge.Select(p => p.RowKey).DefaultIfEmpty().Max();
            foreach (TripOtherChargeModel model in modelList)
            {
                TripOtherCharge tripOtherCharge = new TripOtherCharge();

                tripOtherCharge.RowKey = ++maxKey;
                tripOtherCharge.TripKey = TripKey;
                tripOtherCharge.OtherChargeKey = model.OtherChargeKey ?? 0;
                tripOtherCharge.Amount = model.OtherChargeAmount ?? 0;
                dbContext.TripOtherCharge.Add(tripOtherCharge);
            }
        }
        private void UpdateOtherCharge(List<TripOtherChargeModel> modelList)
        {
            foreach (TripOtherChargeModel model in modelList)
            {
                TripOtherCharge tripOtherCharge = dbContext.TripOtherCharge.SingleOrDefault(row => row.RowKey == model.RowKey);
                tripOtherCharge.OtherChargeKey = model.OtherChargeKey ?? 0;
                tripOtherCharge.Amount = model.OtherChargeAmount ?? 0;
            }
        }

        private void CreateTripExpense(List<ExpenseModel> modelList, long TripKey)
        {
            Int64 maxKey = dbContext.Expense.Select(p => p.RowKey).DefaultIfEmpty().Max();
            foreach (ExpenseModel model in modelList)
            {
                Expense Expense = new Expense();
                Expense.RowKey = ++maxKey;
                Expense.ExpenseDate = Convert.ToDateTime(model.ExpenseDate);
                Expense.TripKey = TripKey;
                Expense.ExpenseTypeKey = model.ExpenseTypeKey;
                Expense.SpentByStaffKey = model.SpentByStaffKey;
                Expense.IsSpentByStaff = model.IsSpentByStaff;
                Expense.Amount = model.Amount ?? 0;
                Expense.Remarks = model.Remarks;
                Expense.VehicleKey = model.VehicleKey;
                dbContext.Expense.Add(Expense);
            }
        }
        private void UpdateTripExpense(List<ExpenseModel> modelList)
        {
            foreach (ExpenseModel model in modelList)
            {
                Expense Expense = new Expense();
                Expense = dbContext.Expense.SingleOrDefault(row => row.RowKey == model.RowKey);
                //Expense.ExpenseName = model.ExpenseName;
                Expense.ExpenseDate = Convert.ToDateTime(model.ExpenseDate);
                Expense.ExpenseTypeKey = model.ExpenseTypeKey;
                Expense.SpentByStaffKey = model.SpentByStaffKey;
                Expense.IsSpentByStaff = model.IsSpentByStaff;
                Expense.Amount = model.Amount ?? 0;
                Expense.Remarks = model.Remarks;
                Expense.VehicleKey = model.VehicleKey;
            }
        }

        //private void CreateOtherCharge(List<TripOtherChargeModel> modelList, long TripKey)
        //{
        //    Int64 maxKey = dbContext.TripOtherCharge.Select(p => p.RowKey).DefaultIfEmpty().Max();
        //    foreach (TripOtherChargeModel model in modelList)
        //    {
        //        TripOtherCharge tripOtherCharge = new TripOtherCharge();

        //        tripOtherCharge.RowKey = ++maxKey;
        //        tripOtherCharge.TripKey = TripKey;
        //        tripOtherCharge.OtherChargeKey = model.OtherChargeKey ?? 0;
        //        tripOtherCharge.Amount = model.OtherChargeAmount ?? 0;
        //        dbContext.TripOtherCharge.Add(tripOtherCharge);
        //    }
        //}
        //private void UpdateOtherCharge(List<TripOtherChargeModel> modelList)
        //{
        //    foreach (TripOtherChargeModel model in modelList)
        //    {
        //        TripOtherCharge tripOtherCharge = dbContext.TripOtherCharge.SingleOrDefault(row => row.RowKey == model.RowKey);
        //        tripOtherCharge.OtherChargeKey = model.OtherChargeKey ?? 0;
        //        tripOtherCharge.Amount = model.OtherChargeAmount ?? 0;
        //    }
        //}
        public TripModel DeleteOtherCharge(TripOtherChargeModel model)
        {
            TripModel objModel = new TripModel();
            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    TripOtherCharge TripOtherChargeModel = dbContext.TripOtherCharge.SingleOrDefault(row => row.RowKey == model.RowKey);
                    dbContext.TripOtherCharge.Remove(TripOtherChargeModel);
                    dbContext.SaveChanges();
                    transaction.Commit();
                    objModel.Message = ApplicationResources.Success;
                    objModel.IsSuccessful = true;
                    // ActivityLog.CreateActivityLog(MenuConstants.Expense, ActionConstants.Delete, DbConstants.LogType.Info, model.RowKey, model.Message);


                }
                catch (DbUpdateException ex)
                {
                    transaction.Rollback();
                    if (ex.GetBaseException().Message.ToUpper().Contains(ApplicationResources.ForeignKeyError.ToUpper()))
                    {
                        objModel.Message = ApplicationResources.CantDeleteOtherCharge;
                        objModel.IsSuccessful = false;

                        //  ActivityLog.CreateActivityLog(MenuConstants.Expense, ActionConstants.Delete, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                    }
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    objModel.Message = ApplicationResources.FailedToDeleteOtherCharge;
                    objModel.IsSuccessful = false;

                    //  ActivityLog.CreateActivityLog(MenuConstants.Expense, ActionConstants.Delete, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return objModel;
        }
        private long CreatePayment(CustomerReceiptModel model, long TripKey)
        {
            CustomerReceipt customerReceipt = new CustomerReceipt();
            Int64 maxKey = dbContext.CustomerReceipt.Select(p => p.RowKey).DefaultIfEmpty().Max();
            customerReceipt.RowKey = maxKey + 1;
            customerReceipt.ReceiptDate = Convert.ToDateTime(model.ReceiptDate);
            customerReceipt.CustomerKey = model.CustomerKey;
            customerReceipt.DueAmount = model.DueAmount ?? 0;
            customerReceipt.AmountReceived = model.AmountReceived ?? 0;
            customerReceipt.AdvanceAmount = model.AdvanceAmount ?? 0;
            customerReceipt.BalanceAmount = model.BalanceAmount ?? 0;
            if ((new List<short> { DbConstants.Designation.Driver, DbConstants.Designation.Operator, DbConstants.Designation.Cleaner }).Contains(DbConstants.User.DesignationKey))
            {
                customerReceipt.IsCleared = false;

            }
            dbContext.CustomerReceipt.Add(customerReceipt);
            TripReceipt tripReceipt = new TripReceipt();
            maxKey = dbContext.TripReceipt.Select(p => p.RowKey).DefaultIfEmpty().Max();
            tripReceipt.RowKey = maxKey + 1;
            tripReceipt.ReceiptDate = Convert.ToDateTime(model.ReceiptDate);
            tripReceipt.ReceiptKey = customerReceipt.RowKey;
            tripReceipt.TripKey = TripKey;
            tripReceipt.ReceivedAmount = (model.AmountReceived ?? 0) > ((model.DueAmount ?? 0) - (model.Discount ?? 0)) && (model.DueAmount ?? 0) > 0 ? ((model.DueAmount ?? 0) - (model.Discount ?? 0)) : (model.AmountReceived ?? 0);
            tripReceipt.Discount = model.Discount;
            tripReceipt.Remarks = model.Remarks;
            dbContext.TripReceipt.Add(tripReceipt);



            return customerReceipt.RowKey;
        }
        private long UpdatePayment(CustomerReceiptModel model, long TripKey)
        {
            CustomerReceipt customerReceipt = customerReceipt = dbContext.CustomerReceipt.FirstOrDefault(row => row.RowKey == model.RowKey);
            if (customerReceipt == null)
            {
                return CreatePayment(model, TripKey);
            }
            else
            {
                customerReceipt.ReceiptDate = Convert.ToDateTime(model.ReceiptDate);
                customerReceipt.DueAmount = model.DueAmount ?? 0;

                customerReceipt.AmountReceived = model.AmountReceived ?? 0;
                customerReceipt.BalanceAmount = model.BalanceAmount ?? 0;
                customerReceipt.AdvanceAmount = model.AdvanceAmount ?? 0;

                TripReceipt tripReceipt = dbContext.TripReceipt.FirstOrDefault(row => row.ReceiptKey == model.RowKey);
                tripReceipt.ReceiptDate = Convert.ToDateTime(model.ReceiptDate);
                tripReceipt.ReceivedAmount = model.AmountReceived ?? 0;
                tripReceipt.Discount = model.Discount;
                tripReceipt.Remarks = model.Remarks;

                CustomerRepayment customerRepayment = dbContext.CustomerRepayment.FirstOrDefault(row => row.AdvanceKey == model.RowKey);
                if (customerRepayment != null)
                {
                    customerRepayment.PaidAmount = model.AmountReceived ?? 0;
                }
                return customerReceipt.RowKey;
            }

        }
        private void CreateCustomerRepayment(CustomerReceiptModel masterModel, long AdvanceKey)
        {
            Int64 maxKey = dbContext.CustomerRepayment.Select(p => p.RowKey).DefaultIfEmpty().Max();

            CustomerRepayment customerRepayment = new CustomerRepayment();

            customerRepayment.RowKey = ++maxKey;
            customerRepayment.PaymentDate = Convert.ToDateTime(masterModel.ReceiptDate);
            customerRepayment.AdvanceKey = AdvanceKey;
            customerRepayment.ReceiptKey = masterModel.RowKey;
            customerRepayment.PaidAmount = masterModel.AmountReceived ?? 0;
            dbContext.CustomerRepayment.Add(customerRepayment);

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


        public TripModel CreateInvoice(TripModel model)
        {
            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    Trip trip = dbContext.Trip.SingleOrDefault(row => row.RowKey == model.RowKey);
                    GenerateInvoice(model, trip);
                    dbContext.SaveChanges();
                    transaction.Commit();

                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                    ActivityLog.CreateActivityLog(MenuConstants.Trip, ActionConstants.Edit, DbConstants.LogType.Info, model.RowKey, model.Message);
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    model.ExceptionMessage = ex.GetBaseException().Message;
                    model.Message = ApplicationResources.FailedToGenerateInvoice;
                    model.IsSuccessful = false;
                    ActivityLog.CreateActivityLog(MenuConstants.Trip, ActionConstants.Edit, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }
            return model;


        }

        public bool CheckVehicleStarted(int VehicleKey)
        {
            return dbContext.Trip.Any(x => x.VehicleKey == VehicleKey && x.TripStatusKey == DbConstants.TripStatus.Started);
        }

        public TripModel CheckMeterStartExists(TripModel model)
        {
            if (dbContext.Trip.Where(x => x.VehicleKey == model.VehicleKey && (x.MeterStart ?? 0) <= model.MeterStart && (x.MeterEnd ?? 0) > model.MeterStart && x.RowKey != model.RowKey && x.CompanyKey == DbConstants.User.CompanyKey).Any())
            {
                model.IsSuccessful = false;

            }
            else
            {
                model.IsSuccessful = true;
                model.Message = "";
            }
            return model;
        }

        public TripModel CheckMeterEndExists(TripModel model)
        {
            if (dbContext.Trip.Where(x => x.VehicleKey == model.VehicleKey && (x.MeterStart ?? 0) < model.MeterEnd && (x.MeterEnd ?? 0) >= model.MeterEnd && x.RowKey != model.RowKey && x.CompanyKey == DbConstants.User.CompanyKey).Any())
            {
                model.IsSuccessful = false;

            }
            else
            {
                model.IsSuccessful = true;
                model.Message = "";
            }
            return model;
        }
        private void GenerateInvoice(TripModel model, Trip tripModel)
        {
            var CompanyStateKey = dbContext.Company.Where(row => row.RowKey == DbConstants.User.CompanyKey).Select(row => row.StateKey).SingleOrDefault();
            string GSTNumber = dbContext.Customer.Where(row => row.RowKey == tripModel.CustomerKey).Select(row => row.Gstinnumber).SingleOrDefault();

            if (tripModel != null)
            {
                bool IsB2B = (GSTNumber ?? "") != "";
                long MaxKey = dbContext.Trip.Where(row => row.CompanyKey == DbConstants.User.CompanyKey && ((row.CustomerKeyNavigation.Gstinnumber ?? row.OneTimeCustomerGstinnumber)) == null && row.RowKey != tripModel.RowKey).Select(p => p.SerialNumber ?? 0).DefaultIfEmpty().Max();




                AutoNumberConfig config = dbContext.AutoNumberConfig.Where(row => (row.CompanyKey ?? DbConstants.User.CompanyKey) == DbConstants.User.CompanyKey && row.AutoNumberTypeKey == DbConstants.AutoNumberType.B2C && row.IsActive && row.AutoNumberTypeKeyNavigation.IsActive).OrderByDescending(row => row.CompanyKey ?? 0).FirstOrDefault();

                string InvoiceNumber = "";
                if (config != null)
                {
                    tripModel.SerialNumber = MaxKey > 0 ? MaxKey + 1 : (config.StartValue ?? 0) + (MaxKey + 1);
                    InvoiceNumber = (tripModel.SerialNumber ?? 0).ToString("D" + config.LeadZeros.ToString());
                    tripModel.InvoiceNumber = (config.PrefixText ?? "") + InvoiceNumber + (config.SufixText ?? "");
                }
                else
                {
                    tripModel.SerialNumber = MaxKey + 1;
                    tripModel.InvoiceNumber = tripModel.SerialNumber.ToString();

                }
                if (tripModel.InvoiceDate == null)
                    tripModel.InvoiceDate = model.InvoiceDate;
            }
        }
        private void GenerateTripNumber(TripModel model, Trip tripModel)
        {
            if (tripModel != null)
            {
                long MaxKey = dbContext.Trip.Where(row => row.CompanyKey == DbConstants.User.CompanyKey).Select(p => p.TripSerialNumber ?? 0).DefaultIfEmpty().Max(); ;



                AutoNumberConfig config = dbContext.AutoNumberConfig.Where(row => (row.CompanyKey ?? DbConstants.User.CompanyKey) == DbConstants.User.CompanyKey && row.AutoNumberTypeKey == DbConstants.AutoNumberType.Trip && row.IsActive && row.AutoNumberTypeKeyNavigation.IsActive).OrderByDescending(row => row.CompanyKey ?? 0).FirstOrDefault();

                string TripNumber = "";
                if (config != null)
                {
                    tripModel.TripSerialNumber = MaxKey > 0 ? MaxKey + 1 : (config.StartValue ?? 0) + (MaxKey + 1);
                    TripNumber = (tripModel.TripSerialNumber ?? 0).ToString("D" + config.LeadZeros.ToString());
                    tripModel.TripNumber = (config.PrefixText ?? "") + TripNumber + (config.SufixText ?? "");
                }
                else
                {
                    tripModel.TripSerialNumber = MaxKey + 1;
                    tripModel.TripNumber = tripModel.TripSerialNumber.ToString();

                }
            }
        }

        private void GetExistingTripById(TripModel model)
        {
            if (model.TripDate != null)
            {
                string tripNumber = dbContext.Trip.Where(x => x.TripStatusKey != DbConstants.TripStatus.Finished && x.VehicleKey == model.VehicleKey && x.TripDate.Value.Date == model.TripDate.Value.Date).Select(x => x.TripNumber).FirstOrDefault();
                if (tripNumber != null)
                {
                    model.IsSuccessful = true;
                    model.Message = string.Format(ApplicationResources.ErrorTripVehicleExists, tripNumber);
                }

            }
        }
    }



}

