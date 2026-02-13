using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace MvcResponseDemo.Controllers
{
    public class TestController : Controller
    {
        // GET: /Test/Text
        public async Task<IActionResult> Text()
        {
            Response.ContentType = "text/plain; charset=utf-8";
            await Response.WriteAsync("Hello, world!");
            return new EmptyResult(); // Возвращаем пустой результат, так как ответ уже отправлен
        }

        // GET: /Test/Html
        public async Task<IActionResult> Html()
        {
            Response.ContentType = "text/html; charset=utf-8";
            string html = @"
                <!DOCTYPE html>
                <html>
                <head>
                    <title>HTML Response</title>
                    <style>
                        body { font-family: Arial; margin: 40px; }
                        h1 { color: #007bff; }
                        p { font-size: 18px; }
                    </style>
                </head>
                <body>
                    <h1>Привет от ASP.NET Core MVC!</h1>
                    <p>Это HTML-ответ, сгенерированный действием Html в TestController.</p>
                    <p>Текущее время: " + DateTime.Now.ToString("HH:mm:ss") + @"</p>
                </body>
                </html>";

            await Response.WriteAsync(html);
            return new EmptyResult();
        }

        // GET: /Test/Json
        public async Task<IActionResult> Json()
        {
            var person = new
            {
                Name = "Иван Петров",
                Age = 30,
                Email = "ivan@example.com",
                IsActive = true
            };

            Response.ContentType = "application/json; charset=utf-8";
            await Response.WriteAsJsonAsync(person);
            return new EmptyResult();
        }

        // GET: /Test/File
        public async Task<IActionResult> File()
        {
            // Создаем временный файл
            string tempFilePath = Path.GetTempFileName();
            string fileName = "test.txt";
            string fileContent = "This is a test file created by ASP.NET Core MVC.\n" +
                                 $"Created at: {DateTime.Now}\n" +
                                 "This file demonstrates file download functionality.";

            // Записываем содержимое в файл
            await System.IO.File.WriteAllTextAsync(tempFilePath, fileContent);

            // Устанавливаем заголовки для скачивания файла
            Response.ContentType = "text/plain; charset=utf-8";
            Response.Headers.Add("Content-Disposition", $"attachment; filename=\"{fileName}\"");

            // Отправляем файл
            await Response.SendFileAsync(tempFilePath);

            // Удаляем временный файл после отправки
            try { System.IO.File.Delete(tempFilePath); } catch { }

            return new EmptyResult();
        }

        // GET: /Test/Status
        public async Task<IActionResult> Status()
        {
            Response.StatusCode = 404;
            Response.ContentType = "text/plain; charset=utf-8";
            await Response.WriteAsync("404 Not Found - Запрашиваемый ресурс не найден.");
            return new EmptyResult();
        }

        // GET: /Test/Cookie
        public async Task<IActionResult> Cookie()
        {
            // Устанавливаем куки
            Response.Cookies.Append("user", "Answer", new CookieOptions
            {
                Expires = DateTimeOffset.Now.AddDays(7),
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Lax
            });

            // Также устанавливаем дополнительную куку для демонстрации
            Response.Cookies.Append("last_visit", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), new CookieOptions
            {
                Expires = DateTimeOffset.Now.AddDays(30),
                HttpOnly = false, // Доступно из JavaScript
                Secure = true
            });

            Response.ContentType = "text/html; charset=utf-8";
            string response = @"
                <!DOCTYPE html>
                <html>
                <head>
                    <title>Cookie Response</title>
                    <style>
                        body { font-family: Arial; margin: 40px; }
                        .success { color: green; }
                        .info { background: #f0f0f0; padding: 20px; border-radius: 5px; }
                    </style>
                </head>
                <body>
                    <h1>Куки успешно установлены!</h1>
                    <div class='info'>
                        <p class='success'>✓ Кука 'user' со значением 'Answer' установлена</p>
                        <p class='success'>✓ Кука 'last_visit' с текущим временем установлена</p>
                    </div>
                    <p>Куки будут доступны в течение 7 дней (user) и 30 дней (last_visit).</p>
                    <p><a href='/Test/CheckCookies'>Проверить установленные куки</a></p>
                </body>
                </html>";

            await Response.WriteAsync(response);
            return new EmptyResult();
        }

        // GET: /Test/CheckCookies (дополнительное действие для проверки кук)
        public async Task<IActionResult> CheckCookies()
        {
            Response.ContentType = "text/html; charset=utf-8";

            string html = "<!DOCTYPE html><html><head><title>Cookie Check</title></head><body>";
            html += "<h1>Проверка кук</h1>";

            if (Request.Cookies.ContainsKey("user"))
            {
                string userValue = Request.Cookies["user"] ?? "не найдено";
                html += $"<p>Кука 'user': <strong>{userValue}</strong></p>";
            }
            else
            {
                html += "<p>Кука 'user' не найдена</p>";
            }

            if (Request.Cookies.ContainsKey("last_visit"))
            {
                string lastVisit = Request.Cookies["last_visit"] ?? "не найдено";
                html += $"<p>Кука 'last_visit': <strong>{lastVisit}</strong></p>";
            }
            else
            {
                html += "<p>Кука 'last_visit' не найдена</p>";
            }

            html += "<p><a href='/Test/Cookie'>Установить куки снова</a> | ";
            html += "<a href='/'>На главную</a></p>";
            html += "</body></html>";

            await Response.WriteAsync(html);
            return new EmptyResult();
        }

        // GET: /Test/All (общая страница со ссылками на все действия)
        public IActionResult All()
        {
            return View();
        }
    }
}