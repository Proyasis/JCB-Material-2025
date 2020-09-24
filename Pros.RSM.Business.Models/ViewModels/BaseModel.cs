using System;
using System.Collections.Generic;
using System.Text;

namespace Pros.RSM.Business.Models.ViewModels
{
    public abstract class BaseModel //: ICloneable
    {
        public BaseModel()
        {

        }

        public bool IsSuccessful { get; set; }
        public string Message { get; set; }
        public string ExceptionMessage { get; set; }
        public bool? AutoEmail { get; set; }
        public bool? AutoSMS { get; set; }
        public int TemplateKey { get; set; }

        public bool IsSecond { get; set; }

        public byte UpdateType { get; set; }

        //public object Clone() // VP TO DO -- Is it required?
        //{
        //    return base.MemberwiseClone();
        //}
    }
}
