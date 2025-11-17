using Ex05.GameLogic.Enums;
using System;

namespace Ex05.GameLogic.BL
{
    public struct GuessResult
    {
        private readonly eGameColors[] r_Guess;
        private readonly eFeedbackType[] r_Feedback;

        public GuessResult(eGameColors[] i_Guess, eFeedbackType[] i_Feedback)
        {
            r_Guess = new eGameColors[i_Guess.Length];

            for (int index = 0; index < i_Guess.Length; index++)
            {
                r_Guess[index] = i_Guess[index];
            }

            r_Feedback = new eFeedbackType[i_Feedback.Length];
            for (int index = 0; index < i_Feedback.Length; index++)
            {
                r_Feedback[index] = i_Feedback[index];
            }
        }

        public eGameColors[] Guess 
        { 
            get
            {
                eGameColors[] guessToReturn = new eGameColors[r_Guess.Length];
                Array.Copy(r_Guess, guessToReturn, r_Guess.Length);
                return guessToReturn;
            }
        }

        public eFeedbackType[] Feedback
        {
            get
            {
                eFeedbackType[] feedbackToReturn = new eFeedbackType[r_Feedback.Length];
                Array.Copy(r_Feedback, feedbackToReturn, r_Feedback.Length);
                return feedbackToReturn;
            }
        }

        public int BullsCount
        {
            get { return r_Feedback.Count(feedback => feedback == eFeedbackType.Bull); }
        }

        public int HitsCount
        {
            get { return r_Feedback.Count(feedback => feedback == eFeedbackType.Hit); }
        }
        public bool IsPerfectGuess()
        {
            return BullsCount == r_Guess.Length;
        }
    }
}