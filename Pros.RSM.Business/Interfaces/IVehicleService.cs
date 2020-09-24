using Pros.RSM.Business.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Pros.RSM.Business.Interfaces
{
    public interface IVehicleService
    {
        VehicleModel CreateVehicle(VehicleModel model);
        VehicleModel UpdateVehicle(VehicleModel model);
        List<VehicleModel> GetAllVehicle(string searchText, byte VehicleType);
        VehicleModel GetVehicleById(int? id);
        List<VehicleModel> GetSelectedVehicles(byte vehicleTypeKey);
        VehicleModel DeleteVehicle(VehicleModel model);
        VehicleModel CheckVehicleNameExists(VehicleModel model);
      






    }
}
