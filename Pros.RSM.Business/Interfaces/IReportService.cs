using Pros.RSM.Business.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Text;

namespace Pros.RSM.Business.Interfaces
{
    public interface IReportService
    {
        List<ExpenseModel> GetDayBook(CustomerModel model);
        List<ExpenseModel> GetIncomeStatement(CustomerModel model, long? CustomerKey, long? VehicleKey, long? EmployeeKey);
        string GetGSTEFiling(byte MonthKey, short YearKey, int GSTType);
        List<TripModel> GetBattaSummary(TripModel model);
        List<dynamic> GetWorkFlowSummary(TripModel model);
        List<TripModel> GetWorkSummary(TripModel model);

        List<PurchaseInvoiceModel> GetPurchaseReport(PurchaseInvoiceModel model);
    }
}
