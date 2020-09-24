using Pros.RSM.Business.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Pros.RSM.Business.Interfaces
{
    public interface IRentTypeService
    {
        RentTypeModel CreateRentType(RentTypeModel model);
        RentTypeModel UpdateRentType(RentTypeModel model);
        List<RentTypeModel> GetAllRentType(string searchText);
        RentTypeModel GetRentTypeById(byte id);

    }
}
