using ASSET_MANAGEMENT.Application.Interface.IService;
using ASSET_MANAGEMENT.Domain.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ASSET_MANAGEMENT.API.Controllers
{
    [Route("api/AssetDepreciation")]
    [ApiController]
    public class AssetDepreciationController : ControllerBase
    {
        private readonly IAssetDepreciationService _sevrice;
        public AssetDepreciationController(IAssetDepreciationService sevrice)
        {
            _sevrice = sevrice; 
        }

        [HttpDelete("Delete")]
        public async Task<IActionResult> DeleteAsync(int MethodId)
        {
            var result = await _sevrice.DeleteAsync(MethodId);
            return StatusCode(result.Statuscode, result);
        }
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAllAsync()
        {
            var result = await _sevrice.GetAllasync();
            return StatusCode(result.Statuscode, result);
        }
        [HttpGet("GetById")]
        public async Task<IActionResult> GetByIdAsync(int MethodId)
        {
            var result = await _sevrice.GetByIdAsync(MethodId);
            return StatusCode(result.Statuscode, result);
        }
        [HttpPatch("Update")]
        public async Task<IActionResult> UpdatedAsync(AssetDepreciation depreciation)
        {
            var result = await _sevrice.UpdatedAsync(depreciation);
            return StatusCode(result.Statuscode, result);
        }
        [HttpPost("Add")]
        public async Task<IActionResult> AddAsync(AssetDepreciation depreciation)
        {
            var result = await _sevrice.AddAsync(depreciation);
            return StatusCode(result.Statuscode, result);
        }
    }
}
