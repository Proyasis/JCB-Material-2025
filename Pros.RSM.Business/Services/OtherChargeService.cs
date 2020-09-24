using Microsoft.EntityFrameworkCore;
using Pros.RSM.Business.Interfaces;
using Pros.RSM.Business.Models.ViewModels;
using Pros.RSM.Business.Resources;
using Pros.RSM.Data.DBContext;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Pros.RSM.Business.Services
{
    public class OtherChargeService : IOtherChargeService
    {

        private RSMContext dbContext;

        public OtherChargeService(RSMContext objDB)
        {
            this.dbContext = objDB;
        }
        public OtherChargeModel CreateOtherCharge(OtherChargeModel model)
        {
            var OtherChargeCheck = dbContext.OtherCharge.Where(row => (row.CompanyKey ?? DbConstants.User.CompanyKey) == DbConstants.User.CompanyKey && row.OtherChargeName.ToLower() == model.OtherChargeName.ToLower()).ToList();
            OtherCharge OtherCharge = new OtherCharge();
            if (OtherChargeCheck.Count != 0)
            {
                model.Message = ApplicationResources.ErrorOtherChargeExists;
                model.IsSuccessful = false;
                return model;
            }

            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    int maxKey = dbContext.OtherCharge.Select(p => p.RowKey).DefaultIfEmpty().Max();
                    OtherCharge.RowKey = ++maxKey;
                    OtherCharge.CompanyKey = DbConstants.User.CompanyKey;
                    OtherCharge.OtherChargeName = model.OtherChargeName;
                    OtherCharge.IsActive = model.IsActive;
                    OtherCharge.IsVehicleCharge = model.IsVehicleCharge;
                    dbContext.OtherCharge.Add(OtherCharge);

                    dbContext.SaveChanges();
                    transaction.Commit();
                    model.RowKey = OtherCharge.RowKey;
                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                    ActivityLog.CreateActivityLog(MenuConstants.OtherCharge, ActionConstants.Add, DbConstants.LogType.Info, model.RowKey, model.Message);

                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    model.ExceptionMessage = ex.GetBaseException().Message;
                    model.Message = ApplicationResources.FailedToSaveOtherCharge;
                    model.IsSuccessful = false;
                    ActivityLog.CreateActivityLog(MenuConstants.OtherCharge, ActionConstants.Add, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }
        public OtherChargeModel UpdateOtherCharge(OtherChargeModel model)
        {
            var OtherChargeCheck = dbContext.OtherCharge.Where(row => (row.CompanyKey ?? DbConstants.User.CompanyKey) == DbConstants.User.CompanyKey && row.OtherChargeName.ToLower() == model.OtherChargeName.ToLower() && row.RowKey != model.RowKey).ToList();
            OtherCharge OtherCharge = new OtherCharge();

            if (OtherChargeCheck.Count != 0)
            {
                model.Message = ApplicationResources.ErrorOtherChargeExists;
                model.IsSuccessful = false;
                return model;
            }

            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    OtherCharge = dbContext.OtherCharge.SingleOrDefault(row => row.RowKey == model.RowKey);
                    OtherCharge.OtherChargeName = model.OtherChargeName;
                    OtherCharge.IsActive = model.IsActive;
                    OtherCharge.IsVehicleCharge = model.IsVehicleCharge;
                    dbContext.SaveChanges();
                    transaction.Commit();

                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                    ActivityLog.CreateActivityLog(MenuConstants.OtherCharge, ActionConstants.Edit, DbConstants.LogType.Info, model.RowKey, model.Message);
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    model.ExceptionMessage = ex.GetBaseException().Message;
                    model.Message = ApplicationResources.FailedToSaveOtherCharge;
                    model.IsSuccessful = false;
                    ActivityLog.CreateActivityLog(MenuConstants.OtherCharge, ActionConstants.Edit, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }
        public List<OtherChargeModel> GetAllOtherCharge(string searchText)
        {
            try
            {
                var lstOtherCharge = dbContext.OtherCharge.Where(row => (row.CompanyKey ?? DbConstants.User.CompanyKey) == DbConstants.User.CompanyKey && row.OtherChargeName.Contains(searchText ?? ""))
                        .Select(row => new OtherChargeModel
                        {
                            RowKey = row.RowKey,
                            OtherChargeName = row.OtherChargeName,
                            IsActive = row.IsActive,
                            CompanyKey = row.CompanyKey
                        }).ToList();

                return lstOtherCharge;
            }
            catch (Exception ex)
            {
                return new List<OtherChargeModel>();
            }
        }

        public OtherChargeModel GetOtherChargeById(int id)
        {
            try
            {
                var OtherCharge = dbContext.OtherCharge.Where(row => row.RowKey == id)
                        .Select(row => new OtherChargeModel
                        {
                            RowKey = row.RowKey,
                            OtherChargeName = row.OtherChargeName,
                            IsActive = row.IsActive,
                            IsVehicleCharge = row.IsVehicleCharge ?? false
                        }).FirstOrDefault();
                if (OtherCharge == null)
                {
                    OtherCharge = new OtherChargeModel { IsActive = true };
                }
                return OtherCharge;
            }
            catch (Exception ex)
            {
                return new OtherChargeModel();
            }
        }

        public OtherChargeModel DeleteOtherCharge(OtherChargeModel model)
        {
            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    OtherCharge OtherChargeModel = dbContext.OtherCharge.SingleOrDefault(row => row.RowKey == model.RowKey);
                    dbContext.OtherCharge.Remove(OtherChargeModel);
                    dbContext.SaveChanges();
                    transaction.Commit();
                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                    // ActivityLog.CreateActivityLog(MenuConstants.OtherCharge, ActionConstants.Delete, DbConstants.LogType.Info, model.RowKey, model.Message);


                }
                catch (DbUpdateException ex)
                {
                    transaction.Rollback();
                    if (ex.GetBaseException().Message.ToUpper().Contains(ApplicationResources.ForeignKeyError.ToUpper()))
                    {
                        model.Message = ApplicationResources.CantDeleteOtherCharge;
                        model.IsSuccessful = false;

                        //  ActivityLog.CreateActivityLog(MenuConstants.OtherCharge, ActionConstants.Delete, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                    }
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    model.Message = ApplicationResources.FailedToDeleteOtherCharge;
                    model.IsSuccessful = false;

                    //  ActivityLog.CreateActivityLog(MenuConstants.OtherCharge, ActionConstants.Delete, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }


    }
}
