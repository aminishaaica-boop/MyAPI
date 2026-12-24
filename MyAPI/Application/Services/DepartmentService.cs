// Application/Services/DepartmentService.cs
using AutoMapper;

public class DepartmentService : IDepartmentService
{
    private readonly IDepartmentRepository _repo;
    private readonly IMapper _mapper;

    public DepartmentService(IDepartmentRepository repo, IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    public async Task<List<DepartmentDto>> GetAllAsync() =>
        _mapper.Map<List<DepartmentDto>>(await _repo.GetAllAsync());

    public async Task<DepartmentDto?> GetByIdAsync(int id)
    {
        var entity = await _repo.GetByIdAsync(id);
        return entity is null ? null : _mapper.Map<DepartmentDto>(entity);
    }

    public async Task<DepartmentDto> CreateAsync(DepartmentDto dto)
    {
        var entity = _mapper.Map<Department>(dto);
        entity.Id = 0;
        return _mapper.Map<DepartmentDto>(await _repo.AddAsync(entity));
    }

    public async Task<bool> UpdateAsync(int id, DepartmentDto dto)
    {
        var entity = await _repo.GetByIdAsync(id);
        if (entity is null) return false;
        entity.Name = dto.Name;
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