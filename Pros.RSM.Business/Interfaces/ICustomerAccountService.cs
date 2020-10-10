using Pros.RSM.Business.Models.ViewModels;
using System.Collections.Generic;

namespace Pros.RSM.Business.Interfaces
{
    public interface ICustomerAccountService
    {
        List<CustomerModel> GetAllCustomerAccount(CustomerModel model);
        List<TripModel> GetCustomerAccountById(CustomerModel model,long? TripKey);
        List<CustomerPaymentModel> GetAllCustomerReceipt(CustomerModel model);
        List<CustomerPaymentModel> GetAllCustomerPayment(CustomerModel model);
        CustomerModel GetCustomerDetailById(long? id);
        #region CustomerPayment
        CustomerPaymentModel CreateCustomerPayment(CustomerPaymentModel model);
        CustomerPaymentModel UpdateCustomerPayment(CustomerPaymentModel model);
        CustomerPaymentModel DeleteCustomerPayment(CustomerPaymentModel model);
        CustomerPaymentModel GetCustomerPaymentById(long id, long CustomerKey);
        #endregion

        #region CustomerReceipt
        CustomerReceiptModel CreateCustomerReceipt(CustomerReceiptModel model);
        CustomerReceiptModel UpdateCustomerReceipt(CustomerReceiptModel model);
        CustomerReceiptModel DeleteCustomerReceipt(CustomerReceiptModel model);
        CustomerReceiptModel GetCustomerReceiptById(long id, long? CustomerKey);
        void FillTripReceipts(CustomerReceiptModel model);
        void FillAdvances(CustomerReceiptModel model);
        #endregion
    }
}
