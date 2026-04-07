namespace SimpleApiWithWeb.Models
{
    public class TaskItem
    {
        private int Id { get; set; }
        private string Title { get; set; } = string.Empty;
        public bool IsCompleted { get; set; }
    }
}
