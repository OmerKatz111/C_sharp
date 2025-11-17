using System;

namespace Ex04.Menus.Interfaces
{
    public class ShowCurrentDateAction : IMenuAction
    {
        public void Execute()
        {
            Console.WriteLine(string.Format("Current Date is {0:dd/MM/yyyy}", DateTime.Now));
        }
    }
}