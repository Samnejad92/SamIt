using Microsoft.AspNetCore.Mvc;
using SamIt.Services.Interfaces;

namespace SamIt.ViewComponents.FooterViewComponent
{
    public class FooterViewComponent : ViewComponent
    {
        private readonly IFooterService _footerService;

        public FooterViewComponent(IFooterService footerService)
        {
            _footerService = footerService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var model = await _footerService.GetAsync();

            return View(model);
        }
    }
}
