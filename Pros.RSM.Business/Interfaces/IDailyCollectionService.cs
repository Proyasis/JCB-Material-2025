using Pros.RSM.Business.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Pros.RSM.Business.Interfaces
{
    public interface IDailyCollectionService
    {
        DailyCollectionModel CreateDailyCollection(DailyCollectionModel model);
        DailyCollectionModel UpdateDailyCollection(DailyCollectionModel model);
        List<DailyCollectionModel> GetAllDailyCollection(DailyCollectionModel model);
        DailyCollectionModel GetDailyCollectionById(DailyCollectionModel model);
        DailyCollectionModel DeleteDailyCollection(DailyCollectionModel model);
        DailyCollectionModel DeleteDailyCollectionDetail(DailyCollectionDetailModel model);
        DailyCollectionDetailModel GetTripDetailById(long id);
    }
}
