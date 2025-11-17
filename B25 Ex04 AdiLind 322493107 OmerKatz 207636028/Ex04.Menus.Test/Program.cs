using System;
using Interfaces = Ex04.Menus.Interfaces;
using Events = Ex04.Menus.Events;

namespace Ex04.Menus.Test
{
    public class Program
    {
        public static void Main()
        {
            runEventsMenu();
            Console.Clear();
            runInterfaceMenu();
        }

        private static void runInterfaceMenu()
        {
            Interfaces.MainMenu mainMenu = new Interfaces.MainMenu("Interfaces Main Menu");
            Interfaces.MenuItem lettersAndVersionMenu = createInterfaceLettersAndVersionMenu();
            Interfaces.MenuItem dateTimeMenu = createInterfaceDateTimeMenu();

            mainMenu.AddSubItem(lettersAndVersionMenu);
            mainMenu.AddSubItem(dateTimeMenu);
            mainMenu.Show();
        }

        private static void runEventsMenu()
        {
            Events.MainMenu eventMenu = new Events.MainMenu("Delegates Main Menu");
            Events.MenuItem lettersAndVersionMenu = createEventsLettersAndVersionMenu();
            Events.MenuItem dateTimeMenu = createEventsDateTimeMenu();

            eventMenu.AddMenuItem(lettersAndVersionMenu);
            eventMenu.AddMenuItem(dateTimeMenu);
            eventMenu.Show();
        }

        private static Interfaces.MenuItem createInterfaceLettersAndVersionMenu()
        {
            Interfaces.MenuItem menu = new Interfaces.MenuItem("Letters and Version");
            menu.AddSubMenuItem(new Interfaces.MenuItem("Show Version", new Interfaces.ShowVersionAction()));
            menu.AddSubMenuItem(new Interfaces.MenuItem("Count Lowercase Letters", new Interfaces.CountLowercaseAction()));

            return menu;
        }

        private static Interfaces.MenuItem createInterfaceDateTimeMenu()
        {
            Interfaces.MenuItem menu = new Interfaces.MenuItem("Show Current Date/Time");
            menu.AddSubMenuItem(new Interfaces.MenuItem("Show Current Date", new Interfaces.ShowCurrentDateAction()));
            menu.AddSubMenuItem(new Interfaces.MenuItem("Show Current Time", new Interfaces.ShowCurrentTimeAction()));

            return menu;
        }

        private static Events.MenuItem createEventsDateTimeMenu() 
        {
            Events.MenuItem menu = new Events.MenuItem("Show Current Date/Time");
            Events.MenuItem showDate = new Events.MenuItem("Show Current Date");
            showDate.ItemSelected += showDate_Selected;
            Events.MenuItem showTime = new Events.MenuItem("Show Current Time");
            showTime.ItemSelected += showTime_Selected;
            menu.AddSubMenuItem(showDate);
            menu.AddSubMenuItem(showTime);

            return menu;
        }

        private static Events.MenuItem createEventsLettersAndVersionMenu() 
        {
            Events.MenuItem menu = new Events.MenuItem("Letters and Version");
            Events.MenuItem showVersion = new Events.MenuItem("Show Version");
            showVersion.ItemSelected += showVersion_Selected;
            Events.MenuItem countLowercase = new Events.MenuItem("Count Lowercase Letters");
            countLowercase.ItemSelected += countLowercase_Selected;
            menu.AddSubMenuItem(showVersion);
            menu.AddSubMenuItem(countLowercase);

            return menu;
        }

        private static void showVersion_Selected()
        {
            Events.MenuActions.ShowVersion();
        }

        private static void countLowercase_Selected()
        {
            Events.MenuActions.CountLowercaseLetters();
        }

        private static void showDate_Selected()
        {
            Events.MenuActions.ShowCurrentDate();
        }

        private static void showTime_Selected()
        {
            Events.MenuActions.ShowCurrentTime();
        }
    }
}