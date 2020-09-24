using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pros.RSM.Business.Interfaces
{
    public interface IPrintInvoiceService
    {

        string GetPrintInvoice(long? RowKey, int PrintType, string ReceiptNumber);
    }
}
