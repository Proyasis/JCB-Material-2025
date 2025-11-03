using Pros.RSM.Business.Models.ViewModels;
using System.Collections.Generic;

namespace Pros.RSM.Business.Interfaces
{
    public interface ISelectListService
    {
        List<SelectListModel> FillVehicle();
        List<SelectListModel> FillReadingVehicle();
        List<SelectListModel> FillVehicleTypes();
        List<SelectListModel> FillMaterialTypes();
        List<SelectListModel> FillVehicleById(short VehicleTypeKey);
        List<SelectListModel> FillStaffById(byte DesignationKey);
        List<SelectListModel> FillDrivers();
        List<SelectListModel> FillCleaners();
        List<SelectListModel> FillCustomerTypes();
        List<SelectListModel> FillCustomers();



        List<SelectListModel> FillB2BCustomers();
        List<SelectListModel> FillCustomerById(byte CustomerTypeKey);
        CustomerModel FillCustomerDetailById(long CustomerKey);
        CustomerModel FillWalkinCustomerDetailById(long TripKey);
        List<CustomerModel> FillCustomersByText(string text);
        decimal FillCustomerBalanceById(long CustomerKey);
        List<SelectListModel> FillSiteById(long CustomerKey);
        SiteModel FillSiteDetailById(long SiteKey);

        List<SelectListModel> FillSuppliers();
        SupplierModel FillSupplierDetailById(long SupplierKey);
        List<SupplierModel> FillSuppliersByText(string text);

        List<SelectListModel> FillTripStatus(byte TripStatusKey);
        List<RentTypeModel> FillRentTypes();
        List<SelectListModel> FillTaxRateTypes();
        List<SelectListModel> FillExpenseTypes();
        List<SelectListModel> FillStaffs();
        List<StaffDetailModel> FillSalaryStaffs();
        List<SelectListModel> FillStaffsBySalaryType(byte SalaryTypeKey);
        decimal FillStaffBalanceById(int StaffKey);
        List<SelectListModel> FillBloodGroups();
        List<SelectListModel> FillStates();
        List<SelectListModel> FillLocations();
        List<SelectListModel> FillDesignations();
        List<SelectListModel> FillOtherCharges();
        List<WageTypeModel> FillWageTypes();
        List<SelectListModel> FillSalaryTypes();
        List<SelectListModel> FillOtherAmountTypes();
        List<SelectListModel> FillGSTMasters();
        TripModel FillGSTDetails();
        TripModel FillGSTDetailsById(long? GSTMasterKey);
        List<SelectListModel> FillInvoiceTripById(long CustomerKey);
        List<SelectListModel> FillTripById(long CustomerKey);

        List<SelectListModel> FillPaymentTypes();
        List<SelectListModel> FillBattaTypes();
        List<UnitOfMeasureModel> FillUnitOfMeasures();
        List<SelectListModel> FillSiteById1(long? customerKey);
    }
}
