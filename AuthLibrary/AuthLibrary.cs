namespace AuthLibrary
{
    public class User
    {
        public string Name { get; private set; }
        public string Password { get; private set; }
        public Dictionary<string, int> AccessRights { get; set; }  // название пункта - статус пункта

        public User(string name, string password)
        {
            Name = name;
            Password = password;
            AccessRights = new Dictionary<string, int>();
        }


        public int GetStatus(string item_name)
        {
            if (AccessRights.TryGetValue(item_name, out int status))
            {
                return status;
            }
            return 0;
        }
    }


    public class Authorization
    {
        private readonly string users_filename;
        private Dictionary<string, User> users;  // имя пользователя - пользователь

        public Authorization(string users_filename = "users.txt")
        {
            this.users_filename = users_filename;
            users = new Dictionary<string, User>();
            LoadUsers();
        }


        public void LoadUsers()
        {
            if (!File.Exists(users_filename))
            {
                throw new FileNotFoundException($"Файл {users_filename} не найден");
            }

            string[] lines = File.ReadAllLines(users_filename);
            if (lines[0][0] != '#')
            {
                throw new FormatException($"Некорректный файл {users_filename}");
            }

            User current_user = new User(null, null);
            foreach(string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                if (line[0] == '#') // #Имя_пользователяПробелПароль
                {
                    if(current_user.Name != null && current_user.Password != null)
                    {
                        users.Add(current_user.Name, current_user);
                    }
                    current_user = new User(null, null);

                    int firstSpace = line.IndexOf(' ');
                    int lastSpace = line.LastIndexOf(' ');

                    string cur_name = null;
                    string cur_passwd = null;

                    if(firstSpace != -1 && lastSpace != -1 && firstSpace == lastSpace) // должен быть всего 1 пробел
                    {
                        cur_name = line.Substring(1, firstSpace - 1).Trim();    // трим удаляет пробелы, тыбуляции, переводы строк
                        cur_passwd = line.Substring(firstSpace + 1).Trim();
                    }
                    else
                        throw new FormatException($"Некорректная строка в файле {users_filename}: {line}");

                    if (!string.IsNullOrWhiteSpace(cur_name) && !string.IsNullOrWhiteSpace(cur_passwd))
                        current_user = new User(cur_name, cur_passwd);
                }
                else   // Название_пунктаПробелСтатус_пункта_для этого пользователя
                {
                    if (current_user.Name == null || current_user.Password == null)
                        throw new FormatException($"Некорректный файл {users_filename}");

                    int lastSpace = line.LastIndexOf(' ');

                    if (lastSpace == -1)
                        throw new FormatException($"Некорректная строка в файле {users_filename}: {line}");

                    string item_name = line.Substring(0, lastSpace).Trim();
                    int item_status = 0;
                    string item_status_str = line.Substring(lastSpace + 1).Trim();
                    if(!int.TryParse(item_status_str, out item_status))
                        throw new FormatException($"Некорректная строка в файле {users_filename}: {line}");
                    if (item_status != 1 && item_status != 2)   // по умолчанию 0 (виден и доступен)
                        item_status = 0;

                    if(string.IsNullOrWhiteSpace(item_name))
                        throw new FormatException($"Некорректная строка в файле {users_filename}: {line}");
                    current_user.AccessRights.Add(item_name, item_status);
                }
            }

            if(current_user.Name != null && current_user.Password != null)  // добавление последнего в список
            {
                users.Add(current_user.Name, current_user);
            }
        }

        // проверка именяи пользователя и пароля
        public User Autentificate(string username, string password)
        {
            foreach(User user in users.Values)
            {
                if (user.Name == username && user.Password == password)
                    return user;
            }
            return null;
        }
    }
}
