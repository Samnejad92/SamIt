namespace SamIt.Services.Interfaces
{
    public interface IVisitorService
    {
        Task LogAsync(HttpContext context);
    }
}
