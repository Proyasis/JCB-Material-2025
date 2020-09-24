using Pros.RSM.Business.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Pros.RSM.Business.Interfaces
{
    public interface IVehicleSubTypeService
    {
        VehicleSubTypeModel CreateVehicleSubType(VehicleSubTypeModel model);
        VehicleSubTypeModel UpdateVehicleSubType(VehicleSubTypeModel model);
        List<VehicleSubTypeModel> GetAllVehicleSubType(string searchText, byte VehicleType);
        List<VehicleSubTypeModel> GetSelectedVehicleSubTypes(byte? vehicleType);
        VehicleSubTypeModel GetVehicleSubTypeById(int? id);
        VehicleSubTypeModel DeleteVehicleSubType(VehicleSubTypeModel model);
        VehicleSubTypeModel CheckVehicleSubTypeNameExists(VehicleSubTypeModel model);
    }
}
