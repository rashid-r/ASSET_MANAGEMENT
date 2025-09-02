using ASSET_MANAGEMENT.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ASSET_MANAGEMENT.Application.Interface.IService
{
    public interface IDepreciationMethodService
    {
        Task<ApiResponse<int>> UpdatedAsync(DepreciationMethod method);
        Task<ApiResponse<int>> AddAsync(DepreciationMethod method);
        Task<ApiResponse<IEnumerable<dynamic>>> GetAllasync();
        Task<ApiResponse<IEnumerable<dynamic>>> GetByIdAsync(int MethodId);
        Task<ApiResponse<int>> DeleteAsync(int MethodId);
    }
}
