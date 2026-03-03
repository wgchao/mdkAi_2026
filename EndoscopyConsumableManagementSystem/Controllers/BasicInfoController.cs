using EndoscopyConsumableManagementSystem.Models;
using EndoscopyConsumableManagementSystem.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace EndoscopyConsumableManagementSystem.Controllers
{
    [Route("api/basic-info")]
    [ApiController]
    public class BasicInfoController : ControllerBase
    {
        private readonly ConsumableService _consumableService;
        private readonly SupplierService _supplierService;
        private readonly DeviceService _deviceService;
        private readonly ILogger<BasicInfoController> _logger;

        public BasicInfoController(ConsumableService consumableService, SupplierService supplierService, DeviceService deviceService, ILogger<BasicInfoController> logger)
        {
            _consumableService = consumableService;
            _supplierService = supplierService;
            _deviceService = deviceService;
            _logger = logger;
        }

        // 耗材分类管理
        [HttpGet("consumable-categories")]
        public async Task<IActionResult> GetConsumableCategories([FromQuery] string? keyword)
        {
            var categories = await _consumableService.GetConsumableCategories(keyword);
            return Ok(new { code = 200, message = "获取成功", data = categories });
        }

        [HttpPost("consumable-categories")]
        public async Task<IActionResult> CreateConsumableCategory([FromBody] ConsumableCategory category)
        {
            try
            {
                var result = await _consumableService.CreateConsumableCategory(category);
                return Ok(new { code = 200, message = "创建成功", data = result });
            }
            catch (Microsoft.EntityFrameworkCore.DbUpdateException dbEx)
            {
                _logger.LogError(dbEx, "控制器捕获到 DbUpdateException");
                // 处理唯一键约束错误
                if (dbEx.InnerException != null && (dbEx.InnerException.Message.Contains("UNIQUE KEY 约束") || dbEx.InnerException.Message.Contains("违反了 UNIQUE KEY 约束")))
                {
                    return Ok(new { code = 400, message = "分类编码不能重复！" });
                }
                return Ok(new { code = 500, message = "数据库操作失败" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "控制器捕获到异常");
                return Ok(new { code = 400, message = ex.Message });
            }
        }

        [HttpPut("consumable-categories/{id}")]
        public async Task<IActionResult> UpdateConsumableCategory(int id, [FromBody] ConsumableCategory category)
        {
            try
            {
                var result = await _consumableService.UpdateConsumableCategory(id, category);
                return Ok(new { code = 200, message = "更新成功", data = result });
            }
            catch (Microsoft.EntityFrameworkCore.DbUpdateException dbEx)
            {
                _logger.LogError(dbEx, "控制器捕获到 DbUpdateException");
                // 处理唯一键约束错误
                if (dbEx.InnerException != null && (dbEx.InnerException.Message.Contains("UNIQUE KEY 约束") || dbEx.InnerException.Message.Contains("违反了 UNIQUE KEY 约束")))
                {
                    return Ok(new { code = 400, message = "分类编码不能重复！" });
                }
                return Ok(new { code = 500, message = "数据库操作失败" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "控制器捕获到异常");
                return Ok(new { code = 400, message = ex.Message });
            }
        }

        [HttpDelete("consumable-categories/{id}")]
        public async Task<IActionResult> DeleteConsumableCategory(int id)
        {
            _logger.LogInformation($"接收到删除耗材分类请求，ID: {id}");
            try
            {
                await _consumableService.DeleteConsumableCategory(id);
                _logger.LogInformation($"删除耗材分类成功，ID: {id}");
                return Ok(new { code = 200, message = "删除成功" });
            }
            catch (Exception ex)
            {
                _logger.LogInformation($"删除耗材分类失败，ID: {id}, 错误: {ex.Message}");
                return Ok(new { code = 400, message = $"删除失败: {ex.Message}" });
            }
        }

        // 耗材信息管理
        [HttpGet("consumables")]
        public async Task<IActionResult> GetConsumables([FromQuery] string? keyword, [FromQuery] string? category)
        {
            var consumables = await _consumableService.GetConsumables(keyword, category);
            return Ok(new { code = 200, message = "获取成功", data = consumables });
        }

        [HttpPost("consumables")]
        public async Task<IActionResult> CreateConsumable([FromBody] ConsumableDto consumableDto)
        {
            var consumable = new Consumable
            {
                Code = consumableDto.Code,
                Name = consumableDto.Name,
                Specification = consumableDto.Specification,
                Unit = consumableDto.Unit,
                Category = consumableDto.Category,
                Manufacturer = consumableDto.Manufacturer,
                MinStock = consumableDto.MinStock,
                MaxStock = consumableDto.MaxStock,
                WarningStock = consumableDto.WarningStock,
                IsActive = true,
                CreateTime = DateTime.Now
            };
            var result = await _consumableService.CreateConsumable(consumable);
            return Ok(new { code = 200, message = "新增成功", data = result });
        }

        [HttpPut("consumables/{id}")]
        public async Task<IActionResult> UpdateConsumable(int id, [FromBody] Consumable consumable)
        {
            var result = await _consumableService.UpdateConsumable(id, consumable);
            return Ok(new { code = 200, message = "编辑成功", data = result });
        }

        [HttpDelete("consumables/{id}")]
        public async Task<IActionResult> DeleteConsumable(int id)
        {
            await _consumableService.DeleteConsumable(id);
            return NoContent();
        }

        // 供应商信息管理
        [HttpGet("suppliers")]
        public async Task<IActionResult> GetSuppliers([FromQuery] string? keyword)
        {
            var suppliers = await _supplierService.GetSuppliers(keyword);
            return Ok(new { code = 200, message = "获取成功", data = suppliers });
        }

        [HttpPost("suppliers")]
        public async Task<IActionResult> CreateSupplier([FromBody] Supplier supplier)
        {
            try
            {
                _logger.LogInformation($"接收到新增供应商请求: 供应商名称={supplier.Name}, 联系人={supplier.ContactPerson}, 联系电话={supplier.ContactPhone}");
                var result = await _supplierService.CreateSupplier(supplier);
                _logger.LogInformation($"新增供应商成功，ID: {result.Id}");
                return CreatedAtAction(nameof(GetSuppliers), new { id = result.Id }, result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "新增供应商失败");
                return Ok(new { code = 400, message = $"新增失败: {ex.Message}" });
            }
        }

        [HttpPut("suppliers/{id}")]
        public async Task<IActionResult> UpdateSupplier(int id, [FromBody] Supplier supplier)
        {
            try
            {
                _logger.LogInformation($"接收到编辑供应商请求: ID={id}, 供应商名称={supplier.Name}");
                var result = await _supplierService.UpdateSupplier(id, supplier);
                _logger.LogInformation($"编辑供应商成功，ID: {id}");
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"编辑供应商失败，ID: {id}");
                return Ok(new { code = 400, message = $"编辑失败: {ex.Message}" });
            }
        }

        [HttpDelete("suppliers/{id}")]
        public async Task<IActionResult> DeleteSupplier(int id)
        {
            try
            {
                _logger.LogInformation($"接收到删除供应商请求，ID: {id}");
                await _supplierService.DeleteSupplier(id);
                _logger.LogInformation($"删除供应商成功，ID: {id}");
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"删除供应商失败，ID: {id}");
                return Ok(new { code = 400, message = $"删除失败: {ex.Message}" });
            }
        }

        // 供应商评分管理
        [HttpGet("suppliers/{supplierId}/ratings")]
        public async Task<IActionResult> GetSupplierRatings(int supplierId)
        {
            var ratings = await _supplierService.GetSupplierRatings(supplierId);
            return Ok(new { code = 200, message = "获取成功", data = ratings });
        }

        [HttpGet("suppliers/ratings")]
        public async Task<IActionResult> GetAllSupplierRatings()
        {
            var ratings = await _supplierService.GetAllSupplierRatings();
            return Ok(new { code = 200, message = "获取成功", data = ratings });
        }

        [HttpPost("suppliers/ratings")]
        public async Task<IActionResult> CreateSupplierRating([FromBody] SupplierRating rating)
        {
            var result = await _supplierService.CreateSupplierRating(rating);
            return CreatedAtAction(nameof(GetSupplierRatings), new { supplierId = result.SupplierId }, result);
        }

        [HttpGet("suppliers/{supplierId}/average-rating")]
        public async Task<IActionResult> GetSupplierAverageRating(int supplierId)
        {
            var averageRating = await _supplierService.GetSupplierAverageRating(supplierId);
            return Ok(new { code = 200, message = "获取成功", data = averageRating });
        }

        // 设备信息管理
        [HttpGet("devices")]
        public async Task<IActionResult> GetDevices([FromQuery] string? keyword, [FromQuery] string? department)
        {
            var devices = await _deviceService.GetDevices(keyword, department);
            return Ok(new { code = 200, message = "获取成功", data = devices });
        }

        [HttpPost("devices")]
        public async Task<IActionResult> CreateDevice([FromBody] Device device)
        {
            try
            {
                _logger.LogInformation($"接收到新增设备请求: 设备编码={device.Code}, 设备名称={device.Name}, 设备型号={device.Model}, 制造商={device.Manufacturer}, 所属科室={device.Department}, 存放位置={device.Location}");
                
                var result = await _deviceService.CreateDevice(device);
                _logger.LogInformation("新增设备成功");
                return Ok(new { code = 200, message = "新增成功", data = result });
            }
            catch (Exception ex)
            {
                _logger.LogInformation($"新增设备失败，错误: {ex.Message}");
                _logger.LogInformation($"错误堆栈: {ex.StackTrace}");
                return Ok(new { code = 400, message = $"新增失败: {ex.Message}" });
            }
        }

        [HttpPut("devices/{id}")]
        public async Task<IActionResult> UpdateDevice(int id, [FromBody] Device device)
        {
            var result = await _deviceService.UpdateDevice(id, device);
            return Ok(new { code = 200, message = "编辑成功", data = result });
        }

        [HttpDelete("devices/{id}")]
        public async Task<IActionResult> DeleteDevice(int id)
        {
            await _deviceService.DeleteDevice(id);
            return Ok(new { code = 200, message = "删除成功" });
        }

        // 设备耗材关联管理
        [HttpPost("device-consumable-relations")]
        public async Task<IActionResult> CreateDeviceConsumableRelation([FromBody] ConsumableDeviceRelation relation)
        {
            var result = await _deviceService.CreateDeviceConsumableRelation(relation);
            return CreatedAtAction(nameof(GetDeviceConsumableRelations), new { id = result.Id }, result);
        }

        [HttpGet("device-consumable-relations/{deviceId}")]
        public async Task<IActionResult> GetDeviceConsumableRelations(int deviceId)
        {
            var relations = await _deviceService.GetDeviceConsumableRelations(deviceId);
            return Ok(relations);
        }

        [HttpDelete("device-consumable-relations/{id}")]
        public async Task<IActionResult> DeleteDeviceConsumableRelation(int id)
        {
            await _deviceService.DeleteDeviceConsumableRelation(id);
            return NoContent();
        }
    }
}
