using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pros.RSM.Business.Models.ViewModels
{
    public class NotificationDataViewModel : BaseModel
    {
        public NotificationDataViewModel()
        {

        }
        public short BranchKey { get; set; }
        public long RowKey { get; set; }
        public int ClientKey { get; set; }
        public string NotificationData { get; set; }


        public string EmailTemplateName { get; set; }
        public string EmailSubject { get; set; }
        public string SMSTemplate { get; set; }

        public string EmailAddess { get; set; }
        public string MobileNumber { get; set; }
        public string AdminEmailAddress { get; set; }

        public long PushNotificationKey { get; set; }
        public int PushNotificationTemplateKey { get; set; }
        public string PushNotificationTitle { get; set; }
        public string PushNotificationContent { get; set; }
        public string PushNotificationRedirectUrl { get; set; }
        public List<int> PushNotificationUserkeys { get; set; }
        public bool PushNotificationRead { get; set; }
        public string PushNotificationType { get; set; }
        public DateTime? CreatedDate { get; set; }
        public byte NotificationTypeKey { get; set; }
      

        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int TotalRecords { get; set; }
        public int TotalLatestRecords { get; set; }
        public int TotalUnreadRecords { get; set; }

    }
}