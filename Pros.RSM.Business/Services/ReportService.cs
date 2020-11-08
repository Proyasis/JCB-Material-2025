using Pros.RSM.Business.Extensions;
using Pros.RSM.Business.Interfaces;
using Pros.RSM.Business.Models.ViewModels;
using Pros.RSM.Data.DBContext;
using System;
using System.Collections.Generic;
using System.Data.Common;

namespace Pros.RSM.Business.Services
{
    public class ReportService : IReportService
    {
        private RSMContext dbContext;

        public ReportService(RSMContext objDB)
        {
            this.dbContext = objDB;
        }

        public List<ExpenseModel> GetDayBook(CustomerModel model)
        {
            try
            {

                List<ExpenseModel> lstDayBook = new List<ExpenseModel>();
                DbParameter OpeningBalanceParam = null;
                DbParameter ClosingBalanceParam = null;


                dbContext.LoadStoredProc("dbo.spDayBook")
                    .WithSqlParam("CompanyKey", DbConstants.User.CompanyKey)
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
           lstDayBook = handler.ReadToList<ExpenseModel>() as List<ExpenseModel>;
       });
                model.OpeningBalance = Convert.ToDecimal((OpeningBalanceParam.Value ?? 0));
                model.ClosingBalance = Convert.ToDecimal((ClosingBalanceParam.Value ?? 0));

                return lstDayBook;
            }
            catch (Exception)
            {
                return new List<ExpenseModel>();
            }
        }

        public List<ExpenseModel> GetIncomeStatement(CustomerModel model, long? CustomerKey, long? VehicleKey, long? EmployeeKey)
        {
            try
            {

                List<ExpenseModel> lstIncomeStatement = new List<ExpenseModel>();
                DbParameter ClosingBalanceParam = null;


                dbContext.LoadStoredProc("dbo.spIncomeStatement")
                     .WithSqlParam("CompanyKey", DbConstants.User.CompanyKey)
                    .WithSqlParam("CustomerKey", CustomerKey)
                    .WithSqlParam("VehicleKey", VehicleKey)
                    .WithSqlParam("EmployeeKey", EmployeeKey)
      .WithSqlParam("FromDate", (dbParam) =>
      {
          dbParam.DbType = System.Data.DbType.String;
          dbParam.Value = (model.FromDate != null ? model.FromDate.Value.ToString("yyyy-MM-dd") : null);
      })
      .WithSqlParam("ToDate", (dbParam) =>
      {
          dbParam.DbType = System.Data.DbType.String;
          dbParam.Value = (model.ToDate != null ? model.ToDate.Value.ToString("yyyy-MM-dd") : null);
      }).WithSqlParam("ClosingBalance", (dbParam) =>
       {
           dbParam.Direction = System.Data.ParameterDirection.Output;
           dbParam.DbType = System.Data.DbType.Decimal;
           dbParam.Precision = 18;
           dbParam.Scale = 3;
           ClosingBalanceParam = dbParam;
       }).ExecuteStoredProc((handler) =>
       {
           lstIncomeStatement = handler.ReadToList<ExpenseModel>() as List<ExpenseModel>;
       });
                model.ClosingBalance = Convert.ToDecimal((ClosingBalanceParam.Value ?? 0));

                return lstIncomeStatement;
            }
            catch (Exception)
            {
                return new List<ExpenseModel>();
            }
        }

        public List<TripModel> GetBattaSummary(TripModel model)
        {
            try
            {
                var Take = model.PageSize;
                var skip = (model.PageIndex - 1) * model.PageSize;


                if (model.SortBy != null)
                {
                    model.SortBy = model.SortBy + " " + model.SortOrder;
                }

                List<TripModel> lstBatta = new List<TripModel>();
                DbParameter TotalAmountParam = null;
                DbParameter TotalAmountReceivedParam = null;
                DbParameter TotalRecordsParam = null;


                dbContext.LoadStoredProc("dbo.spBattaSelect")
                    .WithSqlParam("CompanyKey", DbConstants.User.CompanyKey)
                     .WithSqlParam("StaffKey", model.DriverKey)
                       .WithSqlParam("CustomerKey", model.CustomerKey)
                         .WithSqlParam("PageIndex", model.PageIndex)
                         .WithSqlParam("FromDate", (dbParam) =>
      {
          dbParam.DbType = System.Data.DbType.String;
          dbParam.Value = (model.FromDate != null ? model.FromDate.Value.ToString("yyyy-MM-dd") : null);
      })
      .WithSqlParam("ToDate", (dbParam) =>
      {
          dbParam.DbType = System.Data.DbType.String;
          dbParam.Value = (model.ToDate != null ? model.ToDate.Value.ToString("yyyy-MM-dd") : null);
      })
        .WithSqlParam("PageSize", model.PageSize)
         .WithSqlParam("SortBy", model.SortBy)
         .WithSqlParam("TotalRecords", (dbParam) =>
         {
             dbParam.Direction = System.Data.ParameterDirection.Output;
             dbParam.DbType = System.Data.DbType.Int64;
             TotalRecordsParam = dbParam;
         })
      .WithSqlParam("TotalAmount", (dbParam) =>
      {
          dbParam.Direction = System.Data.ParameterDirection.Output;
          dbParam.DbType = System.Data.DbType.Decimal;
          dbParam.Precision = 18;
          dbParam.Scale = 3;
          TotalAmountParam = dbParam;
      }).WithSqlParam("TotalAmountReceived", (dbParam) =>
      {
          dbParam.Direction = System.Data.ParameterDirection.Output;
          dbParam.DbType = System.Data.DbType.Decimal;
          dbParam.Precision = 18;
          dbParam.Scale = 3;
          TotalAmountReceivedParam = dbParam;
      }).ExecuteStoredProc((handler) =>
      {
          lstBatta = handler.ReadToList<TripModel>() as List<TripModel>;
      });
                model.TotalRecords = Convert.ToInt64((TotalRecordsParam.Value ?? 0));
                model.TotalAmount = Convert.ToDecimal((TotalAmountParam.Value ?? 0));
                model.AmountReceived = Convert.ToDecimal((TotalAmountReceivedParam.Value ?? 0));

                return lstBatta;
            }
            catch (Exception)
            {
                return new List<TripModel>();
            }
        }

        public List<dynamic> GetWorkFlowSummary(TripModel model)
        {
            try
            {

                List<dynamic> lstBatta = new List<dynamic>();

                dbContext.LoadStoredProc("dbo.spWorkFlowReport")
                    .WithSqlParam("CompanyKey", DbConstants.User.CompanyKey)
                    .WithSqlParam("VehicleKey", model.VehicleKey)
      .WithSqlParam("FromDate", (dbParam) =>
      {
          dbParam.DbType = System.Data.DbType.String;
          dbParam.Value = (model.FromDate != null ? model.FromDate.Value.ToString("yyyy-MM-dd") : null);
      })
      .WithSqlParam("ToDate", (dbParam) =>
      {
          dbParam.DbType = System.Data.DbType.String;
          dbParam.Value = (model.ToDate != null ? model.ToDate.Value.ToString("yyyy-MM-dd") : null);
      }).ExecuteStoredProc((handler) =>
      {
          lstBatta = handler.ReadToDynamicList<dynamic>() as List<dynamic>;
      });

                return lstBatta;
            }
            catch (Exception)
            {
                return new List<dynamic>();
            }
        }

        public List<TripModel> GetWorkSummary(TripModel model)
        {
            try
            {

                List<TripModel> lstTrip = new List<TripModel>();
                dbContext.LoadStoredProc("dbo.spWorkReport")
                    .WithSqlParam("CompanyKey", DbConstants.User.CompanyKey)
      .WithSqlParam("CustomerKey", model.CustomerKey)
       .WithSqlParam("CustomerName", model.CustomerName.likeBoth())
      .WithSqlParam("FromDate", (dbParam) =>
      {
          dbParam.DbType = System.Data.DbType.String;
          dbParam.Value = (model.FromDate != null ? model.FromDate.Value.ToString("yyyy-MM-dd") : null);
      })
      .WithSqlParam("ToDate", (dbParam) =>
      {
          dbParam.DbType = System.Data.DbType.String;
          dbParam.Value = (model.ToDate != null ? model.ToDate.Value.ToString("yyyy-MM-dd") : null);
      }).ExecuteStoredProc((handler) =>
       {
           lstTrip = handler.ReadToList<TripModel>() as List<TripModel>;
       });

                return lstTrip;
            }
            catch (Exception)
            {
                return new List<TripModel>();
            }
        }

        public List<PurchaseInvoiceModel> GetPurchaseReport(PurchaseInvoiceModel model)
        {
            try
            {

                List<PurchaseInvoiceModel> lstPurchase = new List<PurchaseInvoiceModel>();
                dbContext.LoadStoredProc("dbo.spPurchaseReport")
                     .WithSqlParam("CompanyKey", DbConstants.User.CompanyKey)
                     .WithSqlParam("SupplierKey", model.SupplierKey)
                     .WithSqlParam("SupplierName", model.SupplierName.likeBoth())
                     .WithSqlParam("FromDate", (dbParam) =>
                      {
                          dbParam.DbType = System.Data.DbType.String;
                          dbParam.Value = (model.FromDate != null ? model.FromDate.Value.ToString("yyyy-MM-dd") : null);
                      })
                      .WithSqlParam("ToDate", (dbParam) =>
                      {
                          dbParam.DbType = System.Data.DbType.String;
                          dbParam.Value = (model.ToDate != null ? model.ToDate.Value.ToString("yyyy-MM-dd") : null);
                      }).ExecuteStoredProc((handler) =>
                      {
                          lstPurchase = handler.ReadToList<PurchaseInvoiceModel>() as List<PurchaseInvoiceModel>;
                      });

                return lstPurchase;
            }
            catch (Exception)
            {
                return new List<PurchaseInvoiceModel>();
            }
        }

        public string GetGSTEFiling(byte MonthKey, short YearKey, int GSTType)
        {
            IEnumerable<string> results = new List<string>();
            dbContext.LoadStoredProc("dbo.spGSTEFilingReport")
               .WithSqlParam("CompanyKey", DbConstants.User.CompanyKey)
               .WithSqlParam("Month", MonthKey)
                  .WithSqlParam("Year", YearKey)
            .WithSqlParam("GSTType", GSTType).ExecuteStoredProc((handler) =>
            {
                results = handler.ReadToStringList<string>();


            });




            return String.Join("", results);
        }
    }
}
