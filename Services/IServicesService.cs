using PrintServiceApi.Models;

namespace PrintServiceApi.Services
{
    public interface IServicesService
    {
        public Task<List<Service>> GetAll();
        public Task<Service?> GetById(int id);
        public Task Create(string name, decimal price); 
        public Task<bool> Delete(int id);
    }
}
