using Pros.RSM.Business.Common;
using Pros.RSM.Business.Interfaces;
using Pros.RSM.Business.Models.Security;
using Pros.RSM.Business.Models.ViewModels;
using Pros.RSM.Data.DBContext;
using System;
using System.Linq;

using System.IO;
using System.Security.Cryptography;
using System.Text;

using ApplicationResources = Pros.RSM.Business.Resources.ApplicationResources;

namespace Pros.RSM.Business.Services
{
    public class LoginService : ILoginService
    {

        private RSMContext dbContext;
        public virtual StaffDetailModel CurrentUser { get; set; }

        public LoginService(RSMContext objDB)
        {
            //this.dbContext = objDB;
            this.dbContext = objDB;

        }

        /// <summary>
        /// Attempts the login.
        /// </summary>
        /// <param name="userName">Name of the user.</param>
        /// <param name="password">The password.</param>
        /// <returns></returns>
        public LoginModel AttemptLogin(LoginModel model)
        {
            //using (System.IO.StreamWriter writer = System.IO.File.AppendText("logfile.txt"))
            //{
            //    writer.WriteLine("333");
            //}

            var loginModel = new LoginModel();

            loginModel = ValidateUser(model, loginModel);

            return loginModel;
        }
        private static string EncryptionKey = "EmlDkS7ZSVJsr2rW6RzP5uPApxpy2ufO";



        /// <summary>
        /// Logs the User out of the system
        /// </summary>
        public void Logout()
        {
            //this.UserIdentityProvider.logout();
        }

        /// <summary>
        /// Validates the user.
        /// </summary>
        /// <param name="userName">Name of the user.</param>
        /// <param name="password">The password.</param>
        /// <param name="loginModel">The login model.</param>
        /// <returns></returns>
        /// 

        public static byte[] Encrypt(string clearText)
        {
            if (string.IsNullOrEmpty(clearText))
                throw new ArgumentNullException(nameof(clearText), "clearText cannot be null or empty.");

            if (string.IsNullOrEmpty(EncryptionKey))
                throw new InvalidOperationException("EncryptionKey is not set.");

            byte[] clearBytes = Encoding.Unicode.GetBytes(clearText);
            using (Aes encryptor = Aes.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(
                    EncryptionKey,
                    new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 }
                );
                encryptor.Key = pdb.GetBytes(32);
                encryptor.IV = pdb.GetBytes(16);

                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateEncryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(clearBytes, 0, clearBytes.Length);
                        cs.Close();
                    }
                    return ms.ToArray();
                }
            }
        }

        private LoginModel ValidateUser(LoginModel model, LoginModel loginModel)
        {
            //using (System.IO.StreamWriter writer = System.IO.File.AppendText("logfile.txt"))
            //{
            //    writer.WriteLine("333 - a");
            //}

             var binPassword = Encrypt(model.LoginPassword);


            //using (System.IO.StreamWriter writer = System.IO.File.AppendText("logfile.txt"))
            //{
            //    writer.WriteLine("333 - b");
            //}

            StaffDetailModel user = new StaffDetailModel();

            //// Check to see if user is locked out add code here laterIsGSTIN
            //var failedLogin = _dataUnit.FailedLoginRepository.Get().OrderByDescending(row => row.DateAdded).FirstOrDefault(row => row.StaffDetailName.Equals(userName, StringComparison.OrdinalIgnoreCase));
            //var lockedTimeMinutes = _configProvider.GetConfigurationInt(AppConstants.ConfigSetting.PASSWORD_LOCKED_TIME);

            // Tries to find a User that has the same username and password combo as what was given
            try
            {
                //// Login Blocked based on date
                //System.Configuration.AppSettingsReader settingsReader = new AppSettingsReader();
                ////Get your key from config file to open the lock!
                //string lockedDate = (string)settingsReader.GetValue("ActivaKey", typeof(String));

                // Login Blocked based on date
                string lockedDate = AppSettings.ActivationKey;



                //string dateLocked = SecurityManagement.Encrypt1("10/10/2022"); // dd-MM-yyyy
                //DateTime DecryptLockedDate = Convert.ToDateTime(SecurityManagement.Decrypt1(lockedDate));

                //using (System.IO.StreamWriter writer = System.IO.File.AppendText("logfile.txt"))
                //{
                //    writer.WriteLine("444");
                //}

                ////user = dbContext.Users.SingleOrDefault(row => row.RowKey == 1);
                ////user.Password = binPassword;

                ////using (var transaction = dbContext.Database.BeginTransaction())
                ////{
                ////    try
                ////    {
                ////        user = dbContext.Users.SingleOrDefault(row => row.RowKey == 1);
                ////        user.Password = binPassword;

                ////        dbContext.SaveChanges();
                ////        transaction.Commit(); 
                ////    }
                ////    catch (Exception ex)
                ////    {
                ////        transaction.Rollback();
                ////    }
                ////}


                //user = dbContext.StaffDetails.Where(u => u.Password.Equals(binPassword) && (u.EmailId.Equals(userName, StringComparison.OrdinalIgnoreCase) || u.LoginId.Equals(userName, StringComparison.OrdinalIgnoreCase)) && u.IsActive == DbConstants.IsActive.Active).Select(row => new StaffDetailViewModel
                //{
                //    RowKey = row.RowKey,
                //    LoginId = row.LoginId,
                //    FirstName = row.FirstName + " " + (row.MiddleName ?? "") + " " + row.LastName,
                //    EmailAddress = row.EmailId,
                //    Phone1 = row.PhoneNo,
                //    Phone2 = row.PhoneNo2,
                //    //Image = row.Image,

                //}).SingleOrDefault();


                //using (System.IO.StreamWriter writer = System.IO.File.AppendText("logfile.txt"))
                //{
                //    writer.WriteLine("555");
                //}
                DateTime DecryptLockedDate = model.UserPrincipalData.TokenExpire ?? DateTimeUTC.Now;

                DateTime currentDate = DateTimeUTC.Now.Date;

                if (model.UserPrincipalData.TokenExpire == null || currentDate <= model.UserPrincipalData.TokenExpire)
                {
                    IQueryable<Login> userQuery = dbContext.Login.Where(row => row.LoginId.Equals(model.LoginUserName, StringComparison.OrdinalIgnoreCase) && row.Password.Equals(binPassword));
                    if (model.UserPrincipalData != null && model.UserPrincipalData.CompanyKey != null && AppSettings.Mode == DbConstants.AppMode.Live)
                    {
                        userQuery = userQuery.Where(row => (row.CompanyKey ?? model.UserPrincipalData.CompanyKey) == model.UserPrincipalData.CompanyKey && (row.CompanyKey != null ? row.CompanyKeyNavigation.IsActive : true));
                    }
                    user = userQuery.Select(row => new StaffDetailModel
                    {
                        UserKey = row.RowKey,
                        RowKey = row.StaffDetailsKey ?? 0,
                        LoginId = row.LoginId,
                        StaffName = row.AppUserName,
                        EmailAddress = row.StaffDetailsKeyNavigation.EmailId,
                        Phone1 = row.StaffDetailsKeyNavigation.PhoneNo,
                        Phone2 = row.StaffDetailsKeyNavigation.PhoneNo2,
                        RoleKey = row.StaffDetailsKeyNavigation.DesignationKey ?? row.RoleKey,
                        DesignationKey = row.StaffDetailsKeyNavigation.DesignationKey,
                        CompanyKey = row.CompanyKey ?? (model.UserPrincipalData != null ? model.UserPrincipalData.CompanyKey : row.CompanyKey),
                        CompanyName = row.CompanyKeyNavigation.CompanyName ?? (model.UserPrincipalData != null ? dbContext.Company.Where(x => x.RowKey == model.UserPrincipalData.CompanyKey).Select(x => x.CompanyName).FirstOrDefault() : row.CompanyKeyNavigation.CompanyName),
                        IsGSTIN = (row.CompanyKey != null ? row.CompanyKeyNavigation.Gstinnumber : dbContext.Company.Where(x => x.RowKey == model.UserPrincipalData.CompanyKey).Select(x => x.Gstinnumber).FirstOrDefault()) != null

                        //Image = row.Image,

                    }).FirstOrDefault();
                    if (user == null)
                    {
                        //using (System.IO.StreamWriter writer = System.IO.File.AppendText("logfile.txt"))
                        //{
                        //    writer.WriteLine("Null");
                        //}
                        loginModel = LoadUser(user, loginModel, false);
                        loginModel.Message = ApplicationResources.LoginFailed;

                    }
                    else
                    {
                        if (user.CompanyKey != null)
                        {
                            bool CompanyActive = dbContext.Company.Where(x => x.RowKey == user.CompanyKey).Select(y => y.IsActive).FirstOrDefault();
                            if (CompanyActive == false)
                            {
                                user.IsActive = false;
                            }
                        }
                    }

                }
                else
                {
                    loginModel = LoadUser(user, loginModel, false);
                    loginModel.IsSuccessful = false;
                    loginModel.Message = ApplicationResources.FailedToLoginPleaseContactAdmin;
                    return loginModel;
                }

            }
            catch (Exception e)
            {
                using (System.IO.StreamWriter writer = System.IO.File.AppendText("logfile.txt"))
                {
                    writer.WriteLine("exception" + e.Message);
                }
                //this.UpdateLoginAttempts(userName, true);
                //this.OnProviderError(e);

                loginModel = LoadUser(user, loginModel, false);
                loginModel.Message = ApplicationResources.LoginFailed;
                loginModel.ExceptionMessage = e.Message;
                //if (IsUserLockedOut(userName))
                //{
                //    var lockedoutTime = failedLogin.StaffDetailLockDate.Value.AddMinutes(lockedTimeMinutes);
                //    loginModel.Message = String.Concat(SkillBaseResourceManager.GetApplicationString(AppConstants.ErrorResourceName.LOCKED_OUT), lockedoutTime);
                //    isLockedOut = true;
                //}
                return loginModel;
            }

            loginModel.User = user;

            //this.UpdateLoginAttempts(userName, user == null);

            if (user == null)
            {
                loginModel = LoadUser(user, loginModel, false);

                //// check if user is locked out
                //if (IsUserLockedOut(userName))
                //{
                //    var lockedoutTime = failedLogin.StaffDetailLockDate.Value.AddMinutes(lockedTimeMinutes);

                //    loginModel.Message = String.Concat(SkillBaseResourceManager.GetApplicationString(AppConstants.ErrorResourceName.LOCKED_OUT), lockedoutTime);
                //    isLockedOut = true;
                //}

                //if (!isLockedOut)
                //    loginModel.Message = SkillBaseResourceManager.GetApplicationString(AppConstants.ErrorResourceName.INVALID_LOGIN);

                loginModel.Message = ApplicationResources.InvalidLogin;
                return loginModel;
            }

            else if (!user.IsActive)
            {
                loginModel = LoadUser(user, loginModel, false);
                loginModel.Message = ApplicationResources.ErrorUserNotActive;
                return loginModel;
            }

            //DateTime lockTime = DateTime.UtcNow;

            //if (failedLogin != null && failedLogin.StaffDetailLockDate.HasValue && failedLogin.StaffDetailLockDate.Value.AddMinutes(lockedTimeMinutes) > lockTime)
            //{
            //    loginModel = LoadUser(user, loginModel, false);
            //    var lockedoutTime = failedLogin.StaffDetailLockDate.Value.AddMinutes(lockedTimeMinutes);
            //    loginModel.Message = String.Concat(SkillBaseResourceManager.GetApplicationString(AppConstants.ErrorResourceName.LOCKED_OUT), lockedoutTime);
            //    return loginModel;
            //}

            // Check If User has Role of Audit Log Viewer
            //loginModel =  IsAuditLogViewerRole(loginModel, user);

            //// check for password change
            //NeedsPasswordChange(loginModel, user);

            //// login was successfull delete the failed login entry 
            //if (failedLogin != null)
            //{
            //    var failedLoginList = this.DataUnit.FailedLoginRepository.Get().Where(row => row.StaffDetailName.Equals(userName, StringComparison.OrdinalIgnoreCase)).ToList();
            //    foreach (var failed in failedLoginList)
            //        this.DataUnit.FailedLoginRepository.Delete(failed);
            //}

            loginModel = LoadUser(user, loginModel, true);

            if (loginModel.User != null)
            {
                dbContext.SaveChanges();

                // Use the UserIdentityProvider from BasePresenter to load the user
                //this.UserIdentityProvider.LoadUser(loginModel.User.EmailAddress);

                // Update the LoginModel with the User information
                //loginModel.UserPrincipalData = dbContext.StaffDetails.Where(row => row.RowKey == loginModel.User.RowKey).Select(row => new TicketBookingPrincipalData
                //{
                //    //BranchKey = row.BranchKey,
                //    //CompanyKey = row.Branch.CompanyKey,
                //    //CompanyName = row.Branch.Company.CompayName

                //}).FirstOrDefault();
                if (loginModel.UserPrincipalData == null)
                {
                    loginModel.UserPrincipalData = new RSMPrincipalData();
                }
                loginModel.UserPrincipalData.Name = loginModel.User.StaffName;
                loginModel.UserPrincipalData.UserKey = loginModel.User.UserKey;
                loginModel.UserPrincipalData.CompanyKey = loginModel.User.CompanyKey;
                loginModel.UserPrincipalData.RoleKey = loginModel.User.RoleKey ?? 0;
                loginModel.UserPrincipalData.DesignationKey = loginModel.User.DesignationKey;
                loginModel.UserPrincipalData.StaffKey = loginModel.User.RowKey;
                loginModel.UserPrincipalData.IsGSTIN = loginModel.User.IsGSTIN;
                loginModel.UserPrincipalData.CompanyName = loginModel.User.CompanyName;
                loginModel.LoginSuccess = true;
                loginModel.IsSuccessful = true;
                loginModel.Message = ApplicationResources.Success;
            }

            return loginModel;
        }

        /// <summary>
        /// Loads the user.
        /// </summary>
        /// <param name="user">The user.</param>
        /// <param name="model">The model.</param>
        /// <param name="loginSuccess">if set to <c>true</c> [login success].</param>
        /// <returns></returns>
        private LoginModel LoadUser(StaffDetailModel user, LoginModel model, bool loginSuccess)
        {
            model.User = user;
            if (user != null)
            {
                model.LoginUserName = user.EmailAddress;
            }

            model.LoginSuccess = loginSuccess;
            model.FailedLogin = !loginSuccess;

            return model;
        }

        private void LoadUser(string username)
        {
            CurrentUser = dbContext.StaffDetails.Where(u => u.EmailId.Equals(username, StringComparison.OrdinalIgnoreCase)).Select(row => new StaffDetailModel
            {
                RowKey = row.RowKey,
                LoginId = row.LoginId,
                StaffName = row.StaffName,
                EmailAddress = row.EmailId,
                Phone1 = row.PhoneNo,
                Phone2 = row.PhoneNo2,
                RoleKey = row.DesignationKey,
                //Image = row.Image,

            }).SingleOrDefault();
            //if (CurrentUser != null) // Harshal TO DO -- Do we need this if statement
            //    UserRoleModel = new RoleModel(CurrentUser.Role.RoleName);
        }


        public ChangePasswordModel ChangePassword(ChangePasswordModel model)
        {
            var binPassword = SecurityManagement.Encrypt(model.OldPassword);
            try
            {
                int userCount = dbContext.Login.Where(u => u.Password.Equals(binPassword) && u.IsActive).Count();
                if (userCount > 0)
                {
                    Login LoginModel = new Login();

                    using (var transaction = dbContext.Database.BeginTransaction())
                    {
                        try
                        {
                            LoginModel = dbContext.Login.SingleOrDefault(row => row.RowKey == DbConstants.User.UserKey);

                            LoginModel.Password = SecurityManagement.Encrypt(model.NewPassword);
                            if (LoginModel.StaffDetailsKeyNavigation != null)
                                LoginModel.StaffDetailsKeyNavigation.Password = SecurityManagement.Encrypt(model.NewPassword);

                            dbContext.SaveChanges();
                            transaction.Commit();
                            model.Message = ApplicationResources.Success;
                            model.IsSuccessful = true;
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();
                            model.ExceptionMessage = ex.GetBaseException().Message;
                            model.Message = ApplicationResources.FailedToChangePassword;
                            model.IsSuccessful = false;
                        }
                    }
                }
                return model;

            }
            catch (Exception ex)
            {
                model = new ChangePasswordModel();
                model.ExceptionMessage = ex.GetBaseException().Message;
                return model;
            }

        }

        public LoginModel CheckPasswordExists(string Password)
        {
            LoginModel model = new LoginModel();
            var binPassword = SecurityManagement.Encrypt(Password);

            //if (dbContext.StaffDetails.Where(u => u.Password.Equals(binPassword) && u.RowKey == StaffDetailKey).Any())
            if (dbContext.Login.Where(u => u.Password.Equals(binPassword) && u.RowKey == DbConstants.User.UserKey).Any())
            {
                model.Message = ApplicationResources.Success;
                model.IsSuccessful = true;
            }
            else
            {
                model.Message = ApplicationResources.NotExists;
                model.IsSuccessful = false;
            }
            return model;
        }


    }

}
