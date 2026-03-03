using EndoscopyConsumableManagementSystem.Models;
using EndoscopyConsumableManagementSystem.Repositories;

namespace EndoscopyConsumableManagementSystem.Services
{
    public class DeviceService
    {
        private readonly DeviceRepository _deviceRepository;

        public DeviceService(DeviceRepository deviceRepository)
        {
            _deviceRepository = deviceRepository;
        }

        // 设备信息管理
        public async Task<List<Device>> GetDevices(string? keyword, string? department)
        {
            return await _deviceRepository.GetDevices(keyword, department);
        }

        public async Task<Device> CreateDevice(Device device)
        {
            return await _deviceRepository.CreateDevice(device);
        }

        public async Task<Device> UpdateDevice(int id, Device device)
        {
            return await _deviceRepository.UpdateDevice(id, device);
        }

        public async Task DeleteDevice(int id)
        {
            await _deviceRepository.DeleteDevice(id);
        }

        // 设备耗材关联管理
        public async Task<ConsumableDeviceRelation> CreateDeviceConsumableRelation(ConsumableDeviceRelation relation)
        {
            return await _deviceRepository.CreateDeviceConsumableRelation(relation);
        }

        public async Task<List<ConsumableDeviceRelation>> GetDeviceConsumableRelations(int deviceId)
        {
            return await _deviceRepository.GetDeviceConsumableRelations(deviceId);
        }

        public async Task DeleteDeviceConsumableRelation(int id)
        {
            await _deviceRepository.DeleteDeviceConsumableRelation(id);
        }
    }
}
