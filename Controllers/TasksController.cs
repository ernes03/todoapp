using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using todobackendapp.DTOs;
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

            }   
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        
        [HttpPut]
        public async Task<IActionResult> EditTask(EditTaskItemRequest task)
        {
            var editTask = await _taskServices.EditTaskItem(task);

            if (editTask == null)
            {
                return NotFound();
            }

            return Ok(editTask);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTask(int id)
        {
            var task = await _taskServices.DeleteTaskItem(id);

            if (task == null)
            {
                return NotFound();
            }

            return Ok(task);
        
    }
    }
}
