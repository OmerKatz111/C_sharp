using System;
using Ex02.GameLogic;
using Ex02.ConsoleUtils;

namespace Ex02.ConsoleUI
{
    public class ConsoleGameUI
    {
        private const int k_PlayerPressedQuit = -1;
        public void RunGame()
        {
            showWelcomeMessage();
            bool continuePlaying = true;

            while (continuePlaying)
            {
                int maxGuesses = getNumberOfAttempts();
                if (maxGuesses == k_PlayerPressedQuit) 
                {
                    break;
                }

                bool isUserQuit = playGame(maxGuesses);
                if (isUserQuit)
                {
                    break;
                }
                continuePlaying = askToPlayAgain();
            }

            showGoodbyeMessage();
        }

        private bool playGame(int i_MaxGuesses)
        {
            GameBoard gameBoard = new GameBoard(i_MaxGuesses);
            bool isUserQuit = false;

            while (!gameBoard.IsGameOver)
            {
                Screen.Clear();
                displayBoard(gameBoard);
                string guess = getGuessFromUser();

                if (isQuitCommand(guess))
                {
                    isUserQuit = true;
                    return isUserQuit;
                }

                gameBoard.MakeGuess(guess);
            }

            Screen.Clear();
            displayBoard(gameBoard);
            displayGameResult(gameBoard);

            return isUserQuit;
        }

        private int getNumberOfAttempts()
        {
            int maxGuesses = 0;
            bool isValidInput = false;

            while (!isValidInput)
            {
                Console.Write("Enter number of guess attempts ({0}-{1}) or '{2}' to quit: ",
                GameConstants.k_MinGuessAttempts, GameConstants.k_MaxGuessAttempts, GameConstants.k_QuitButton);
                string input = Console.ReadLine();
                if (isQuitCommand(input))
                {
                    return k_PlayerPressedQuit;
                }

                if (int.TryParse(input, out maxGuesses))
                {
                    if (GuessValidator.IsValidNumberOfGuesses(maxGuesses))
                    {
                        isValidInput = true;
                    }
                    else
                    {
                        Console.WriteLine("Number must be between {0} and {1}. Try again.",
                            GameConstants.k_MinGuessAttempts,
                            GameConstants.k_MaxGuessAttempts);
                        Console.WriteLine();
                    }
                }
                else
                {
                    Console.WriteLine("Invalid input. Please enter a number.");
                    Console.WriteLine();
                }
            }

            return maxGuesses;
        }

        private string getGuessFromUser()
        {
            string userInput = string.Empty;
            bool isValid = false;

            while (!isValid)
            {
                Console.Write("Enter your guess (or '{0}' to quit): ",
                    GameConstants.k_QuitButton);
                userInput = Console.ReadLine();

                if (userInput == GameConstants.k_QuitButton.ToString())
                {
                    isValid = true;
                }
                else
                {
                    string errorMessage;

                    if (GuessValidator.IsValidGuess(userInput, out errorMessage))
                    {
                        isValid = true;
                    }
                    else
                    {
                        Console.WriteLine(errorMessage + "\n");
                    }
                }
            }

            return userInput;
        }

        private void displayGuessRow(GuessResult i_GuessResult)
        {
            string guessCell = formatCell(i_GuessResult.GuessString);
            string resultCell = formatCell(i_GuessResult.GetResultString());

            Console.WriteLine("|{0}|{1}|", guessCell, resultCell);
            Console.WriteLine(GameConstants.k_RowSeparator);
        }

        private string formatCell(string i_CellContent)
        {
            int padding = GameConstants.k_CellWidth - i_CellContent.Length;
            if (padding > 0)
            {
                return i_CellContent + new string(' ', padding);
            }
            else
            {
                return i_CellContent;
            }
        }

        private void displayBoard(GameBoard i_Game)
        {
            Console.WriteLine(GameConstants.k_BoardHeader);
            Console.WriteLine();
            Console.WriteLine(GameConstants.k_PinsHeader);
            Console.WriteLine(GameConstants.k_HeaderSeparator);

            for (int i = 0; i < i_Game.NumberOfGuesses; i++)
            {
                displayGuessRow(i_Game.GetGuessResult(i));
            }

            int remainingRows = i_Game.MaxGuesses - i_Game.NumberOfGuesses;
            for (int i = 0; i < remainingRows; i++)
            {
                Console.WriteLine(GameConstants.k_EmptyCell);
                Console.WriteLine(GameConstants.k_RowSeparator);
            }

            Console.WriteLine();
        }

        private void displayGameResult(GameBoard i_GameBoard)
        {
            if (i_GameBoard.IsWon)
            {
                showWinMessage(i_GameBoard.CurrentGuessNumber - 1);
            }
            else
            {
                showLoseMessage(i_GameBoard.RevealSecret());
            }
        }

        private void showWelcomeMessage()
        {
            Console.WriteLine("=== Welcome to Bulls and Cows ===\n");
        }
        private void showGoodbyeMessage()
        {
            Console.WriteLine("Thank you for playing! Goodbye!");
        }
        private void showWinMessage(int i_NumberOfSteps)
        {
            Console.WriteLine("Congratulations! You guessed the sequence in {0} steps!", i_NumberOfSteps);
        }

        private void showLoseMessage(string i_CorrectSequence)
        {
            Console.WriteLine("No more guesses allowed. You Lost.");
            Console.WriteLine("The correct sequence was: {0}", i_CorrectSequence);
        }

        private bool askToPlayAgain()
        {
            bool isValidInput = false;
            bool playAgain = false;

            while (!isValidInput)
            {
                Console.Write("Would you like to start a new game? (Y/N): ");
                string answer = Console.ReadLine();

                if (!string.IsNullOrEmpty(answer))
                {
                    char userDecision = char.ToUpper(answer.Trim()[0]);

                    if (userDecision == 'Y')
                    {
                        playAgain = true;
                        isValidInput = true;
                    }
                    else if (userDecision == 'N')
                    {
                        playAgain = false;
                        isValidInput = true;
                    }
                    else
                    {
                        Console.WriteLine("Please enter Y or N.");
                        Console.WriteLine();
                    }
                }
            }

            return playAgain;
        }

        private bool isQuitCommand(string i_Input)
        {
            return i_Input.ToUpper() == GameConstants.k_QuitButton.ToString();
        }
    }
}