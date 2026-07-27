using SamIt.ViewModels;

namespace SamIt.Services.Interfaces
{
    public interface IMenuService
    {
        Task<List<MenuViewModel>> GetMenusAsync();
    }
}
