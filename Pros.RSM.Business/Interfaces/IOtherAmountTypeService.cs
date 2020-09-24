using Pros.RSM.Business.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Pros.RSM.Business.Interfaces
{
    public interface IOtherAmountTypeService
    {
        OtherAmountTypeModel CreateOtherAmountType(OtherAmountTypeModel model);
        OtherAmountTypeModel UpdateOtherAmountType(OtherAmountTypeModel model);
        List<OtherAmountTypeModel> GetAllOtherAmountType(string searchText);
        OtherAmountTypeModel GetOtherAmountTypeById(int id);
        OtherAmountTypeModel DeleteOtherAmountType(OtherAmountTypeModel model);
    }
}
