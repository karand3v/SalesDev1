using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using salesReportBackend.models;
using salesReportBackend.services;

namespace salesReportBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SalesReportManagementController(IProductManagementServiceInterface service) : ControllerBase
    {
        [HttpGet("{userId}")]
        public async Task<IActionResult> GetSalesManagementDataByUserId(int userId)
        {
            var data = await service.GetSalesManagementDataByUserIdAsync(userId);
            return Ok(data);
        }

        [HttpPost]
        public async Task<IActionResult> CreateSalesManagementData(SalesManagementData data)
        {
            var createdData = await service.CreateSalesManagementDataAsync(data);
            
            return CreatedAtAction(nameof(GetSalesManagementDataByUserId), new { userId = createdData.UserId }, createdData);
        }


    }
}
