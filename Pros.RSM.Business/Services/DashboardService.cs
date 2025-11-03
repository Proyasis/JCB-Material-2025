using Pros.RSM.Business.Extensions;
using Pros.RSM.Business.Interfaces;
using Pros.RSM.Business.Models.ViewModels;
using Pros.RSM.Data.DBContext;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Pros.RSM.Business.Services
{
    public class DashboardService : IDashboardService
    {
        private RSMContext dbContext;
        public DashboardService(RSMContext objDB)
        {
            this.dbContext = objDB;

        }

        public dynamic GetDashboardData(string type, DateTime? FromDate, DateTime? ToDate,
     DateTime? PrevFromDate, DateTime? PrevToDate, int? StaffKey, int? VehicleKey)
        {
            dynamic data = null;
            var startTime = DateTime.Now;  // start timer
            try
            {
                if (StaffKey == null &&
                    (new short[] { DbConstants.Designation.Driver, DbConstants.Designation.Operator })
                    .Contains(DbConstants.User.DesignationKey))
                {
                    StaffKey = DbConstants.User.StaffKey;
                }

                dbContext.LoadStoredProc("dbo.spDashboard")
                    .WithSqlParam("type", type)
                    .WithSqlParam("CompanyKey", DbConstants.User.CompanyKey)
                    .WithSqlParam("StaffKey", StaffKey)
                    .WithSqlParam("VehicleKey", VehicleKey)
                    .WithSqlParam("FromDate", p => {
                        p.DbType = System.Data.DbType.String;
                        p.Value = FromDate?.ToString("yyyy-MM-dd");
                    })
                    .WithSqlParam("ToDate", p => {
                        p.DbType = System.Data.DbType.String;
                        p.Value = ToDate?.ToString("yyyy-MM-dd");
                    })
                    .WithSqlParam("PrevFromDate", p => {
                        p.DbType = System.Data.DbType.String;
                        p.Value = PrevFromDate?.ToString("yyyy-MM-dd");
                    })
                    .WithSqlParam("PrevToDate", p => {
                        p.DbType = System.Data.DbType.String;
                        p.Value = PrevToDate?.ToString("yyyy-MM-dd");
                    })
                    .WithSqlParam("@DateToday", DateTimeUTC.Now.ToString("yyyy-MM-dd"))
                    .WithSqlParam("@DateTomorrow", DateTimeUTC.Tomorrow.ToString("yyyy-MM-dd"))
                    .ExecuteStoredProc(handler =>
                    {
                        data = handler.ReadToDynamicList<dynamic>() as dynamic;
                    });

                var duration = (DateTime.Now - startTime).TotalSeconds;
                Console.WriteLine($"[DEBUG] spDashboard executed in {duration} sec, Rows = {(data != null ? data.Count : 0)}");

                return data;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] {ex.Message}");
                return null;
            }
        }

        public List<dynamic> GetDashboardListData(string type, DateTime? FromDate, DateTime? ToDate, DateTime? PrevFromDate, DateTime? PrevToDate, int? StaffKey, int? VehicleKey)
        {
            List<dynamic> lstData = new List<dynamic>();
            try
            {
                dbContext.LoadStoredProc("dbo.spDashboard")
                       .WithSqlParam("type", type)
                       .WithSqlParam("CompanyKey", DbConstants.User.CompanyKey)
                       .WithSqlParam("StaffKey", StaffKey)
                       .WithSqlParam("VehicleKey", VehicleKey)
         .WithSqlParam("FromDate", (dbParam) =>
         {
             dbParam.DbType = System.Data.DbType.String;
             dbParam.Value = (FromDate != null ? FromDate.Value.ToString("yyyy-MM-dd") : null);
         })
         .WithSqlParam("ToDate", (dbParam) =>
         {
             dbParam.DbType = System.Data.DbType.String;
             dbParam.Value = (ToDate != null ? ToDate.Value.ToString("yyyy-MM-dd") : null);
         }).WithSqlParam("PrevFromDate", (dbParam) =>
         {
             dbParam.DbType = System.Data.DbType.String;
             dbParam.Value = (PrevFromDate != null ? PrevFromDate.Value.ToString("yyyy-MM-dd") : null);
         }).WithSqlParam("PrevToDate", (dbParam) =>
         {
             dbParam.DbType = System.Data.DbType.String;
             dbParam.Value = (PrevToDate != null ? PrevToDate.Value.ToString("yyyy-MM-dd") : null);
         }).WithSqlParam("@DateToday", DateTimeUTC.Now.ToString("yyyy-MM-dd"))
           .WithSqlParam("@DateTomorrow", DateTimeUTC.Tomorrow.ToString("yyyy-MM-dd"))
           .ExecuteStoredProc((handler) =>
           {
               lstData = handler.ReadToDynamicList<dynamic>() as dynamic;
           });
                return lstData;
            }
            catch (Exception)
            {
                return new List<dynamic>();
            }
        }
    }
}
