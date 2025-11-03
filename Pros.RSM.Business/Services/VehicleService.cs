using Pros.RSM.Business.Interfaces;
using Pros.RSM.Business.Resources;
using Pros.RSM.Business.Models.ViewModels;
using Pros.RSM.Data.DBContext;
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Pros.RSM.Business.Services
{
    public class VehicleService : IVehicleService
    {
        private RSMContext dbContext;

        public VehicleService(RSMContext objDB)
        {
            this.dbContext = objDB;
        }

        public VehicleModel CreateVehicle(VehicleModel model)
        {
            var vehicleCheck = dbContext.Vehicle.Where(row => row.CompanyKey == DbConstants.User.CompanyKey && row.VehicleName.ToLower() == model.VehicleName.ToLower() && row.RegistrationNumber.ToLower() == model.RegistrationNumber.ToLower()).ToList();
            Vehicle vehicle = new Vehicle();


            if (vehicleCheck.Count != 0)
            {
                model.Message = ApplicationResources.ErrorVehicleExists;
                model.IsSuccessful = false;
                return model;
            }

            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    Int32 maxKey = dbContext.Vehicle.Select(p => p.RowKey).DefaultIfEmpty().Max();
                    vehicle.RowKey = maxKey + 1;
                    vehicle.VehicleName = model.VehicleName;
                    vehicle.VehicleTypeKey = model.VehicleTypeKey;
                    //vehicle.VehicleSubTypeKey = model.VehicleSubTypeKey;
                    vehicle.RegistrationNumber = model.RegistrationNumber;
                    vehicle.ChassisNumber = model.ChassisNumber;
                    vehicle.EngineNumber = model.EngineNumber;
                    vehicle.PurchaseDate = model.PurchaseDate;
                    vehicle.InsuranceDate = model.InsuranceDate;
                    vehicle.IsActive = model.IsActive;
                    vehicle.RentTypeKey = model.RentTypeKey;
                    vehicle.RentAmount = model.RentAmount;
                    vehicle.IncRentAmount = model.RentWithGSTAmount;
                    dbContext.Vehicle.Add(vehicle);

                    dbContext.SaveChanges();
                    transaction.Commit();
                    model.RowKey = vehicle.RowKey;
                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                    ActivityLog.CreateActivityLog(MenuConstants.Vehicle, ActionConstants.Add, DbConstants.LogType.Info, model.RowKey, model.Message);

                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    model.ExceptionMessage = ex.GetBaseException().Message;
                    model.Message = ApplicationResources.FailedToSaveVehicle;
                    model.IsSuccessful = false;
                    ActivityLog.CreateActivityLog(MenuConstants.Vehicle, ActionConstants.Add, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }

        public VehicleModel UpdateVehicle(VehicleModel model)
        {


            var vehicleCheck = dbContext.Vehicle.Where(row => row.VehicleName.ToLower() == model.VehicleName.ToLower() && row.RegistrationNumber.ToLower() == model.RegistrationNumber.ToLower() && row.RowKey != model.RowKey).ToList();
            Vehicle vehicle = new Vehicle();

            if (vehicleCheck.Count != 0)
            {
                model.Message = ApplicationResources.ErrorVehicleExists;
                model.IsSuccessful = false;
                return model;
            }

            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    vehicle = dbContext.Vehicle.SingleOrDefault(row => row.RowKey == model.RowKey);
                    vehicle.VehicleName = model.VehicleName;
                    vehicle.VehicleTypeKey = model.VehicleTypeKey;
                    //vehicle.VehicleSubTypeKey = model.VehicleSubTypeKey;
                    vehicle.RegistrationNumber = model.RegistrationNumber;
                    vehicle.ChassisNumber = model.ChassisNumber;
                    vehicle.EngineNumber = model.EngineNumber;
                    vehicle.PurchaseDate = model.PurchaseDate;
                    vehicle.InsuranceDate = model.InsuranceDate;
                    vehicle.IsActive = model.IsActive;
                    vehicle.RentTypeKey = model.RentTypeKey;
                    vehicle.RentAmount = model.RentAmount;
                    vehicle.IncRentAmount = model.RentWithGSTAmount;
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
                    model.Message = ApplicationResources.FailedToSaveVehicle;
                    model.IsSuccessful = false;
                    ActivityLog.CreateActivityLog(MenuConstants.Vehicle, ActionConstants.Add, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }

        public List<VehicleModel> GetAllVehicle(string searchText, byte VehicleType)
        {
            try
            {
                var lstVehicle = (from v in dbContext.Vehicle
                                  join vt in dbContext.VehicleType on v.VehicleTypeKey equals vt.RowKey
                                  where (v.CompanyKey == DbConstants.User.CompanyKey) &&
                                        (v.VehicleName.Contains(searchText) || v.RegistrationNumber.Contains(searchText))
                                  select new VehicleModel
                                  {
                                      RowKey = v.RowKey,
                                      VehicleName = v.VehicleName,
                                      VehicleTypeKey = v.VehicleTypeKey,
                                      RegistrationNumber = v.RegistrationNumber,
                                      ChassisNumber = v.ChassisNumber,
                                      EngineNumber = v.EngineNumber,
                                      PurchaseDate = v.PurchaseDate,
                                      InsuranceDate = v.InsuranceDate,
                                      IsActive = v.IsActive,
                                      VehicleCategory = vt.VehicleCategory 
                                  });

                if (VehicleType != 0)
                {
                    lstVehicle = lstVehicle.Where(row => row.VehicleTypeKey == VehicleType);
                }

                return lstVehicle.ToList();
            }
            catch (Exception ex)
            {
                return new List<VehicleModel>();
            }
        }


        public VehicleModel GetVehicleById(int? id)
        {
            try
            {

                VehicleModel model = new VehicleModel();


                model = dbContext.Vehicle.Select(row => new VehicleModel
                {
                    RowKey = row.RowKey,
                    VehicleTypeKey = row.VehicleTypeKey,
                    //VehicleSubTypeKey = row.VehicleSubTypeKey,
                    VehicleName = row.VehicleName,
                    RegistrationNumber = row.RegistrationNumber,
                    ChassisNumber = row.ChassisNumber,
                    EngineNumber = row.EngineNumber,
                    PurchaseDate = row.PurchaseDate,
                    InsuranceDate = row.InsuranceDate,
                    IsActive = row.IsActive,
                    RentTypeKey = row.RentTypeKey,
                    RentAmount = row.RentAmount,
                    RentWithGSTAmount = row.IncRentAmount
                }).Where(x => x.RowKey == id).FirstOrDefault();

                if (model == null)
                {
                    model = new VehicleModel();
                }

                return model;
            }
            catch (Exception ex)

            {
                // ActivityLog.CreateActivityLog(MenuConstants.Department, ActionConstants.View, DbConstants.LogType.Error, id, ex.GetBaseException().Message);
                return new VehicleModel();

            }
        }

        public List<VehicleModel> GetSelectedVehicles(byte vehicleTypeKey)
        {
            try
            {
                var lstVehicle = dbContext.Vehicle.Where(r => r.VehicleTypeKey == vehicleTypeKey)
                        .Select(row => new VehicleModel
                        {
                            RowKey = row.RowKey,
                            VehicleName = row.VehicleName,
                            VehicleTypeKey = row.VehicleTypeKey,
                            //VehicleSubTypeKey = row.VehicleSubTypeKey,
                            RegistrationNumber = row.RegistrationNumber,
                            ChassisNumber = row.ChassisNumber,
                            EngineNumber = row.EngineNumber,
                            PurchaseDate = row.PurchaseDate,
                            InsuranceDate = row.InsuranceDate,
                            IsActive = row.IsActive
                        }).ToList();

                return lstVehicle;
            }
            catch (Exception ex)
            {
                return new List<VehicleModel>();
            }
        }
        public VehicleModel DeleteVehicle(VehicleModel model)
        {
            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    Vehicle VehicleModel = dbContext.Vehicle.SingleOrDefault(row => row.RowKey == model.RowKey);
                    dbContext.Vehicle.Remove(VehicleModel);
                    dbContext.SaveChanges();
                    transaction.Commit();
                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                    // ActivityLog.CreateActivityLog(MenuConstants.Vehicle, ActionConstants.Delete, DbConstants.LogType.Info, model.RowKey, model.Message);


                }
                catch (DbUpdateException ex)
                {
                    transaction.Rollback();
                    if (ex.GetBaseException().Message.ToUpper().Contains(ApplicationResources.ForeignKeyError.ToUpper()))
                    {
                        model.Message = ApplicationResources.CantDeleteVehicle;
                        model.IsSuccessful = false;

                        //  ActivityLog.CreateActivityLog(MenuConstants.Vehicle, ActionConstants.Delete, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                    }
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    model.Message = ApplicationResources.FailedToDeleteVehicle;
                    model.IsSuccessful = false;

                    //  ActivityLog.CreateActivityLog(MenuConstants.Vehicle, ActionConstants.Delete, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }

        public VehicleModel CheckVehicleNameExists(VehicleModel model)
        {
            if (dbContext.Vehicle.Where(x => x.VehicleName.ToLower() == model.VehicleName.ToLower() && x.RowKey != model.RowKey && x.CompanyKey == DbConstants.User.CompanyKey).Any())
            {
                model.IsSuccessful = false;
                model.Message = ApplicationResources.ErrorVehicleNameExists;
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
