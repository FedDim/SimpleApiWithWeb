using SimpleApiWithWeb.Models;

namespace SimpleApiWithWeb.Services
{
    public class TaskService : ITaskService
    {
        private readonly List<TaskItem> _tasks = [];
        private int _nextId = 1;

        public List<TaskItem> GetAll() => _tasks;

        public TaskItem? GetById(int id) => _tasks.FirstOrDefault(t => t.Id == id);

        public TaskItem Add(TaskItem task)
        {
            task.Id = _nextId++;
            _tasks.Add(task);
            return task;
        }

        public bool Delete(int id)
        {
            var task = GetById(id);

            if (task == null) return false;

            return _tasks.Remove(task);
        }
    }
}
