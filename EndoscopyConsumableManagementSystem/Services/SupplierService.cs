using EndoscopyConsumableManagementSystem.Models;
using EndoscopyConsumableManagementSystem.Repositories;

namespace EndoscopyConsumableManagementSystem.Services
{
    public class SupplierService
    {
        private readonly SupplierRepository _supplierRepository;
        private readonly SupplierRatingRepository _supplierRatingRepository;

        public SupplierService(SupplierRepository supplierRepository, SupplierRatingRepository supplierRatingRepository)
        {
            _supplierRepository = supplierRepository;
            _supplierRatingRepository = supplierRatingRepository;
        }

        // 供应商信息管理
        public async Task<List<Supplier>> GetSuppliers(string? keyword)
        {
            return await _supplierRepository.GetSuppliers(keyword);
        }

        public async Task<Supplier> CreateSupplier(Supplier supplier)
        {
            return await _supplierRepository.CreateSupplier(supplier);
        }

        public async Task<Supplier> UpdateSupplier(int id, Supplier supplier)
        {
            return await _supplierRepository.UpdateSupplier(id, supplier);
        }

        public async Task DeleteSupplier(int id)
        {
            await _supplierRepository.DeleteSupplier(id);
        }

        // 供应商评分管理
        public async Task<List<SupplierRating>> GetSupplierRatings(int supplierId)
        {
            return await _supplierRatingRepository.GetSupplierRatings(supplierId);
        }

        public async Task<List<SupplierRating>> GetAllSupplierRatings()
        {
            return await _supplierRatingRepository.GetAllSupplierRatings();
        }

        public async Task<SupplierRating> CreateSupplierRating(SupplierRating rating)
        {
            return await _supplierRatingRepository.CreateSupplierRating(rating);
        }

        public async Task<double> GetSupplierAverageRating(int supplierId)
        {
            return await _supplierRatingRepository.GetSupplierAverageRating(supplierId);
        }
    }
}
