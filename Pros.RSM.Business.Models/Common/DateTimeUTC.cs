using System;
using System.Collections.Generic;
using System.Text;

namespace Pros.RSM.Business.Models.ViewModels
{
    public static class DateTimeUTC
    {
        private static TimeZoneInfo timeZoneInfo
        {
            get
            {
                try { return AppSettings.TimeZone != null && AppSettings.TimeZone != "" ? TimeZoneInfo.FindSystemTimeZoneById(AppSettings.TimeZone) : TimeZoneInfo.Local; }
                catch (Exception ex) { return TimeZoneInfo.Local; }
            }
        }
        public static DateTime Now { get { return TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, timeZoneInfo); } }
        public static DateTime Tomorrow { get { return TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, timeZoneInfo).AddDays(1); } }
        public static DateTime FinancialStart { get { return TimeZoneInfo.ConvertTimeFromUtc((DateTime.UtcNow.Month >= 4 ? new DateTime(DateTime.UtcNow.Year, 4, 1) : new DateTime(DateTime.UtcNow.AddYears(-1).Year, 4, 1)), timeZoneInfo); } }
        public static DateTime FinancialEnd { get { return TimeZoneInfo.ConvertTimeFromUtc((DateTime.UtcNow.Month >= 4 ? new DateTime(DateTime.UtcNow.AddYears(1).Year, 4, 1) : new DateTime(DateTime.UtcNow.Year, 4, 1)), timeZoneInfo); } }

    }
}
