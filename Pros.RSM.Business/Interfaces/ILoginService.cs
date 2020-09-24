using Pros.RSM.Business.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Pros.RSM.Business.Interfaces
{
    public interface ILoginService
    {
        LoginModel AttemptLogin(LoginModel model);

        void Logout();

        ChangePasswordModel ChangePassword(ChangePasswordModel model);

        LoginModel CheckPasswordExists(string Password);
    }
}
