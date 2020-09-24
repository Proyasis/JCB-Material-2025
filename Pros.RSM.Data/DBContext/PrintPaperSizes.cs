using System;
using System.Collections.Generic;

namespace Pros.RSM.Data.DBContext
{
    public partial class PrintPaperSizes
    {
        public PrintPaperSizes()
        {
            PrintConfiguration = new HashSet<PrintConfiguration>();
            PrintSizeConvertionChartFromSizeKeyNavigation = new HashSet<PrintSizeConvertionChart>();
            PrintSizeConvertionChartToSizeKeyNavigation = new HashSet<PrintSizeConvertionChart>();
        }

        public byte RowKey { get; set; }
        public string PaperSize { get; set; }
        public bool IsActive { get; set; }

        public virtual ICollection<PrintConfiguration> PrintConfiguration { get; set; }
        public virtual ICollection<PrintSizeConvertionChart> PrintSizeConvertionChartFromSizeKeyNavigation { get; set; }
        public virtual ICollection<PrintSizeConvertionChart> PrintSizeConvertionChartToSizeKeyNavigation { get; set; }
    }
}
