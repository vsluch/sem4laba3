using System;
using System.Collections.Generic;
using System.Reflection;

namespace WPF_Explicit
{
    public static class Dll_Loader
    {
        private static Assembly _authAssembly;
        private static Assembly _menuAssembly;

        public static void LoadDlls()
        {
            _authAssembly = Assembly.LoadFrom("AuthLibrary.dll");
            _menuAssembly = Assembly.LoadFrom("MenuLibrary.dll");
        }

        
        // AuthLibrary
        public static object CreateAuthorization(string filename = "users.txt")
        {
            Type type = _authAssembly.GetType("AuthLibrary.Authorization");
            return Activator.CreateInstance(type, filename);
        }

        public static object Authenticate(object authorization, string username, string password)
        {
            Type type = _authAssembly.GetType("AuthLibrary.Authorization");
            MethodInfo method = type.GetMethod("Autentificate");
            return method.Invoke(authorization, new object[] { username, password });
        }

        public static int GetUserStatus(object user, string itemName)
        {
            Type userType = _authAssembly.GetType("AuthLibrary.User");
            MethodInfo method = userType.GetMethod("GetStatus");
            return (int)method.Invoke(user, new object[] { itemName });
        }

        public static string GetUserName(object user)
        {
            Type userType = _authAssembly.GetType("AuthLibrary.User");
            PropertyInfo prop = userType.GetProperty("Name");
            return (string)prop.GetValue(user);
        }



        // MenuLibrary
        public static object CreateMenu(string filename = "menu.txt")
        {
            Type type = _menuAssembly.GetType("MenuLibrary.Menu");
            return Activator.CreateInstance(type, filename);
        }

        public static IEnumerable<object> GetRootItems(object menu)
        {
            Type type = _menuAssembly.GetType("MenuLibrary.Menu");
            MethodInfo method = type.GetMethod("GetRootItems");
            return (IEnumerable<object>)method.Invoke(menu, null);
        }

        public static string GetMenuItemTitle(object menuItem)
        {
            Type type = _menuAssembly.GetType("MenuLibrary.MenuItem");
            PropertyInfo prop = type.GetProperty("Title");
            return (string)prop.GetValue(menuItem);
        }

        public static string GetMenuItemMethodName(object menuItem)
        {
            Type type = _menuAssembly.GetType("MenuLibrary.MenuItem");
            PropertyInfo prop = type.GetProperty("MethodName");
            return (string)prop.GetValue(menuItem);
        }

        public static IEnumerable<object> GetMenuItemChildren(object menuItem)
        {
            Type type = _menuAssembly.GetType("MenuLibrary.MenuItem");
            PropertyInfo prop = type.GetProperty("Children");
            return (IEnumerable<object>)prop.GetValue(menuItem);
        }
    }
}
