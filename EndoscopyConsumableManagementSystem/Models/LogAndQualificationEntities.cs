namespace EndoscopyConsumableManagementSystem.Models
{
    // 操作日志表
    public class OperationLog
    {
        public int Id { get; set; }
        public string Operator { get; set; } // 操作人
        public string OperationType { get; set; } // 操作类型：新增、修改、删除、查询
        public string Module { get; set; } // 操作模块
        public string Content { get; set; } // 操作内容
        public string Result { get; set; } // 操作结果：成功、失败
        public string IpAddress { get; set; } // IP地址
        public DateTime OperationTime { get; set; } = DateTime.Now; // 操作时间
    }

    // 资质文件表
    public class Qualification
    {
        public int Id { get; set; }
        public string Type { get; set; } // 资质类型：耗材注册证、供应商资质
        public int RelatedId { get; set; } // 关联ID：耗材ID或供应商ID
        public string FileName { get; set; } // 文件名
        public string FilePath { get; set; } // 文件路径
        public DateTime? ExpiryDate { get; set; } // 有效期
        public string Uploader { get; set; } // 上传人
        public DateTime UploadTime { get; set; } = DateTime.Now; // 上传时间
        public string Remark { get; set; } // 备注
    }
}
