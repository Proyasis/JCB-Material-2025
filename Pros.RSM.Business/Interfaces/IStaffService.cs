using Pros.RSM.Business.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Pros.RSM.Business.Interfaces
{
    public interface IStaffService
    {
        StaffDetailModel CreateStaff(StaffDetailModel model);
        StaffDetailModel UpdateStaff(StaffDetailModel model);
        StaffDetailModel GetStaffById(int? id);
        StaffDetailModel DeleteStaff(StaffDetailModel model);

        StaffDetailModel DeleteStaffWage(StaffDetailWageModel model);
        StaffDetailModel CheckStaffDetailsNameExists(StaffDetailModel model);
        StaffDetailModel CheckStaffLoginIdExists(StaffDetailModel model);

        List<StaffDetailModel> GetAllStaff(string searchText, byte DesignationKey);
        List<DesigationWiseStaffModel> GetStaffByDesignation(byte designationKey);



        UserPermissionViewModel CheckUserPermission(UserPermissionViewModel model);

        StaffUserPermissionViewModel GetUserPermissionsById(int StaffDetailsKey);
        StaffUserPermissionViewModel UpdateEmployeeUserPermission(StaffUserPermissionViewModel model);

        bool CheckUserLoginLimit(int StaffDetailsKey);
    }
}
