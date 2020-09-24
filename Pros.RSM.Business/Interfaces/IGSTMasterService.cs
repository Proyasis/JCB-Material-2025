using Pros.RSM.Business.Models.ViewModels;
using System.Collections.Generic;

namespace Pros.RSM.Business.Interfaces
{
    public interface IGSTMasterService
    {
        GSTMasterModel CreateGSTMaster(GSTMasterModel model);
        GSTMasterModel UpdateGSTMaster(GSTMasterModel model);
        GSTMasterModel GetGSTMasterById(long? id);
        List<GSTMasterModel> GetAllGSTMaster(string searchText);
        GSTMasterModel DeleteGSTMaster(GSTMasterModel model);
    }
}
