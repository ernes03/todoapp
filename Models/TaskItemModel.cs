using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace todobackendapp.Models
{
    [Table("Tasks")] 
    
    public class TaskItemModel : BaseModel
    {
            [PrimaryKey("taskId", shouldInsert: false)]
  
        //[Column("taskId")]
            public int? TaskId { get; set; }

            [Column("task")]
            public string Task { get; set; } = string.Empty;

            [Column("taskStatusId")]
            public int TaskStatusId { get; set; }

            [Column("createdAt")]
            public DateTime? CreatedAt { get; set; }
        }
    }

