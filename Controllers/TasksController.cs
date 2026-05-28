using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using todobackendapp.Models;
using todobackendapp.DTOs;
using todobackendapp.Services;
using System.Text.Json;


namespace todobackendapp.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : Controller
    {

        private TaskServices _taskServices;
   

        public TasksController(TaskServices taskServices)
        {
            _taskServices = taskServices;
        }

        /// <summary>
        /// Get all the user Tasks
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetTasks()
        {
            try
            {
                var  tasks = await _taskServices.GetTasks();
               // var json = JsonSerializer.Serialize(tasks);
                //Console.WriteLine(json);
                return Ok(tasks);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return BadRequest();

            }
        }

        /// <summary>
        /// Add a new task to the list
        /// </summary>
        /// <param name="task">
        /// taskId is a new sequence, 
        /// task is the new action to the list and 
        /// taskStatus is the current status</param>
        /// 
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> AddTask(AddTaskItemRequest task) 
        {
            try
            {
                var addTask = await _taskServices.AddTasksItem(task);
                return Ok(addTask);

                //return null;
            }   
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        //[HttpPut]
        //public async Task<IActionResult> EditTask(EditTask task)
        //{
        //    try
        //    {
        //        //var editTask = _taskServices.EditTask(task);

        //        //return Ok(editTask);

        //        return null;
        //    }
        //    catch (Exception ex)
        //    {
        //        return (StatusCode(500, ex.Message));

        //    }
        //}


        [HttpDelete]
        [Route("delete")]
        public async Task<IActionResult> DeleteTask(int task_id)
        {
            try 
            {
                //var DeleteTask = _taskServices.DeleteTask(task_id);
                //return Ok(DeleteTask);
                return null;
            }
            catch (Exception ex) 
            {
                return (StatusCode(500, ex.Message));
            }
            
        }
    }
}
