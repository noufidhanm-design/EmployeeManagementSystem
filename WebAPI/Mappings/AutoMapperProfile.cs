using AutoMapper;
using WebAPI.Model.DTO;
using WebAPI.Model.Entities;

namespace WebAPI.Mappings
{
    public class AutoMapperProfile:Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<EmployeeAddDTO, Employee>().ReverseMap();

        }
    }
}
