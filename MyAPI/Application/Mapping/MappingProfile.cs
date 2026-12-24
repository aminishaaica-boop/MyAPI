// Application/Mapping/MappingProfile.cs
using AutoMapper;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Department, DepartmentDto>().ReverseMap();

        CreateMap<Employee, EmployeeDto>()
            .ForMember(d => d.DepartmentName, o => o.MapFrom(s => s.Department!.Name));

        CreateMap<EmployeeDto, Employee>()
            .ForMember(d => d.Department, o => o.Ignore());
    }
}