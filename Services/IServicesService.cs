using PrintServiceApi.DTOs;
using PrintServiceApi.Models;

namespace PrintServiceApi.Services
{
    public interface IServicesService
    {
        public Task<List<Service>> GetAll();
        public Task<Service?> GetById(int id);
        public Task Create(CreateServiceDto createServiceDto); 
        public Task<bool> Delete(int id);
        public Task<bool> Update(int id, UpdateServiceDto updateServiceDto);
    }
}
