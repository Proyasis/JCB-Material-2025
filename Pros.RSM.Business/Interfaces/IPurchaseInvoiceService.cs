using Pros.RSM.Business.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Pros.RSM.Business.Interfaces
{
    public interface IPurchaseInvoiceService
    {
        PurchaseInvoiceModel CreatePurchaseInvoice(PurchaseInvoiceModel model);
        PurchaseInvoiceModel UpdatePurchaseInvoice(PurchaseInvoiceModel model);
        List<PurchaseInvoiceModel> GetAllPurchaseInvoice(PurchaseInvoiceModel model);
        PurchaseInvoiceModel GetPurchaseInvoiceById(long? id);
        PurchaseInvoiceModel DeletePurchaseInvoice(PurchaseInvoiceModel model);
        PurchaseInvoiceModel DeletePurchaseInvoiceDetail(PurchaseInvoiceDetailModel model);
        PurchaseInvoiceDetailModel GetExpenseTypeDetailById(int id);
        SupplierPaymentModel GetInvoicePayments(long id);

    }
}
