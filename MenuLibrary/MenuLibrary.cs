namespace MenuLibrary
{
    public class MenuItem
    {
        private int _level;
        public int Level { 
            get { return _level; }
            private set
            {
                if(value >= 0) { _level = value; }
                else { throw new ArgumentOutOfRangeException("Некорректное значение уровня в иерархии меню"); }
            }
        }
        public string Title { get; private set; }
        public string MethodName { get; private set; }
        public List<MenuItem> Children { get; set; }    // для подпунктов

        public MenuItem(int level, string title, string methodName)
        {
            Level = level;
            Title = title;
            MethodName = methodName;
            Children = new List<MenuItem>();
        }
    }


    public class Menu
    {
        public List<MenuItem> RootItems { get; private set; }   // корневые элементы (уровень иерархии 0)

        public Menu(string filename = "menu.txt")
        {
            RootItems = new List<MenuItem>();
            LoadMenu(filename);
        }


        public List<MenuItem> GetRootItems()
        {
            return RootItems;
        } 


        public void LoadMenu(string filename)
        {
            if (!File.Exists(filename))
            {
                throw new FileNotFoundException($"Файл меню {filename} не найден");
            }

            string[] lines = File.ReadAllLines(filename);
            Stack<MenuItem> stack = new Stack<MenuItem>();

            // Номер_уровня_в_иерархииПробелНазвание_пунктаПробелИмяМетода
            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                
                // Разбиение строки
                int firstSpace = line.IndexOf(' '); // до пробела идёт номер уровня
                if (firstSpace == -1)
                    throw new FormatException($"Некорректная строка в файле меню: {line}");

                string levelStr = line.Substring(0, firstSpace);
                if (!int.TryParse(levelStr, out int level))
                    throw new FormatException($"Неверный формат уровня: {levelStr}");

                // Проверка существования имени метода
                int lastSpace = line.LastIndexOf(' ');
                string methodName = null;
                string title;

                if (lastSpace > firstSpace) // т.е. есть минимум 1 пробел
                {
                    // Всё что после последнего пробела — имя метода
                    methodName = line.Substring(lastSpace + 1);
                    title = line.Substring(firstSpace + 1, lastSpace - firstSpace - 1);
                }
                else  // только название
                {
                    title = line.Substring(firstSpace + 1);
                }

                MenuItem item = new MenuItem(level, title, methodName);

                // Поиск родителя
                while (stack.Count > 0 && stack.Peek().Level >= level)
                    stack.Pop();

                if (stack.Count == 0)   // корневой пункт
                {
                    RootItems.Add(item);
                }
                else // дочерний
                {
                    stack.Peek().Children.Add(item);
                }

                stack.Push(item);
            }
        }
    }
}
