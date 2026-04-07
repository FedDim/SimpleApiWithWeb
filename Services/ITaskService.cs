using SimpleApiWithWeb.Models;

namespace SimpleApiWithWeb.Services
{
    /// <summary>
    /// Интерфейс сервиса для управления задачами.
    /// Определяет CRUD-операции над коллекцией <see cref="TaskItem"/>.
    /// Зарегистрирован в DI-контейнере как Singleton.
    /// </summary>
    public interface ITaskService
    {
        /// <summary>
        /// Возвращает список всех задач.
        /// </summary>
        /// <returns>Коллекция всех задач. Может быть пустой.</returns>
        List<TaskItem> GetAll();

        /// <summary>
        /// Возвращает задачу по идентификатору.
        /// </summary>
        /// <param name="id">Уникальный идентификатор задачи.</param>
        /// <returns>Задача с указанным ID или <c>null</c>, если не найдена.</returns>
        TaskItem? GetById(int id);

        /// <summary>
        /// Создаёт новую задачу с автоматической генерацией идентификатора.
        /// </summary>
        /// <param name="task">Объект задачи для добавления.</param>
        /// <returns>Созданная задача с присвоенным <see cref="TaskItem.Id"/>.</returns>
        TaskItem Add(TaskItem task);

        /// <summary>
        /// Удаляет задачу по идентификатору.
        /// </summary>
        /// <param name="id">Уникальный идентификатор задачи для удаления.</param>
        /// <returns><c>true</c>, если задача была найдена и удалена; иначе <c>false</c></returns>
        bool Delete(int id);
    }
}
