using EndoscopyConsumableManagementSystem.Models;
using System;
using System.Linq;

namespace EndoscopyConsumableManagementSystem.Repositories
{
    public class SupplierRepository
    {
        private readonly AppDbContext _context;

        public SupplierRepository(AppDbContext context)
        {
            _context = context;
            // 初始化数据库数据
            InitializeData();
        }

        // 初始化数据库数据
        private void InitializeData()
        {
            if (!_context.Suppliers.Any())
            {
                var suppliers = new List<Supplier>
                {
                    new Supplier { Code = "S001", Name = "北京医疗器械有限公司", ContactPerson = "张三", ContactPhone = "13812345678", Address = "北京市朝阳区", Email = "zhangsan@example.com" },
                    new Supplier { Code = "S002", Name = "上海医疗设备有限公司", ContactPerson = "李四", ContactPhone = "13987654321", Address = "上海市浦东新区", Email = "lisi@example.com" },
                    new Supplier { Code = "S003", Name = "广州医疗器械股份有限公司", ContactPerson = "王五", ContactPhone = "13765432198", Address = "广州市天河区", Email = "wangwu@example.com" }
                };
                _context.Suppliers.AddRange(suppliers);
                _context.SaveChanges();
            }
        }

        // 供应商信息管理
        public async Task<List<Supplier>> GetSuppliers(string? keyword)
        {
            var query = _context.Suppliers.AsQueryable();
            
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(s => s.Name.Contains(keyword) || s.Code.Contains(keyword) || s.ContactPerson.Contains(keyword));
            }
            
            return query.ToList();
        }

        public async Task<Supplier> CreateSupplier(Supplier supplier)
        {
            _context.Suppliers.Add(supplier);
            await _context.SaveChangesAsync();
            return supplier;
        }

        public async Task<Supplier> UpdateSupplier(int id, Supplier supplier)
        {
            Console.WriteLine($"更新供应商，ID: {id}, IsActive: {supplier.IsActive}, Deleted: {supplier.Deleted}");
            var existingSupplier = _context.Suppliers.FirstOrDefault(s => s.Id == id);
            if (existingSupplier != null)
            {
                Console.WriteLine($"现有供应商，ID: {existingSupplier.Id}, 原IsActive: {existingSupplier.IsActive}, 原Deleted: {existingSupplier.Deleted}");
                existingSupplier.Code = supplier.Code;
                existingSupplier.Name = supplier.Name;
                existingSupplier.ContactPerson = supplier.ContactPerson;
                existingSupplier.ContactPhone = supplier.ContactPhone;
                existingSupplier.Address = supplier.Address;
                existingSupplier.Email = supplier.Email;
                existingSupplier.IsActive = supplier.IsActive;
                existingSupplier.Deleted = supplier.Deleted;
                existingSupplier.UpdateTime = DateTime.Now;
                Console.WriteLine($"更新后IsActive: {existingSupplier.IsActive}, 更新后Deleted: {existingSupplier.Deleted}");
                await _context.SaveChangesAsync();
                Console.WriteLine("保存成功");
            }
            return existingSupplier;
        }

        public async Task DeleteSupplier(int id)
        {
            var supplier = _context.Suppliers.FirstOrDefault(s => s.Id == id);
            if (supplier != null)
            {
                _context.Suppliers.Remove(supplier);
                await _context.SaveChangesAsync();
            }
        }
    }
}
