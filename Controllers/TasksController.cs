using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using todobackendapp.Models;
using todobackendapp.Services;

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


        [HttpGet]
        public async Task<IActionResult> GetTasks()
        {
            try
            {
                var tasks = _taskServices.GetTasks();
                return Ok(tasks);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return BadRequest();

            }
        }
        [HttpPost]
        public async Task<IActionResult> AddTask(AddTask task) 
        {
            try
            {
                var addTask = _taskServices.AddTask(task);
                return Ok(addTask);
            }   
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        [HttpPut]
        public async Task<IActionResult> EditTask(EditTask task)
        {
            try
            {
                var editTask = _taskServices.EditTask(task);

                return Ok(editTask);
            }
            catch (Exception ex)
            {
                return (StatusCode(500, ex.Message));

            }


        }


        [HttpDelete]
        [Route("delete")]
        public async Task<IActionResult> DeleteTask(int task_id)
        {
            try 
            {
                var DeleteTask = _taskServices.DeleteTask(task_id);
                return Ok(DeleteTask);
            }
            catch (Exception ex) 
            {
                return (StatusCode(500, ex.Message));
            }
            
        }
    }
}
