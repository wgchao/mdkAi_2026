using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EndoscopyConsumableManagementSystem.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {}

        // 耗材分类表
        public DbSet<ConsumableCategory> ConsumableCategories { get; set; }

        // 耗材表
        public DbSet<Consumable> Consumables { get; set; }

        // 供应商表
        public DbSet<Supplier> Suppliers { get; set; }

        // 设备表
        public DbSet<Device> Devices { get; set; }

        // 耗材设备适配表
        public DbSet<ConsumableDeviceRelation> ConsumableDeviceRelations { get; set; }

        // 库存表
        public DbSet<Inventory> Inventories { get; set; }

        // 入库记录表
        public DbSet<StockInRecord> StockInRecords { get; set; }

        // 入库明细
        public DbSet<StockInDetail> StockInDetails { get; set; }

        // 出库记录表
        public DbSet<StockOutRecord> StockOutRecords { get; set; }

        // 出库明细
        public DbSet<StockOutDetail> StockOutDetails { get; set; }

        // 采购计划表
        public DbSet<PurchasePlan> PurchasePlans { get; set; }

        // 采购计划明细
        public DbSet<PurchasePlanDetail> PurchasePlanDetails { get; set; }

        // 采购订单表
        public DbSet<PurchaseOrder> PurchaseOrders { get; set; }

        // 采购订单明细
        public DbSet<PurchaseOrderDetail> PurchaseOrderDetails { get; set; }

        // 盘点计划表
        public DbSet<InventoryCheckPlan> InventoryCheckPlans { get; set; }

        // 盘点记录
        public DbSet<InventoryCheckRecord> InventoryCheckRecords { get; set; }

        // 用户表
        public DbSet<User> Users { get; set; }

        // 角色表
        public DbSet<Role> Roles { get; set; }

        // 用户角色关联表
        public DbSet<UserRole> UserRoles { get; set; }

        // 操作日志表
        public DbSet<OperationLog> OperationLogs { get; set; }

        // 资质文件表
        public DbSet<Qualification> Qualifications { get; set; }

        // 供应商评分表
        public DbSet<SupplierRating> SupplierRatings { get; set; }

        // 系统日志表
        public DbSet<Log> Logs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // 配置关系
            modelBuilder.Entity<ConsumableDeviceRelation>()
                .HasOne(cdr => cdr.Consumable)
                .WithMany(c => c.DeviceRelations)
                .HasForeignKey(cdr => cdr.ConsumableId);

            modelBuilder.Entity<ConsumableDeviceRelation>()
                .HasOne(cdr => cdr.Device)
                .WithMany(d => d.ConsumableRelations)
                .HasForeignKey(cdr => cdr.DeviceId);

            modelBuilder.Entity<Inventory>()
                .HasOne(i => i.Consumable)
                .WithOne(c => c.Inventory)
                .HasForeignKey<Inventory>(i => i.ConsumableId);

            modelBuilder.Entity<StockInDetail>()
                .HasOne(sid => sid.StockInRecord)
                .WithMany(sir => sir.Details)
                .HasForeignKey(sid => sid.StockInRecordId);

            modelBuilder.Entity<StockInDetail>()
                .HasOne(sid => sid.Consumable)
                .WithMany()
                .HasForeignKey(sid => sid.ConsumableId);

            modelBuilder.Entity<StockOutDetail>()
                .HasOne(sod => sod.StockOutRecord)
                .WithMany(sor => sor.Details)
                .HasForeignKey(sod => sod.StockOutRecordId);

            modelBuilder.Entity<StockOutDetail>()
                .HasOne(sod => sod.Consumable)
                .WithMany()
                .HasForeignKey(sod => sod.ConsumableId);

            modelBuilder.Entity<PurchasePlanDetail>()
                .HasOne(ppd => ppd.PurchasePlan)
                .WithMany(pp => pp.Details)
                .HasForeignKey(ppd => ppd.PurchasePlanId);

            modelBuilder.Entity<PurchasePlanDetail>()
                .HasOne(ppd => ppd.Consumable)
                .WithMany()
                .HasForeignKey(ppd => ppd.ConsumableId);

            modelBuilder.Entity<PurchaseOrderDetail>()
                .HasOne(pod => pod.PurchaseOrder)
                .WithMany(po => po.Details)
                .HasForeignKey(pod => pod.PurchaseOrderId);

            modelBuilder.Entity<PurchaseOrderDetail>()
                .HasOne(pod => pod.Consumable)
                .WithMany()
                .HasForeignKey(pod => pod.ConsumableId);

            modelBuilder.Entity<InventoryCheckRecord>()
                .HasOne(icr => icr.CheckPlan)
                .WithMany(icp => icp.Records)
                .HasForeignKey(icr => icr.InventoryCheckPlanId);

            modelBuilder.Entity<InventoryCheckRecord>()
                .HasOne(icr => icr.Consumable)
                .WithMany()
                .HasForeignKey(icr => icr.ConsumableId);

            modelBuilder.Entity<UserRole>()
                .HasOne(ur => ur.User)
                .WithMany(u => u.Roles)
                .HasForeignKey(ur => ur.UserId);

            modelBuilder.Entity<UserRole>()
                .HasOne(ur => ur.Role)
                .WithMany(r => r.Users)
                .HasForeignKey(ur => ur.RoleId);

            // 配置供应商评分关系
            modelBuilder.Entity<SupplierRating>()
                .HasOne(sr => sr.Supplier)
                .WithMany()
                .HasForeignKey(sr => sr.SupplierId);
        }
    }
}
