namespace todobackendapp.DTOs
{
    public class AddTaskItemRequest
    {
        public string Task {  get; set; } = string.Empty;

        public int TaskStatusId { get; set; } = 0;
    }
}
