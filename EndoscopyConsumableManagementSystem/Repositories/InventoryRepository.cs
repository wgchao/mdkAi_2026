using EndoscopyConsumableManagementSystem.Models;
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace EndoscopyConsumableManagementSystem.Repositories
{
    public class InventoryRepository
    {
        private readonly AppDbContext _context;

        public InventoryRepository(AppDbContext context)
        {
            _context = context;
        }

        // 入库管理
        public async Task<List<StockInRecord>> GetStockInRecords(DateTime? startDate, DateTime? endDate, string? consumableName)
        {
            // 暂时返回空列表
            return new List<StockInRecord>();
        }

        public async Task<StockInRecord> CreateStockInRecord(StockInRecord record)
        {
            record.BillNo = "IN" + DateTime.Now.ToString("yyyyMMdd") + (new Random().Next(1000)).ToString().PadLeft(3, '0');
            record.CreateTime = DateTime.Now;
            // 暂时不保存到数据库
            return record;
        }

        public async Task<StockInRecord> BatchStockIn(List<StockInDetail> details)
        {
            var record = new StockInRecord
            {
                BillNo = "IN" + DateTime.Now.ToString("yyyyMMdd") + (new Random().Next(1000)).ToString().PadLeft(3, '0'),
                SupplierId = 1,
                TotalAmount = details.Sum(d => d.Quantity * d.UnitPrice),
                Operator = "李四",
                Remark = "批量入库",
                CreateTime = DateTime.Now,
                Details = details
            };
            // 暂时不保存到数据库
            return record;
        }

        public async Task<object> HandleStockInException(object exception)
        {
            // 暂时返回异常对象
            return exception;
        }

        // 出库管理
        public async Task<List<StockOutRecord>> GetStockOutRecords(DateTime? startDate, DateTime? endDate, string? department, string? purpose)
        {
            // 暂时返回空列表
            return new List<StockOutRecord>();
        }

        public async Task<StockOutRecord> CreateStockOutRecord(StockOutRecord record)
        {
            record.BillNo = "OUT" + DateTime.Now.ToString("yyyyMMdd") + (new Random().Next(1000)).ToString().PadLeft(3, '0');
            record.CreateTime = DateTime.Now;
            // 暂时不保存到数据库
            return record;
        }

        public async Task<StockOutRecord> EmergencyStockOut(StockOutRecord record)
        {
            record.BillNo = "EMG" + DateTime.Now.ToString("yyyyMMdd") + (new Random().Next(1000)).ToString().PadLeft(3, '0');
            record.CreateTime = DateTime.Now;
            // 暂时不保存到数据库
            return record;
        }

        public async Task<object> ReturnStockOut(object returnData)
        {
            // 暂时返回退回数据
            return returnData;
        }

        // 库存监控
        public async Task<List<object>> GetInventoryStatus(string? category, string? keyword)
        {
            // 暂时返回模拟数据
            return new List<object>
            {
                new
                {
                    ConsumableId = 1,
                    ConsumableName = "胃镜导管",
                    Specification = "φ8.9mm",
                    Category = "内镜导管",
                    CurrentStock = 40,
                    MinStock = 10,
                    MaxStock = 50,
                    WarningStock = 20,
                    LastInTime = DateTime.Now.AddDays(-1),
                    LastOutTime = DateTime.Now.AddDays(-1)
                },
                new
                {
                    ConsumableId = 2,
                    ConsumableName = "肠镜导管",
                    Specification = "φ13.2mm",
                    Category = "内镜导管",
                    CurrentStock = 25,
                    MinStock = 8,
                    MaxStock = 40,
                    WarningStock = 15,
                    LastInTime = DateTime.Now.AddDays(-1),
                    LastOutTime = DateTime.Now.AddDays(-1)
                }
            };
        }

        public async Task<List<object>> GetInventoryAlerts()
        {
            // 暂时返回模拟数据
            return new List<object>
            {
                new
                {
                    ConsumableId = 3,
                    ConsumableName = "活检钳",
                    Specification = "标准型",
                    AlertType = "库存不足",
                    Message = "库存低于预警值",
                    CurrentStock = 15,
                    WarningStock = 30
                }
            };
        }

        public async Task<object> UpdateInventoryAlertSettings(object settings)
        {
            // 暂时返回设置
            return settings;
        }
    }
}
