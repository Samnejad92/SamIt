using SamIt.Services.Interfaces;
using SamIt.ViewModels;

namespace SamIt.Services.Implementations
{
    public class ServiceSectionService : IServiceSectionService
    {
        public async Task<List<ServiceSectionViewModel>> GetServicesAsync()
        {
            return new List<ServiceSectionViewModel>
            {
                new()
                {
                    Title="",
                    Description="",
                    Icon="",
                    Url=""
                },
                new()
                {
                    Title="",
                    Description="",
                    Icon="",
                    Url=""
                }
            };


        }
    }
}
