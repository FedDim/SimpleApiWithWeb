using SimpleApiWithWeb.Services;

namespace SimpleApiWithWeb
{
    /// <summary>
    /// Точка входа приложения. 
    /// Настраивает веб-хост, DI-контейнер, middleware-конвейер
    /// и запускает ASP.NET Core приложение.
    /// </summary>
    public class Program
    {
        /// <summary>
        /// Главный метод приложения. 
        /// Создаёт builder, регистрирует сервисы, настраивает pipeline и запускает сервер.
        /// </summary>
        /// <param name="args">Аргументы командной строки.</param>
        public static void Main(string[] args)
        {
            #region Builder Configuration

            var builder = WebApplication.CreateBuilder(args);

            // Регистрация MVC-контроллеров и API
            builder.Services.AddControllers();
            // Генератор Swagger-документации для API
            builder.Services.AddEndpointsApiExplorer();
            // Middleware Swagger UI для интерактивной документации API
            builder.Services.AddSwaggerGen();
            // Сервис задач как Singleton (единый экземпляр на всё приложение)
            builder.Services.AddSingleton<ITaskService, TaskService>();

            #endregion

            var app = builder.Build();

            #region Middleware Pipeline

            // Swagger доступен только в среде Development
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            // Автоматическое перенаправление c HTTP на HTTPS
            app.UseHttpsRedirection();
            // Включение авторизации (заглушка для будущего расширения)
            app.UseAuthorization();
            // Маппинг маршрутов контроллеров (attribute routing)
            app.MapControllers();

            #endregion

            #region Static Files

            // Обслуживание index.html по умолчанию из wwwroot/
            app.UseDefaultFiles();
            // Раздача статических файлов (CSS, JS, HTML) из wwwroot/
            app.UseStaticFiles();

            #endregion

            app.Run();
        }
    }
}
