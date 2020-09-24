using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Pros.RSM.Business.Models.Resources;
using Pros.RSM.Business.Models.ViewModels;

namespace Pros.RSM.UI.Controllers
{
    public class SharedController : Controller
    {
        public ActionResult Resources()
        {


            var constants = typeof(UIResources)
           .GetProperties().Where(x => x.PropertyType.Name == "String")
           .ToDictionary(x => x.Name, x => x.GetValue(null));
            var Json = JsonConvert.SerializeObject(constants, Formatting.Indented);
            return new JavaScript("var Resources = " + Json + ";");
        }
        public ActionResult DbConstants()
        {
            var constants = typeof(DbConstants)
                .GetFields()
                .ToDictionary(x => x.Name, x => x.GetValue(null));
            var classes = typeof(DbConstants)
               .GetNestedTypes()
               .ToDictionary(x => x.Name, x => x.GetFields()
                .ToDictionary(y => y.Name, y => y.GetValue(null)));
            var json = JsonConvert.SerializeObject(constants, Formatting.Indented);
            var nestedjson = JsonConvert.SerializeObject(classes, Formatting.Indented);
            return new JavaScript("var DbConstants = " + json.Replace("}", "," + nestedjson.Substring(1)) + ";");
        }
        public ActionResult UrlConstants()
        {
            var constants = typeof(UrlConstants)
                .GetFields()
                .ToDictionary(x => x.Name, x => x.GetValue(null));
            var Json = JsonConvert.SerializeObject(constants, Formatting.Indented);
            return new JavaScript("var UrlConstants = " + Json + ";");
        }
    }
}