
using Pros.RSM.Business.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Pros.RSM.Business.Interfaces
{
    public interface IStaffAccountService
    {
        List<StaffDetailModel> GetAllStaffAccount(StaffDetailModel model);
        List<StaffSalaryModel> GetStaffAccountById(StaffDetailModel model);
        List<StaffPaymentModel> GetAllStaffReceipt(StaffDetailModel model);
        List<StaffPaymentModel> GetAllStaffPayment(StaffDetailModel model);
        List<StaffPaymentModel> GetAllStaffAdvance(StaffDetailModel model);
        StaffDetailModel GetStaffDetailById(int? id);
        #region StaffAdvance
        StaffAdvanceModel CreateStaffAdvance(StaffAdvanceModel model);
        StaffAdvanceModel UpdateStaffAdvance(StaffAdvanceModel model);
        StaffAdvanceModel DeleteStaffAdvance(StaffAdvanceModel model);

        StaffAdvanceModel GetStaffAdvanceById(long id, int StaffKey);
        #endregion

        #region StaffPayment
        StaffPaymentModel CreateStaffPayment(StaffPaymentModel model);
        StaffPaymentModel UpdateStaffPayment(StaffPaymentModel model);
        StaffPaymentModel DeleteStaffPayment(StaffPaymentModel model);
        StaffPaymentModel GetStaffPaymentById(long id, int StaffKey);
        #endregion
        #region StaffReceipt
        StaffReceiptModel CreateStaffReceipt(StaffReceiptModel model);
        StaffReceiptModel UpdateStaffReceipt(StaffReceiptModel model);
        StaffReceiptModel DeleteStaffReceipt(StaffReceiptModel model);
        StaffReceiptModel GetStaffReceiptById(long id, int StaffKey);
        #endregion

        //#region StaffWage
        //StaffWageModel CreateStaffWage(StaffWageModel model);
        //StaffWageModel UpdateStaffWage(StaffWageModel model);
        //StaffWageModel DeleteStaffWage(StaffWageModel model);
        //StaffWageModel DeleteStaffWageDetail(StaffWageDetailModel model);
        //StaffWageModel DeleteStaffWageOther(StaffOtherModel model);

        //List<StaffWageModel> GetAllStaffWage(StaffWageModel model);
        //List<StaffWageDetailModel> GetStaffWageDetailsById(long id);
        //StaffWageModel GetStaffWageById(long id);
        //StaffWageDetailModel GetWageTypeDetailById(DateTime? FromDate, DateTime? ToDate, int StaffKey, byte WageTypeKey);
        //bool CheckOtherAmountTypeIsAddtion(int RowKey);
        //#endregion

        #region StaffSalary
        StaffSalaryModel CreateStaffSalary(StaffSalaryModel model);
        StaffSalaryModel UpdateStaffSalary(StaffSalaryModel model);
        StaffSalaryModel DeleteStaffSalary(StaffSalaryModel model);
        StaffSalaryModel DeleteStaffSalaryOther(StaffOtherModel model);
        StaffSalaryModel DeleteStaffWageDetail(StaffWageDetailModel model);
        List<StaffSalaryModel> GetAllStaffSalary(StaffSalaryModel model);
        StaffSalaryModel GetStaffSalaryById(long id);
        List<StaffWageDetailModel> GetStaffSalaryDetailsById(long id);
        bool CheckOtherAmountTypeIsAddtion(int RowKey);
        StaffWageDetailModel GetWageTypeDetailById(DateTime? FromDate, DateTime? ToDate, int StaffKey, byte WageTypeKey);
        void FillSalaryDetails(StaffSalaryModel model);
        #endregion
    }
}
