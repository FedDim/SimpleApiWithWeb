using Microsoft.AspNetCore.Mvc;
using SimpleApiWithWeb.Models;
using SimpleApiWithWeb.Services;

namespace SimpleApiWithWeb.Controllers
{
    /// <summary>
    /// API-контроллер для управления задачами.
    /// Предоставляет CRUD-эндпоинты по маршруту <c>/api/tasks</c>.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class TasksController(ITaskService taskService) : ControllerBase
    {
        #region Private Fields

        /// <summary>
        /// Сервис для работы с задачами, полученный через DI.
        /// </summary>
        private readonly ITaskService _taskService = taskService;

        #endregion

        #region Read Operations

        /// <summary>
        /// Возвращает список всех задач.
        /// GET: /api/tasks
        /// </summary>
        /// <response code="200">Коллекция задач в формате JSON.</response>
        [HttpGet]
        public IActionResult GetAll() => Ok(_taskService.GetAll());

        /// <summary>
        /// Возвращает задачу по идентификатору.
        /// GET: /api/tasks/{id}
        /// </summary>
        /// <param name="id">Идентификатор задачи.</param>
        /// <response code="200">Задача найдена и возвращена.</response>
        /// <response code="404">Задача с указанным ID не существует.</response>
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var task = _taskService.GetById(id);

            if (task == null) return NotFound();
            return Ok(task);
        }

        #endregion

        #region Write Operations

        /// <summary>
        /// Создаёт новую задачу.
        /// </summary>
        /// <param name="task">Данные задачи из тела запроса (JSON).</param>
        /// <response code="201">Задача успешно создана. Возвращает Location header.</response>
        /// <response code="400">Поле Title пустое или отсутствует.</response>
        [HttpPost]
        public IActionResult Create([FromBody] TaskItem task)
        {
            if (string.IsNullOrWhiteSpace(task.Title))
                return BadRequest("Title is required");

            var created = _taskService.Add(task);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        /// <summary>
        /// Удаляет задачу по идентификатору.
        /// DELETE: /api/tasks/{id}
        /// </summary>
        /// <param name="id">Идентификатор задачи для удаления.</param>
        /// <response code="204">Задача успешно удалена.</response>
        /// <response code="404">Задача с указанным ID не существует.</response>
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var deleted = _taskService.Delete(id);

            if (!deleted) return NotFound();
            return NoContent();
        }

        #endregion

    }
}
