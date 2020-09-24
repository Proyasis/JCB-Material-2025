using System;
using System.Collections.Generic;
using System.Text;

namespace Pros.RSM.Business.Models.ViewModels
{
    public static class AppSettings
    {
        public static string Secret { get; set; }
        public static string SecurityKey { get; set; }
        public static string ActivationKey { get; set; }
        public static string TimeZone { get; set; }
        public static string EmailFrom { get; set; }
        public static string EmailTo { get; set; }
        public static string EmalSSLEnable { get; set; }
        public static string EmailPassword { get; set; }
        public static string EmailPort { get; set; }
        public static string EmailSmtpClient { get; set; }
        public static byte Mode { get; set; }
        public static string ActivationAPI { get; set; }
    }
}
