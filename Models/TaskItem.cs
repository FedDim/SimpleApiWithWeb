namespace SimpleApiWithWeb.Models
{
    /// <summary>
    /// Модель задачи для управления списком дел (ToDo).
    /// Содержит идентификатор и название.
    /// </summary>
    public class TaskItem
    {
        /// <summary>
        /// Уникальный идентификатор задачи. 
        /// Генерируется автоматически при создании через <see cref="Services.TaskService"/>.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Название задачи. Обязательное поле, 
        /// проверяется в <see cref="Controllers.TasksController.Create(TaskItem)"/>.
        /// </summary>
        public string Title { get; set; } = string.Empty;
    }
}
