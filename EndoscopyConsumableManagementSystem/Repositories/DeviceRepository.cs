using EndoscopyConsumableManagementSystem.Models;
using System;
using System.Linq;

namespace EndoscopyConsumableManagementSystem.Repositories
{
    public class DeviceRepository
    {
        private readonly AppDbContext _context;

        public DeviceRepository(AppDbContext context)
        {
            _context = context;
            // 初始化数据库数据
            InitializeData();
        }

        // 初始化数据库数据
        private void InitializeData()
        {
            if (!_context.Devices.Any())
            {
                var devices = new List<Device>
                {
                    new Device { Code = "D001", Name = "胃镜", Model = "GIF-H290", Manufacturer = "奥林巴斯", Department = "消化内科", Location = "内镜中心1室" },
                    new Device { Code = "D002", Name = "肠镜", Model = "CF-H290I", Manufacturer = "奥林巴斯", Department = "消化内科", Location = "内镜中心2室" },
                    new Device { Code = "D003", Name = "超声内镜", Model = "GF-UCT260", Manufacturer = "富士胶片", Department = "消化内科", Location = "内镜中心3室" }
                };
                _context.Devices.AddRange(devices);
                _context.SaveChanges();
            }
        }

        // 设备信息管理
        public async Task<List<Device>> GetDevices(string? keyword, string? department)
        {
            var query = _context.Devices.AsQueryable();
            
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(d => d.Name.Contains(keyword) || d.Code.Contains(keyword) || d.Model.Contains(keyword));
            }
            
            if (!string.IsNullOrEmpty(department))
            {
                query = query.Where(d => d.Department == department);
            }
            
            return query.ToList();
        }

        public async Task<Device> CreateDevice(Device device)
        {
            _context.Devices.Add(device);
            await _context.SaveChangesAsync();
            return device;
        }

        public async Task<Device> UpdateDevice(int id, Device device)
        {
            var existingDevice = _context.Devices.FirstOrDefault(d => d.Id == id);
            if (existingDevice != null)
            {
                existingDevice.Code = device.Code;
                existingDevice.Name = device.Name;
                existingDevice.Model = device.Model;
                existingDevice.Manufacturer = device.Manufacturer;
                existingDevice.Department = device.Department;
                existingDevice.Location = device.Location;
                existingDevice.IsActive = device.IsActive;
                existingDevice.Deleted = device.Deleted;
                existingDevice.UpdateTime = DateTime.Now;
                await _context.SaveChangesAsync();
            }
            return existingDevice;
        }

        public async Task DeleteDevice(int id)
        {
            var device = _context.Devices.FirstOrDefault(d => d.Id == id);
            if (device != null)
            {
                _context.Devices.Remove(device);
                await _context.SaveChangesAsync();
            }
        }

        // 设备耗材关联管理
        public async Task<ConsumableDeviceRelation> CreateDeviceConsumableRelation(ConsumableDeviceRelation relation)
        {
            _context.ConsumableDeviceRelations.Add(relation);
            await _context.SaveChangesAsync();
            return relation;
        }

        public async Task<List<ConsumableDeviceRelation>> GetDeviceConsumableRelations(int deviceId)
        {
            return _context.ConsumableDeviceRelations.Where(cdr => cdr.DeviceId == deviceId).ToList();
        }

        public async Task DeleteDeviceConsumableRelation(int id)
        {
            var relation = _context.ConsumableDeviceRelations.FirstOrDefault(cdr => cdr.Id == id);
            if (relation != null)
            {
                _context.ConsumableDeviceRelations.Remove(relation);
                await _context.SaveChangesAsync();
            }
        }
    }
}
