using Microsoft.EntityFrameworkCore;
using InventoryAPI.Data;
using InventoryAPI.DTOs;
using InventoryAPI.Models;

namespace InventoryAPI.Services
{
    public class DepartmentService : IDepartmentService
    {
        private readonly AppDbContext _db;

        public DepartmentService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IEnumerable<DepartmentDTO>> GetAllAsync()
        {
            return await _db.Departments
                .Select(d => new DepartmentDTO
                {
                    Id = d.Id,
                    Name = d.Name,
                    Description = d.Description,
                    ProductCount = d.Products.Count
                })
                .OrderBy(d => d.Name)
                .ToListAsync();
        }

        public async Task<DepartmentDTO?> GetByIdAsync(int id)
        {
            var d = await _db.Departments
                .Include(d => d.Products)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (d == null) return null;

            return new DepartmentDTO
            {
                Id = d.Id,
                Name = d.Name,
                Description = d.Description,
                ProductCount = d.Products.Count
            };
        }

        public async Task<DepartmentDTO> CreateAsync(CreateDepartmentDTO dto)
        {
            var department = new Department
            {
                Name = dto.Name,
                Description = dto.Description
            };

            _db.Departments.Add(department);
            await _db.SaveChangesAsync();

            return new DepartmentDTO
            {
                Id = department.Id,
                Name = department.Name,
                Description = department.Description,
                ProductCount = 0
            };
        }

        public async Task<DepartmentDTO?> UpdateAsync(int id, UpdateDepartmentDTO dto)
        {
            var department = await _db.Departments
                .Include(d => d.Products)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (department == null) return null;

            department.Name = dto.Name;
            department.Description = dto.Description;

            await _db.SaveChangesAsync();

            return new DepartmentDTO
            {
                Id = department.Id,
                Name = department.Name,
                Description = department.Description,
                ProductCount = department.Products.Count
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var department = await _db.Departments.FindAsync(id);
            if (department == null) return false;

            _db.Departments.Remove(department);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}