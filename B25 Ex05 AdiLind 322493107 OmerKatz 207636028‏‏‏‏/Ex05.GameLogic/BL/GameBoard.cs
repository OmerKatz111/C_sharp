using Ex05.GameLogic.Enums;
using System;

namespace Ex05.GameLogic.BL
{
    public class GameBoard
    {
        private readonly eGameColors[] r_ComputerChoice;
        private readonly GuessResult[] r_GuessHistory;
        private readonly int r_MaxGuesses;
        private int m_CurrentGuessIndex;
        private bool m_IsWon;

        public GameBoard(int i_MaxGuesses)
        {
            r_MaxGuesses = i_MaxGuesses;
            r_GuessHistory = new GuessResult[i_MaxGuesses];
            r_ComputerChoice = GameEngine.GenerateRandomSequence();
            m_CurrentGuessIndex = 0;
            m_IsWon = false;
        }

        public int MaxGuesses
        {
            get { return r_MaxGuesses; }
        }

        public bool IsGameOver
        {
            get { return m_IsWon || m_CurrentGuessIndex >= r_MaxGuesses; }
        }

        public bool IsWon
        {
            get { return m_IsWon; }
        }

        public eGameColors[] RevealSecret()
        {
            eGameColors[] secretToReturn = new eGameColors[r_ComputerChoice.Length];
            Array.Copy(r_ComputerChoice, secretToReturn, r_ComputerChoice.Length);
            return IsGameOver ? secretToReturn : null;

        }

        public GuessResult GetGuessResult(int i_Index)
        {
            if (i_Index < 0 || i_Index >= m_CurrentGuessIndex)
            {
                throw new ArgumentOutOfRangeException("i_Index");
            }

            return r_GuessHistory[i_Index];
        }

        public int NumberOfGuesses
        {
            get { return m_CurrentGuessIndex; }
        }

        public bool MakeGuess(eGameColors[] i_Guess)
        {
            bool guessAccepted = false;

            if (IsGameOver || !GuessValidator.IsValidColorSequence(i_Guess))
            {
                guessAccepted = false;
            }
            else
            {
                GuessResult result = GameEngine.EvaluateGuess(i_Guess, r_ComputerChoice);
                r_GuessHistory[m_CurrentGuessIndex] = result;
                m_CurrentGuessIndex++;

                if (result.IsPerfectGuess())
                {
                    m_IsWon = true;
                }

                guessAccepted = true;
            }

            return guessAccepted;
        }
    }
}