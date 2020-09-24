using Pros.RSM.Business.Models.ViewModels;
using System.Collections.Generic;

namespace Pros.RSM.Business.Interfaces
{
    public interface ITripService
    {
        TripModel CreateTrip(TripModel model);
        TripModel UpdateTrip(TripModel model);
        TripModel DeleteTrip(TripModel model);
        List<TripModel> GetAllTrip(TripModel model);
        CustomerReceiptModel GetTripReceipts(long id);
        TripModel GetTripById(long id);
        void GetVehicleDetailById(TripModel model);
        void GetVehicleRentById(TripModel model);
        TripModel StartTrip(TripModel model);
        TripModel FinishTrip(TripModel model);
        TripModel DeleteOtherCharge(TripOtherChargeModel model);
        bool CheckVehicleStarted(int VehicleKey);
        TripModel CheckMeterStartExists(TripModel model);
        TripModel CheckMeterEndExists(TripModel model);
    }
}
