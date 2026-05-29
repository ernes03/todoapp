
using Microsoft.EntityFrameworkCore;
using Supabase;
using todobackendapp.DTOs;
using todobackendapp.Models;


namespace todobackendapp.Data
{
    public class TasksData
    {

        private readonly AppDbContext _context;

        public TasksData(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<TaskItemsResponse>> GetTasks()
        {
            var tasks = await _context.Tasks
                .Include(t => t.TaskStatus)
                .Select(t => new TaskItemsResponse
                {
                    TaskId = t.TaskId,
                    Task = t.Task,
                    TaskStatusId = t.TaskStatusId,
                    TaskStatus = t.TaskStatus != null
                        ? t.TaskStatus.TaskStatus
                        : "",
                    CreatedAt = t.CreatedAt ?? DateTime.UtcNow,
                })
                .ToListAsync();

            return tasks;
        }

        public async Task<TaskItemsResponse?> AddTask(AddTaskItemRequest task)
        {
            var newTask = new TaskItemModel
            {
                Task = task.Task,
                TaskStatusId = task.TaskStatusId,
                CreatedAt = DateTime.UtcNow
            };

            _context.Tasks.Add(newTask);

            await _context.SaveChangesAsync();

            var createdTask = await _context.Tasks
                .Include(t => t.TaskStatus)
                .Where(t => t.TaskId == newTask.TaskId)
                .Select(t => new TaskItemsResponse
                {
                    TaskId = t.TaskId,
                    Task = t.Task,
                    TaskStatusId = t.TaskStatusId,
                    TaskStatus = t.TaskStatus != null
                        ? t.TaskStatus.TaskStatus
                        : "",
                    CreatedAt = t.CreatedAt ?? new DateTime()
                })
                .FirstOrDefaultAsync();

            return createdTask;
        }

        public async Task<TaskItemsResponse?> DeleteTask(int taskId)
        {
            var existingTask = await _context.Tasks
                .Include(t => t.TaskStatus)
                .FirstOrDefaultAsync(t => t.TaskId == taskId);

            if (existingTask == null)
            {
                return null;
            }

            var response = new TaskItemsResponse
            {
                TaskId = existingTask.TaskId,
                Task = existingTask.Task,
                TaskStatusId = existingTask.TaskStatusId,
                TaskStatus = existingTask.TaskStatus?.TaskStatus ?? "",
                CreatedAt = existingTask.CreatedAt ?? new DateTime()
            };

            _context.Tasks.Remove(existingTask);

            await _context.SaveChangesAsync();

            return response;
        }

        public async Task<TaskItemsResponse?> EditTask(EditTaskItemRequest task)
        {
            var existingTask = await _context.Tasks
                .Include(t => t.TaskStatus)
                .FirstOrDefaultAsync(t => t.TaskId == task.taskId);

            if (existingTask == null)
            {
                return null;
            }

            // Actualizar campos
            existingTask.Task = task.Task;
            existingTask.TaskStatusId = task.TaskStatusId;

            await _context.SaveChangesAsync();

            // Recargar relación
            await _context.Entry(existingTask)
                .Reference(t => t.TaskStatus)
                .LoadAsync();

            return new TaskItemsResponse
            {
                TaskId = existingTask.TaskId,
                Task = existingTask.Task,
                TaskStatusId = existingTask.TaskStatusId,
                TaskStatus = existingTask.TaskStatus?.TaskStatus ?? "",
                CreatedAt = existingTask.CreatedAt ?? DateTime.UtcNow
            };
        }

    }

   
}
