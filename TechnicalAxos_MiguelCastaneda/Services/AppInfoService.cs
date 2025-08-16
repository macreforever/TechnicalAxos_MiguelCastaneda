using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace TechnicalAxos_MiguelCastaneda.Services
{
    public class AppInfoService: IAppInfoService
    {
        public string GetPackageIdentifier()
        {
             return AppInfo.PackageName;
        }
    }
}
