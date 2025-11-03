using System;
using System.Collections.Generic;
using System.Text;

namespace Pros.RSM.Business.Models.ViewModels
{
    public class SelectListModel : BaseModel
    {
        public SelectListModel()
        {

        }

        public long? RowKey { get; set; }
        public string Text { get; set; }
        public bool Selected { get; set; }
        public int IntValue { get; set; }
        public long? CustomerKey { get; set; }
    }
}
