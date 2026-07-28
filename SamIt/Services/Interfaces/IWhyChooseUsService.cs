using SamIt.ViewModels;

namespace SamIt.Services.Interfaces
{
    public interface IWhyChooseUsService
    {
        Task<WhyChooseUsViewModel> GetAsync();
    }
}
