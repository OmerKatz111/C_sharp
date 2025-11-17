using System;
using System.Text;

namespace Ex01_05
{
    public class Program
    {
        private const int k_ValidStringLength = 8;
        public static void Main()
        {
            string inputString = GetValidInput(k_ValidStringLength);
            countDigitsSmallerThanLeftmost(inputString);
            countDigitsDivisibleByThree(inputString);
            calculateMinMaxDifference(inputString);
            findMostFrequentDigit(inputString);

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }

        private static void findMostFrequentDigit(string i_inputString)
        {
            char mostFrequentChar = i_inputString[0];
            int maxCount = 1;
            for (int i = 0; i < i_inputString.Length; i++)
            {
                char currentChar = i_inputString[i];
                int count = 1;
                for (int j = i + 1; j < i_inputString.Length; j++)
                {
                    if (currentChar == i_inputString[j])
                    {
                        count++;
                    }
                }
                if (count > maxCount)
                {
                    maxCount = count;
                    mostFrequentChar = currentChar;
                }
            }
            Console.WriteLine(string.Format("The most frequent digit is: {0} and it appears {1} times.", mostFrequentChar, maxCount));
        }

        private static void calculateMinMaxDifference(string i_inputString)
        {
            char minChar = i_inputString[0];
            char maxChar = i_inputString[0];
            for (int i = 1; i < i_inputString.Length; i++)
            {
                char currentChar = i_inputString[i];
                if (currentChar < minChar)
                {
                    minChar = currentChar;
                }
                if (currentChar > maxChar)
                {
                    maxChar = currentChar;
                }
            }
            int minDigit = int.Parse(minChar.ToString());
            int maxDigit = int.Parse(maxChar.ToString());
            int difference = maxDigit - minDigit;
            Console.WriteLine(string.Format("The difference between max to min digits is {0} - {1} = {2}",maxDigit, minDigit, difference));
        }

        private static void countDigitsSmallerThanLeftmost(string i_inputString)
        {
            char leftmostChar = i_inputString[0];
            int countSmallerThanLeftmost = 0;
            StringBuilder toPrint = new StringBuilder("The digits that are smaller than the leftmost digit are: ");
            bool hasSmaller = false;

            for (int i = 1; i < i_inputString.Length; i++)
            {
                char currentChar = i_inputString[i];
                if (currentChar < leftmostChar)
                {
                    countSmallerThanLeftmost++;
                    toPrint.Append(currentChar + ", ");
                    hasSmaller = true;
                }
            }

            if (!hasSmaller)
            {
                toPrint.Append("None");
            }
            else
            {
                toPrint.Remove(toPrint.Length - 2, 2);
            }
            toPrint.Append(". In Total " + countSmallerThanLeftmost);
            Console.WriteLine(toPrint.ToString());
        }

        private static void countDigitsDivisibleByThree(string i_inputString)
        {
            int countDivingBy3 = 0;
            StringBuilder toPrint = new StringBuilder("The digits that are divisible by 3 are: ");
            bool hasDivingBy3 = false;
            for(int i=0;  i<i_inputString.Length; i++) 
            {
                char currentChar = i_inputString[i];
                    int digit = int.Parse(currentChar.ToString());
                if (digit % 3 == 0)
                {
                    hasDivingBy3 = true;
                    countDivingBy3++;
                    toPrint.Append(currentChar + ", ");
                }
            }

            if (!hasDivingBy3)
            {
                toPrint.Append("None");
            }
            else
            {
                toPrint.Remove(toPrint.Length - 2, 2);
            }

            toPrint.Append(". In Total " + countDivingBy3);
            Console.WriteLine(toPrint.ToString());
        }

        private static string GetValidInput(int i_ValidStringLength)
        {
            Console.WriteLine(string.Format("Please enter a number with {0} chars: ", i_ValidStringLength));
            string inputString = Console.ReadLine();
            bool isValid = true;
            bool isNumber = int.TryParse(inputString, out int number);
            if (inputString.Length != i_ValidStringLength || !isNumber)
            {
                isValid = false;
            }
            while (!isValid)
            {
                Console.WriteLine(string.Format("Invalid input. Please enter a number with exactly {0} digits.", i_ValidStringLength));
                inputString = Console.ReadLine();
                isNumber = int.TryParse(inputString, out number);
                isValid = (inputString.Length == i_ValidStringLength && isNumber);
            }
            return inputString;
        }
    }
}