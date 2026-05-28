using Microsoft.AspNetCore.Mvc;
using Supabase;
using todobackendapp.Models;
using todobackendapp.Services;
using todobackendapp.DTOs;

namespace todobackendapp.Data
{
    public class TasksData
    {

        private readonly Client _client;

        public TasksData(IConfiguration configuration)
        {
            var url = configuration["Supabase:Url"];
            var key = configuration["Supabase:ServiceRoleKey"];

            _client = new Client(url ?? "", key);

            _client.InitializeAsync().Wait();
        }

        //public async Task<List<TaskItem>> GetTasks()
        //{

        //    try
        //    {
        //        var response = await _client
        //          .From<TaskItem>()
        //            .Get();

        //        return response.Models;

        //    }
        //    catch (Exception ex)
        //    {

        //        return null;

        //    }

        //}


        public async Task<List<TaskItemModel>> GetTasks()
        {
            var response = await _client
                .From<TaskItemModel>()
                .Get();

            return response.Models;
        }

        public async Task<TaskItemsResponse?> AddTask(AddTaskItemRequest task)
        {
            try
            {
                var newTask = new TaskItemModel
                {
                    Task = task.Task,
                    TaskStatusId = task.TaskStatusId,
                    CreatedAt = DateTime.UtcNow
                };

                var response = await _client
                    .From<TaskItemModel>()
                    .Insert(newTask);

                var createdTask = response.Models.FirstOrDefault();

                if (createdTask == null)
                    return null;

                return new TaskItemsResponse
                {
                    TaskId = createdTask.TaskId ?? 0,
                    Task = createdTask.Task,
                    TaskStatusId = createdTask.TaskStatusId,
                    CreatedAt = createdTask.CreatedAt ?? new DateTime()
                };
            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }

   
}
