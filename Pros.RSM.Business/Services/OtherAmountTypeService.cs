using Microsoft.EntityFrameworkCore;
using Pros.RSM.Business.Interfaces;
using Pros.RSM.Business.Models.ViewModels;
using Pros.RSM.Business.Resources;
using Pros.RSM.Data.DBContext;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace Pros.RSM.Business.Services
{
    public class OtherAmountTypeService : IOtherAmountTypeService
    {
        private RSMContext dbContext;

        public OtherAmountTypeService(RSMContext objDB)
        {
            this.dbContext = objDB;
        }
        public OtherAmountTypeModel CreateOtherAmountType(OtherAmountTypeModel model)
        {
            var OtherAmountTypeCheck = dbContext.OtherAmountType.Where(row => (row.CompanyKey ?? DbConstants.User.CompanyKey) == DbConstants.User.CompanyKey && row.OtherAmountTypeName.ToLower() == model.OtherAmountTypeName.ToLower()).ToList();
            OtherAmountType OtherAmountType = new OtherAmountType();
            if (OtherAmountTypeCheck.Count != 0)
            {
                model.Message = ApplicationResources.ErrorOtherAmountTypeExists;
                model.IsSuccessful = false;
                return model;
            }

            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    int maxKey = dbContext.OtherAmountType.Select(p => p.RowKey).DefaultIfEmpty().Max();
                    OtherAmountType.RowKey = ++maxKey;
                    OtherAmountType.CompanyKey = DbConstants.User.CompanyKey;
                    OtherAmountType.OtherAmountTypeName = model.OtherAmountTypeName;
                    OtherAmountType.IsAddition = model.IsAddition;
                    OtherAmountType.IsActive = model.IsActive;
                    dbContext.OtherAmountType.Add(OtherAmountType);

                    dbContext.SaveChanges();
                    transaction.Commit();
                    model.RowKey = OtherAmountType.RowKey;
                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                    ActivityLog.CreateActivityLog(MenuConstants.OtherAmountType, ActionConstants.Add, DbConstants.LogType.Info, model.RowKey, model.Message);

                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    model.ExceptionMessage = ex.GetBaseException().Message;
                    model.Message = ApplicationResources.FailedToSaveOtherAmountType;
                    model.IsSuccessful = false;
                    ActivityLog.CreateActivityLog(MenuConstants.OtherAmountType, ActionConstants.Add, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }
        public OtherAmountTypeModel UpdateOtherAmountType(OtherAmountTypeModel model)
        {
            var OtherAmountTypeCheck = dbContext.OtherAmountType.Where(row => (row.CompanyKey ?? DbConstants.User.CompanyKey) == DbConstants.User.CompanyKey && row.OtherAmountTypeName.ToLower() == model.OtherAmountTypeName.ToLower() && row.RowKey != model.RowKey).ToList();
            OtherAmountType OtherAmountType = new OtherAmountType();

            if (OtherAmountTypeCheck.Count != 0)
            {
                model.Message = ApplicationResources.ErrorOtherAmountTypeExists;
                model.IsSuccessful = false;
                return model;
            }

            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    OtherAmountType = dbContext.OtherAmountType.SingleOrDefault(row => row.RowKey == model.RowKey);
                    OtherAmountType.OtherAmountTypeName = model.OtherAmountTypeName;
                    OtherAmountType.IsAddition = model.IsAddition;
                    OtherAmountType.IsActive = model.IsActive;
                    dbContext.SaveChanges();
                    transaction.Commit();

                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                    ActivityLog.CreateActivityLog(MenuConstants.OtherAmountType, ActionConstants.Edit, DbConstants.LogType.Info, model.RowKey, model.Message);
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    model.ExceptionMessage = ex.GetBaseException().Message;
                    model.Message = ApplicationResources.FailedToSaveOtherAmountType;
                    model.IsSuccessful = false;
                    ActivityLog.CreateActivityLog(MenuConstants.OtherAmountType, ActionConstants.Edit, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }
        public List<OtherAmountTypeModel> GetAllOtherAmountType(string searchText)
        {
            try
            {
                var lstOtherAmountType = dbContext.OtherAmountType.Where(row => (row.CompanyKey ?? DbConstants.User.CompanyKey) == DbConstants.User.CompanyKey && row.OtherAmountTypeName.Contains(searchText ?? ""))
                        .Select(row => new OtherAmountTypeModel
                        {
                            RowKey = row.RowKey,
                            OtherAmountTypeName = row.OtherAmountTypeName,
                            IsAddition = row.IsAddition,
                            CompanyKey = row.CompanyKey,
                            IsActive = row.IsActive
                        }).ToList();

                return lstOtherAmountType;
            }
            catch (Exception ex)
            {
                return new List<OtherAmountTypeModel>();
            }
        }

        public OtherAmountTypeModel GetOtherAmountTypeById(int id)
        {
            try
            {
                var OtherAmountType = dbContext.OtherAmountType.Where(row => row.RowKey == id)
                        .Select(row => new OtherAmountTypeModel
                        {
                            RowKey = row.RowKey,
                            OtherAmountTypeName = row.OtherAmountTypeName,
                            IsAddition = row.IsAddition,
                            IsActive = row.IsActive
                        }).FirstOrDefault();
                if (OtherAmountType == null)
                {
                    OtherAmountType = new OtherAmountTypeModel { IsActive = true };
                }
                return OtherAmountType;
            }
            catch (Exception ex)
            {
                return new OtherAmountTypeModel();
            }
        }

        public OtherAmountTypeModel DeleteOtherAmountType(OtherAmountTypeModel model)
        {
            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    OtherAmountType OtherAmountTypeModel = dbContext.OtherAmountType.SingleOrDefault(row => row.RowKey == model.RowKey);
                    dbContext.OtherAmountType.Remove(OtherAmountTypeModel);
                    dbContext.SaveChanges();
                    transaction.Commit();
                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                    // ActivityLog.CreateActivityLog(MenuConstants.OtherAmountType, ActionConstants.Delete, DbConstants.LogType.Info, model.RowKey, model.Message);


                }
                catch (DbUpdateException ex)
                {
                    transaction.Rollback();
                    if (ex.GetBaseException().Message.ToUpper().Contains(ApplicationResources.ForeignKeyError.ToUpper()))
                    {
                        model.Message = ApplicationResources.CantDeleteOtherAmountType;
                        model.IsSuccessful = false;

                        //  ActivityLog.CreateActivityLog(MenuConstants.OtherAmountType, ActionConstants.Delete, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                    }
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    model.Message = ApplicationResources.FailedToDeleteOtherAmountType;
                    model.IsSuccessful = false;

                    //  ActivityLog.CreateActivityLog(MenuConstants.OtherAmountType, ActionConstants.Delete, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }


    }
}
