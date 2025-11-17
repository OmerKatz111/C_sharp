using System;

namespace Ex04.Menus.Interfaces
{
    public class CountLowercaseAction : IMenuAction
    {
        public void Execute()
        {
            Console.WriteLine("Enter a text:");
            string userInputText = Console.ReadLine();
            int numOfLowerCase = countLowercaseChars(userInputText);
            Console.WriteLine(string.Format("There are {0} lowercase letters in the text you wrote.", numOfLowerCase));
        }

        private int countLowercaseChars(string i_Text)
        {
            int lowercaseCount = 0;
            foreach (char c in i_Text)
            {
                if (char.IsLetter(c) && char.IsLower(c))
                {
                    lowercaseCount++;
                }
            }

            return lowercaseCount;
        }
    }
}