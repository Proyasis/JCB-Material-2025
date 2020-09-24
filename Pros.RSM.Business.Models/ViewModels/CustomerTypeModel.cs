
using System;
using System.Collections.Generic;
using System.Text;

namespace Pros.RSM.Business.Models.ViewModels
{
    public class CustomerTypeModel : BaseModel
    {
        public CustomerTypeModel()
        {
            
            IsActive=true;
        }

        public byte RowKey { get; set; }
        public string CustomerTypeName { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? ModifiedBy { get; set; }
        

    }
}
