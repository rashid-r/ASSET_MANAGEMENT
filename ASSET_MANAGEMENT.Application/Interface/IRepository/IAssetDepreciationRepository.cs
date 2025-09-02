using ASSET_MANAGEMENT.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ASSET_MANAGEMENT.Application.Interface.IRepository
{
    public interface IAssetDepreciationRepository
    {
        Task<int> DeleteAsync(int DepreciationId);
        Task<int> AddAsync(AssetDepreciation depreciation);
        Task<int> UpdateAsync(AssetDepreciation depreciation);
        Task<IEnumerable<dynamic>> GetAllAsync();
        Task<IEnumerable<dynamic>> GetByIdAsync(int DepreciationId);
    }
}
