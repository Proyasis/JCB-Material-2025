using Pros.RSM.Business.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Pros.RSM.Business.Interfaces
{
    public interface IVehicleTypeService
    {
        VehicleTypeModel CreateVehicleType(VehicleTypeModel model);
        VehicleTypeModel UpdateVehicleType(VehicleTypeModel model);
        VehicleTypeModel GetVehicleTypeById(int? id);
        List<VehicleTypeModel> GetAllVehicleType(string searchText);
        VehicleTypeModel DeleteVehicleType(VehicleTypeModel model);
        VehicleTypeModel CheckVehicleTypeNameExists(VehicleTypeModel model);
    }
}
