using Pros.RSM.Business.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Pros.RSM.Business.Interfaces
{
    public interface IDesignationService
    {
        DesignationModel CreateDesignation(DesignationModel model);
        DesignationModel UpdateDesignation(DesignationModel model);
        DesignationModel GetDesignationById(int? id);
        List<DesignationModel> GetAllDesignation(string searchText);
        DesignationModel DeleteDesignation(DesignationModel model);
        DesignationModel CheckDesignationNameExists(DesignationModel model);

        StaffUserPermissionViewModel GetDesignationPermissionsById(byte DesignationKey);

        StaffUserPermissionViewModel UpdateDesignationUserPermission(StaffUserPermissionViewModel model);
    }
}
