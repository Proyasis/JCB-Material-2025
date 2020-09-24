using System;
using System.Collections.Generic;

namespace Pros.RSM.Data.DBContext
{
    public partial class PrintConfiguration
    {
        public byte RowKey { get; set; }
        public short? CompanyKey { get; set; }
        public string PrintTypeName { get; set; }
        public byte PaperSizeKey { get; set; }
        public byte? PaperOrientationKey { get; set; }
        public byte? CopiesPerPaper { get; set; }

        public virtual PrintPaperSizes PaperSizeKeyNavigation { get; set; }
    }
}
