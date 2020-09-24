using Pros.RSM.Business.Models.ViewModels;

namespace Pros.RSM.Business.Services
{
    public static class ActivityLog
    {
        public static void CreateActivityLog(string menuCode, string actionCode, byte type, object RowKey, string message)
        {
            //log4net.GlobalContext.Properties["appuserkey"] = Thread.CurrentPrincipal.Identity != null && Thread.CurrentPrincipal.Identity.IsAuthenticated ? DbConstants.User.UserKey.ToString() : null;
            //log4net.GlobalContext.Properties["menucode"] = menuCode;
            //log4net.GlobalContext.Properties["actioncode"] = actionCode;
            //if (RowKey != null)
            //{
            //    log4net.GlobalContext.Properties["rowkey"] = RowKey.ToString();
            //}
            //else
            //{
            //    log4net.GlobalContext.Properties["rowkey"] = RowKey;
            //}

            //if (type == DbConstants.LogType.Info)
            //{

            //    LogHelper.Info(message);
            //}
            //else if (type == DbConstants.LogType.Error)
            //{

            //    LogHelper.Error(message);
            //}
            //else if (type == DbConstants.LogType.Warn)
            //{

            //    LogHelper.Warn(message);
            //}
            if (type == DbConstants.LogType.Error)
            {

                using (System.IO.StreamWriter writer = System.IO.File.AppendText("logfile.txt"))
                {
                    writer.WriteLine(string.Format("CompanyKey :{0}, UserKey :{1}, Menu Code:{2},  Action Code : {3},  Message: {4}", DbConstants.User.CompanyKey, DbConstants.User.UserKey, menuCode,actionCode,message));
                }
            }

        }


    }

}