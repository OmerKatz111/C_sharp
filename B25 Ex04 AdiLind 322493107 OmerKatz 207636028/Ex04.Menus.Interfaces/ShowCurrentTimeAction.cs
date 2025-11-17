using System;

namespace Ex04.Menus.Interfaces
{
    public class ShowCurrentTimeAction : IMenuAction
    {
        public void Execute()
        {
            Console.WriteLine(string.Format("Current Time is {0:HH:mm}", DateTime.Now));
        }
    }
}