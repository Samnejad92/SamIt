using SamIt.Services.Interfaces;
using SamIt.ViewModels;

namespace SamIt.Services.Implementations
{
    public class WhyChooseUsService : IWhyChooseUsService
    {
        public async Task<WhyChooseUsViewModel> GetAsync()
        {
            return await Task.FromResult(new WhyChooseUsViewModel
            {
                Tagline = "چرا SamIt؟",
                Title = "راهکارهای حرفه‌ای برای توسعه کسب‌وکار آنلاین شما",
                Description =
                    "در SamIt با استفاده از جدیدترین فناوری‌های طراحی و توسعه وب، وب‌سایت‌ها و نرم‌افزارهای اختصاصی را با تمرکز بر سرعت، امنیت، تجربه کاربری و سئو پیاده‌سازی می‌کنیم.",
                Image = "/assets/images/whychooseus/whychooseus (1).jpg",
                ProjectCount = 120,
                CustomerCount = 80,
                ExperienceYear = 5,
                Items = new List<WhyChooseUsItemViewModel>
            {
                new()
                {
                    Icon="fas fa-laptop-code",
                    Title="طراحی اختصاصی",
                    Description="طراحی کاملاً سفارشی مطابق برند شما."
                },

                new()
                {
                    Icon="fas fa-code",
                    Title="کدنویسی استاندارد",
                    Description="توسعه با ASP.NET Core MVC."
                },

                new()
                {
                    Icon="fas fa-rocket",
                    Title="سرعت و سئو",
                    Description="بهینه‌سازی کامل برای موتورهای جستجو."
                },

                new()
                {
                    Icon="fas fa-headset",
                    Title="پشتیبانی حرفه‌ای",
                    Description="همراه شما قبل و بعد از تحویل پروژه."
                }
            }
            });
        }
    }
}
