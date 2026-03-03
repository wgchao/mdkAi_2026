namespace EndoscopyConsumableManagementSystem.Models
{
    // 耗材DTO
    public class ConsumableDto
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Specification { get; set; }
        public string Unit { get; set; }
        public string Category { get; set; }
        public string Manufacturer { get; set; }
        public string Supplier { get; set; } = string.Empty;
        public int MinStock { get; set; }
        public int MaxStock { get; set; }
        public int WarningStock { get; set; }
    }

    // 入库异常处理
    public class StockInException
    {
        public int StockInRecordId { get; set; }
        public string ExceptionType { get; set; } // 拒收、退回
        public string Reason { get; set; }
        public string Handler { get; set; }
    }

    // 出库退回
    public class StockOutReturn
    {
        public int StockOutRecordId { get; set; }
        public List<ReturnDetail> Details { get; set; }
        public string Reason { get; set; }
        public string Handler { get; set; }
    }

    public class ReturnDetail
    {
        public int StockOutDetailId { get; set; }
        public int Quantity { get; set; }
        public string Reason { get; set; }
    }

    // 预警设置
    public class AlertSettings
    {
        public int MinStockThreshold { get; set; }
        public int ExpiryWarningDays { get; set; }
    }

    // 库存状态
    public class InventoryStatus
    {
        public int ConsumableId { get; set; }
        public string ConsumableName { get; set; }
        public string Specification { get; set; }
        public string Category { get; set; }
        public int CurrentStock { get; set; }
        public int MinStock { get; set; }
        public int MaxStock { get; set; }
        public int WarningStock { get; set; }
        public DateTime? LastInTime { get; set; }
        public DateTime? LastOutTime { get; set; }
    }

    // 库存预警
    public class InventoryAlert
    {
        public int ConsumableId { get; set; }
        public string ConsumableName { get; set; }
        public string Specification { get; set; }
        public string AlertType { get; set; } // 库存不足、临近过期
        public string Message { get; set; }
        public int CurrentStock { get; set; }
        public int WarningStock { get; set; }
        public DateTime? ExpiryDate { get; set; }
    }
}
