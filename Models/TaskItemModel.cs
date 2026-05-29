using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace todobackendapp.Models
{
    [Table("Tasks")]
    public class TaskItemModel
    {
        [Key]
        [Column("taskId")]
        public int TaskId { get; set; }

        [Column("task")]
        public string Task { get; set; } = string.Empty;

        [Column("taskStatusId")]
        public int TaskStatusId { get; set; }

        [Column("createdAt")]
        public DateTime? CreatedAt { get; set; }

        [ForeignKey("TaskStatusId")]
        public TaskStatusModel? TaskStatus { get; set; }
    }
}