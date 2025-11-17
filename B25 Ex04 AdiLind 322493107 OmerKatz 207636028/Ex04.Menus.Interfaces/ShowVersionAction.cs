using System;

namespace Ex04.Menus.Interfaces
{
    public class ShowVersionAction : IMenuAction
    {
        private const string k_AppVersion = "25.2.4.4480";
        public void Execute()
        {
            Console.WriteLine(string.Format("App Version: {0}", k_AppVersion));
        }
    }
}