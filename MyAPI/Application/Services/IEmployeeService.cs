// Application/Services/IEmployeeService.cs
public interface IEmployeeService
{
    Task<List<EmployeeDto>> GetAllAsync();
    Task<EmployeeDto?> GetByIdAsync(int id);
    Task<EmployeeDto?> CreateAsync(EmployeeDto dto);
    Task<bool> UpdateAsync(int id, EmployeeDto dto);
    Task<bool> DeleteAsync(int id);
}