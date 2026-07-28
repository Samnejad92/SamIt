using SamIt.Services.Interfaces;
using SamIt.ViewModels;

namespace SamIt.Services.Implementations
{
    public class FooterService : IFooterService
    {
        public async Task<FooterViewModel> GetAsync()
        {
            return await Task.FromResult(new FooterViewModel
            {
                Logo = "/assets/images/resources/footer-logo.png",

                Description =
                    "SamIt ارائه‌دهنده خدمات طراحی سایت، توسعه نرم‌افزارهای تحت وب، سئو، تولید محتوا و راهکارهای دیجیتال برای رشد کسب‌وکار شما.",

                Address = "بم، کرمان",

                Phone = "09125456020",

                Email = "info@samit.ir",

                Copyright =
                    $"© {DateTime.Now.Year} SamIt - تمامی حقوق محفوظ است.",

                QuickLinks = new List<FooterLinkViewModel>
            {
                new()
                {
                    Title="خانه",
                    Url="/"
                },

                new()
                {
                    Title="درباره ما",
                    Url="/about"
                },

                new()
                {
                    Title="نمونه کارها",
                    Url="/portfolio"
                },

                new()
                {
                    Title="وبلاگ",
                    Url="/blog"
                },

                new()
                {
                    Title="تماس با ما",
                    Url="/contact"
                }
            },

                Services = new List<FooterLinkViewModel>
            {
                new()
                {
                    Title="طراحی سایت",
                    Url="/services/web-design"
                },

                new()
                {
                    Title="برنامه نویسی اختصاصی",
                    Url="/services/programming"
                },

                new()
                {
                    Title="اپلیکیشن تحت وب",
                    Url="/services/web-app"
                },

                new()
                {
                    Title="سئو",
                    Url="/services/seo"
                },

                new()
                {
                    Title="تولید محتوا",
                    Url="/services/content"
                },

                new()
                {
                    Title="طراحی لوگو",
                    Url="/services/logo-design"
                }
            },

                Socials = new List<FooterSocialViewModel>
            {
                new()
                {
                    Icon="fab fa-instagram",
                    Url="https://instagram.com/"
                },

                new()
                {
                    Icon="fab fa-linkedin-in",
                    Url="https://linkedin.com/"
                },

                new()
                {
                    Icon="fab fa-telegram-plane",
                    Url="https://t.me/"
                },

                new()
                {
                    Icon="fab fa-github",
                    Url="https://github.com/"
                }
            }
            });
        }
    }
}
