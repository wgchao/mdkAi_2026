namespace EndoscopyConsumableManagementSystem.Models
{
    // 库存表
    public class Inventory
    {
        public int Id { get; set; }
        public int ConsumableId { get; set; } // 耗材ID
        public int CurrentStock { get; set; } // 当前库存量
        public int LockedStock { get; set; } // 锁定库存量
        public DateTime? LastInTime { get; set; } // 最后入库时间
        public DateTime? LastOutTime { get; set; } // 最后出库时间
        public DateTime UpdateTime { get; set; } = DateTime.Now; // 更新时间

        // 导航属性
        public virtual Consumable Consumable { get; set; }
    }

    // 入库记录表
    public class StockInRecord
    {
        public int Id { get; set; }
        public string BillNo { get; set; } // 入库单号
        public int SupplierId { get; set; } // 供应商ID
        public decimal TotalAmount { get; set; } // 总金额
        public string Operator { get; set; } // 操作人
        public string Remark { get; set; } // 备注
        public DateTime CreateTime { get; set; } = DateTime.Now; // 创建时间

        // 导航属性
        public virtual Supplier Supplier { get; set; }
        public virtual ICollection<StockInDetail> Details { get; set; }
    }

    // 入库明细
    public class StockInDetail
    {
        public int Id { get; set; }
        public int StockInRecordId { get; set; } // 入库记录ID
        public int ConsumableId { get; set; } // 耗材ID
        public int Quantity { get; set; } // 入库数量
        public decimal UnitPrice { get; set; } // 单价
        public string BatchNo { get; set; } // 批号
        public DateTime? ExpiryDate { get; set; } // 有效期

        // 导航属性
        public virtual StockInRecord StockInRecord { get; set; }
        public virtual Consumable Consumable { get; set; }
    }

    // 出库记录表
    public class StockOutRecord
    {
        public int Id { get; set; }
        public string BillNo { get; set; } // 出库单号
        public string Department { get; set; } // 领用科室
        public string Operator { get; set; } // 操作人
        public string Remark { get; set; } // 备注
        public DateTime CreateTime { get; set; } = DateTime.Now; // 创建时间

        // 导航属性
        public virtual ICollection<StockOutDetail> Details { get; set; }
    }

    // 出库明细
    public class StockOutDetail
    {
        public int Id { get; set; }
        public int StockOutRecordId { get; set; } // 出库记录ID
        public int ConsumableId { get; set; } // 耗材ID
        public int Quantity { get; set; } // 出库数量
        public string Purpose { get; set; } // 用途

        // 导航属性
        public virtual StockOutRecord StockOutRecord { get; set; }
        public virtual Consumable Consumable { get; set; }
    }
}
