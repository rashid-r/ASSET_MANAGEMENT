using ASSET_MANAGEMENT.Application.Interface.IService;
using ASSET_MANAGEMENT.Domain.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ASSET_MANAGEMENT.API.Controllers
{
    [Route("api/DepreciationMethod")]
    [ApiController]
    public class DepreciationMethodController : ControllerBase
    {
        private readonly IDepreciationMethodService _Service;
        public DepreciationMethodController(IDepreciationMethodService depreciationMethodService)
        {
            _Service = depreciationMethodService;
        }

        [HttpDelete("Delete")]
        public async Task<IActionResult> DeleteAsync(int METHODID)
        {
            var result = await _Service.DeleteAsync(METHODID);
            return Ok(result);
        }
        [HttpPost("Add")]
        public async Task<IActionResult> AddAsync([FromForm] DepreciationMethod method)
        {
            var result = await _Service.AddAsync(method);
            return Ok(result);
        }
        [HttpPatch("Update")]
        public async Task<IActionResult> UpdateAsync(DepreciationMethod method)
        {
            var result = await _Service.UpdatedAsync(method);
            return Ok(result);
        }
        [HttpGet("GetById")]
        public async Task<IActionResult> GetByIdAsync(int METHODID)
        {
            var result = await _Service.GetByIdAsync(METHODID);
            return Ok(result);
        }
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAllAsync()
        {
            var result = await _Service.GetAllasync();
            return Ok(result);
        }

    }
}
