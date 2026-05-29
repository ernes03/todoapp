namespace todobackendapp.DTOs
{
    public class EditTaskItemRequest
    {
        
        public int taskId {  get; set; }
        public string Task { get; set; } = string.Empty;

        public int TaskStatusId { get; set; }
    }
}
