using EndoscopyConsumableManagementSystem.Models;
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace EndoscopyConsumableManagementSystem.Repositories
{
    public class ConsumableRepository
    {
        private readonly AppDbContext _context;

        public ConsumableRepository(AppDbContext context)
        {
            _context = context;
            // 初始化数据库数据
            InitializeData();
        }

        // 初始化数据库数据
        private void InitializeData()
        {
            if (!_context.ConsumableCategories.Any())
            {
                var categories = new List<ConsumableCategory>
                {
                    new ConsumableCategory { Code = "01", Name = "内镜导管", Level = 1, Description = "内镜检查用导管", CreatedAt = DateTime.Now },
                    new ConsumableCategory { Code = "02", Name = "活检钳", Level = 1, Description = "内镜活检用钳子", CreatedAt = DateTime.Now },
                    new ConsumableCategory { Code = "01-01", Name = "普通导管", Level = 2, Description = "常规内镜检查用导管", CreatedAt = DateTime.Now },
                    new ConsumableCategory { Code = "01-02", Name = "特殊导管", Level = 2, Description = "特殊内镜检查用导管", CreatedAt = DateTime.Now }
                };
                _context.ConsumableCategories.AddRange(categories);
                _context.SaveChanges();
            }
        }

        // 耗材分类管理
        public async Task<List<ConsumableCategory>> GetConsumableCategories(string? keyword)
        {
            var query = _context.ConsumableCategories.AsQueryable();
            
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(c => c.Name.Contains(keyword) || c.Code.Contains(keyword));
            }
            
            return await query.ToListAsync();
        }

        public async Task<ConsumableCategory> CreateConsumableCategory(ConsumableCategory category)
        {
            // 检查分类编码是否重复
            Console.WriteLine($"=== 开始检查分类编码 ===");
            Console.WriteLine($"检查的编码: '{category.Code}'");
            Console.WriteLine($"编码长度: {category.Code?.Length}");
            
            // 先获取所有分类编码，看看数据库中的实际值
            var allCategories = await _context.ConsumableCategories.ToListAsync();
            Console.WriteLine($"数据库中共有 {allCategories.Count} 个分类");
            foreach (var c in allCategories)
            {
                Console.WriteLine($"  - 编码: '{c.Code}', 名称: '{c.Name}'");
            }
            
            // 检查编码是否重复（只检查未删除的分类）
            var existingCategory = allCategories.FirstOrDefault(c => c.Code == category.Code && c.Deleted != 1);
            Console.WriteLine($"检查结果: {(existingCategory != null ? "存在" : "不存在")}");
            
            if (existingCategory != null)
            {
                Console.WriteLine($"发现重复编码: '{existingCategory.Code}'");
                throw new Exception("分类编码不能重复！");
            }
            
            category.CreatedAt = DateTime.Now;
            _context.ConsumableCategories.Add(category);
            Console.WriteLine("准备保存更改...");
            
            try
            {
                await _context.SaveChangesAsync();
                Console.WriteLine("保存成功");
                return category;
            }
            catch (Microsoft.EntityFrameworkCore.DbUpdateException dbEx)
            {
                Console.WriteLine($"捕获到 DbUpdateException: {dbEx.Message}");
                if (dbEx.InnerException != null)
                {
                    Console.WriteLine($"内部异常: {dbEx.InnerException.Message}");
                    // 处理唯一键约束错误
                    if (dbEx.InnerException.Message.Contains("UNIQUE KEY 约束") || dbEx.InnerException.Message.Contains("违反了 UNIQUE KEY 约束"))
                    {
                        throw new Exception("分类编码不能重复！");
                    }
                }
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"捕获到其他异常: {ex.Message}");
                throw;
            }
        }

        public async Task<ConsumableCategory> UpdateConsumableCategory(int id, ConsumableCategory category)
        {
            Console.WriteLine($"开始更新耗材分类，ID: {id}");
            Console.WriteLine($"更新前: Code={category.Code}, Name={category.Name}, Level={category.Level}, Description={category.Description}, Deleted={category.Deleted}");
            
            var existingCategory = await _context.ConsumableCategories.FirstOrDefaultAsync(c => c.Id == id);
            if (existingCategory != null)
            {
                Console.WriteLine($"找到分类: ID={existingCategory.Id}, Name={existingCategory.Name}");
                
                // 检查分类编码是否与其他分类重复（排除当前分类，只检查未删除的分类）
                if (existingCategory.Code != category.Code)
                {
                    var duplicateCategory = await _context.ConsumableCategories.FirstOrDefaultAsync(c => c.Code == category.Code && c.Id != id && c.Deleted != 1);
                    if (duplicateCategory != null)
                    {
                        throw new Exception("分类编码不能重复！");
                    }
                }
                
                existingCategory.Code = category.Code;
                existingCategory.Name = category.Name;
                existingCategory.Level = category.Level;
                existingCategory.Description = category.Description;
                existingCategory.Deleted = category.Deleted;
                existingCategory.UpdatedAt = DateTime.Now;
                
                Console.WriteLine($"准备保存更改...");
                var changes = await _context.SaveChangesAsync();
                Console.WriteLine($"保存完成，影响的行数: {changes}");
                
                // 验证保存是否成功
                var updatedCategory = await _context.ConsumableCategories.FirstOrDefaultAsync(c => c.Id == id);
                if (updatedCategory != null)
                {
                    Console.WriteLine($"验证更新: Name={updatedCategory.Name}, Description={updatedCategory.Description}, Deleted={updatedCategory.Deleted}");
                }
            }
            else
            {
                Console.WriteLine($"未找到ID为 {id} 的分类");
            }
            return existingCategory;
        }

        public async Task DeleteConsumableCategory(int id)
        {
            var category = await _context.ConsumableCategories.FirstOrDefaultAsync(c => c.Id == id);
            if (category != null)
            {
                // 检查是否有耗材使用此分类
                var hasConsumables = await _context.Consumables.AnyAsync(c => c.Category == category.Code);
                if (hasConsumables)
                {
                    throw new Exception($"无法删除分类 '{category.Name}'，因为有耗材使用此分类");
                }
                
                _context.ConsumableCategories.Remove(category);
                await _context.SaveChangesAsync();
            }
            else
            {
                throw new Exception("分类不存在");
            }
        }

        // 耗材信息管理
        public async Task<List<Consumable>> GetConsumables(string? keyword, string? category)
        {
            var query = _context.Consumables.AsQueryable();
            
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(c => c.Name.Contains(keyword) || c.Code.Contains(keyword));
            }
            
            if (!string.IsNullOrEmpty(category))
            {
                query = query.Where(c => c.Category == category);
            }
            
            return await query.ToListAsync();
        }

        public async Task<Consumable> CreateConsumable(Consumable consumable)
        {
            _context.Consumables.Add(consumable);
            await _context.SaveChangesAsync();
            return consumable;
        }

        public async Task<Consumable> UpdateConsumable(int id, Consumable consumable)
        {
            var existingConsumable = await _context.Consumables.FirstOrDefaultAsync(c => c.Id == id);
            if (existingConsumable != null)
            {
                existingConsumable.Code = consumable.Code;
                existingConsumable.Name = consumable.Name;
                existingConsumable.Specification = consumable.Specification;
                existingConsumable.Unit = consumable.Unit;
                existingConsumable.Category = consumable.Category;
                existingConsumable.Manufacturer = consumable.Manufacturer;
                existingConsumable.MinStock = consumable.MinStock;
                existingConsumable.MaxStock = consumable.MaxStock;
                existingConsumable.WarningStock = consumable.WarningStock;
                existingConsumable.Deleted = consumable.Deleted;
                existingConsumable.UpdateTime = DateTime.Now;
                await _context.SaveChangesAsync();
            }
            return existingConsumable;
        }

        public async Task DeleteConsumable(int id)
        {
            var consumable = await _context.Consumables.FirstOrDefaultAsync(c => c.Id == id);
            if (consumable != null)
            {
                _context.Consumables.Remove(consumable);
                await _context.SaveChangesAsync();
            }
        }
    }
}
