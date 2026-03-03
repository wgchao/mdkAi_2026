namespace EndoscopyConsumableManagementSystem.Models
{
    // 盘点计划表
    public class InventoryCheckPlan
    {
        public int Id { get; set; }
        public string PlanNo { get; set; } // 计划编号
        public string PlanName { get; set; } // 计划名称
        public string CheckType { get; set; } // 盘点类型：全部、指定分类
        public string CategoryIds { get; set; } // 指定分类ID，多个用逗号分隔
        public string Operator { get; set; } // 操作人
        public string Status { get; set; } // 状态：待执行、执行中、已完成
        public string Remark { get; set; } // 备注
        public DateTime CreateTime { get; set; } = DateTime.Now; // 创建时间
        public DateTime? UpdateTime { get; set; } // 更新时间

        // 导航属性
        public virtual ICollection<InventoryCheckRecord> Records { get; set; }
    }

    // 盘点记录
    public class InventoryCheckRecord
    {
        public int Id { get; set; }
        public int InventoryCheckPlanId { get; set; } // 盘点计划ID
        public int ConsumableId { get; set; } // 耗材ID
        public int SystemStock { get; set; } // 系统库存
        public int ActualStock { get; set; } // 实际库存
        public int Difference { get; set; } // 差异数量
        public string DifferenceReason { get; set; } // 差异原因
        public string Handler { get; set; } // 处理人
        public DateTime CheckTime { get; set; } = DateTime.Now; // 盘点时间

        // 导航属性
        public virtual InventoryCheckPlan CheckPlan { get; set; }
        public virtual Consumable Consumable { get; set; }
    }
}
