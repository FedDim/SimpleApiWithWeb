using SimpleApiWithWeb.Models;

namespace SimpleApiWithWeb.Services
{
    public interface ITaskService
    {
        List<TaskItem> GetAll();
        TaskItem? GetById(int id);
        TaskItem Add(TaskItem task);
        bool Delete(int id);
    }
}
