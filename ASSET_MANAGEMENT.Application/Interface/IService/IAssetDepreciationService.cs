using ASSET_MANAGEMENT.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ASSET_MANAGEMENT.Application.Interface.IService
{
    public interface IAssetDepreciationService
    {
        Task<ApiResponse<int>> DeleteAsync(int MethodId);
        Task<ApiResponse<IEnumerable<dynamic>>> GetByIdAsync(int MethodId);
        Task<ApiResponse<IEnumerable<dynamic>>> GetAllasync();
        Task<ApiResponse<int>> AddAsync(AssetDepreciation depreciation);
        Task<ApiResponse<int>> UpdatedAsync(AssetDepreciation depreciation);
    }
}
