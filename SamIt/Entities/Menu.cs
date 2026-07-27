namespace SamIt.Entities
{
    public class Menu
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Url { get; set; } = string.Empty;

        public string? Icon { get; set; }

        public int? ParentId { get; set; }

        public int DisplayOrder { get; set; }

        public bool IsActive { get; set; }

        public bool OpenInNewTab { get; set; }

        public Menu? Parent { get; set; }

        public ICollection<Menu> Children { get; set; } = new List<Menu>();
    }
}
