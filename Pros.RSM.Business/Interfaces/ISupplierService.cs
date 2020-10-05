using Pros.RSM.Business.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Pros.RSM.Business.Interfaces
{
    public interface ISupplierService
    {
        SupplierModel CreateSupplier(SupplierModel model);
        SupplierModel UpdateSupplier(SupplierModel model);
        List<SupplierModel> GetAllSupplier(SupplierModel model);
        List<SupplierModel> GetSelectedSupplier(byte customerTypeKey);
        SupplierModel GetSupplierById(long? id);
        SupplierModel DeleteSupplier(SupplierModel model);

        SupplierModel CheckMobileNumberExists(SupplierModel model);
    }
}
