using System;
using System.Text;

namespace Ex01_02
{
    public class Program
    {
        private const int k_DefaultTreeHeight = 7;
        private const int k_DefaultTrunkHeight = 2;

        public static void Main()
        {
            PrintNumberTree();
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }

        public static void PrintNumberTree()
        {
            PrintNumberTree(k_DefaultTreeHeight);
        }

        public static void PrintNumberTree(int i_treeHeight)
        {
            int crownHeight = i_treeHeight - k_DefaultTrunkHeight;
            int trunkHeight = k_DefaultTrunkHeight;
            int maxWidth = calculateMaxWidth(crownHeight);

            printTreeCrownRecursive(0, 1, crownHeight, maxWidth);
            printTreeTrunkRecursive(0, trunkHeight, crownHeight,  maxWidth);
        }
        private static int calculateMaxWidth(int i_crownHeight)
        {
            int maxNumbersInRow = 0;
            for (int i = 0; i < i_crownHeight; i++)
            {
                int numbersInRow = calculateNumbersInRow(i);
                if (numbersInRow > maxNumbersInRow)
                {
                    maxNumbersInRow = numbersInRow;
                }
            }

            return (maxNumbersInRow * 2 - 1);
        }

        private static void printTreeCrownRecursive(int i_currentRow, int i_startNumber, int i_crownHeight, int i_maxWidth)
        {
            if (i_currentRow >= i_crownHeight)
            {
                return;
            }

            char rowLetter = getRowLetterByNumber(i_currentRow);
            int numbersInRow = calculateNumbersInRow(i_currentRow);
            StringBuilder rowStringBuilder = new StringBuilder();
            rowStringBuilder.Append(rowLetter);
            int rowWidth = numbersInRow * 2 - 1;
            int spacesNeeded = (i_maxWidth - rowWidth + 2) / 2;
            rowStringBuilder.Append(' ', spacesNeeded);
            int nextStartNumber = AppendNumbersRecursive(rowStringBuilder, i_startNumber, 0, numbersInRow);
            Console.WriteLine(rowStringBuilder.ToString().TrimEnd());
            printTreeCrownRecursive(i_currentRow + 1, nextStartNumber, i_crownHeight, i_maxWidth);
        }

        private static char getRowLetterByNumber(int i_row)
        {
            return (char)('A' + i_row);
        }

        private static int AppendNumbersRecursive(StringBuilder io_stringBuilder, int i_currentNumber, int i_count, int i_total)
        {
            if (i_count >= i_total)
            {
                return i_currentNumber;
            }

            io_stringBuilder.Append(i_currentNumber);
            if (i_count < i_total - 1)
            {
                io_stringBuilder.Append(" ");
            }

            int nextNumber = (i_currentNumber == 9) ? 1 : i_currentNumber + 1;

            return AppendNumbersRecursive(io_stringBuilder, nextNumber, i_count + 1, i_total);
        }
        private static int getNumberInTrunk(int i_crownHeight)
        {
            int currentNumber = 1;

            for (int row = 0; row < i_crownHeight; row++)
            {
                int numbersInRow = calculateNumbersInRow(row);
                for (int i = 0; i < numbersInRow; i++)
                {
                    currentNumber = (currentNumber == 9) ? 1 : currentNumber + 1;
                }
            }

            return (currentNumber == 9) ? 1 : currentNumber;
        }


        private static void printTreeTrunkRecursive(int i_currentTrunkRow, int i_trunkHeight, int i_crownHeight, int i_maxWidth)
        {
            if (i_currentTrunkRow >= i_trunkHeight)
            {
                return;
            }

            char rowLetter = getRowLetterByNumber(i_crownHeight + i_currentTrunkRow);
            StringBuilder rowStringBuilder = new StringBuilder();
            rowStringBuilder.Append(rowLetter);
            int trunkWidth = 3;
            int spacesNeeded = (i_maxWidth - trunkWidth + 2) / 2;
            int numberInTrunk = getNumberInTrunk(i_crownHeight);
            rowStringBuilder.Append(' ', spacesNeeded);
            rowStringBuilder.Append(string.Format("|{0}|", numberInTrunk));
            Console.WriteLine(rowStringBuilder.ToString());
            printTreeTrunkRecursive(i_currentTrunkRow + 1, i_trunkHeight, i_crownHeight, i_maxWidth);
        }

        private static int calculateNumbersInRow(int i_row)
        {
            if (i_row <= 2)
            {
                return i_row * 2 + 1;
            }
            else
            {
                return 7 + (i_row - 3) * 2;
            }
        }
    }
}