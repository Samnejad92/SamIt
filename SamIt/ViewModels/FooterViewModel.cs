namespace SamIt.ViewModels
{
    public class FooterViewModel
    {
        public string Logo { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;

        public string Phone { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Copyright { get; set; } = string.Empty;

        public List<FooterLinkViewModel> QuickLinks { get; set; } = new();

        public List<FooterLinkViewModel> Services { get; set; } = new();

        public List<FooterSocialViewModel> Socials { get; set; } = new();
    }
}
