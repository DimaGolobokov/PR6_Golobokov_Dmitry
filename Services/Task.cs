namespace WebAPI.Services
{
    public class Task
    {
        public int TaskId { get; set; }
        public string Description { get; set; } = string.Empty;
        public string CurrentStatus { get; set; } = string.Empty;
    }
}