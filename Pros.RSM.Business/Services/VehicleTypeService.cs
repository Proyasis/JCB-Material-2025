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
    public class VehicleTypeService : IVehicleTypeService
    {

        private RSMContext dbContext;

        public VehicleTypeService(RSMContext objDB)
        {
            this.dbContext = objDB;
        }

        public VehicleTypeModel CreateVehicleType(VehicleTypeModel model)
        {
            var vehicleTypeCheck = dbContext.VehicleType.Where(row => (row.CompanyKey ?? DbConstants.User.CompanyKey) == DbConstants.User.CompanyKey && row.VehicleTypeName.ToLower() == model.VehicleTypeName.ToLower()).ToList();
            VehicleType vehicleType = new VehicleType();



            if (vehicleTypeCheck.Count != 0)
            {
                model.Message = ApplicationResources.ErrorVehicleTypeExists;
                model.IsSuccessful = false;
                return model;
            }

            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    byte maxKey = dbContext.VehicleType.Select(p => p.RowKey).DefaultIfEmpty().Max();
                    vehicleType.RowKey = Convert.ToByte(maxKey + 1);
                    vehicleType.VehicleTypeName = model.VehicleTypeName;
                    vehicleType.ShowMeterReading = model.ShowMeterReading;
                    vehicleType.GstmasterKey = model.GSTMasterKey;
                    vehicleType.IsActive = model.IsActive;
                    vehicleType.VehicleCategory = model.VehicleCategory;
                    dbContext.VehicleType.Add(vehicleType);

                    dbContext.SaveChanges();
                    transaction.Commit();
                    model.RowKey = vehicleType.RowKey;
                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                    ActivityLog.CreateActivityLog(MenuConstants.Vehicle, ActionConstants.Add, DbConstants.LogType.Info, model.RowKey, model.Message);

                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    model.ExceptionMessage = ex.GetBaseException().Message;
                    model.Message = ApplicationResources.FailedToSaveVehicleType;
                    model.IsSuccessful = false;
                    ActivityLog.CreateActivityLog(MenuConstants.Vehicle, ActionConstants.Add, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }

        public VehicleTypeModel UpdateVehicleType(VehicleTypeModel model)
        {


            var vehicleTypeCheck = dbContext.VehicleType.Where(row => (row.CompanyKey ?? DbConstants.User.CompanyKey) == DbConstants.User.CompanyKey && row.VehicleTypeName.ToLower() == model.VehicleTypeName.ToLower() && row.RowKey != model.RowKey).ToList();
            VehicleType vehicleType = new VehicleType();

            if (vehicleTypeCheck.Count != 0)
            {
                model.Message = ApplicationResources.ErrorVehicleTypeExists;
                model.IsSuccessful = false;
                return model;
            }

            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    vehicleType = dbContext.VehicleType.SingleOrDefault(row => row.RowKey == model.RowKey);
                    vehicleType.VehicleTypeName = model.VehicleTypeName;
                    vehicleType.IsActive = model.IsActive;
                    vehicleType.ShowMeterReading = model.ShowMeterReading;
                    vehicleType.GstmasterKey = model.GSTMasterKey;
                    vehicleType.VehicleCategory = model.VehicleCategory;
                    dbContext.SaveChanges();
                    transaction.Commit();

                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                    ActivityLog.CreateActivityLog(MenuConstants.Vehicle, ActionConstants.Add, DbConstants.LogType.Info, model.RowKey, model.Message);
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    model.ExceptionMessage = ex.GetBaseException().Message;
                    model.Message = ApplicationResources.FailedToSaveVehicleType;
                    model.IsSuccessful = false;
                    ActivityLog.CreateActivityLog(MenuConstants.Vehicle, ActionConstants.Add, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }

        public List<VehicleTypeModel> GetAllVehicleType(string searchText)
        {
            try
            {
                var VehicleTypeList = dbContext.VehicleType.Where(row => (row.CompanyKey ?? DbConstants.User.CompanyKey) == DbConstants.User.CompanyKey && row.VehicleTypeName.Contains(searchText ?? ""))
                                      .Select(row => new VehicleTypeModel
                                      {
                                          RowKey = row.RowKey,
                                          VehicleTypeName = row.VehicleTypeName,
                                          CompanyKey = row.CompanyKey,
                                          VehicleCategory = row.VehicleCategory,
                                          // IsActiveText = p.IsActive == true ? ApplicationResources.Yes : ApplicationResources.No
                                          IsActive = row.IsActive
                                      }).ToList();
                return VehicleTypeList;
            }
            catch (Exception ex)
            {
                return new List<VehicleTypeModel>();
            }
        }

        public VehicleTypeModel GetVehicleTypeById(int? id)
        {
            try
            {
                VehicleTypeModel model = new VehicleTypeModel();
                model = dbContext.VehicleType.Select(row => new VehicleTypeModel
                {
                    RowKey = row.RowKey,
                    VehicleTypeName = row.VehicleTypeName,
                    ShowMeterReading = row.ShowMeterReading,
                    IsActive = row.IsActive,
                    GSTMasterKey = row.GstmasterKey,
                    VehicleCategory = row.VehicleCategory
                }).Where(x => x.RowKey == id).FirstOrDefault();
                if (model == null)
                {
                    model = new VehicleTypeModel();
                }
                return model;
            }
            catch (Exception ex)
            {
                // ActivityLog.CreateActivityLog(MenuConstants.VehicleType, ActionConstants.View, DbConstants.LogType.Error, id, ex.GetBaseException().Message);
                return new VehicleTypeModel();

            }
        }
        public VehicleTypeModel DeleteVehicleType(VehicleTypeModel model)
        {
            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    VehicleType VehicleTypeModel = dbContext.VehicleType.SingleOrDefault(row => row.RowKey == model.RowKey);
                    dbContext.VehicleType.Remove(VehicleTypeModel);
                    dbContext.SaveChanges();
                    transaction.Commit();
                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                    // ActivityLog.CreateActivityLog(MenuConstants.VehicleType, ActionConstants.Delete, DbConstants.LogType.Info, model.RowKey, model.Message);


                }
                catch (DbUpdateException ex)
                {
                    transaction.Rollback();
                    if (ex.GetBaseException().Message.ToUpper().Contains(ApplicationResources.ForeignKeyError.ToUpper()))
                    {
                        model.Message = ApplicationResources.CantDeleteVehicleType;
                        model.IsSuccessful = false;

                        //  ActivityLog.CreateActivityLog(MenuConstants.VehicleType, ActionConstants.Delete, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                    }
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    model.Message = ApplicationResources.FailedToDeleteVehicleType;
                    model.IsSuccessful = false;

                    //  ActivityLog.CreateActivityLog(MenuConstants.VehicleType, ActionConstants.Delete, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }
        public VehicleTypeModel CheckVehicleTypeNameExists(VehicleTypeModel model)
        {
            if (dbContext.VehicleType.Where(x => x.VehicleTypeName.ToLower() == model.VehicleTypeName.ToLower() && x.RowKey != model.RowKey && (x.CompanyKey ?? DbConstants.User.CompanyKey) == DbConstants.User.CompanyKey).Any())
            {
                model.IsSuccessful = false;
                model.Message = ApplicationResources.ErrorVehicleTypeNameExists;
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
