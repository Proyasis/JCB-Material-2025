using System;
using System.Collections.Generic;
using System.Text;

namespace Pros.RSM.Business.Models.ViewModels
{
    public static class StringExtension
    {
        public static string likeBegin(this string data)
        {
            return (string.IsNullOrEmpty(data) ? "%" : "%" + data);
        }
        public static string likeEnd(this string data)
        {
            return (string.IsNullOrEmpty(data) ? "%" : data + "%");
        }
        public static string likeBoth(this string data)
        {
            return (string.IsNullOrEmpty(data) ? "%" : "%" + data + "%");
        }
    }
}
