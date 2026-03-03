namespace EndoscopyConsumableManagementSystem.Models
{
    // 耗材分类实体
    public class ConsumableCategory
    {
        public int Id { get; set; }
        public string Code { get; set; } // 分类编码
        public string Name { get; set; } // 分类名称
        public int Level { get; set; } // 分类层级
        public string Description { get; set; } // 描述
        public int Deleted { get; set; } = 0; // 删除标记，0=未删除，1=已删除
        public DateTime CreatedAt { get; set; } = DateTime.Now; // 创建时间
        public DateTime? UpdatedAt { get; set; } // 更新时间
    }
}
