using Pros.RSM.Business.Models.Resources;
using Pros.RSM.Business.Models.Security;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Pros.RSM.Business.Models.ViewModels
{
    public class DesigationWiseStaffModel : BaseModel
    {
        public DesigationWiseStaffModel()
        {
            
            Designations = new List<SelectListModel>();
            IsActive=true;
        }

        public Int32 RowKey { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public byte? DesignationKey { get; set; }
        public string DesignationName { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? ModifiedBy { get; set; }
        
        public List<SelectListModel> Designations { get; set; }
    }

}
