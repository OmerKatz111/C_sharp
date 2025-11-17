using Ex05.GameLogic.Enums;

namespace Ex05.GameLogic.BL
{
    public static class GameEngine
    {
        private static readonly Random sr_Random = new Random();

        internal static eGameColors[] GenerateRandomSequence()
        {
            eGameColors[] sequence = new eGameColors[GameConstants.k_SequenceLength];
            bool[] usedColorsFlags = new bool[GameConstants.k_NumOfLegalColors];

            for (int i = 0; i < GameConstants.k_SequenceLength; i++)
            {
                int randomColorIndex = sr_Random.Next(GameConstants.k_NumOfLegalColors);
                while (usedColorsFlags[randomColorIndex])
                {
                    randomColorIndex = sr_Random.Next(GameConstants.k_NumOfLegalColors);
                }

                usedColorsFlags[randomColorIndex] = true;
                sequence[i] = (eGameColors) randomColorIndex;
            }

            return sequence;
        }

        public static GuessResult EvaluateGuess(eGameColors[] i_GuessInput, eGameColors[] i_Secret)
        {
            eFeedbackType[] bullAndHitFeedback = new eFeedbackType[GameConstants.k_SequenceLength];
            bool[] guessUsedFlags = new bool[GameConstants.k_SequenceLength];
            bool[] secretLetterUsageFlags = new bool[GameConstants.k_SequenceLength];

            for (int i = 0; i < bullAndHitFeedback.Length; i++)
            {
                bullAndHitFeedback[i] = eFeedbackType.Miss;
            }

            for (int i = 0; i < GameConstants.k_SequenceLength; i++)
            {
                if (i_GuessInput[i] == i_Secret[i])
                {
                    guessUsedFlags[i] = true;
                    secretLetterUsageFlags[i] = true;
                    bullAndHitFeedback[i] = eFeedbackType.Bull;
                }
            }

            for (int i = 0; i < GameConstants.k_SequenceLength; i++)
            {
                if (!guessUsedFlags[i])
                {
                    for (int j = 0; j < GameConstants.k_SequenceLength; j++)
                    {
                        if (!secretLetterUsageFlags[j] && i_Secret[j] == i_GuessInput[i])
                        {
                            secretLetterUsageFlags[j] = true;
                            bullAndHitFeedback[i] = eFeedbackType.Hit;
                            break;
                        }
                    }
                }
            }

            return new GuessResult(i_GuessInput, bullAndHitFeedback);
        }
    }
}