using WebAPI.Model.Entities;
namespace WebAPI.Service.Interfaces
{
    public interface IDesignationService
    {
        Task<List<Designation>> GetDesignationsAsync();
        Task<Designation> AddDesignationAsync(Designation designation);
    }
}
