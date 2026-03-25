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
            Menu menu = new Menu("menu.txt");
            List<MenuItem> items = menu.GetRootItems();
            foreach (MenuItem item in items)
            {
                Console.WriteLine(item.Title);
                foreach (MenuItem pod in item.Children)
                {
                    Console.WriteLine($"* {pod.Title}");
                }
            }

            Console.WriteLine();
            Console.WriteLine();
            Authorization auth = new Authorization();
            
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.WriteLine(ex.Message);
        }
        catch (FileNotFoundException ex)
        {
            Console.WriteLine(ex.Message);
        }
        catch (FormatException ex)
        {
            Console.WriteLine(ex.Message);
        }



    }
}
