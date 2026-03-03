namespace EndoscopyConsumableManagementSystem.Models
{
    // 用户表
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } // 用户名
        public string Password { get; set; } // 密码
        public string Name { get; set; } // 姓名
        public string Department { get; set; } // 所属科室
        public string Position { get; set; } // 职位
        public string Phone { get; set; } // 电话
        public string Email { get; set; } // 邮箱
        public bool IsActive { get; set; } = true; // 是否启用
        public DateTime CreateTime { get; set; } = DateTime.Now; // 创建时间
        public DateTime? UpdateTime { get; set; } // 更新时间

        // 导航属性
        public virtual ICollection<UserRole> Roles { get; set; }
    }

    // 角色表
    public class Role
    {
        public int Id { get; set; }
        public string Name { get; set; } // 角色名称
        public string Description { get; set; } // 角色描述
        public bool IsActive { get; set; } = true; // 是否启用
        public DateTime CreateTime { get; set; } = DateTime.Now; // 创建时间
        public DateTime? UpdateTime { get; set; } // 更新时间

        // 导航属性
        public virtual ICollection<UserRole> Users { get; set; }
    }

    // 用户角色关联表
    public class UserRole
    {
        public int Id { get; set; }
        public int UserId { get; set; } // 用户ID
        public int RoleId { get; set; } // 角色ID
        public DateTime CreateTime { get; set; } = DateTime.Now; // 创建时间

        // 导航属性
        public virtual User User { get; set; }
        public virtual Role Role { get; set; }
    }
}
