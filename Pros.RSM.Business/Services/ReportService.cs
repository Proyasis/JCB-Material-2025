using Pros.RSM.Business.Extensions;
using Pros.RSM.Business.Interfaces;
using Pros.RSM.Business.Models.ViewModels;
using Pros.RSM.Data.DBContext;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.IO;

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
