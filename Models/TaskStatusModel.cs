using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace todobackendapp.Models
{
    [Table("TaskStatus")]
    public class TaskStatusModel
    {
        [Key]
        [Column("taskStatusId")]
        public int TaskStatusId { get; set; }

        [Column("taskStatus")]
        public string TaskStatus { get; set; } = string.Empty;

        // Relación inversa
        public ICollection<TaskItemModel>? Tasks { get; set; }
    }
}