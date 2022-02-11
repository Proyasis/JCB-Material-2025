using Microsoft.EntityFrameworkCore;
using Pros.RSM.Business.Interfaces;
using Pros.RSM.Business.Models.ViewModels;
using Pros.RSM.Business.Resources;
using Pros.RSM.Data.DBContext;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Pros.RSM.Business.Services
{
    public class GSTMasterService : IGSTMasterService
    {

        private RSMContext dbContext;

        public GSTMasterService(RSMContext objDB)
        {
            this.dbContext = objDB;
        }
        public GSTMasterModel CreateGSTMaster(GSTMasterModel model)
        {

            Gstmaster gstMaster = new Gstmaster();
            if (dbContext.Gstmaster.Where(x => x.Hsnsaccode.ToLower() == model.HSNSACCode.ToLower() && x.Description.ToLower() == model.Description.ToLower() && (x.CompanyKey ?? DbConstants.User.CompanyKey) == DbConstants.User.CompanyKey).Any())
            {
                model.IsSuccessful = false;
                model.Message = ApplicationResources.ErrorGSTMasterExists;
                return model;
            }

            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    long maxKey = dbContext.Gstmaster.Select(p => p.RowKey).DefaultIfEmpty().Max();
                    gstMaster.RowKey = Convert.ToByte(maxKey + 1);
                    gstMaster.Hsnsaccode = model.HSNSACCode;
                    gstMaster.Description = model.Description;
                    gstMaster.Cgstper = model.CGSTPer ?? 0;
                    gstMaster.Sgstper = model.SGSTPer ?? 0;
                    gstMaster.Igstper = model.IGSTPer ?? 0;
                    gstMaster.CessPer = model.CessPer ?? 0;
                    gstMaster.Description = model.Description;
                    gstMaster.IsActive = model.IsActive;
                    dbContext.Gstmaster.Add(gstMaster);

                    dbContext.SaveChanges();
                    transaction.Commit();
                    model.RowKey = gstMaster.RowKey;
                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                    ActivityLog.CreateActivityLog(MenuConstants.GSTMaster, ActionConstants.Add, DbConstants.LogType.Info, model.RowKey, model.Message);

                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    model.ExceptionMessage = ex.GetBaseException().Message;
                    model.Message = ApplicationResources.FailedToSaveGSTMaster;
                    model.IsSuccessful = false;
                    ActivityLog.CreateActivityLog(MenuConstants.Vehicle, ActionConstants.Add, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }

        public GSTMasterModel UpdateGSTMaster(GSTMasterModel model)
        {
            Gstmaster gstMaster = new Gstmaster();
            if (dbContext.Gstmaster.Where(x => x.Hsnsaccode.ToLower() == model.HSNSACCode.ToLower() && x.Description.ToLower() == model.Description.ToLower() && x.RowKey != model.RowKey && (x.CompanyKey ?? DbConstants.User.CompanyKey) == DbConstants.User.CompanyKey).Any())
            {
                model.IsSuccessful = false;
                model.Message = ApplicationResources.ErrorGSTMasterExists;
                return model;
            }
            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    gstMaster = dbContext.Gstmaster.SingleOrDefault(row => row.RowKey == model.RowKey);
                    gstMaster.Hsnsaccode = model.HSNSACCode;
                    gstMaster.Description = model.Description;
                    gstMaster.Cgstper = model.CGSTPer ?? 0;
                    gstMaster.Sgstper = model.SGSTPer ?? 0;
                    gstMaster.Igstper = model.IGSTPer ?? 0;
                    gstMaster.CessPer = model.CessPer ?? 0;
                    gstMaster.Description = model.Description;
                    gstMaster.IsActive = model.IsActive;

                    dbContext.SaveChanges();
                    transaction.Commit();
                    model.RowKey = gstMaster.RowKey;
                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                    ActivityLog.CreateActivityLog(MenuConstants.GSTMaster, ActionConstants.Edit, DbConstants.LogType.Info, model.RowKey, model.Message);

                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    model.ExceptionMessage = ex.GetBaseException().Message;
                    model.Message = ApplicationResources.FailedToSaveGSTMaster;
                    model.IsSuccessful = false;
                    ActivityLog.CreateActivityLog(MenuConstants.Vehicle, ActionConstants.Edit, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }

        public GSTMasterModel DeleteGSTMaster(GSTMasterModel model)
        {
            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    Gstmaster gstMaster = dbContext.Gstmaster.SingleOrDefault(row => row.RowKey == model.RowKey);
                    dbContext.Gstmaster.Remove(gstMaster);
                    dbContext.SaveChanges();
                    transaction.Commit();
                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                    ActivityLog.CreateActivityLog(MenuConstants.GSTMaster, ActionConstants.Delete, DbConstants.LogType.Info, model.RowKey, model.Message);


                }
                catch (DbUpdateException ex)
                {
                    transaction.Rollback();
                    if (ex.GetBaseException().Message.ToUpper().Contains(ApplicationResources.ForeignKeyError.ToUpper()))
                    {
                        model.Message = ApplicationResources.CantDeleteGSTMaster;
                        model.IsSuccessful = false;

                        ActivityLog.CreateActivityLog(MenuConstants.GSTMaster, ActionConstants.Delete, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                    }
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    model.Message = ApplicationResources.FailedToDeleteGSTMaster;
                    model.IsSuccessful = false;

                    ActivityLog.CreateActivityLog(MenuConstants.GSTMaster, ActionConstants.Delete, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }

        public List<GSTMasterModel> GetAllGSTMaster(string searchText)
        {
            try
            {
                var GSTMasterList = dbContext.Gstmaster.Where(row => (row.CompanyKey ?? DbConstants.User.CompanyKey) == DbConstants.User.CompanyKey && (row.Hsnsaccode.Contains(searchText ?? "") || row.Description.Contains(searchText ?? "")))
                                      .Select(row => new GSTMasterModel
                                      {
                                          RowKey = row.RowKey,
                                          HSNSACCode = row.Hsnsaccode,
                                          Description = row.Description,
                                          CGSTPer = row.Cgstper,
                                          SGSTPer = row.Sgstper,
                                          IGSTPer = row.Igstper,
                                          CompanyKey = row.CompanyKey,
                                          IsActive = row.IsActive
                                      }).ToList();
                return GSTMasterList;
            }
            catch (Exception)
            {
                return new List<GSTMasterModel>();
            }
        }

        public GSTMasterModel GetGSTMasterById(long? id)
        {
            try
            {
                GSTMasterModel model = new GSTMasterModel();
                model = dbContext.Gstmaster.Select(row => new GSTMasterModel
                {
                    RowKey = row.RowKey,
                    HSNSACCode = row.Hsnsaccode,
                    Description = row.Description,
                    CGSTPer = row.Cgstper,
                    SGSTPer = row.Sgstper,
                    IGSTPer = row.Igstper,
                    CessPer = row.CessPer,
                    IsActive = row.IsActive
                }).Where(x => x.RowKey == id).FirstOrDefault();
                if (model == null)
                {
                    model = new GSTMasterModel();
                }
                return model;
            }
            catch (Exception ex)
            {
                ActivityLog.CreateActivityLog(MenuConstants.GSTMaster, ActionConstants.View, DbConstants.LogType.Error, id, ex.GetBaseException().Message);
                return new GSTMasterModel();

            }
        }


    }
}
