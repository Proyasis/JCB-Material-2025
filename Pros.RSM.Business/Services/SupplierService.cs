using Microsoft.EntityFrameworkCore;
using Pros.RSM.Business.Extensions;
using Pros.RSM.Business.Interfaces;
using Pros.RSM.Business.Models.ViewModels;
using Pros.RSM.Business.Resources;
using Pros.RSM.Data.DBContext;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;

namespace Pros.RSM.Business.Services
{
    public class SupplierService : ISupplierService
    {
        private RSMContext dbContext;

        public SupplierService(RSMContext objDB)
        {
            this.dbContext = objDB;
        }

        #region Supplier
        public SupplierModel CreateSupplier(SupplierModel model)
        {
            Supplier Supplier = new Supplier();

            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    Int64 maxKey = dbContext.Supplier.Select(p => p.RowKey).DefaultIfEmpty().Max();
                    Supplier.RowKey = maxKey + 1;
                    Supplier.SupplierName = model.SupplierName;
                    Supplier.MobileNumber = model.MobileNumber;
                    Supplier.ContactAddress = model.ContactAddress;
                    Supplier.StateKey = model.StateKey;
                    Supplier.Gstinnumber = model.GSTINNumber;
                    Supplier.ContactAddress = model.ContactAddress;
                    Supplier.IsActive = model.IsActive;
                    Supplier.OpeningBalance = model.OpeningBalance;
                    dbContext.Supplier.Add(Supplier);
                    model.RowKey = Supplier.RowKey;

                    if (model.OpeningBalance != null)
                        CreateOpeningBalance(model);

                    dbContext.SaveChanges();
                    transaction.Commit();

                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                    ActivityLog.CreateActivityLog(MenuConstants.Supplier, ActionConstants.Add, DbConstants.LogType.Info, model.RowKey, model.Message);

                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    model.ExceptionMessage = ex.GetBaseException().Message;
                    model.Message = ApplicationResources.FailedToSaveSupplier;
                    model.IsSuccessful = false;
                    ActivityLog.CreateActivityLog(MenuConstants.Supplier, ActionConstants.Add, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }

        public SupplierModel UpdateSupplier(SupplierModel model)
        {
            //FillSupplierTypes(model);

            var SupplierCheck = dbContext.Supplier.Where(row => row.SupplierName.ToLower() == model.SupplierName.ToLower() && row.RowKey != model.RowKey).ToList();
            Supplier Supplier = new Supplier();

            //if (SupplierCheck.Count != 0)
            //{
            //    model.Message = ApplicationResources.ErrorSupplierExists;
            //    model.IsSuccessful = false;
            //    return model;
            //}

            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    Supplier = dbContext.Supplier.SingleOrDefault(row => row.RowKey == model.RowKey);
                    decimal OldOpeningBalance = Supplier.OpeningBalance ?? 0;
                    Supplier.SupplierName = model.SupplierName;
                    Supplier.MobileNumber = model.MobileNumber;
                    Supplier.ContactAddress = model.ContactAddress;
                    Supplier.StateKey = model.StateKey;
                    Supplier.Gstinnumber = model.GSTINNumber;
                    Supplier.IsActive = model.IsActive;
                    Supplier.OpeningBalance = model.OpeningBalance;
                    model.CreatedDate = Supplier.CreatedDate;

                    if ((model.OpeningBalance ?? 0) != OldOpeningBalance)
                        UpdateOpeningBalance(model);

                    dbContext.SaveChanges();
                    transaction.Commit();

                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                    ActivityLog.CreateActivityLog(MenuConstants.Supplier, ActionConstants.Add, DbConstants.LogType.Info, model.RowKey, model.Message);
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    model.ExceptionMessage = ex.GetBaseException().Message;
                    model.Message = ApplicationResources.FailedToSaveSupplier;
                    model.IsSuccessful = false;
                    ActivityLog.CreateActivityLog(MenuConstants.Supplier, ActionConstants.Add, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }

        public List<SupplierModel> GetAllSupplier(SupplierModel model)
        {
            try
            {

                var Take = model.PageSize;
                var skip = (model.PageIndex - 1) * model.PageSize;


                if (model.SortBy != null)
                {
                    model.SortBy = model.SortBy + " " + model.SortOrder;
                }
                model.SupplierName = model.SupplierName.likeBoth();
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

        public List<SupplierModel> GetSelectedSupplier(byte customerTypeKey)
        {
            try
            {
                var lstSupplier = dbContext.Supplier
                        .Select(row => new SupplierModel
                        {
                            RowKey = row.RowKey,
                            SupplierName = row.SupplierName,
                            MobileNumber = row.MobileNumber,
                            ContactAddress = row.ContactAddress,
                            StateKey = row.StateKey,
                            GSTINNumber = row.Gstinnumber,
                            IsActive = row.IsActive
                        }).ToList();

                return lstSupplier;
            }
            catch (Exception)
            {
                return new List<SupplierModel>();
            }
        }
        public SupplierModel GetSupplierById(long? id)
        {
            try
            {

                SupplierModel model = new SupplierModel();


                model = dbContext.Supplier.Select(row => new SupplierModel
                {
                    RowKey = row.RowKey,
                    SupplierName = row.SupplierName,
                    MobileNumber = row.MobileNumber,
                    GSTINNumber = row.Gstinnumber,
                    StateKey = row.StateKey,
                    StateName = row.StateKeyNavigation.StateName,
                    ContactAddress = row.ContactAddress,
                    OpeningBalance = row.OpeningBalance,
                    IsActive = row.IsActive
                }).Where(x => x.RowKey == id).FirstOrDefault();

                if (model == null)
                {
                    model = dbContext.Company.Where(row => row.RowKey == DbConstants.User.CompanyKey).Select(row => new SupplierModel
                    {

                        StateKey = row.StateKey

                    }).SingleOrDefault();
                }

                return model;
            }
            catch (Exception ex)

            {
                ActivityLog.CreateActivityLog(MenuConstants.Supplier, ActionConstants.View, DbConstants.LogType.Error, id, ex.GetBaseException().Message);
                return new SupplierModel();

            }
        }

        public SupplierModel DeleteSupplier(SupplierModel model)
        {
            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    Supplier SupplierModel = dbContext.Supplier.SingleOrDefault(row => row.RowKey == model.RowKey);
                    SupplierOpening SupplierOpeningModel = dbContext.SupplierOpening.FirstOrDefault(row => row.SupplierKey == model.RowKey);
                    if (SupplierOpeningModel != null)
                        dbContext.SupplierOpening.Remove(SupplierOpeningModel);
                    dbContext.Supplier.Remove(SupplierModel);
                    dbContext.SaveChanges();
                    transaction.Commit();
                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                    ActivityLog.CreateActivityLog(MenuConstants.Supplier, ActionConstants.Delete, DbConstants.LogType.Info, model.RowKey, model.Message);


                }
                catch (DbUpdateException ex)
                {
                    transaction.Rollback();
                    if (ex.GetBaseException().Message.ToUpper().Contains(ApplicationResources.ForeignKeyError.ToUpper()))
                    {
                        model.Message = ApplicationResources.CantDeleteSupplier;
                        model.IsSuccessful = false;

                        ActivityLog.CreateActivityLog(MenuConstants.Supplier, ActionConstants.Delete, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                    }
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    model.Message = ApplicationResources.FailedToDeleteSupplier;
                    model.IsSuccessful = false;

                    ActivityLog.CreateActivityLog(MenuConstants.Supplier, ActionConstants.Delete, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }

        public SupplierModel CheckMobileNumberExists(SupplierModel model)
        {
            if (dbContext.Supplier.Where(x => x.MobileNumber == model.MobileNumber && x.RowKey != model.RowKey && x.CompanyKey == DbConstants.User.CompanyKey).Any())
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

        private void CreateOpeningBalance(SupplierModel model)
        {
            SupplierOpening SupplierOpening = new SupplierOpening();
            Int64 maxKey = dbContext.SupplierOpening.Select(p => p.RowKey).DefaultIfEmpty().Max();
            SupplierOpening.RowKey = maxKey + 1;
            SupplierOpening.SupplierKey = model.RowKey;
            SupplierOpening.OpeningBalance = model.OpeningBalance ?? 0;
            SupplierOpening.OpeningDate = model.CreatedDate ?? DateTimeUTC.Now;
            dbContext.SupplierOpening.Add(SupplierOpening);


        }

        private void UpdateOpeningBalance(SupplierModel model)
        {
            SupplierOpening SupplierOpening = new SupplierOpening();
            SupplierOpening = dbContext.SupplierOpening.Where(row => row.SupplierKey == model.RowKey).FirstOrDefault();
            if (SupplierOpening != null)
            {
                SupplierOpening.OpeningBalance = model.OpeningBalance ?? 0;
            }
            else
            {
                CreateOpeningBalance(model);
            }

        }




        #endregion
    }
}
