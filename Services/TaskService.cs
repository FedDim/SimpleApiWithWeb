using SimpleApiWithWeb.Models;

namespace SimpleApiWithWeb.Services
{
    /// <summary>
    /// Реализация <see cref="ITaskService"/> с хранением данных в памяти.
    /// Использует <see cref="List{T}"/> как in-memory хранилище.
    /// Жизненный цикл — Singleton (один экземпляр на всё приложение).
    /// </summary>
    public class TaskService : ITaskService
    {
        #region Private Fields

        /// <summary>
        /// Коллекция задач, хранящаяся в памяти. 
        /// Данные теряются при перезапуске приложения.
        /// </summary>
        private readonly List<TaskItem> _tasks = [];

        /// <summary>
        /// Счётчик для генерации уникальных идентификаторов задач.
        /// Инкрементируется при каждом добавлении новой задачи.
        /// </summary>
        private int _nextId = 1;

        #endregion

        #region ITaskService Implementation

        /// <inheritdoc />
        public List<TaskItem> GetAll() => _tasks;

        /// <inheritdoc />
        public TaskItem? GetById(int id) => _tasks.FirstOrDefault(t => t.Id == id);

        /// <inheritdoc />
        public TaskItem Add(TaskItem task)
        {
            task.Id = _nextId++;
            _tasks.Add(task);
            return task;
        }

        /// <inheritdoc />
        public bool Delete(int id)
        {
            var task = GetById(id);

            if (task == null) return false;

            return _tasks.Remove(task);
        }

        #endregion

    }
}
