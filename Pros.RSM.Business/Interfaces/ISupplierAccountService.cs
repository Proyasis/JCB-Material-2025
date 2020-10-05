using Pros.RSM.Business.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Pros.RSM.Business.Interfaces
{
    public interface ISupplierAccountService
    {
        List<SupplierModel> GetAllSupplierAccount(SupplierModel model);
        List<PurchaseInvoiceModel> GetSupplierAccountById(SupplierModel model);
        List<SupplierPaymentModel> GetAllSupplierPayment(SupplierModel model);
        SupplierModel GetSupplierDetailById(long? id);

        #region SupplierPayment
        SupplierPaymentModel CreateSupplierPayment(SupplierPaymentModel model);
        SupplierPaymentModel UpdateSupplierPayment(SupplierPaymentModel model);
        SupplierPaymentModel DeleteSupplierPayment(SupplierPaymentModel model);
        SupplierPaymentModel GetSupplierPaymentById(long id, long? SupplierKey);
        void FillInvoicePayments(SupplierPaymentModel model);
        void FillAdvances(SupplierPaymentModel model);
        #endregion
    }
}
