using System;
using System.Collections.Generic;

namespace Ex04.Menus.Events
{
    public class MainMenu
    {
        private readonly MenuItem m_MainMenuItem;
        private const int k_ExitKey = 0;

        public MainMenu(string i_Title)
        {
            if (string.IsNullOrWhiteSpace(i_Title))
            {
                throw new ArgumentException("Title cannot be null or empty.", i_Title);
            }

            m_MainMenuItem = new MenuItem(i_Title);
        }

        public void AddMenuItem(MenuItem i_Item)
        {
            m_MainMenuItem.AddSubMenuItem(i_Item);
        }

        public void Show()
        {
            showMenuRecursive(m_MainMenuItem, true);
        }

        private void showMenuRecursive(MenuItem i_CurrentMenuItem, bool i_IsRoot)
        {
            bool exitMenu = false;
            bool clearScreen = true;

            while (!exitMenu)
            {
                if(clearScreen)
                {
                    Console.Clear();
                }

                displayMenuHeader(i_CurrentMenuItem.Title);
                displayMenuItems(i_CurrentMenuItem.SubMenuItems);
                displayExitOption(i_IsRoot);
                int userChoice = getUserChoice(i_CurrentMenuItem.SubMenuItems.Count);

                if (userChoice == k_ExitKey)
                {
                    exitMenu = true;
                }
                else
                {
                    MenuItem selectedItem = i_CurrentMenuItem.SubMenuItems[userChoice - 1];

                    if (selectedItem.IsLeaf)
                    {
                        selectedItem.Activate();
                        clearScreen = false;
                    }
                    else
                    {
                        clearScreen = true;
                        showMenuRecursive(selectedItem, false);
                    }
                }
            }

            if(!i_IsRoot)
            {
                Console.Clear();
            }
        }

        private void displayMenuHeader(string i_Title)
        {
            string header = string.Format("** {0} **", i_Title);
            Console.WriteLine(header);
            Console.WriteLine(new string('-', header.Length));
        }

        private void displayMenuItems(List<MenuItem> i_MenuItems)
        {
            for (int i = 0; i < i_MenuItems.Count; i++)
            {
                Console.WriteLine(string.Format("{0}. {1}", i + 1, i_MenuItems[i].Title));
            }
        }

        private void displayExitOption(bool i_IsRoot)
        {
            Console.WriteLine(string.Format("0. {0}", i_IsRoot ? "Exit" : "Back"));
        }

        private int getUserChoice(int i_MaxOption)
        {
            int userChoice = -1;
            bool validInput = false;

            while (!validInput)
            {
                Console.Write(string.Format("Please enter your choice (1-{0} or 0): ", i_MaxOption));
                string userInput = Console.ReadLine();

                if (int.TryParse(userInput, out userChoice) &&
                    userChoice >= k_ExitKey && userChoice <= i_MaxOption && userChoice != -1)
                {
                    validInput = true;
                }
                else
                {
                    Console.WriteLine("Invalid choice. Please try again.");
                }
            }
            
            return userChoice;
        }
    }
}