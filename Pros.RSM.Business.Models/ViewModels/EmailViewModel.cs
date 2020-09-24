using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pros.RSM.Business.Models.ViewModels
{
    public class EmailViewModel
    {
        public EmailViewModel()
        {
            EmailAttachment = new List<string>();
        }

        public string EmailTo { get; set; }

        public string EmailCC { get; set; }

        public string EmailBody { get; set; }

        public string EmailSubject { get; set; }

        public List<string> EmailAttachment { get; set; }
        
    }
}
