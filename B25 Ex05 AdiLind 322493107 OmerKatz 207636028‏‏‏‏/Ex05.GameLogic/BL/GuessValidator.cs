using System;
using Ex05.GameLogic.Enums;

namespace Ex05.GameLogic.BL
{
    public static class GuessValidator
    {
        public static bool IsValidNumberOfGuesses(int i_MaxGuesses)
        {
            return i_MaxGuesses >= GameConstants.k_MinGuessAttempts &&
                   i_MaxGuesses <= GameConstants.k_MaxGuessAttempts;
        }

        public static bool IsValidColorSequence(eGameColors[] i_Sequence)
        {
            bool isValid = true;

            if (i_Sequence == null || i_Sequence.Length != GameConstants.k_SequenceLength)
            {
                isValid = false;
            }
            else
            {
                isValid = !hasColorDuplicates(i_Sequence);
            }

            return isValid;
        }

        private static bool hasColorDuplicates(eGameColors[] i_Sequence)
        {
            bool[] usedColorsFlags = new bool[GameConstants.k_NumOfLegalColors];
            bool hasDuplicates = false;

            foreach (eGameColors color in i_Sequence)
            {
                int colorIndex = (int)color;
                if (colorIndex < 0 || colorIndex >= GameConstants.k_NumOfLegalColors)
                {
                    hasDuplicates = true;
                }

                if (usedColorsFlags[colorIndex])
                {
                    hasDuplicates = true;
                }

                usedColorsFlags[colorIndex] = true;
            }

            return hasDuplicates;
        }
    }
}