namespace todobackendapp.DTOs
{
    public class TaskItemsResponse
    {
        public int TaskId { get; set; }

        public string Task { get; set; } = string.Empty;

        public int TaskStatusId { get; set; }

        public string TaskStatus { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }
    }
}
