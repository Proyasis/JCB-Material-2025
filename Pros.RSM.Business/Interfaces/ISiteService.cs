using Pros.RSM.Business.Models.ViewModels;
using System;
using System.Collections.Generic;

namespace Pros.RSM.Business.Interfaces
{
    public interface ISiteService
    {
        SiteModel CreateSite(SiteModel model);
        SiteModel UpdateSite(SiteModel model);
        List<SiteModel> GetAllSite(SiteModel model);
        List<SiteModel> GetSelectedSites(Int32 CustomerKey);
        SiteModel GetSiteById(Int32? id);
        SiteModel DeleteSite(SiteModel model);
        SiteModel CheckSiteNameExists(SiteModel model);
    }
}
