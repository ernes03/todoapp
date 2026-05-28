namespace todobackendapp.DTOs
{
    public class TaskItemsResponse
    {
        public long TaskId { get; set; }

        public string Task { get; set; } = string.Empty;

        public int TaskStatusId { get; set; }

        public string TaskStatusName { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }
    }
}
