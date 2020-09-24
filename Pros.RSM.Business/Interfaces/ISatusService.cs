using Pros.RSM.Business.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Pros.RSM.Business.Interfaces
{
    public interface IStatusService
    {
        List<StatusModel> GetAllSatuses();
        List<StatusModel> GetActiveSatuses();

    }
}
