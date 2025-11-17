using System;
using System.Text;
using Ex01_02;

namespace Ex01_03
{
    public class Program
    {
        private const int k_MinHeight = 4;
        private const int k_MaxHeight = 15;

        public static void Main()
        {
            bool keepRunningApplication = true;
            while (keepRunningApplication)
            {
                keepRunningApplication = runApplication();
            }
        }

        private static bool runApplication()
        {
            Console.WriteLine("Please enter the height of the tree (4-15): ");
            string heightInput = Console.ReadLine();
            int treeHeight = 0;
            bool convertSuccesful = int.TryParse(heightInput, out treeHeight);
            if (convertSuccesful && treeHeight >= k_MinHeight && treeHeight <= k_MaxHeight)
            {
                Ex01_02.Program.PrintNumberTree(treeHeight);
                return false;
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter a number between 4 and 15.");
            }
            return true;
        }
    }
}