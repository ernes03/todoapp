using todobackendapp.Models;

namespace todobackendapp.Data
{
    public static class TasksData
    {

        public static List<_Task> TaskData = new List<_Task>{
    new _Task
    {
        taskId = 1,
        task = "Revisar los logs",
        taskStatus = "inprocess"
    },
    new _Task
    {
        taskId = 2,
        task = "Implementar las autenticacion con jwt token",
        taskStatus = "todo"
    }
};

    }
}
