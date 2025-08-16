using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TechnicalAxos_MiguelCastaneda.Models;

namespace TechnicalAxos_MiguelCastaneda.Services
{
    public interface ICountryService
    {
        Task<IReadOnlyList<Country>> GetAllAsync(CancellationToken ct = default);
    }
}
