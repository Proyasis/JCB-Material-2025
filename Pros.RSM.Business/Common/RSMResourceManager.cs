using System;
using System.Collections.Generic;
using System.Reflection;
using System.Resources;
using System.Text;

namespace Pros.RSM.Business.Common
{
    public static class RSMResourceManager
    {
        private static readonly ResourceManager ApplicationResourceManager;

        static RSMResourceManager()
        {
            ApplicationResourceManager = new ResourceManager("Pros.RSM.Business.Resources.ApplicationResources", Assembly.GetExecutingAssembly());
        }

        static public string GetApplicationString(string code)
        {
            return ApplicationResourceManager.GetString(code);
        }
    }
}
