using EndoscopyConsumableManagementSystem.Models;
using EndoscopyConsumableManagementSystem.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace EndoscopyConsumableManagementSystem.Controllers
{
    [Route("api/inventory")]
    [ApiController]
    public class InventoryController : ControllerBase
    {
        private readonly InventoryService _inventoryService;
        private readonly ILogger<InventoryController> _logger;

        public InventoryController(InventoryService inventoryService, ILogger<InventoryController> logger)
        {
            _inventoryService = inventoryService;
            _logger = logger;
        }

        // 入库管理
        [HttpGet("stock-in-records")]
        public async Task<IActionResult> GetStockInRecords([FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate, [FromQuery] string? consumableName)
        {
            var records = await _inventoryService.GetStockInRecords(startDate, endDate, consumableName);
            return Ok(records);
        }

        [HttpPost("stock-in")]
        public async Task<IActionResult> CreateStockInRecord([FromBody] StockInRecord record)
        {
            var result = await _inventoryService.CreateStockInRecord(record);
            return CreatedAtAction(nameof(GetStockInRecords), new { id = result.Id }, result);
        }

        [HttpPost("batch-stock-in")]
        public async Task<IActionResult> BatchStockIn([FromBody] List<StockInDetail> details)
        {
            var result = await _inventoryService.BatchStockIn(details);
            return Ok(result);
        }

        [HttpPost("stock-in/exception")]
        public async Task<IActionResult> HandleStockInException([FromBody] StockInException exception)
        {
            var result = await _inventoryService.HandleStockInException(exception);
            return Ok(result);
        }

        // 出库管理
        [HttpGet("stock-out-records")]
        public async Task<IActionResult> GetStockOutRecords([FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate, [FromQuery] string? department, [FromQuery] string? purpose)
        {
            var records = await _inventoryService.GetStockOutRecords(startDate, endDate, department, purpose);
            return Ok(records);
        }

        [HttpPost("stock-out")]
        public async Task<IActionResult> CreateStockOutRecord([FromBody] StockOutRecord record)
        {
            var result = await _inventoryService.CreateStockOutRecord(record);
            return CreatedAtAction(nameof(GetStockOutRecords), new { id = result.Id }, result);
        }

        [HttpPost("emergency-stock-out")]
        public async Task<IActionResult> EmergencyStockOut([FromBody] StockOutRecord record)
        {
            var result = await _inventoryService.EmergencyStockOut(record);
            return Ok(result);
        }

        [HttpPost("stock-out/return")]
        public async Task<IActionResult> ReturnStockOut([FromBody] StockOutReturn returnData)
        {
            var result = await _inventoryService.ReturnStockOut(returnData);
            return Ok(result);
        }

        // 库存监控
        [HttpGet("inventory-status")]
        public async Task<IActionResult> GetInventoryStatus([FromQuery] string? category, [FromQuery] string? keyword)
        {
            var status = await _inventoryService.GetInventoryStatus(category, keyword);
            return Ok(status);
        }

        [HttpGet("inventory-alerts")]
        public async Task<IActionResult> GetInventoryAlerts()
        {
            var alerts = await _inventoryService.GetInventoryAlerts();
            return Ok(alerts);
        }

        [HttpPut("inventory-alert-settings")]
        public async Task<IActionResult> UpdateInventoryAlertSettings([FromBody] AlertSettings settings)
        {
            var result = await _inventoryService.UpdateInventoryAlertSettings(settings);
            return Ok(result);
        }
    }
}
