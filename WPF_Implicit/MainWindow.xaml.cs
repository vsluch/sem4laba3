using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using MenuLibrary;
using AuthLibrary;
using MessageBox = System.Windows.MessageBox;

namespace WPF_Implicit
{
    public partial class MainWindow : Window
    {
        private User _currentUser;

        public MainWindow(User user)
        {
            InitializeComponent();
            _currentUser = user;
            BuildMenu();
        }

        private void BuildMenu()
        {
            try
            {
                MenuLibrary.Menu menu = new MenuLibrary.Menu();
                List<MenuLibrary.MenuItem> rootItems = menu.GetRootItems();

                foreach (var item in rootItems)
                {
                    var menuItem = new System.Windows.Controls.MenuItem();
                    menuItem.Header = item.Title;

                    if (!string.IsNullOrEmpty(item.MethodName))
                    {
                        menuItem.Click += (s, e) => ShowMessage(item.Title);
                    }

                    AddSubItems(menuItem, item.Children);
                    ApplyRights(menuItem, item.Title);

                    MainMenu.Items.Add(menuItem);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при построении меню: {ex.Message}");
            }
        }

        private void AddSubItems(System.Windows.Controls.MenuItem parent, List<MenuLibrary.MenuItem> children)
        {
            if (children == null || children.Count == 0) return;

            foreach (var child in children)
            {
                var subItem = new System.Windows.Controls.MenuItem();
                subItem.Header = child.Title;

                if (!string.IsNullOrEmpty(child.MethodName))
                {
                    subItem.Click += (s, e) => ShowMessage(child.Title);
                }

                AddSubItems(subItem, child.Children);
                parent.Items.Add(subItem);
            }
        }

        private void ApplyRights(System.Windows.Controls.MenuItem menuItem, string itemTitle)
        {
            int status = _currentUser.GetStatus(itemTitle);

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
                if (child is System.Windows.Controls.MenuItem childItem)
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