using ASSET_MANAGEMENT.Application.Interface.IRepository;
using ASSET_MANAGEMENT.Application.Interface.IService;
using ASSET_MANAGEMENT.Domain.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ASSET_MANAGEMENT.Application.Service
{
    public class AssetDepreciationService : IAssetDepreciationService
    {
        private readonly IAssetDepreciationRepository _repository;
        public AssetDepreciationService(IAssetDepreciationRepository repository)
        {
            _repository = repository;
        }

        public async Task<ApiResponse<int>> DeleteAsync(int MethodId)
        {
            try
            {
                var result = await _repository.DeleteAsync(MethodId);
                if (result > 0)
                    return new ApiResponse<int>(200, "Deleted Successfully", result);

                return new ApiResponse<int>(404, "Not fount");
            }
            catch (SqlException ex)
            {
                return new ApiResponse<int>(500, $"Sql Error : {ex.Message}");
            }
            catch (Exception ex)
            {
                return new ApiResponse<int>(500, $"Internal Error : {ex.Message}");
            }
            
        }
        public async Task<ApiResponse<IEnumerable<dynamic>>> GetByIdAsync(int MethodId)
        {
            try
            {
                var result = await _repository.GetByIdAsync(MethodId);
                if (result != null)
                    return new ApiResponse<IEnumerable<dynamic>> (200, "Retrived By id Successfully",result);

                return new ApiResponse<IEnumerable<dynamic>>(404, "Not fount");
            }
            catch (SqlException ex)
            {
                return new ApiResponse<IEnumerable<dynamic>>(500, $"Sql Error : {ex.Message}");
            }
            catch (Exception ex)
            {
                return new ApiResponse<IEnumerable<dynamic>>(500, $"Internal Error : {ex.Message}");
            }

        }

        public async Task<ApiResponse<IEnumerable<dynamic>>> GetAllasync()
        {
            try
            {
                var result = await _repository.GetAllAsync();
                    return new ApiResponse<IEnumerable<dynamic>> (200, "Retrived All Successfully", result);

            }
            catch (SqlException ex)
            {
                return new ApiResponse<IEnumerable<dynamic>>(500, $"Sql Error : {ex.Message}");
            }
            catch (Exception ex)
            {
                return new ApiResponse<IEnumerable<dynamic>>(500, $"Internal Error : {ex.Message}");
            }

        }

        public async Task<ApiResponse<int>> AddAsync(AssetDepreciation depreciation)
        {
            try
            {
                var result = await _repository.AddAsync(depreciation);
                if (result > 0)
                    return new ApiResponse<int>(200, "Added Successfully", result);

                return new ApiResponse<int>(404, "Not fount");
            }
            catch (SqlException ex)
            {
                return new ApiResponse<int>(500, $"Sql Error : {ex.Message}");
            }
            catch (Exception ex)
            {
                return new ApiResponse<int>(500, $"Internal Error : {ex.Message}");
            }

        }

        public async Task<ApiResponse<int>> UpdatedAsync(AssetDepreciation depreciation)
        {
            try
            {
                var result = await _repository.UpdateAsync(depreciation);
                if (result > 0)
                    return new ApiResponse<int>(200, "Updated Successfully", result);

                return new ApiResponse<int>(404, "Not fount");
            }
            catch (SqlException ex)
            {
                return new ApiResponse<int>(500, $"Sql Error : {ex.Message}");
            }
            catch (Exception ex)
            {
                return new ApiResponse<int>(500, $"Internal Error : {ex.Message}");
            }

        }
    }
}
