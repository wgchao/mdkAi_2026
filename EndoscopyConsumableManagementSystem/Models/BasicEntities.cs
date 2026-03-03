namespace EndoscopyConsumableManagementSystem.Models
{
    // 耗材表
    public class Consumable
    {
        public int Id { get; set; }
        public string Code { get; set; } // 耗材编码
        public string Name { get; set; } // 耗材名称
        public string Specification { get; set; } // 规格型号
        public string Unit { get; set; } // 单位
        public string Category { get; set; } // 分类
        public string Manufacturer { get; set; } // 生产厂家
        public int MinStock { get; set; } // 最小库存量
        public int MaxStock { get; set; } // 最大库存量
        public int WarningStock { get; set; } // 预警库存量
        public bool IsActive { get; set; } = true; // 是否启用
        public int Deleted { get; set; } = 0; // 删除标记，0=未删除，1=已删除
        public DateTime CreateTime { get; set; } = DateTime.Now; // 创建时间
        public DateTime? UpdateTime { get; set; } // 更新时间

        // 导航属性
        public virtual Inventory? Inventory { get; set; }
        public virtual ICollection<ConsumableDeviceRelation>? DeviceRelations { get; set; }
    }

    // 供应商表
    public class Supplier
    {
        public int Id { get; set; }
        public string Code { get; set; } // 供应商编码
        public string Name { get; set; } // 供应商名称
        public string ContactPerson { get; set; } // 联系人
        public string ContactPhone { get; set; } // 联系电话
        public string Address { get; set; } // 地址
        public string Email { get; set; } // 邮箱
        public bool IsActive { get; set; } = true; // 是否启用
        public int Deleted { get; set; } = 0; // 删除标记，0=未删除，1=已删除
        public DateTime CreateTime { get; set; } = DateTime.Now; // 创建时间
        public DateTime? UpdateTime { get; set; } // 更新时间
    }

    // 设备表
    public class Device
    {
        public int Id { get; set; }
        public string Code { get; set; } // 设备编码
        public string Name { get; set; } // 设备名称
        public string Model { get; set; } // 型号
        public string Manufacturer { get; set; } // 生产厂家
        public string Department { get; set; } // 所属科室
        public string Location { get; set; } // 存放位置
        public bool IsActive { get; set; } = true; // 是否启用
        public int Deleted { get; set; } = 0; // 删除标记，0=未删除，1=已删除
        public DateTime CreateTime { get; set; } = DateTime.Now; // 创建时间
        public DateTime? UpdateTime { get; set; } // 更新时间

        // 导航属性
        public virtual ICollection<ConsumableDeviceRelation>? ConsumableRelations { get; set; }
    }

    // 耗材设备适配表
    public class ConsumableDeviceRelation
    {
        public int Id { get; set; }
        public int ConsumableId { get; set; } // 耗材ID
        public int DeviceId { get; set; } // 设备ID
        public DateTime CreateTime { get; set; } = DateTime.Now; // 创建时间

        // 导航属性
        public virtual Consumable Consumable { get; set; }
        public virtual Device Device { get; set; }
    }

    // 供应商评分表
    public class SupplierRating
    {
        public int Id { get; set; }
        public int SupplierId { get; set; } // 供应商ID
        public int ProductQuality { get; set; } // 产品质量评分
        public int ServiceAttitude { get; set; } // 服务态度评分
        public int DeliveryTimeliness { get; set; } // 交付及时性评分
        public int PriceReasonableness { get; set; } // 价格合理性评分
        public string Comment { get; set; } = string.Empty; // 评价内容
        public DateTime RatingDate { get; set; } = DateTime.Now; // 评分日期

        // 导航属性
        public virtual Supplier? Supplier { get; set; }
    }
}
