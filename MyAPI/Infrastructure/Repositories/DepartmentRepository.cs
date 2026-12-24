// Infrastructure/Repositories/DepartmentRepository.cs
using Microsoft.EntityFrameworkCore;

public class DepartmentRepository : IDepartmentRepository
{
    private readonly AppDbContext _context;
    public DepartmentRepository(AppDbContext context) => _context = context;

    public Task<List<Department>> GetAllAsync() => _context.Departments.ToListAsync();

    public Task<Department?> GetByIdAsync(int id) =>
        _context.Departments.FirstOrDefaultAsync(d => d.Id == id);

    public async Task<Department> AddAsync(Department department)
    {
        _context.Departments.Add(department);
        await _context.SaveChangesAsync();
        return department;
    }

    public async Task UpdateAsync(Department department)
    {
        _context.Departments.Update(department);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Department department)
    {
        _context.Departments.Remove(department);
        await _context.SaveChangesAsync();
    }
}