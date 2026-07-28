using Microsoft.AspNetCore.Mvc;
using SamIt.Services.Interfaces;

namespace SamIt.ViewComponents.WhyChooseUsViewComponent
{
    public class WhyChooseUsViewComponent : ViewComponent
    {
        private readonly IWhyChooseUsService _service;

        public WhyChooseUsViewComponent(IWhyChooseUsService service)
        {
            _service = service;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var model = await _service.GetAsync();

            return View(model);
        }
    }
}
