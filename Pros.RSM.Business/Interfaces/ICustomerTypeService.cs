using Pros.RSM.Business.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Pros.RSM.Business.Interfaces
{
    public interface ICustomerTypeService
    {
        CustomerTypeModel CreateCustomerType(CustomerTypeModel model);
        CustomerTypeModel UpdateCustomerType(CustomerTypeModel model);
        List<CustomerTypeModel> GetAllCustomerType(string searchText);
        CustomerTypeModel GetCustomerTypeById(int? id);
        CustomerTypeModel DeleteCustomerType(CustomerTypeModel model);
        CustomerTypeModel CheckCustomerTypeNameExists(CustomerTypeModel model);

    }
}
