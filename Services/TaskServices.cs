using todobackendapp.Models;
using todobackendapp.DTOs;
using todobackendapp.Data;



namespace todobackendapp.Services

{
    public class TaskServices
    {

        private readonly TasksData _tasksData;


        public TaskServices(TasksData tasksData)
        {
            _tasksData = tasksData;
        }

        public async Task<List<TaskItemsResponse>> GetTasks()
        {
            var tasks = await _tasksData.GetTasks();

            return tasks.Select(t => new TaskItemsResponse
            {
                TaskId = t.TaskId,
                Task = t.Task,
                TaskStatusId = t.TaskStatusId,
                TaskStatus = t.TaskStatus,
                CreatedAt = t.CreatedAt
            }).ToList();
        }

        public async Task<TaskItemsResponse?> AddTasksItem(AddTaskItemRequest task)
        {
            try
            {
           
                var taskItem = await _tasksData.AddTask(task ?? new AddTaskItemRequest { });
                return taskItem;
            }
            catch (Exception ex)
            {

                return new TaskItemsResponse { };
            }
        }

        public async Task<TaskItemsResponse> EditTaskItem(EditTaskItemRequest task)
        {
            try
            {
               

                var taskItem = await _tasksData.EditTask(task);

                return taskItem ?? new TaskItemsResponse { };
            }
            catch (Exception ex)
            {

                return new TaskItemsResponse { };
            }

        }
        public async Task<TaskItemsResponse>DeleteTaskItem(int taskId)
            {
                try
                {
         
                    var taskItem = await _tasksData.DeleteTask(taskId);

                    return taskItem ?? new TaskItemsResponse { };
                }
                catch (Exception ex)
                {

                    return new TaskItemsResponse { };
                }

            }

        }
    }

