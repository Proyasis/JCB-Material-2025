using Pros.RSM.Business.Interfaces;
using Pros.RSM.Business.Resources;
using Pros.RSM.Business.Models.ViewModels;
using Pros.RSM.Data.DBContext;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Pros.RSM.Business.Services
{
    public class VehicleSubTypeService : IVehicleSubTypeService
    {

        private RSMContext dbContext;

        public VehicleSubTypeService(RSMContext objDB)
        {
            this.dbContext = objDB;
        }

        public VehicleSubTypeModel CreateVehicleSubType(VehicleSubTypeModel model)
        {
            var vehicleSubTypeCheck = dbContext.VehicleSubType.Where(row => row.VehicleSubTypeName.ToLower() == model.VehicleSubTypeName.ToLower()).ToList();
            VehicleSubType vehicleSubType = new VehicleSubType();

            if (vehicleSubTypeCheck.Count != 0)
            {
                model.Message = ApplicationResources.ErrorVehicleSubTypeExists;
                model.IsSuccessful = false;
                return model;
            }

            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    Int16 maxKey = dbContext.VehicleSubType.Select(p => p.RowKey).DefaultIfEmpty().Max();
                    vehicleSubType.RowKey = Convert.ToByte(maxKey + 1);
                    vehicleSubType.VehicleSubTypeName = model.VehicleSubTypeName;
                    vehicleSubType.IsActive = model.IsActive;
                    vehicleSubType.VehicleTypeKey = model.VehicleTypeKey;
                    vehicleSubType.CreatedBy = 1; // TO DO - This value should be from model
                    vehicleSubType.CreatedDate = DateTime.UtcNow; // TO DO - UtcNow is correct nor not??
                    dbContext.VehicleSubType.Add(vehicleSubType);

                    dbContext.SaveChanges();
                    transaction.Commit();
                    model.RowKey = vehicleSubType.RowKey;
                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                    //ActivityLog.CreateActivityLog(MenuConstant.Vehicle, ActionConstant.Add, DbConstants.LogType.Info, model.RowKey, model.Message); -- TO DO - Uncomment this line

                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    model.ExceptionMessage = ex.GetBaseException().Message;
                    model.Message = ApplicationResources.FailedToSaveVehicleType;
                    model.IsSuccessful = false;
                    //ActivityLog.CreateActivityLog(MenuConstant.Vehicle, ActionConstant.Add, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message); --TO DO - Uncomment this line
                }
            }

            return model;
        }

        public VehicleSubTypeModel UpdateVehicleSubType(VehicleSubTypeModel model)
        {

            var vehicleSubTypeCheck = dbContext.VehicleSubType.Where(row => row.VehicleSubTypeName.ToLower() == model.VehicleSubTypeName.ToLower() && row.RowKey != model.RowKey).ToList();
            VehicleSubType vehicleSubType = new VehicleSubType();

            if (vehicleSubTypeCheck.Count != 0)
            {
                model.Message = ApplicationResources.ErrorVehicleSubTypeExists;
                model.IsSuccessful = false;
                return model;
            }

            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    vehicleSubType = dbContext.VehicleSubType.SingleOrDefault(row => row.RowKey == model.RowKey);
                    vehicleSubType.VehicleSubTypeName = model.VehicleSubTypeName;
                    vehicleSubType.IsActive = model.IsActive;
                    vehicleSubType.VehicleTypeKey = model.VehicleTypeKey;
                    vehicleSubType.ModifiedBy = 1; // TO DO - This value should be from model
                    vehicleSubType.ModifiedDate = DateTime.UtcNow; // TO DO - UtcNow is correct nor not??
                    dbContext.SaveChanges();
                    transaction.Commit();

                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                    //ActivityLog.CreateActivityLog(MenuConstant.Vehicle, ActionConstant.Add, DbConstants.LogType.Info, model.RowKey, model.Message); -- TO DO - Uncomment this line
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    model.ExceptionMessage = ex.GetBaseException().Message;
                    model.Message = ApplicationResources.FailedToSaveVehicleSubType;
                    model.IsSuccessful = false;
                    //ActivityLog.CreateActivityLog(MenuConstant.Vehicle, ActionConstant.Add, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message); --TO DO - Uncomment this line
                }
            }

            return model;
        }


        public List<VehicleSubTypeModel> GetAllVehicleSubType(string searchText, byte VehicleType)
        {
            try
            {
                IQueryable<VehicleSubTypeModel> lstVehicleSubType = dbContext.VehicleSubType
                                      .Select(row => new VehicleSubTypeModel
                                      {
                                          RowKey = row.RowKey,
                                          VehicleSubTypeName = row.VehicleSubTypeName,
                                          IsActive = row.IsActive,
                                          VehicleTypeKey = row.VehicleTypeKey
                                      });

                if (VehicleType != 0)
                {
                    lstVehicleSubType = lstVehicleSubType.Where(row => row.VehicleTypeKey == VehicleType);
                }
                if (searchText != null)
                {
                    lstVehicleSubType = lstVehicleSubType.Where(row => row.VehicleSubTypeName.Contains(searchText));
                }

                return lstVehicleSubType.ToList();
            }
            catch (Exception ex)
            {
                return new List<VehicleSubTypeModel>();
            }
        }


        public List<VehicleSubTypeModel> GetSelectedVehicleSubTypes(byte? VehicleType)
        {
            try
            {
                var lstVehicleSubType = dbContext.VehicleSubType.Where(row => row.VehicleTypeKey == VehicleType)
                        .Select(row => new VehicleSubTypeModel
                        {
                            RowKey = row.RowKey,
                            VehicleSubTypeName = row.VehicleSubTypeName,
                            IsActive = row.IsActive,
                            VehicleTypeKey = row.VehicleTypeKey
                        }).ToList();

                return lstVehicleSubType;
            }
            catch (Exception ex)
            {
                return new List<VehicleSubTypeModel>();
            }
        }

        public VehicleSubTypeModel GetVehicleSubTypeById(int? id)
        {
            try
            {

                VehicleSubTypeModel model = new VehicleSubTypeModel();

                model = dbContext.VehicleSubType.Select(row => new VehicleSubTypeModel
                {
                    RowKey = row.RowKey,
                    VehicleTypeKey = row.VehicleTypeKey,
                    VehicleSubTypeName = row.VehicleSubTypeName,
                    IsActive = row.IsActive
                }).Where(x => x.RowKey == id).FirstOrDefault();

                if (model == null)
                {
                    model = new VehicleSubTypeModel();
                }

                return model;
            }
            catch (Exception ex)
            {
                // ActivityLog.CreateActivityLog(MenuConstants.VehicleSubType, ActionConstants.View, DbConstants.LogType.Error, id, ex.GetBaseException().Message);
                return new VehicleSubTypeModel();

            }
        }

        public VehicleSubTypeModel DeleteVehicleSubType(VehicleSubTypeModel model)
        {
            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    VehicleSubType VehicleSubTypeModel = dbContext.VehicleSubType.SingleOrDefault(row => row.RowKey == model.RowKey);
                    dbContext.VehicleSubType.Remove(VehicleSubTypeModel);
                    dbContext.SaveChanges();
                    transaction.Commit();
                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                    // ActivityLog.CreateActivityLog(MenuConstants.VehicleSubType, ActionConstants.Delete, DbConstants.LogType.Info, model.RowKey, model.Message);


                }
                catch (DbUpdateException ex)
                {
                    transaction.Rollback();
                    if (ex.GetBaseException().Message.ToUpper().Contains(ApplicationResources.ForeignKeyError.ToUpper()))
                    {
                        model.Message = ApplicationResources.CantDeleteVehicleSubType;
                        model.IsSuccessful = false;

                        //  ActivityLog.CreateActivityLog(MenuConstants.VehicleSubType, ActionConstants.Delete, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                    }
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    model.Message = ApplicationResources.FailedToDeleteVehicleSubType;
                    model.IsSuccessful = false;

                    //  ActivityLog.CreateActivityLog(MenuConstants.VehicleSubType, ActionConstants.Delete, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }
        public VehicleSubTypeModel CheckVehicleSubTypeNameExists(VehicleSubTypeModel model)
        {
            if (dbContext.VehicleSubType.Where(x => x.VehicleSubTypeName.ToLower() == model.VehicleSubTypeName.ToLower() && x.RowKey != model.RowKey).Any())
            {
                model.IsSuccessful = false;
                model.Message = ApplicationResources.ErrorVehicleSubTypeNameExists;
            }
            else
            {
                model.IsSuccessful = true;
                model.Message = "";
            }
            return model;
        }

    }
}
