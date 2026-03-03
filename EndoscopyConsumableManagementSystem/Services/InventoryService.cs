using EndoscopyConsumableManagementSystem.Models;
using EndoscopyConsumableManagementSystem.Repositories;

namespace EndoscopyConsumableManagementSystem.Services
{
    public class InventoryService
    {
        private readonly InventoryRepository _inventoryRepository;

        public InventoryService(InventoryRepository inventoryRepository)
        {
            _inventoryRepository = inventoryRepository;
        }

        // 入库管理
        public async Task<List<StockInRecord>> GetStockInRecords(DateTime? startDate, DateTime? endDate, string? consumableName)
        {
            return await _inventoryRepository.GetStockInRecords(startDate, endDate, consumableName);
        }

        public async Task<StockInRecord> CreateStockInRecord(StockInRecord record)
        {
            return await _inventoryRepository.CreateStockInRecord(record);
        }

        public async Task<StockInRecord> BatchStockIn(List<StockInDetail> details)
        {
            return await _inventoryRepository.BatchStockIn(details);
        }

        public async Task<object> HandleStockInException(object exception)
        {
            return await _inventoryRepository.HandleStockInException(exception);
        }

        // 出库管理
        public async Task<List<StockOutRecord>> GetStockOutRecords(DateTime? startDate, DateTime? endDate, string? department, string? purpose)
        {
            return await _inventoryRepository.GetStockOutRecords(startDate, endDate, department, purpose);
        }

        public async Task<StockOutRecord> CreateStockOutRecord(StockOutRecord record)
        {
            return await _inventoryRepository.CreateStockOutRecord(record);
        }

        public async Task<StockOutRecord> EmergencyStockOut(StockOutRecord record)
        {
            return await _inventoryRepository.EmergencyStockOut(record);
        }

        public async Task<object> ReturnStockOut(object returnData)
        {
            return await _inventoryRepository.ReturnStockOut(returnData);
        }

        // 库存监控
        public async Task<List<object>> GetInventoryStatus(string? category, string? keyword)
        {
            return await _inventoryRepository.GetInventoryStatus(category, keyword);
        }

        public async Task<List<object>> GetInventoryAlerts()
        {
            return await _inventoryRepository.GetInventoryAlerts();
        }

        public async Task<object> UpdateInventoryAlertSettings(object settings)
        {
            return await _inventoryRepository.UpdateInventoryAlertSettings(settings);
        }
    }
}

