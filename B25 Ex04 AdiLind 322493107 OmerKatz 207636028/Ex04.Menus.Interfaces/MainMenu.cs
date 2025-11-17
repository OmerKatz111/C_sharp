using System;
using System.Collections.Generic;

namespace Ex04.Menus.Interfaces
{
    public class MainMenu
    {
        private readonly MenuItem m_MainMenuItem;

        public MainMenu(string i_Title)
        {
            if (string.IsNullOrWhiteSpace(i_Title))
            {
                throw new ArgumentException("Title cannot be null or empty.", nameof(i_Title));
            }

            m_MainMenuItem = new MenuItem(i_Title);
        }

        public void AddSubItem(MenuItem i_Item)
        {
            m_MainMenuItem.AddSubMenuItem(i_Item);
        }

        public void Show()
        {
            showMenuRecursive(m_MainMenuItem, i_IsRoot: true);
        }

        private void showMenuRecursive(MenuItem i_CurrentItem, bool i_IsRoot)
        {
            while (true)
            {
                Console.WriteLine(string.Format("** {0} **", i_CurrentItem.Title));
                Console.WriteLine(new string('-', i_CurrentItem.Title.Length + 6));

                List<MenuItem> items = i_CurrentItem.SubMenuItems;

                for (int i = 0; i < items.Count; i++)
                {
                    Console.WriteLine(string.Format("{0}. {1}", i + 1, items[i].Title));
                }

                Console.WriteLine(string.Format("0. {0}", i_IsRoot ? "Exit" : "Back"));
                Console.Write(string.Format("Please enter your choice (1-{0} or 0 to {1}): ", items.Count, i_IsRoot ? "exit" : "go back"));

                string userInputText = Console.ReadLine();
                int userChoice;

                if (!int.TryParse(userInputText, out userChoice) || userChoice < 0 || userChoice > items.Count)
                {
                    Console.WriteLine("Invalid choice. Press Enter to choose again...");
                    Console.ReadLine();
                    Console.Write(Environment.NewLine);
                    continue;
                }

                if (userChoice == 0)
                {
                    Console.Clear();
                    break;
                }

                MenuItem selectedItem = items[userChoice - 1];

                if (selectedItem.IsLeaf)
                {
                    selectedItem.Activate();
                    Console.Write(Environment.NewLine);
                    continue;
                }
                else
                {
                    Console.Clear();
                    showMenuRecursive(selectedItem, false);
                }
            }
        }
    }
}