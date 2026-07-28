using SamIt.ViewModels;

namespace SamIt.Services.Interfaces
{
    public interface IFooterService
    {
        Task<FooterViewModel> GetAsync();
    }
}
