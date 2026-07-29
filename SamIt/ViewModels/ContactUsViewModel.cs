using System.ComponentModel.DataAnnotations;

namespace SamIt.ViewModels
{
    public class ContactUsViewModel
    {
        [Required]
        [Display(Name = "نام و نام خانوادگی")]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [Display(Name = "شماره تماس")]
        public string PhoneNumber { get; set; } = string.Empty;

        [EmailAddress]
        [Display(Name = "ایمیل")]
        public string? Email { get; set; }

        [Required]
        [Display(Name = "نوع پروژه")]
        public string ProjectType { get; set; } = string.Empty;

        [Display(Name = "بودجه تقریبی")]
        public string? Budget { get; set; }

        [Display(Name = "زمان تحویل")]
        public string? DeliveryTime { get; set; }

        [Display(Name = "نام شرکت")]
        public string? CompanyName { get; set; }

        [Display(Name = "آدرس وب سایت")]
        public string? Website { get; set; }

        [Required]
        [Display(Name = "توضیحات پروژه")]
        public string Message { get; set; } = string.Empty;

        public IFormFile? Attachment { get; set; }
    }
}
