namespace EndoscopyConsumableManagementSystem.Models
{
    // 采购计划表
    public class PurchasePlan
    {
        public int Id { get; set; }
        public string PlanNo { get; set; } // 计划编号
        public string PlanName { get; set; } // 计划名称
        public string Creator { get; set; } // 创建人
        public string Department { get; set; } // 申请科室
        public string Status { get; set; } // 状态：待审批、审批中、已通过、已驳回
        public string Remark { get; set; } // 备注
        public DateTime CreateTime { get; set; } = DateTime.Now; // 创建时间
        public DateTime? UpdateTime { get; set; } // 更新时间

        // 导航属性
        public virtual ICollection<PurchasePlanDetail> Details { get; set; }
    }

    // 采购计划明细
    public class PurchasePlanDetail
    {
        public int Id { get; set; }
        public int PurchasePlanId { get; set; } // 采购计划ID
        public int ConsumableId { get; set; } // 耗材ID
        public int Quantity { get; set; } // 采购数量
        public decimal EstimatedPrice { get; set; } // 预估单价
        public string Reason { get; set; } // 采购原因

        // 导航属性
        public virtual PurchasePlan PurchasePlan { get; set; }
        public virtual Consumable Consumable { get; set; }
    }

    // 采购订单表
    public class PurchaseOrder
    {
        public int Id { get; set; }
        public string OrderNo { get; set; } // 订单编号
        public int SupplierId { get; set; } // 供应商ID
        public decimal TotalAmount { get; set; } // 总金额
        public string Status { get; set; } // 状态：待发货、已发货、已到货、异常
        public string Operator { get; set; } // 操作人
        public string Remark { get; set; } // 备注
        public DateTime CreateTime { get; set; } = DateTime.Now; // 创建时间
        public DateTime? UpdateTime { get; set; } // 更新时间

        // 导航属性
        public virtual Supplier Supplier { get; set; }
        public virtual ICollection<PurchaseOrderDetail> Details { get; set; }
    }

    // 采购订单明细
    public class PurchaseOrderDetail
    {
        public int Id { get; set; }
        public int PurchaseOrderId { get; set; } // 采购订单ID
        public int ConsumableId { get; set; } // 耗材ID
        public int Quantity { get; set; } // 采购数量
        public decimal UnitPrice { get; set; } // 单价
        public decimal Amount { get; set; } // 金额

        // 导航属性
        public virtual PurchaseOrder PurchaseOrder { get; set; }
        public virtual Consumable Consumable { get; set; }
    }
}
