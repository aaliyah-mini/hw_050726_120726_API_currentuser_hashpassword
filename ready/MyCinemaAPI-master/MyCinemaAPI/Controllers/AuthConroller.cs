using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyCinemaAPI.Models;
using System.Diagnostics.CodeAnalysis;

using MyCinemaAPI.Database;
using System.Threading.Tasks;
using System.Security.Cryptography;
using System.Text;


namespace MyCinemaAPI.Controllers
{
    [ApiController]
    public class AuthConroller : ControllerBase
    {

        // ++ добавлено функция для хеширования пароля
        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));

                StringBuilder builder = new StringBuilder();

                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }

                return builder.ToString();
            }
        }


        // ++ добавлено функция для генерации токена
        private string GenerateToken(User user)
        {            
            // простой токен на основе данных пользователя
            string data = $"{user.Login}:{user.Role}:{DateTime.Now.Ticks}";

            return Convert.ToBase64String(Encoding.UTF8.GetBytes(data));
        }





        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] User NewUser)
        {
            //Проверка всех полей на коорекность ввода.

            if (NewUser.Login == null || NewUser.Login.Length < 3)
            {
                return BadRequest(new { success = false, message = "Ваш логин пуст или сликом короткий." });
            }

            if (NewUser.Email == null || (!NewUser.Email.Contains("@") && !NewUser.Email.Contains(".")))
            {
                return BadRequest(new { success = false, message = "Некорректный Email." });
            }

            if (NewUser.Password == null || NewUser.Password.Length <= 8)
            {
                return BadRequest(new { success = false, message = "Пароль минимум 8 символов." });
            }

            if (NewUser.Password != NewUser.ConfirmPassword)
            {
                return BadRequest(new { success = false, message = "Пароли не совпадают." });
            }

            //Проверка на наличие пользователя с X логином (при регистрации)

            // ++ добавлена проверка на наличие пользователя с таким логином
            var existingUser = await UserData.GetUserByLoginAsync(NewUser.Login);

            if (existingUser != null)
            {
                return BadRequest(new { success = false, message = "Пользователь с таким логином уже существует." });
            }

            // создание нового пользователя
            NewUser.PasswordHash = HashPassword(NewUser.Password);
            NewUser.Role = "user"; // по умолчанию - обычный пользователь user
            NewUser.isAsctive = true;
            NewUser.CreatedAt = DateTime.Now;

            try
            {
                int userId = await UserData.CreateUserAsync(NewUser);
                NewUser.Id = userId;

                // генерируем токен
                string token = GenerateToken(NewUser);

                return Ok(new
                {
                    success = true,
                    message = "Регистрация успешна.",
                    token = token,
                    user = new { NewUser.Id, NewUser.Login, NewUser.Email, NewUser.Role }
                });
            }
            catch
            {
                return BadRequest(new { success = false, message = "Ошибка при регистрации. Попробуйте позже." });
            }


            //// было изначальо 
            //return Ok(new
            //{
            //    success = true,
            //    message = "Вход выполнен.",
            //    token = "ЗАГЛУШКА", //Генерация токена доступа - будет отдельная.
            //    user = NewUser
            //});
        }




        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] User CurrentUser)
        {
            //Проверки к логину и паролю (Пароль в еденичном экз).
            if (CurrentUser.Login == null && CurrentUser.Password == null)
            {
                return BadRequest(new { success = false, message = "Логин и пароль не заполнены." }); ;
            }

            if (CurrentUser.Login == null || CurrentUser.Password == null)
            {
                return BadRequest(new { success = false, message = "Логин или парольы не заполнены." }); ;
            }

            //Проверка на наличие CurrentUser в БД. (при наличии - мы сохраняем его в экз. класса USER)

            //Проверка на IsActive (Забанен ли аккаунт)
            //Проверка на пароль (сверка шифрованного пароля и пароля в БД)

            //Обновление поля LastLogin
            //Генерация TOKEN'а


            // ++ добавлено 1) проверка на наличие CurrentUser в БД
            var userFromDb = await UserData.GetUserByLoginAsync(CurrentUser.Login);

            if (userFromDb == null)
            {
                return BadRequest(new { success = false, message = "Пользователь с таким логином не найден." });
            }

            // ++ добавлено 2) проверка на IsActive (забанен ли аккаунт)
            if (!userFromDb.isAsctive)
            {
                return BadRequest(new { success = false, message = "Ваш аккаунт заблокирован. Обратитесь к администратору." });
            }

            // ++ добавлено 3) проверка на пароль (сверка шифрованного пароля и пароля в БД)
            string hashedInputPassword = HashPassword(CurrentUser.Password);

            if (hashedInputPassword != userFromDb.PasswordHash)
            {
                return BadRequest(new { success = false, message = "Неверный пароль." });
            }

            // ++ добавлено 4) обновление поля LastLogin
            await UserData.UpdateLastLoginAsync(userFromDb.Id);

            // ++ добавлено 5) генерация TOKEN'а
            string token = GenerateToken(userFromDb);

            // ++ добавлено 6) возвращаем успешный ответ
            return Ok(new
            {
                success = true,
                message = "Вход выполнен успешно.",
                token = token,
                user = new
                {
                    userFromDb.Id,
                    userFromDb.Login,
                    userFromDb.Email,
                    userFromDb.Role,
                    userFromDb.CreatedAt,
                    userFromDb.LastLogin
                }
            });



            //// было изначальо 
            //return Ok(new
            //{
            //    success = true,
            //    message = "Вход выполнен.",
            //    token = "ЗАГЛУШКА", //Генерация токена доступа - будет отдельная.
            //    user = CurrentUser
            //});
        }




        [HttpGet("check")]
        public async Task<IActionResult> CheckAuth([FromHeader] string status)
        {
            // проверка на наличие токена в заголовках
            var token = Request.Headers["Authorization"].ToString();

            if (string.IsNullOrEmpty(token))
            {
                return Unauthorized(new { success = false, message = "Требуется авторизация." });
            }

            try
            {                
                // для упрощения считаю, что если токен есть, то авторизация прошла
                if (status == "true")
                {
                    return Ok(new { success = true, message = "Авторизация прошла успешно" });
                }
                else
                {
                    return Unauthorized(new { success = false, message = "Доступ запрещен." });
                }
            }
            catch
            {
                return Unauthorized(new { success = false, message = "Недействительный токен." });
            }



            //// было изначальо 
            //if (status == "true")
            //{
            //    //Пускаем пользователя на главную страницу
            //}
            //else
            //{
            //    //Выбиваем ошибку доступа (можно расписать как отдельная HTML-оформленная страница)
            //    //Просто красивая картинка (без полей ввода или кнопок) Кастомная 404 страница.
            //}
            //return Ok(new { success = true, message = "Авторизация прошла успешно" });
        }
    }
}