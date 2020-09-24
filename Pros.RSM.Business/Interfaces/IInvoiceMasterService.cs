using Pros.RSM.Business.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Pros.RSM.Business.Interfaces
{
    public interface IInvoiceMasterService
    {
        InvoiceModel CreateInvoice(InvoiceModel model);
        InvoiceModel UpdateInvoice(InvoiceModel model);
        List<InvoiceModel> GetAllInvoice(InvoiceModel model);
        InvoiceModel GetInvoiceById(long? id);
        InvoiceModel DeleteInvoice(InvoiceModel model);
        InvoiceModel DeleteInvoiceDetail(InvoiceDetailModel model);
        InvoiceDetailModel GetTripDetailById(long id);
    }
}
