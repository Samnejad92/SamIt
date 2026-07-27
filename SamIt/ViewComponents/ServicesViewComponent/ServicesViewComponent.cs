using Microsoft.AspNetCore.Mvc;
using SamIt.Services.Interfaces;

namespace SamIt.ViewComponents.ServicesViewComponent
{
    public class ServicesViewComponent : ViewComponent
    {
        private readonly IServiceSectionService _service;
        public ServicesViewComponent(IServiceSectionService service)
        {
            _service = service;
        }
        public async Task<IViewComponentResult> InvokeAsync() { 
            var model = await _service.GetServicesAsync();
            return View(model);
        }
    }
}
