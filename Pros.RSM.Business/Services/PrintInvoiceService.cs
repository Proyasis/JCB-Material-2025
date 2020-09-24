
using Pros.RSM.Business.Extensions;
using Pros.RSM.Business.Interfaces;
using Pros.RSM.Business.Models.ViewModels;
using Pros.RSM.Data.DBContext;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pros.RSM.Business.Services
{
    public class PrintInvoiceService : IPrintInvoiceService
    {
        private RSMContext dbContext;

        public PrintInvoiceService(RSMContext objDB)
        {
            this.dbContext = objDB;
        }

        public string GetPrintInvoice(long? RowKey, int PrintType, string ReceiptNumber)
        {
            IEnumerable<string> results = new List<string>();
            dbContext.LoadStoredProc("dbo.spPrintInvoice")
               .WithSqlParam("CompanyKey", DbConstants.User.CompanyKey)
               .WithSqlParam("PrintType", PrintType)
                  .WithSqlParam("RowKey", RowKey)
            .WithSqlParam("ReceiptNumber", ReceiptNumber).ExecuteStoredProc((handler) =>
            {
                results = handler.ReadToStringList<string>();


            });




            return String.Join("", results);
        }


    }


}
