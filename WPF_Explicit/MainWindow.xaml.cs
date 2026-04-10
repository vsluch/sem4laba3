using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using MessageBox = System.Windows.MessageBox;

namespace WPF_Explicit
{
    public partial class MainWindow : Window
    {
        private object _currentUser;

        public MainWindow(object user)
        {
            InitializeComponent();
            _currentUser = user;
            BuildMenu();
        }

        private void BuildMenu()
        {
            try
            {
                object menu = Dll_Loader.CreateMenu();
                var rootItems = Dll_Loader.GetRootItems(menu);

                foreach (var item in rootItems)
                {
                    var menuItem = new MenuItem();
                    menuItem.Header = Dll_Loader.GetMenuItemTitle(item);
                    string methodName = Dll_Loader.GetMenuItemMethodName(item);

                    if (!string.IsNullOrEmpty(methodName))
                    {
                        menuItem.Click += (s, e) => ShowMessage(Dll_Loader.GetMenuItemTitle(item));
                    }

                    AddSubItems(menuItem, Dll_Loader.GetMenuItemChildren(item));
                    ApplyRights(menuItem, Dll_Loader.GetMenuItemTitle(item));

                    MainMenu.Items.Add(menuItem);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при построении меню: {ex.Message}");
            }
        }

        private void AddSubItems(MenuItem parent, IEnumerable<object> children)
        {
            if (children == null) return;

            foreach (var child in children)
            {
                var subItem = new MenuItem();
                subItem.Header = Dll_Loader.GetMenuItemTitle(child);
                string methodName = Dll_Loader.GetMenuItemMethodName(child);

                if (!string.IsNullOrEmpty(methodName))
                {
                    subItem.Click += (s, e) => ShowMessage(Dll_Loader.GetMenuItemTitle(child));
                }

                AddSubItems(subItem, Dll_Loader.GetMenuItemChildren(child));
                parent.Items.Add(subItem);
            }
        }

        private void ApplyRights(MenuItem menuItem, string itemTitle)
        {
            int status = Dll_Loader.GetUserStatus(_currentUser, itemTitle);

            switch (status)
            {
                case 0:
                    menuItem.Visibility = Visibility.Visible;
                    menuItem.IsEnabled = true;
                    break;
                case 1:
                    menuItem.Visibility = Visibility.Visible;
                    menuItem.IsEnabled = false;
                    break;
                case 2:
                    menuItem.Visibility = Visibility.Collapsed;
                    break;
            }

            foreach (var child in menuItem.Items)
            {
                if (child is MenuItem childItem)
                {
                    string childTitle = childItem.Header.ToString();
                    ApplyRights(childItem, childTitle);
                }
            }
        }

        private void ShowMessage(string itemTitle)
        {
            txtStatus.Text = $"Выбран пункт: {itemTitle}";
        }

        private void Window_Loaded(object sender, RoutedEventArgs e) { }
    }
}