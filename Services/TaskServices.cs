using todobackendapp.Models;
using todobackendapp.Data;
using System.Runtime.Intrinsics.X86;
using Microsoft.AspNetCore.Mvc;

namespace todobackendapp.Services

{
    public class TaskServices
    {

        public List<_Task> GetTasks()
        {
            return TasksData.TaskData;
        }


        public _Task AddTask(AddTask task)
        {
            TasksData.TaskData.Add(task);

            return task;
        }
        public _Task EditTask(EditTask editTask)
        {
            var task = TasksData.TaskData.FirstOrDefault(t => t.taskId == editTask.taskId);

            if (task == null)
            {
                return new _Task { };
            }

            task.task = editTask.task;
            task.taskStatus = editTask.taskStatus;

            return task ?? new _Task { };

        }

        public bool DeleteTask(int taskId)
        {
            
           var currentTask = TasksData.TaskData.FirstOrDefault(t => t.taskId==taskId);

            if (currentTask == null) {
                return false;
            }

            TasksData.TaskData.Remove(currentTask);

            return true;
        }
    }
}
