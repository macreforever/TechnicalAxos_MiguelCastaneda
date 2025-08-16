using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TechnicalAxos_MiguelCastaneda.Services
{
    public interface IPhotoPickerService
    {        
        Task<string?> PickPhotoAsync();
    }
}
