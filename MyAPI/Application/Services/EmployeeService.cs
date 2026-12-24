// Application/Services/EmployeeService.cs
using AutoMapper;

public class EmployeeService : IEmployeeService
{
    private readonly IEmployeeRepository _repo;
    private readonly IDepartmentRepository _deptRepo;
    private readonly IMapper _mapper;

    public EmployeeService(IEmployeeRepository repo, IDepartmentRepository deptRepo, IMapper mapper)
    {
        _repo = repo;
        _deptRepo = deptRepo;
        _mapper = mapper;
    }

    public async Task<List<EmployeeDto>> GetAllAsync() =>
        _mapper.Map<List<EmployeeDto>>(await _repo.GetAllAsync());

    public async Task<EmployeeDto?> GetByIdAsync(int id)
    {
        var entity = await _repo.GetByIdAsync(id);
        return entity is null ? null : _mapper.Map<EmployeeDto>(entity);
    }

    public async Task<EmployeeDto?> CreateAsync(EmployeeDto dto)
    {
        if (await _deptRepo.GetByIdAsync(dto.DepartmentId) is null) return null;

        var entity = _mapper.Map<Employee>(dto);
        entity.Id = 0;
        var created = await _repo.AddAsync(entity);
        return _mapper.Map<EmployeeDto>(await _repo.GetByIdAsync(created.Id));
    }

    public async Task<bool> UpdateAsync(int id, EmployeeDto dto)
    {
        var entity = await _repo.GetByIdAsync(id);
        if (entity is null) return false;

        entity.Name = dto.Name;
        entity.Email = dto.Email;
        entity.DepartmentId = dto.DepartmentId;
        await _repo.UpdateAsync(entity);
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _repo.GetByIdAsync(id);
        if (entity is null) return false;
        await _repo.DeleteAsync(entity);
        return true;
    }
}