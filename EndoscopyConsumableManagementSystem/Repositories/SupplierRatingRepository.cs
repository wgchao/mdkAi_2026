using EndoscopyConsumableManagementSystem.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EndoscopyConsumableManagementSystem.Repositories
{
    public class SupplierRatingRepository
    {
        private readonly AppDbContext _context;

        public SupplierRatingRepository(AppDbContext context)
        {
            _context = context;
        }

        // 获取供应商的所有评分
        public async Task<List<SupplierRating>> GetSupplierRatings(int supplierId)
        {
            return _context.SupplierRatings.Where(sr => sr.SupplierId == supplierId).ToList();
        }

        // 获取所有评分（用于导出报表）
        public async Task<List<SupplierRating>> GetAllSupplierRatings()
        {
            return _context.SupplierRatings.ToList();
        }

        // 创建供应商评分
        public async Task<SupplierRating> CreateSupplierRating(SupplierRating rating)
        {
            _context.SupplierRatings.Add(rating);
            await _context.SaveChangesAsync();
            return rating;
        }

        // 获取供应商的平均评分
        public async Task<double> GetSupplierAverageRating(int supplierId)
        {
            var ratings = _context.SupplierRatings.Where(sr => sr.SupplierId == supplierId).ToList();
            if (ratings.Count == 0)
                return 0;

            var totalScore = ratings.Sum(r => r.ProductQuality + r.ServiceAttitude + r.DeliveryTimeliness + r.PriceReasonableness);
            return (double)totalScore / (ratings.Count * 4);
        }
    }
}
