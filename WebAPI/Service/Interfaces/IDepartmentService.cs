using WebAPI.Model.Entities;

namespace WebAPI.Service.Interfaces
{
    public interface IDepartmentService
    {
        Task<List<Department>> GetDepartmentsAsync();

        Task<Department> AddDepartmentAsync(Department department);
    }
}
