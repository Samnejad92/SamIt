namespace SamIt.ViewModels
{
    public class WhyChooseUsViewModel
    {
        public string Tagline { get; set; } = string.Empty;

        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string Image { get; set; } = string.Empty;

        public List<WhyChooseUsItemViewModel> Items { get; set; } = new();

        public int ProjectCount { get; set; }

        public int CustomerCount { get; set; }

        public int ExperienceYear { get; set; }
    }
}
