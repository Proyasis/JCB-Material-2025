using Pros.RSM.Business.Extensions;
using Pros.RSM.Business.Interfaces;
using Pros.RSM.Business.Models.Resources;
using Pros.RSM.Business.Models.ViewModels;
using Pros.RSM.Data.DBContext;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Pros.RSM.Business.Services
{
    public class SelectListService : ISelectListService
    {
        private RSMContext dbContext;

        public SelectListService(RSMContext objDB)
        {
            this.dbContext = objDB;
        }


        public List<SelectListModel> FillVehicle()
        {
            return dbContext.Vehicle.Where(row => row.CompanyKey == DbConstants.User.CompanyKey && row.IsActive).OrderBy(row => row.VehicleName + UIResources.BlankSpace + (row.RegistrationNumber ?? "")).Select(row => new SelectListModel
            {
                RowKey = row.RowKey,
                Text = row.VehicleName + UIResources.BlankSpace + row.RegistrationNumber
            }).ToList();
        }

        public List<SelectListModel> FillReadingVehicle()
        {
            return dbContext.Vehicle.Where(row =>row.CompanyKey == DbConstants.User.CompanyKey && row.IsActive).OrderBy(row => row.VehicleName + UIResources.BlankSpace + (row.RegistrationNumber ?? "")).Select(row => new SelectListModel
            {
                RowKey = row.RowKey,
                Text = row.VehicleName + UIResources.BlankSpace + row.RegistrationNumber
            }).ToList();
        }

        public List<SelectListModel> FillVehicleTypes()
        {
            return dbContext.VehicleType.Where(row => (row.CompanyKey ?? DbConstants.User.CompanyKey) == DbConstants.User.CompanyKey && row.IsActive).OrderBy(row => row.VehicleTypeName).Select(row => new SelectListModel
            {
                RowKey = row.RowKey,
                Text = row.VehicleTypeName
            }).ToList();
        }

        public List<SelectListModel> FillMaterialTypes()
        {
            return dbContext.Material.OrderBy(row => row.MaterialTypeName).Select(row => new SelectListModel
            {
                RowKey = row.Id,
                Text = row.MaterialTypeName
            }).ToList();
        }
        public List<SelectListModel> FillVehicleById(short VehicleTypeKey)
        {
            return dbContext.Vehicle.Where(row => row.CompanyKey == DbConstants.User.CompanyKey && row.IsActive && row.VehicleTypeKey == VehicleTypeKey).OrderBy(row => row.VehicleName + UIResources.BlankSpace + (row.RegistrationNumber ?? "")).Select(row => new SelectListModel
            {
                RowKey = row.RowKey,
                Text = row.VehicleName + UIResources.BlankSpace + (row.RegistrationNumber ?? "")
            }).ToList();
        }

        public List<SelectListModel> FillStaffById(byte DesignationKey)
        {
            return dbContext.StaffDetails.Where(row => row.CompanyKey == DbConstants.User.CompanyKey && row.IsActive && row.DesignationKey == DesignationKey).OrderBy(row => row.StaffName).Select(row => new SelectListModel
            {
                RowKey = row.RowKey,
                Text = row.StaffName,
                Selected = row.DesignationKey == DesignationKey && row.Login.Select(x => x.RowKey).FirstOrDefault() == DbConstants.User.UserKey
            }).ToList();
        }
        public List<SelectListModel> FillDrivers()
        {
            return dbContext.StaffDetails.Where(row => row.CompanyKey == DbConstants.User.CompanyKey && row.IsActive && (new List<short> { DbConstants.Designation.Driver, DbConstants.Designation.Operator }).Contains((row.DesignationKey ?? 0))).OrderBy(row => row.StaffName).Select(row => new SelectListModel
            {
                RowKey = row.RowKey,
                Text = row.StaffName,
                Selected = (new byte[] { DbConstants.Designation.Driver, DbConstants.Designation.Operator }).Contains((row.DesignationKey ?? 0)) && row.Login.Select(x => x.RowKey).FirstOrDefault() == DbConstants.User.UserKey
            }).ToList();
        }
        public List<SelectListModel> FillCleaners()
        {
            return dbContext.StaffDetails.Where(row => row.CompanyKey == DbConstants.User.CompanyKey && row.IsActive && row.DesignationKey == DbConstants.Designation.Cleaner).OrderBy(row => row.StaffName).Select(row => new SelectListModel
            {
                RowKey = row.RowKey,
                Text = row.StaffName,
                Selected = row.DesignationKey == DbConstants.Designation.Cleaner && row.Login.Select(x => x.RowKey).FirstOrDefault() == DbConstants.User.UserKey
            }).ToList();
        }

        public List<SelectListModel> FillCustomerTypes()
        {
            return dbContext.CustomerType.Where(row => row.IsActive).Select(row => new SelectListModel
            {
                RowKey = row.RowKey,
                Text = row.CustomerTypeName
            }).ToList();
        }
        public List<SelectListModel> FillCustomers()
        {
            return dbContext.Customer.Where(row => row.CompanyKey == DbConstants.User.CompanyKey && row.IsActive).OrderBy(row => row.CustomerName).Select(row => new SelectListModel
            {
                RowKey = row.RowKey,
                Text = row.CustomerName + (row.MobileNumber != null ? (UIResources.BlankSpace + row.MobileNumber) : "")
            }).ToList();
        }

        public List<SelectListModel> FillB2BCustomers()
        {
            return dbContext.Customer.Where(row => row.CompanyKey == DbConstants.User.CompanyKey && row.IsActive && !string.IsNullOrEmpty(row.Gstinnumber)).OrderBy(row => row.CustomerName).Select(row => new SelectListModel
            {
                RowKey = row.RowKey,
                Text = row.CustomerName
            }).ToList();
        }
        public List<SelectListModel> FillCustomerById(byte CustomerTypeKey)
        {
            return dbContext.Customer.Where(row => row.CompanyKey == DbConstants.User.CompanyKey && row.IsActive && row.CustomerTypeKey == CustomerTypeKey).OrderBy(row => row.CustomerName).Select(row => new SelectListModel
            {
                RowKey = row.RowKey,
                Text = row.CustomerName
            }).ToList();
        }
        public CustomerModel FillCustomerDetailById(long CustomerKey)
        {
            return dbContext.Customer.Where(row => row.RowKey == CustomerKey).Select(row => new CustomerModel
            {
                CustomerName = row.CustomerName,
                MobileNumber = row.MobileNumber,
                ContactAddress = row.ContactAddress,
                StateKey = row.StateKey,
                GSTINNumber = row.Gstinnumber
            }).FirstOrDefault();
        }
        public CustomerModel FillWalkinCustomerDetailById(long TripKey)
        {
            return dbContext.Trip.Where(row => row.RowKey == TripKey).Select(row => new CustomerModel
            {
                CustomerName = row.OneTimeCustomerName,
                MobileNumber = row.OneTimeCustomerPhone,
                ContactAddress = row.OneTimeCustomerAddress,
                StateKey = row.OneTimeCustomerStateKey,
                GSTINNumber = row.OneTimeCustomerGstinnumber
            }).FirstOrDefault();
        }
        public List<CustomerModel> FillCustomersByText(string text)
        {
            return dbContext.Customer.Where(row => row.CompanyKey == DbConstants.User.CompanyKey && row.IsActive && (row.CustomerName.Contains(text) || (row.MobileNumber ?? "").Contains(text))).OrderBy(row => row.CustomerName).Select(row => new CustomerModel
            {
                RowKey = row.RowKey,
                CustomerName = row.CustomerName,
                MobileNumber = row.MobileNumber
            }).ToList();
        }

        public decimal FillCustomerBalanceById(long CustomerKey)
        {
            CustomerModel customer = new CustomerModel();


            dbContext.LoadStoredProc("dbo.spCustomerSelect")
  .WithSqlParam("CompanyKey", DbConstants.User.CompanyKey)
  .WithSqlParam("CustomerKey", CustomerKey)
  .ExecuteStoredProc((handler) =>
  {
      customer = handler.ReadToList<CustomerModel>().FirstOrDefault() as CustomerModel;


  });
            if (customer == null)
            {
                customer = new CustomerModel();
            }
            return (customer.TotalBalanceAmount ?? 0);
        }
        public List<SelectListModel> FillSiteById(long CustomerKey)
        {
            return dbContext.Site.Where(row => row.CustomerKey == CustomerKey).OrderBy(row => row.SiteName).Select(row => new SelectListModel
            {
                RowKey = row.RowKey,
                Text = row.SiteName

            }).ToList();
        }
        public List<SelectListModel> FillSiteById1(long? CustomerKey)
        {
            return dbContext.Site
                
                .OrderBy(row => row.SiteName)
                .Select(row => new SelectListModel
                {
                    RowKey = row.RowKey,
                    Text = row.SiteName
                })
                .ToList();
        }


        public SiteModel FillSiteDetailById(long SiteKey)
        {
            return dbContext.Site.Where(row => row.RowKey == SiteKey).Select(row => new SiteModel
            {
                SiteName = row.SiteName,
                SiteAddress = row.SiteAddress

            }).FirstOrDefault();
        }

        public List<SelectListModel> FillSuppliers()
        {
            return dbContext.Supplier.Where(row => row.CompanyKey == DbConstants.User.CompanyKey && row.IsActive).OrderBy(row => row.SupplierName).Select(row => new SelectListModel
            {
                RowKey = row.RowKey,
                Text = row.SupplierName + (row.MobileNumber != null ? (UIResources.BlankSpace + row.MobileNumber) : "")
            }).ToList();
        }
        public SupplierModel FillSupplierDetailById(long SupplierKey)
        {
            return dbContext.Supplier.Where(row => row.RowKey == SupplierKey).Select(row => new SupplierModel
            {
                SupplierName = row.SupplierName,
                MobileNumber = row.MobileNumber,
                ContactAddress = row.ContactAddress,
                StateKey = row.StateKey,
                GSTINNumber = row.Gstinnumber
            }).FirstOrDefault();
        }
        public List<SupplierModel> FillSuppliersByText(string text)
        {
            return dbContext.Supplier.Where(row => row.CompanyKey == DbConstants.User.CompanyKey && row.IsActive && (row.SupplierName.Contains(text) || (row.MobileNumber ?? "").Contains(text))).OrderBy(row => row.SupplierName).Select(row => new SupplierModel
            {
                RowKey = row.RowKey,
                SupplierName = row.SupplierName,
                MobileNumber = row.MobileNumber
            }).ToList();
        }


        public List<SelectListModel> FillTripStatus(byte TripStatusKey)
        {
            List<SelectListModel> List = new List<SelectListModel>();
            if (TripStatusKey == DbConstants.TripStatus.Pending)
            {
                List.Add(new SelectListModel { RowKey = DbConstants.TripStatus.Pending, Text = UIResources.NotYetStarted });
            }
            if (TripStatusKey != DbConstants.TripStatus.Finished)
            {
                List.Add(new SelectListModel { RowKey = DbConstants.TripStatus.Started, Text = UIResources.Started });
            }
            List.Add(new SelectListModel { RowKey = DbConstants.TripStatus.Finished, Text = UIResources.Finished });
            return List;
        }
        public List<SelectListModel> FillTaxRateTypes()
        {
            List<SelectListModel> List = new List<SelectListModel>();
            List.Add(new SelectListModel { RowKey = DbConstants.TaxRateType.Exclusive, Text = UIResources.ETR });

            List.Add(new SelectListModel { RowKey = DbConstants.TaxRateType.Inclusive, Text = UIResources.ITR });
            List.Add(new SelectListModel { RowKey = DbConstants.TaxRateType.NoTax, Text = UIResources.NTR });
            return List;
        }
        public List<RentTypeModel> FillRentTypes()
        {
            return dbContext.RentType.Where(row => row.IsActive).Select(row => new RentTypeModel
            {
                RowKey = row.RowKey,
                RentTypeCode = row.RentTypeCode,
                RentTypeName = row.RentTypeName

            }).ToList();
        }
        public List<SelectListModel> FillExpenseTypes()
        {
            return dbContext.ExpenseType.Where(row => (row.CompanyKey ?? DbConstants.User.CompanyKey) == DbConstants.User.CompanyKey && row.IsActive).OrderBy(row => row.ExpenseTypeName).Select(row => new SelectListModel
            {
                RowKey = row.RowKey,
                Text = row.ExpenseTypeName

            }).ToList();
        }
        public List<SelectListModel> FillStaffs()
        {
            return dbContext.StaffDetails.Where(row => row.CompanyKey == DbConstants.User.CompanyKey && row.IsActive).Where(row => row.IsActive).OrderBy(row => row.StaffName).Select(row => new SelectListModel
            {
                RowKey = row.RowKey,
                Text = row.StaffName

            }).ToList();
        }
        public List<StaffDetailModel> FillSalaryStaffs()
        {
            return dbContext.StaffDetails.Where(row => row.CompanyKey == DbConstants.User.CompanyKey && row.IsActive).Where(row => row.IsActive).OrderBy(row => row.StaffName).Select(row => new StaffDetailModel
            {
                RowKey = row.RowKey,
                StaffName = row.StaffName,
                SalaryTypeKey = row.SalaryTypeKey ?? 0

            }).ToList();
        }
        public List<SelectListModel> FillStaffsBySalaryType(byte SalaryTypeKey)
        {
            return dbContext.StaffDetails.Where(row => row.CompanyKey == DbConstants.User.CompanyKey && row.IsActive && row.SalaryTypeKey == SalaryTypeKey).OrderBy(row => row.StaffName).Select(row => new SelectListModel
            {
                RowKey = row.RowKey,
                Text = row.StaffName

            }).ToList();
        }
        public decimal FillStaffBalanceById(int StaffKey)
        {
            StaffDetailModel staff = new StaffDetailModel();


            dbContext.LoadStoredProc("dbo.spStaffSelect")
  .WithSqlParam("CompanyKey", DbConstants.User.CompanyKey)
  .WithSqlParam("StaffKey", StaffKey)
  .ExecuteStoredProc((handler) =>
  {
      staff = handler.ReadToList<StaffDetailModel>().FirstOrDefault() as StaffDetailModel;


  });
            if (staff == null)
            {
                staff = new StaffDetailModel();
            }
            return -(staff.TotalBalanceAmount ?? 0);
        }


        public List<SelectListModel> FillBloodGroups()
        {
            return dbContext.BloodGroup.Where(row => row.IsActive).Select(row => new SelectListModel
            {
                RowKey = row.RowKey,
                Text = row.BloodGroupName
            }).ToList();
        }

        public List<SelectListModel> FillStates()
        {
            return dbContext.State.Where(row => row.IsActive).OrderBy(row => row.StateName).Select(row => new SelectListModel
            {
                RowKey = row.RowKey,
                Text = row.StateName
            }).ToList();
        }

        public List<SelectListModel> FillLocations()
        {
            return dbContext.City.Where(row => row.IsActive).Select(row => new SelectListModel
            {
                RowKey = row.RowKey,
                Text = row.CityName
            }).ToList();
        }

        public List<SelectListModel> FillDesignations()
        {
            return dbContext.Designation.Where(row => (row.CompanyKey ?? DbConstants.User.CompanyKey) == DbConstants.User.CompanyKey && row.IsActive).Select(row => new SelectListModel
            {
                RowKey = row.RowKey,
                Text = row.DesignationName
            }).ToList();
        }

        public List<SelectListModel> FillOtherCharges()
        {
            return dbContext.OtherCharge.Where(row => row.IsActive && (row.CompanyKey ?? DbConstants.User.CompanyKey) == DbConstants.User.CompanyKey).OrderBy(row => row.OtherChargeName).Select(row => new SelectListModel
            {
                RowKey = row.RowKey,
                Text = row.OtherChargeName
            }).ToList();
        }

        public List<WageTypeModel> FillWageTypes()
        {
            return dbContext.WageType.Where(row => row.IsActive).Select(row => new WageTypeModel
            {
                RowKey = row.RowKey,
                WageTypeCode = row.WageTypeCode,
                WageTypeName = row.WageTypeName
            }).ToList();
        }

        public List<SelectListModel> FillSalaryTypes()
        {
            return typeof(DbConstants.SalaryType).GetFields().Select(row => new SelectListModel
            {
                RowKey = Convert.ToByte((row.GetValue(null).ToString())),
                Text = row.Name
            }).ToList();
        }

        public List<SelectListModel> FillOtherAmountTypes()
        {
            return dbContext.OtherAmountType.Where(row => row.IsActive && (row.CompanyKey ?? DbConstants.User.CompanyKey) == DbConstants.User.CompanyKey).OrderBy(row => row.OtherAmountTypeName).Select(row => new SelectListModel
            {
                RowKey = row.RowKey,
                Text = row.OtherAmountTypeName,
                IsSecond = row.IsAddition
            }).ToList();
        }
        public List<SelectListModel> FillGSTMasters()
        {
            return dbContext.Gstmaster.Where(row => (row.CompanyKey ?? DbConstants.User.CompanyKey) == DbConstants.User.CompanyKey && row.IsActive).Select(row => new SelectListModel
            {

                RowKey = row.RowKey,
                Text = row.Description + " (" + row.Hsnsaccode + ")"

            }).ToList();
        }
        public TripModel FillGSTDetails()
        {
            return dbContext.Gstmaster.Where(row => (row.CompanyKey ?? DbConstants.User.CompanyKey) == DbConstants.User.CompanyKey && row.IsActive).Select(row => new TripModel
            {

                CGSTPer = row.Cgstper,
                SGSTPer = row.Sgstper,
                IGSTPer = row.Igstper,
                CessPer = row.CessPer
            }).FirstOrDefault();
        }
        public TripModel FillGSTDetailsById(long? GSTMasterKey)
        {
            return dbContext.Gstmaster.Where(row => (row.CompanyKey ?? DbConstants.User.CompanyKey) == DbConstants.User.CompanyKey && row.IsActive && row.RowKey == GSTMasterKey).Select(row => new TripModel
            {

                CGSTPer = row.Cgstper,
                SGSTPer = row.Sgstper,
                IGSTPer = row.Igstper,
                CessPer = row.CessPer
            }).FirstOrDefault();
        }
        public List<SelectListModel> FillTripById(long CustomerKey)
        {
            return dbContext.Trip.Where(row => row.CustomerKey == CustomerKey && row.TripStatusKey == DbConstants.TripStatus.Finished).OrderBy(row => row.TripNumber).Select(row => new SelectListModel
            {
                RowKey = row.RowKey,
                Text = row.TripNumber
            }).ToList();
        }
        public List<SelectListModel> FillInvoiceTripById(long CustomerKey)
        {
            return dbContext.Trip.Where(row => row.CustomerKey == CustomerKey && row.TaxRateTypeKey != DbConstants.TaxRateType.NoTax && row.TripStatusKey == DbConstants.TripStatus.Finished && row.InvoiceNumber == null && row.InvoiceDate == null).OrderBy(row => row.TripNumber).Select(row => new SelectListModel
            {
                RowKey = row.RowKey,
                Text = row.TripNumber
            }).ToList();
        }

        public List<SelectListModel> FillPaymentTypes()
        {
            return dbContext.BloodGroup.Where(row => row.IsActive).Select(row => new SelectListModel
            {
                RowKey = row.RowKey,
                Text = row.BloodGroupName
            }).ToList();
        }

        public List<SelectListModel> FillBattaTypes()
        {
            List<SelectListModel> List = new List<SelectListModel>();
            List.Add(new SelectListModel { RowKey = DbConstants.BattaType.Fixed, Text = UIResources.Fixed });

            List.Add(new SelectListModel { RowKey = DbConstants.BattaType.PerUnit, Text = UIResources.PerUnit });
            List.Add(new SelectListModel { RowKey = DbConstants.BattaType.Percentage, Text = UIResources.PercentageSymbol });
            return List;
        }

        public List<UnitOfMeasureModel> FillUnitOfMeasures()
        {
            return dbContext.UnitOfMeasure.Where(row => row.IsActive).Select(row => new UnitOfMeasureModel
            {
                RowKey = row.RowKey,
                UOMCode = row.Uomcode,
                UOMName = row.Uomname

            }).ToList();
        }




    }
}
