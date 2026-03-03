using EndoscopyConsumableManagementSystem.Models;
using EndoscopyConsumableManagementSystem.Repositories;

namespace EndoscopyConsumableManagementSystem.Services
{
    public class ConsumableService
    {
        private readonly ConsumableRepository _consumableRepository;

        public ConsumableService(ConsumableRepository consumableRepository)
        {
            _consumableRepository = consumableRepository;
        }

        // 耗材分类管理
        public async Task<List<ConsumableCategory>> GetConsumableCategories(string? keyword)
        {
            return await _consumableRepository.GetConsumableCategories(keyword);
        }

        public async Task<ConsumableCategory> CreateConsumableCategory(ConsumableCategory category)
        {
            return await _consumableRepository.CreateConsumableCategory(category);
        }

        public async Task<ConsumableCategory> UpdateConsumableCategory(int id, ConsumableCategory category)
        {
            return await _consumableRepository.UpdateConsumableCategory(id, category);
        }

        public async Task DeleteConsumableCategory(int id)
        {
            await _consumableRepository.DeleteConsumableCategory(id);
        }

        // 耗材信息管理
        public async Task<List<Consumable>> GetConsumables(string? keyword, string? category)
        {
            return await _consumableRepository.GetConsumables(keyword, category);
        }

        public async Task<Consumable> CreateConsumable(Consumable consumable)
        {
            return await _consumableRepository.CreateConsumable(consumable);
        }

        public async Task<Consumable> UpdateConsumable(int id, Consumable consumable)
        {
            return await _consumableRepository.UpdateConsumable(id, consumable);
        }

        public async Task DeleteConsumable(int id)
        {
            await _consumableRepository.DeleteConsumable(id);
        }
    }
}
