using System;
using System.Collections.Generic;

namespace Pros.RSM.Data.DBContext
{
    public partial class PrintSizeConvertionChart
    {
        public int RowKey { get; set; }
        public byte FromSizeKey { get; set; }
        public byte ToSizeKey { get; set; }
        public decimal Size { get; set; }

        public virtual PrintPaperSizes FromSizeKeyNavigation { get; set; }
        public virtual PrintPaperSizes ToSizeKeyNavigation { get; set; }
    }
}
