using Ex05.GameLogic.BL;
using Ex05.GameLogic.Enums;
using System.Text;

namespace Ex05.GameUI
{
    public partial class FormGameBoard : Form
    {
        private const int k_ButtonSize = 40;
        private const int k_ButtonSpacing = 45;
        private const int k_ResultButtonSize = 18;
        private const int k_ResultButtonSpacing = 3;
        private const int k_ArrowButtonWidth = 30;
        private const int k_MarginFromLeft = 10;
        private const int k_MarginBetweenSections = 15;

        private GameBoard m_GameBoard;
        private int m_MaxGuesses;
        private int m_CurrentRow;
        private Button[,] m_GuessButtons;
        private Button[] m_ArrowButtons;
        private Button[,] m_ResultButtons;

        public FormGameBoard(int i_MaxGuesses)
        {
            InitializeComponent();
            if (!GuessValidator.IsValidNumberOfGuesses(i_MaxGuesses))
            {
                throw new ArgumentException("Invalid number of guesses");
            }

            m_MaxGuesses = i_MaxGuesses;
            m_GameBoard = new GameBoard(i_MaxGuesses);
            m_CurrentRow = 0;
            initializeGameArea();
            setupInitialState();
        }

        private void initializeGameArea()
        {
            m_GuessButtons = new Button[m_MaxGuesses, GameConstants.k_SequenceLength];
            m_ArrowButtons = new Button[m_MaxGuesses];
            m_ResultButtons = new Button[m_MaxGuesses, GameConstants.k_SequenceLength];
            setupGuessGamePanel();
            createDynamicControls();
            adjustFormSizeByMaxGuesses();
        }

        private void createDynamicControls()
        {
            createGuessButtonsInPanel();
            createArrowButtonsInPanel();
            createResultButtonsInPanel();
        }

        private void setupGuessGamePanel()
        {
            int panelWidth = (GameConstants.k_SequenceLength * k_ButtonSpacing) +
                           k_MarginBetweenSections + k_ArrowButtonWidth +
                           k_MarginBetweenSections + (2 * k_ResultButtonSize) + 20;

            int panelHeight = m_MaxGuesses * k_ButtonSpacing + 20;
            panelGameArea.Size = new Size(panelWidth, panelHeight);
        }

        private void createGuessButtonsInPanel()
        {
            for (int row = 0; row < m_MaxGuesses; row++)
            {
                for (int col = 0; col < GameConstants.k_SequenceLength; col++)
                {
                    m_GuessButtons[row, col] = new Button();
                    m_GuessButtons[row, col].Size = new Size(k_ButtonSize, k_ButtonSize);
                    m_GuessButtons[row, col].Location = new Point(
                        k_MarginFromLeft + (col * k_ButtonSpacing),
                        row * k_ButtonSpacing
                    );
                    m_GuessButtons[row, col].BackColor = Color.LightGray;
                    m_GuessButtons[row, col].FlatStyle = FlatStyle.Flat;
                    m_GuessButtons[row, col].Text = "";
                    m_GuessButtons[row, col].Tag = new Point(row, col);
                    m_GuessButtons[row, col].Click += guessButton_Click;
                    m_GuessButtons[row, col].Enabled = (row == 0);
                    panelGameArea.Controls.Add(m_GuessButtons[row, col]);
                }
            }
        }

        private void createArrowButtonsInPanel()
        {
            int arrowXpos = k_MarginFromLeft + (GameConstants.k_SequenceLength * k_ButtonSpacing) + k_MarginBetweenSections;

            for (int row = 0; row < m_MaxGuesses; row++)
            {
                m_ArrowButtons[row] = new Button();
                m_ArrowButtons[row].Size = new Size(k_ArrowButtonWidth, k_ButtonSize);
                m_ArrowButtons[row].Location = new Point(
                    arrowXpos,
                    row * k_ButtonSpacing
                );
                m_ArrowButtons[row].Text = "->";
                m_ArrowButtons[row].Tag = row;
                m_ArrowButtons[row].Click += arrowButton_Click;
                m_ArrowButtons[row].Enabled = false;
                panelGameArea.Controls.Add(m_ArrowButtons[row]);
            }
        }

        private void createResultButtonsInPanel()
        {
            int resultX = k_MarginFromLeft + (GameConstants.k_SequenceLength * k_ButtonSpacing) +
                         k_MarginBetweenSections + k_ArrowButtonWidth + k_MarginBetweenSections;

            for (int row = 0; row < m_MaxGuesses; row++)
            {
                for (int col = 0; col < GameConstants.k_SequenceLength; col++)
                {
                    m_ResultButtons[row, col] = new Button();
                    m_ResultButtons[row, col].Size = new Size(k_ResultButtonSize, k_ResultButtonSize);

                    int offsetX = (col % 2) * (k_ResultButtonSize + k_ResultButtonSpacing);
                    int offsetY = (col / 2) * (k_ResultButtonSize + k_ResultButtonSpacing);

                    m_ResultButtons[row, col].Location = new Point(
                        resultX + offsetX,
                        (row * k_ButtonSpacing) + 5 + offsetY
                    );
                    m_ResultButtons[row, col].BackColor = Color.LightGray;
                    m_ResultButtons[row, col].FlatStyle = FlatStyle.Flat;
                    m_ResultButtons[row, col].Text = "";
                    m_ResultButtons[row, col].Enabled = false;
                    panelGameArea.Controls.Add(m_ResultButtons[row, col]);
                }
            }
        }

        private void adjustFormSizeByMaxGuesses()
        {
            int requiredHeight = buttonSecret1.Bottom + panelGameArea.Height + 50;
            int requiredWidth = Math.Max(400, panelGameArea.Width + 40);
            this.Size = new Size(requiredWidth, requiredHeight);
        }

        private void setupInitialState()
        {

            setupSecretButtons();
            enableRowButtons(0, true);
        }

        private void setupSecretButtons()
        {
            Button[] secretButtons = { buttonSecret1, buttonSecret2, buttonSecret3, buttonSecret4 };
            int startX = 28;
            int startY = 15;

            for (int i = 0; i < secretButtons.Length; i++)
            {
                secretButtons[i].BackColor = Color.Black;
                secretButtons[i].FlatStyle = FlatStyle.Flat;
                secretButtons[i].Enabled = false;
                secretButtons[i].Size = new Size(k_ButtonSize, k_ButtonSize);
                secretButtons[i].Location = new Point(
                    startX + (i * k_ButtonSpacing),
                    startY
                );
            }
        }

        private void guessButton_Click(object sender, EventArgs e)
        {
            Button clickedButton = sender as Button;
            Point position;
            if (clickedButton.Tag is object[] tagData && tagData.Length > 0)
            {
                position = (Point)tagData[0];
            }
            else
            {
                position = (Point)clickedButton.Tag;
            }

            int row = position.X;
            int col = position.Y;
            if (row != m_CurrentRow)
                return;

            showColorPicker(clickedButton, row);
        }

        private void showColorPicker(Button i_ButtonToColor, int i_Row)
        {
            Point buttonPosition;
            bool isButtonColored = i_ButtonToColor.Tag is object[];
            eGameColors? previousColor = null;

            if (isButtonColored)
            {
                object[] tagData = (object[])i_ButtonToColor.Tag;
                buttonPosition = (Point)tagData[0];
                previousColor = (eGameColors)tagData[1];

            }
            else
            {
                buttonPosition = (Point)i_ButtonToColor.Tag;
            }

            eGameColors[] usedColors = getUsedColorsInRowExcludingButton(i_Row, i_ButtonToColor);
            FormColorPicker colorPicker = new FormColorPicker(usedColors);
            colorPicker.Owner = this;

            if (colorPicker.ShowDialog() == DialogResult.OK)
            {
                eGameColors selectedColor = colorPicker.SelectedColor;
                i_ButtonToColor.BackColor = ColorManager.GetColorForGameColor(selectedColor);
                i_ButtonToColor.Tag = new object[] { buttonPosition, selectedColor };
                checkRowCompletion(i_Row);
            }
        }

        private eGameColors[] getUsedColorsInRowExcludingButton(int i_Row, Button i_ExcludeButton)
        {
            List<eGameColors> usedColors = new List<eGameColors>();
            for (int col = 0; col < GameConstants.k_SequenceLength; col++)
            {
                Button currentButton = m_GuessButtons[i_Row, col];
                if (currentButton != i_ExcludeButton)
                {
                    object[] tagData = currentButton.Tag as object[];
                    if (tagData != null && tagData.Length > 1)
                    {
                        usedColors.Add((eGameColors)tagData[1]);
                    }
                }
            }

            return usedColors.ToArray();
        }

        private void checkRowCompletion(int i_Row)
        {
            bool isRowComplete = true;

            for (int col = 0; col < GameConstants.k_SequenceLength; col++)
            {
                object[] tagData = m_GuessButtons[i_Row, col].Tag as object[];
                if (tagData == null || tagData.Length <= 1)
                {
                    isRowComplete = false;
                    break;
                }
            }

            m_ArrowButtons[i_Row].Enabled = isRowComplete;
        }

        private void arrowButton_Click(object sender, EventArgs e)
        {
            Button arrowButton = sender as Button;
            int row = (int)arrowButton.Tag;

            eGameColors[] guess = getRowGuess(row);
            bool guessAccepted = m_GameBoard.MakeGuess(guess);

            if (guessAccepted)
            {
                GuessResult result = m_GameBoard.GetGuessResult(m_GameBoard.NumberOfGuesses - 1);
                displayGuessResult(row, result);
                enableRowButtons(row, false);
                arrowButton.Enabled = false;
                if (m_GameBoard.IsWon)
                {
                    gameWon();
                }
                else if (m_GameBoard.IsGameOver)
                {
                    gameLost();
                }
                else
                {
                    m_CurrentRow++;
                    if (m_CurrentRow < m_MaxGuesses)
                    {
                        enableRowButtons(m_CurrentRow, true);
                    }
                }
            }
        }

        private eGameColors[] getRowGuess(int i_Row)
        {
            eGameColors[] guess = new eGameColors[GameConstants.k_SequenceLength];
            for (int col = 0; col < GameConstants.k_SequenceLength; col++)
            {
                object[] tagData = m_GuessButtons[i_Row, col].Tag as object[];
                guess[col] = (eGameColors)tagData[1];
            }

            return guess;
        }

        private void displayGuessResult(int i_Row, GuessResult i_Result)
        {
            int bulls = i_Result.BullsCount;
            int hits = i_Result.HitsCount;
            int index = 0;

            for (int i = 0; i < bulls; i++)
            {
                m_ResultButtons[i_Row, index].BackColor = Color.Black;
                index++;
            }

            for (int i = 0; i < hits; i++)
            {
                m_ResultButtons[i_Row, index].BackColor = Color.Yellow;
                index++;
            }
        }

        private void enableRowButtons(int i_Row, bool i_Enable)
        {
            for (int col = 0; col < GameConstants.k_SequenceLength; col++)
            {
                m_GuessButtons[i_Row, col].Enabled = i_Enable;
            }
        }

        private void gameWon()
        {
            revealSecret();
            StringBuilder message = new StringBuilder("Congratulations! You won!");
            message.AppendLine("Would you like to play again?");
            DialogResult result = MessageBox.Show(message.ToString(), "Game Won",
                MessageBoxButtons.YesNo, MessageBoxIcon.Information);

            handleIsGameOver(result);
        }

        private void gameLost()
        {
            revealSecret();
            StringBuilder message = new StringBuilder("Game Over! You lost. ");
            message.AppendLine("Would you like to play again?");
            DialogResult result = MessageBox.Show(message.ToString(), "Game Over",
                MessageBoxButtons.YesNo, MessageBoxIcon.Information);

            handleIsGameOver(result);
        }

        private void handleIsGameOver(DialogResult i_Result)
        {
            if (i_Result == DialogResult.Yes)
            {
                this.DialogResult = DialogResult.Retry;
                this.Close();
            }
            else
            {
                Application.Exit();
            }

        }

        private void revealSecret()
        {
            eGameColors[] secret = m_GameBoard.RevealSecret();
            if (secret != null)
            {
                Button[] secretButtons = { buttonSecret1, buttonSecret2, buttonSecret3, buttonSecret4 };

                for (int i = 0; i < GameConstants.k_SequenceLength; i++)
                {
                    secretButtons[i].BackColor = ColorManager.GetColorForGameColor(secret[i]);
                }
            }
        }
    }
}
