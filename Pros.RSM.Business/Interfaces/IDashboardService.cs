using System;
using System.Collections.Generic;

namespace Pros.RSM.Business.Interfaces
{
    public interface IDashboardService
    {
        dynamic GetDashboardData(string type, DateTime? FromDate, DateTime? ToDate, DateTime? PrevFromDate, DateTime? PrevToDate, int? StaffKey, int? VehicleKey);
        List<dynamic> GetDashboardListData(string type, DateTime? FromDate, DateTime? ToDate, DateTime? PrevFromDate, DateTime? PrevToDate, int? StaffKey, int? VehicleKey);

    }
}
