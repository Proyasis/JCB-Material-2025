using Pros.RSM.Business.Models.ViewModels;
using Pros.RSM.Business.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using Pros.RSM.Data.DBContext;
using System.Linq;
using Pros.RSM.Business.Resources;
using Microsoft.EntityFrameworkCore;

namespace Pros.RSM.Business.Services
{
    public class VehicleRentService : IVehicleRentService
    {
        private RSMContext dbContext;

        public VehicleRentService(RSMContext objDB)
        {
            this.dbContext = objDB;
        }
        public VehicleRentModel CreateVehicleRent(VehicleRentModel model)
        {

            using (var transaction = dbContext.Database.BeginTransaction())
            {
                VehicleRent vehicleRent = new VehicleRent();

                try
                {
                    Int64 maxKey = dbContext.VehicleRent.Select(p => p.RowKey).DefaultIfEmpty().Max();
                    vehicleRent.RowKey = ++maxKey;
                    vehicleRent.VehicleKey = model.VehicleKey;
                    vehicleRent.VehicleTypeKey = model.VehicleTypeKey;
                    vehicleRent.CustomerKey = model.CustomerKey;
                    CreateVehicleRentDetail(model.VehicleRentDetails.Where(row => row.RowKey == 0).ToList(), vehicleRent.RowKey);
                    dbContext.VehicleRent.Add(vehicleRent);
                    dbContext.SaveChanges();
                    transaction.Commit();
                    model.RowKey = vehicleRent.RowKey;
                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                    ActivityLog.CreateActivityLog(MenuConstants.Vehicle, ActionConstants.Add, DbConstants.LogType.Info, model.RowKey, model.Message);

                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    model.ExceptionMessage = ex.GetBaseException().Message;
                    model.Message = ApplicationResources.FailedToSaveTrip;
                    model.IsSuccessful = false;
                    ActivityLog.CreateActivityLog(MenuConstants.Vehicle, ActionConstants.Add, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }

        public VehicleRentModel UpdateVehicleRent(VehicleRentModel model)
        {
            using (var transaction = dbContext.Database.BeginTransaction())
            {
                VehicleRent vehicleRent = new VehicleRent();

                try
                {
                    vehicleRent = dbContext.VehicleRent.SingleOrDefault(row => row.RowKey == model.RowKey);
                    vehicleRent.VehicleKey = model.VehicleKey;
                    vehicleRent.VehicleTypeKey = model.VehicleTypeKey;
                    vehicleRent.CustomerKey = model.CustomerKey;
                    UpdateVehicleRentDetail(model.VehicleRentDetails.Where(row => row.RowKey == 0).ToList());
                    CreateVehicleRentDetail(model.VehicleRentDetails.Where(row => row.RowKey == 0).ToList(), vehicleRent.RowKey);

                    dbContext.SaveChanges();
                    transaction.Commit();
                    model.RowKey = vehicleRent.RowKey;
                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                    ActivityLog.CreateActivityLog(MenuConstants.Vehicle, ActionConstants.Add, DbConstants.LogType.Info, model.RowKey, model.Message);

                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    model.ExceptionMessage = ex.GetBaseException().Message;
                    model.Message = ApplicationResources.FailedToSaveTrip;
                    model.IsSuccessful = false;
                    ActivityLog.CreateActivityLog(MenuConstants.Vehicle, ActionConstants.Add, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }


        public List<VehicleRentModel> GetAllVehicleRent(VehicleRentModel model)
        {
            try
            {
                IQueryable<VehicleRentModel> lstvehicleRent = dbContext.VehicleRent.Where(row => row.CompanyKey == DbConstants.User.CompanyKey)
                        .Select(row => new VehicleRentModel
                        {
                            RowKey = row.RowKey,
                            CustomerKey = row.CustomerKey,
                            CustomerName = row.CustomerKeyNavigation.CustomerName,
                            VehicleKey = row.VehicleKey,
                            VehicleName = row.VehicleTypeKeyNavigation.VehicleTypeName,
                            VehicleTypeKey = row.VehicleTypeKey,
                            VehicleTypeName = row.VehicleTypeKeyNavigation.VehicleTypeName
                        });
                if ((model.CustomerKey ?? 0) != 0)
                {
                    lstvehicleRent = lstvehicleRent.Where(row => row.CustomerKey == model.CustomerKey);
                }
                if (model.VehicleTypeKey != 0)
                {
                    lstvehicleRent = lstvehicleRent.Where(row => row.VehicleTypeKey == model.VehicleTypeKey);
                }
                if ((model.VehicleKey ?? 0) != 0)
                {
                    lstvehicleRent = lstvehicleRent.Where(row => row.VehicleKey == model.VehicleKey);
                }

                return lstvehicleRent.ToList();
            }
            catch (Exception ex)
            {
                return new List<VehicleRentModel>();
            }
        }

        public VehicleRentModel GetVehicleRentById(long? id)
        {
            try
            {

                VehicleRentModel model = new VehicleRentModel();


                model = dbContext.VehicleRent.Where(x => x.RowKey == id).Select(row => new VehicleRentModel
                {
                    RowKey = row.RowKey,
                    CustomerKey = row.CustomerKey,
                    VehicleTypeKey = row.VehicleTypeKey,
                    VehicleKey = row.VehicleKey

                }).FirstOrDefault();

                if (model == null)
                {
                    model = new VehicleRentModel();

                }

                return model;
            }
            catch (Exception ex)

            {
                // ActivityLog.CreateActivityLog(MenuConstants.VehicleRent, ActionConstants.View, DbConstants.LogType.Error, id, ex.GetBaseException().Message);
                return new VehicleRentModel();

            }
        }

        public VehicleRentModel FillVehicleRentDetails(VehicleRentModel model)
        {
            var vehicleKey = model.VehicleKey;
            model = dbContext.VehicleRent.Where(row => row.VehicleTypeKey == model.VehicleTypeKey
            && (row.VehicleKey ?? model.VehicleKey) == model.VehicleKey
            && (row.CustomerKey ?? model.CustomerKey) == model.CustomerKey
            ).Select(row => new VehicleRentModel
            {
                RowKey = row.RowKey,
                RentTypeUnitName = row.VehicleKeyNavigation.RentTypeKeyNavigation.RentTypeCode,
                VehicleRentDetails = row.VehicleRentDetail.Select(x => new VehicleRentDetailModel
                {
                    RowKey = x.RowKey,
                    FromRange = x.StartRange,
                    ToRange = x.EndRange,
                    RentAmount = x.Amount,
                    IsMinimum = x.IsMinimum
                }).ToList()
            }).FirstOrDefault();
            if (model == null)
            {
                model = new VehicleRentModel { VehicleKey = vehicleKey };
                model.RentTypeUnitName = dbContext.Vehicle.Where(row => row.RowKey == model.VehicleKey).Select(row => row.RentTypeKeyNavigation.RentTypeCode).FirstOrDefault();
                if (model.VehicleRentDetails.Count == 0)
                {
                    model.VehicleRentDetails.Add(new VehicleRentDetailModel { FromRange = 1 });
                }
            }
            return model;
        }
        private void CreateVehicleRentDetail(List<VehicleRentDetailModel> modelList, long VehicleRentKey)
        {
            foreach (VehicleRentDetailModel model in modelList)
            {
                VehicleRentDetail vehicleRentDetail = new VehicleRentDetail();
                Int64 maxKey = dbContext.VehicleRentDetail.Select(p => p.RowKey).DefaultIfEmpty().Max();
                vehicleRentDetail.RowKey = ++maxKey;
                vehicleRentDetail.VehicleRentKey = VehicleRentKey;
                vehicleRentDetail.StartRange = model.FromRange;
                vehicleRentDetail.EndRange = model.ToRange;
                vehicleRentDetail.Amount = model.RentAmount ?? 0;
                vehicleRentDetail.IsMinimum = model.IsMinimum;
                dbContext.VehicleRentDetail.Add(vehicleRentDetail);
            }


        }
        private void UpdateVehicleRentDetail(List<VehicleRentDetailModel> modelList)
        {
            foreach (VehicleRentDetailModel model in modelList)
            {
                VehicleRentDetail vehicleRentDetail = new VehicleRentDetail();
                vehicleRentDetail = dbContext.VehicleRentDetail.SingleOrDefault(row => row.RowKey == model.RowKey);
                vehicleRentDetail.StartRange = model.FromRange;
                vehicleRentDetail.EndRange = model.ToRange;
                vehicleRentDetail.Amount = model.RentAmount ?? 0;
                vehicleRentDetail.IsMinimum = model.IsMinimum;
            }

        }
        public VehicleRentModel DeleteVehicleRent(VehicleRentModel model)
        {
            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    VehicleRent VehicleRentModel = dbContext.VehicleRent.SingleOrDefault(row => row.RowKey == model.RowKey);
                    dbContext.VehicleRentDetail.RemoveRange(VehicleRentModel.VehicleRentDetail);
                    dbContext.VehicleRent.Remove(VehicleRentModel);
                    dbContext.SaveChanges();
                    transaction.Commit();
                    model.Message = ApplicationResources.Success;
                    model.IsSuccessful = true;
                    // ActivityLog.CreateActivityLog(MenuConstants.VehicleRent, ActionConstants.Delete, DbConstants.LogType.Info, model.RowKey, model.Message);


                }
                catch (DbUpdateException ex)
                {
                    transaction.Rollback();
                    if (ex.GetBaseException().Message.ToUpper().Contains(ApplicationResources.ForeignKeyError.ToUpper()))
                    {
                        model.Message = ApplicationResources.CantDeleteVehicleRent;
                        model.IsSuccessful = false;

                        //  ActivityLog.CreateActivityLog(MenuConstants.VehicleRent, ActionConstants.Delete, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                    }
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    model.Message = ApplicationResources.FailedToDeleteVehicleRent;
                    model.IsSuccessful = false;

                    //  ActivityLog.CreateActivityLog(MenuConstants.VehicleRent, ActionConstants.Delete, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return model;
        }

        public VehicleRentModel DeleteVehicleRentDetail(VehicleRentDetailModel model)
        {
            VehicleRentModel objViewModel = new VehicleRentModel();

            using (var transaction = dbContext.Database.BeginTransaction())
            {
                try
                {
                    VehicleRentDetail VehicleRentDetailModel = dbContext.VehicleRentDetail.SingleOrDefault(row => row.RowKey == model.RowKey);
                    dbContext.VehicleRentDetail.Remove(VehicleRentDetailModel);
                    dbContext.SaveChanges();
                    transaction.Commit();
                    objViewModel.Message = ApplicationResources.Success;
                    objViewModel.IsSuccessful = true;
                    // ActivityLog.CreateActivityLog(MenuConstants.VehicleRent, ActionConstants.Delete, DbConstants.LogType.Info, model.RowKey, model.Message);


                }
                catch (DbUpdateException ex)
                {
                    transaction.Rollback();
                    if (ex.GetBaseException().Message.ToUpper().Contains(ApplicationResources.ForeignKeyError.ToUpper()))
                    {
                        objViewModel.Message = ApplicationResources.CantDeleteVehicleRent;
                        objViewModel.IsSuccessful = false;

                        //  ActivityLog.CreateActivityLog(MenuConstants.VehicleRent, ActionConstants.Delete, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                    }
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    objViewModel.Message = ApplicationResources.FailedToDeleteVehicleRent;
                    objViewModel.IsSuccessful = false;

                    //  ActivityLog.CreateActivityLog(MenuConstants.VehicleRent, ActionConstants.Delete, DbConstants.LogType.Error, model.RowKey, ex.GetBaseException().Message);
                }
            }

            return objViewModel;
        }



    }
}
