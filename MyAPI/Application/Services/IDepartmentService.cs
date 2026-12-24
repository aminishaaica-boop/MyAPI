// Application/Services/IDepartmentService.cs
public interface IDepartmentService
{
    Task<List<DepartmentDto>> GetAllAsync();
    Task<DepartmentDto?> GetByIdAsync(int id);
    Task<DepartmentDto> CreateAsync(DepartmentDto dto);
    Task<bool> UpdateAsync(int id, DepartmentDto dto);
    Task<bool> DeleteAsync(int id);
}