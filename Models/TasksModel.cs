namespace todobackendapp.Models
{
    public class BaseTask
    {
        public string task { get; set; } = string.Empty;

        public string taskStatus { get; set; } = string.Empty;
    }

    public class _Task : BaseTask
    {
        public int taskId { get; set; }
    }

    public class AddTask : _Task
    {
        public DateTime createdAt { get; set; }
    }


    public class EditTask : _Task
    {
        public DateTime updatedAt { get; set; }
    }

    public class AllTask
    {
        public _Task[] allTasks { get; set; } = [];
    }
}