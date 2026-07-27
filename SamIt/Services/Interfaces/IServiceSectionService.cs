using SamIt.ViewModels;

namespace SamIt.Services.Interfaces
{
    public interface IServiceSectionService
    {
        Task<List<ServiceSectionViewModel>> GetServicesAsync();
    }
}
