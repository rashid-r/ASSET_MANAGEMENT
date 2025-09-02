using ASSET_MANAGEMENT.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ASSET_MANAGEMENT.Application.Interface.IRepository
{
    public interface IDepreciationMethodRepository
    {
        Task<int> DeleteAsync(int MethodId);
        Task<int> AddAsync(DepreciationMethod method);
        Task<int> UpdateAsync(DepreciationMethod method);
        Task<IEnumerable<dynamic>> GetAllAysnc();
        Task<IEnumerable<dynamic>> GetByIdAsync(int MethodId);
    }
}
