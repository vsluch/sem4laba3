using System.Reflection;
using System.IO;
using MenuLibrary;
using AuthLibrary;


public class Programm
{
    static void Main()
    {
        try
        {
            Console.WriteLine("=== Загрузка пользователей ===");
            Authorization auth = new Authorization("users.txt");
            Console.WriteLine("Файл users.txt загружен.\n");


            var fieldInfo = typeof(Authorization).GetField("users", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var users = fieldInfo.GetValue(auth) as Dictionary<string, User>;

            if (users != null)
            {
                Console.WriteLine($"Всего пользователей: {users.Count}");
                foreach (var u in users)
                {
                    Console.WriteLine($"- Имя: {u.Key}, Пароль: {u.Value.Password}");
                    Console.WriteLine($"  Права: {u.Value.AccessRights.Count} записей");
                    foreach (var right in u.Value.AccessRights)
                    {
                        Console.WriteLine($"    {right.Key} -> {right.Value}");
                    }
                    Console.WriteLine();
                }
            }
            else
            {
                Console.WriteLine("Не удалось получить список пользователей.");
            }

            // Проверка аутентификации
            Console.WriteLine("=== Проверка аутентификации ===");
            var user = auth.Autentificate("Boss", "1234");
            if (user != null)
            {
                Console.WriteLine($"Успех: пользователь {user.Name} аутентифицирован.");
            }
            else
            {
                Console.WriteLine("Ошибка: пользователь Boss с паролем 1234 не найден.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Исключение: {ex.Message}");
            Console.WriteLine(ex.StackTrace);
        }

        Console.WriteLine("\nНажмите любую клавишу для выхода...");
        Console.ReadKey();

    }
}
