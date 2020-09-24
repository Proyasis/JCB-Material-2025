using Pros.RSM.Business.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Pros.RSM.Business.Interfaces
{
    public interface IVehicleRentService
    {
        VehicleRentModel CreateVehicleRent(VehicleRentModel model);
        VehicleRentModel UpdateVehicleRent(VehicleRentModel model);
        List<VehicleRentModel> GetAllVehicleRent(VehicleRentModel model);
        VehicleRentModel GetVehicleRentById(long? id);
        VehicleRentModel DeleteVehicleRent(VehicleRentModel model);
        VehicleRentModel DeleteVehicleRentDetail(VehicleRentDetailModel model);
        VehicleRentModel FillVehicleRentDetails(VehicleRentModel model);
    }
}
