/**
 * Базовый URL API задач.
 * Соответствует маршруту TasksController → /api/tasks
 */
const API_URL = '/api/tasks';

/** Загружает список задач с сервера и рендерит их в DOM. */
async function loadTasks()
{
    const response = await fetch(API_URL);
    const tasks = await response.json();
    const list = document.getElementById('taskList');

    list.innerHTML = '';

    tasks.forEach(task =>
    {
        const li = document.createElement('li');

        li.innerHTML =
        `    
            <span>${escapeHtml(task.title)}</span>
            <button class="delete-btn" data-id="${task.id}">Удалить</button>
        `;

        list.appendChild(li);
    });

    document.querySelectorAll('.delete-btn').forEach(btn =>
    {
        btn.addEventListener('click', async (e) =>
        {
            const id = btn.getAttribute('data-id');
            await fetch(`${API_URL}/${id}`, { method: 'DELETE' });
            loadTasks();
        });
    });
}

/** Отправляет новую задачу на сервер и обновляет список. */
async function addTask()
{
    const input = document.getElementById('taskTitle');
    const title = input.value.trim();

    if (!title) return;

    await fetch(API_URL, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ title: title, isCompleted: false })
    });

    input.value = '';
    loadTasks();
}

/**
 * Экранирует HTML-спецсимволы для предотвращения XSS
 * при вставке пользовательского ввода через innerHTML.
 */
function escapeHtml(str)
{
    return str.replace(/[&<>]/g, function (m)
    {
        if (m === '&') return '&amp;';
        if (m === '<') return '&lt;';
        if (m === '>') return '&gt;';
        return m;
    });
}

// Обработчики событи
document.getElementById('addBtn').addEventListener('click', addTask);
document.getElementById('taskTitle').addEventListener('keypress', (e) =>
{
    if (e.key === 'Enter') addTask();
});

// Начальная загрузка задач при открытии страницы
loadTasks();