using Pros.RSM.Business.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Pros.RSM.Business.Interfaces
{
    public interface ICompanyService
    {
        CompanyModel CreateCompany(CompanyModel model);
        CompanyModel UpdateCompany(CompanyModel model);
        List<CompanyModel> GetAllCompany(string searchText);
        CompanyModel GetCompanyById(int? id);
        CompanyModel DeleteCompany(CompanyModel model);
    }
}
