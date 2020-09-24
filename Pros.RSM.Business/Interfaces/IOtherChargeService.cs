using Pros.RSM.Business.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Pros.RSM.Business.Interfaces
{
    public interface IOtherChargeService
    {
        OtherChargeModel CreateOtherCharge(OtherChargeModel model);
        OtherChargeModel UpdateOtherCharge(OtherChargeModel model);
        List<OtherChargeModel> GetAllOtherCharge(string searchText);
        OtherChargeModel GetOtherChargeById(int id);
        OtherChargeModel DeleteOtherCharge(OtherChargeModel model);
    }
}
