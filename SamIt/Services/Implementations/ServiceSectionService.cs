using Microsoft.EntityFrameworkCore;
using SamIt.Data;
using SamIt.Services.Interfaces;
using SamIt.ViewModels;

namespace SamIt.Services.Implementations
{
    public class ServiceSectionService : IServiceSectionService
    {
        //private readonly ApplicationDbContext _context;

        //public ServiceSectionService(ApplicationDbContext context)
        //{
        //    _context = context;
        //}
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
            //return await _context.Services
            //.Select(x => new ServiceSectionViewModel
            //{
            //    Title = x.Title,
            //    Description = x.Description,
            //    Icon = x.Icon,
            //    Url = x.Url
            //})
            //.ToListAsync();

        }
    }
}
