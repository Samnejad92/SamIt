using SamIt.Data;
using SamIt.Entities;
using SamIt.Services.Interfaces;
using SamIt.ViewModels;
using Microsoft.EntityFrameworkCore;
namespace SamIt.Services.Implementations
{
    public class MenuService : IMenuService
    {
        //private readonly ApplicationDbContext _context;

        //public MenuService(ApplicationDbContext context)
        //{
        //    _context = context;
        //}

        //public async Task<List<MenuViewModel>> GetMenusAsync()
        //{
        //    var menus = await _context.Menus
        //        .Where(x => x.IsActive)
        //        .OrderBy(x => x.DisplayOrder)
        //        .ToListAsync();

        //    return BuildMenu(null, menus);
        //}

        //private List<MenuViewModel> BuildMenu(int? parentId, List<Menu> menus)
        //{
        //    return menus
        //        .Where(x => x.ParentId == parentId)
        //        .Select(x => new MenuViewModel
        //        {
        //            Id = x.Id,
        //            Title = x.Title,
        //            Url = x.Url,
        //            Icon = x.Icon,
        //            Children = BuildMenu(x.Id, menus)
        //        })
        //        .ToList();
        //}
        public async Task<List<MenuViewModel>> GetMenusAsync()
        {
            var menus = new List<MenuViewModel>
    {
        new MenuViewModel
        {
            Id = 1,
            Title = "خانه",
            Url = "/"
        },

        new MenuViewModel
        {
            Id = 2,
            Title = "خدمات",
            Url = "#",
            Children = new List<MenuViewModel>
            {
                new()
                {
                    Id = 21,
                    Title = "طراحی سایت",
                    Url = "/services/web-design"
                },
                new()
                {
                    Id = 22,
                    Title = "فروشگاه اینترنتی",
                    Url = "/services/ecommerce"
                },
                new()
                {
                    Id = 23,
                    Title = "برنامه نویسی اختصاصی",
                    Url = "/services/programming"
                },
                new()
                {
                    Id = 24,
                    Title = "اپلیکیشن وب",
                    Url = "/services/web-application"
                },
                new()
                {
                    Id = 25,
                    Title = "طراحی لوگو",
                    Url = "/services/logo-design"
                },
                new()
                {
                    Id = 26,
                    Title = "تولید محتوا",
                    Url = "/services/content-writing"
                },
                new()
                {
                    Id = 27,
                    Title = "سئو و بهینه سازی",
                    Url = "/services/seo"
                },
                new()
                {
                    Id = 28,
                    Title = "منوی دیجیتال",
                    Url = "/services/digital-menu"
                },
                new()
                {
                    Id = 29,
                    Title = "پشتیبانی سایت",
                    Url = "/services/support"
                }
            }
        },

        new MenuViewModel
        {
            Id = 3,
            Title = "نمونه کارها",
            Url = "/portfolio"
        },

        new MenuViewModel
        {
            Id = 4,
            Title = "وبلاگ",
            Url = "/blog"
        },

        new MenuViewModel
        {
            Id = 5,
            Title = "درباره ما",
            Url = "/aboutus"
        },

        new MenuViewModel
        {
            Id = 6,
            Title = "تماس با ما",
            Url = "/contactus"
        },

        new MenuViewModel
        {
            Id = 7,
            Title = "آموزش",
            Url = "#",
            Children = new List<MenuViewModel>
            {
                new()
                {
                    Id = 71,
                    Title = "طراحی سایت",
                    Url = "/learn/web-design"
                },
                new()
                {
                    Id = 72,
                    Title = "بورس",
                    Url = "/learn/stock"
                },
                new()
                {
                    Id = 73,
                    Title = "ارز دیجیتال",
                    Url = "/learn/crypto"
                },
            }
        }
    };

            return await Task.FromResult(menus);
        }
    }
}
