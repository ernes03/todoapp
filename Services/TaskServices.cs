using todobackendapp.Models;
using todobackendapp.DTOs;
using todobackendapp.Data;
using System.Runtime.Intrinsics.X86;
using Microsoft.AspNetCore.Mvc;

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
                TaskStatusName = t.TaskStatusName,
                CreatedAt = t.CreatedAt
            }).ToList();
        }

        public async Task<TaskItemsResponse?> AddTasksItem(AddTaskItemRequest task)
        {
            try
            {
                //if (task != null)
                //{
                //    return new TaskItemsResponse { };
                //}

                var taskItem = await _tasksData.AddTask(task ?? new AddTaskItemRequest { });
                
                return taskItem;
            }
            catch (Exception ex)
            {

                return new TaskItemsResponse { };
            }


            //public async Task<List<TaskItem>> GetTasks()
            //{


            //    try
            //    {

            //        return await _tasksData.GetTasks();
            //    }
            //    catch (Exception ex) {
            //        return null;
            //    }
            //}


            //    public _Task AddTask(AddTask task)
            //    {
            //        TasksData.TaskData.Add(task);

            //        return task;
            //    }
            //    public _Task EditTask(EditTask editTask)
            //    {
            //        var task = TasksData.TaskData.FirstOrDefault(t => t.taskId == editTask.taskId);

            //        if (task == null)
            //        {
            //            return new _Task { };
            //        }

            //        task.task = editTask.task;
            //        task.taskStatus = editTask.taskStatus;

            //        return task ?? new _Task { };

            //    }

            //    public bool DeleteTask(int taskId)
            //    {

            //       var currentTask = TasksData.TaskData.FirstOrDefault(t => t.taskId==taskId);

            //        if (currentTask == null) {
            //            return false;
            //        }

            //        TasksData.TaskData.Remove(currentTask);

            //        return true;
            //    }
        }
    }
}
