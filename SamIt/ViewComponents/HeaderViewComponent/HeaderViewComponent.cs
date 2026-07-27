    using Microsoft.AspNetCore.Mvc;
    using SamIt.Services.Interfaces;

namespace SamIt.ViewComponents.HeaderViewComponent
{

    public class HeaderViewComponent : ViewComponent
    {
        private readonly IMenuService _menuService;

        public HeaderViewComponent(IMenuService menuService)
        {
            _menuService = menuService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var model = await _menuService.GetMenusAsync();

            return View(model);
        }
    }
}
