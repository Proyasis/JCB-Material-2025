using System;
using System.Collections.Generic;
using System.Text;

namespace Pros.RSM.Business.Models.ViewModels
{
    public class StatusModel
    {
        public Int32 RowKey { get; set; }

        public string StatusName { get; set; }

        public byte IsActive { get; set; }

    }   
}
