using Pros.RSM.Business.Interfaces;
using Pros.RSM.Business.Resources;
using Pros.RSM.Business.Models.ViewModels;
using Pros.RSM.Data.DBContext;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace Pros.RSM.Business.Services
{
    public class RentTypeService : IRentTypeService
    {

        private RSMContext dbContext;

        public RentTypeService(RSMContext objDB)
        {
            this.dbContext = objDB;
        }

        public RentTypeModel CreateRentType(RentTypeModel model)
        {
            var RentTypeCheck = dbContext.RentType.Where(row => row.RentTypeName.ToLower() == model.RentTypeName.ToLower()).ToList();
            RentType RentType = new RentType();
            if (RentTypeCheck.Count != 0)
            {
                model.Message = ApplicationResources.ErrorRentTypeExists;
                model.IsSuccessful = false;
                return model;
            }

            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    byte maxKey = dbContext.RentType.Select(p => p.RowKey).DefaultIfEmpty().Max();
                    RentType.RowKey = Convert.ToByte(maxKey + 1);
                    RentType.RentTypeName = model.RentTypeName;
                    RentType.IsActive = model.IsActive;
                    dbContext.RentType.Add(RentType);

                    dbContext.SaveChanges();
                    transaction.Commit();
                    model.RowKey = RentType.RowKey;
                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                    ActivityLog.CreateActivityLog(MenuConstants.RentType, ActionConstants.Add, DbConstants.LogType.Info, model.RowKey, model.Message);

                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    model.ExceptionMessage = ex.GetBaseException().Message;
                    model.Message = ApplicationResources.FailedToSaveRentType;
                    model.IsSuccessful = false;
                    ActivityLog.CreateActivityLog(MenuConstants.RentType, ActionConstants.Add, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }

        public RentTypeModel UpdateRentType(RentTypeModel model)
        {
            var RentTypeCheck = dbContext.RentType.Where(row => row.RentTypeName.ToLower() == model.RentTypeName.ToLower() && row.RowKey != model.RowKey).ToList();
            RentType RentType = new RentType();

            if (RentTypeCheck.Count != 0)
            {
                model.Message = ApplicationResources.ErrorRentTypeExists;
                model.IsSuccessful = false;
                return model;
            }

            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    RentType = dbContext.RentType.SingleOrDefault(row => row.RowKey == model.RowKey);
                    RentType.RentTypeName = model.RentTypeName;
                    RentType.IsActive = model.IsActive;
                    dbContext.SaveChanges();
                    transaction.Commit();

                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                    ActivityLog.CreateActivityLog(MenuConstants.RentType, ActionConstants.Edit, DbConstants.LogType.Info, model.RowKey, model.Message);
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    model.ExceptionMessage = ex.GetBaseException().Message;
                    model.Message = ApplicationResources.FailedToSaveRentType;
                    model.IsSuccessful = false;
                    ActivityLog.CreateActivityLog(MenuConstants.RentType, ActionConstants.Edit, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }

        public RentTypeModel GetRentTypeById(byte id)
        {

            try
            {
                var RentType = dbContext.RentType.Where(row => row.RowKey == id)
                        .Select(row => new RentTypeModel
                        {
                            RowKey = row.RowKey,
                            RentTypeName = row.RentTypeName,
                            IsActive = row.IsActive
                        }).FirstOrDefault();

                return RentType;
            }
            catch (Exception ex)
            {
                return new RentTypeModel();
            }
        }

        public List<RentTypeModel> GetAllRentType(string searchText)
        {
            try
            {
                var lstRentType = dbContext.RentType.Where(row=>row.RentTypeName.Contains(searchText??""))
                        .Select(row => new RentTypeModel
                        {
                            RowKey = row.RowKey,
                            RentTypeName = row.RentTypeName,
                            IsActive = row.IsActive
                        }).ToList();

                return lstRentType;
            }
            catch (Exception ex)
            {
                return new List<RentTypeModel>();
            }
        }



    }
}
