using Microsoft.EntityFrameworkCore;
using PrintServiceApi.DTOs;
using PrintServiceApi.Models;

namespace PrintServiceApi.Services
{
    public class ServicesService: IServicesService
    {
        private readonly AppDbContext _dbContext;
        public ServicesService(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<List<Service>> GetAll()
        {
            var servicesList = await _dbContext.Services
            .OrderBy(p => p.Id)
            .ToListAsync();
            return servicesList;
        }
        public async Task<Service?> GetById(int id)
        {
            var service = await _dbContext.Services.FindAsync(id);
            return service;
        }
        public async Task Create(CreateServiceDto createServiceDto)
        {
            var service = new Service
            {
                Name = createServiceDto.Name,
                Price = createServiceDto.Price
            };
            await _dbContext.Services.AddAsync(service);
            await _dbContext.SaveChangesAsync();
        }
        public async Task<bool> Delete(int id)
        {
            var service = await _dbContext.Services.FindAsync(id);
            if (service is null)
            {
                System.Console.WriteLine("Ошибка");
                return false;
            }
            _dbContext.Services.Remove(service);
            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> Update(int id, UpdateServiceDto updateServiceDto)
        {
            var service = await _dbContext.Services.FindAsync(id);
            if (service is null) return false;
            service.Name = updateServiceDto.Name;
            service.Price = updateServiceDto.Price;
            await _dbContext.SaveChangesAsync();
            return true;
        }
    }
}
