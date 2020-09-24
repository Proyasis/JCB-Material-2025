using Pros.RSM.Business.Models.ViewModels;
using System.Collections.Generic;
using System;
using System.Threading.Tasks;

namespace Pros.RSM.Business.Interfaces
{
    public interface ICustomerService
    {
        CustomerModel CreateCustomer(CustomerModel model);
        CustomerModel UpdateCustomer(CustomerModel model);
        List<CustomerModel> GetAllCustomer(CustomerModel model);
        List<CustomerModel> GetSelectedCustomer(byte customerTypeKey);
        CustomerModel GetCustomerById(long? id);
        CustomerModel DeleteCustomer(CustomerModel model);
       
        CustomerModel CheckMobileNumberExists(CustomerModel model);
       
    }
}
