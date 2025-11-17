using Ex05.GameLogic.BL;

namespace Ex05.GameUI
{
    public partial class FormGameSettings : Form
    {
        private int m_NumOfChances;
        public FormGameSettings()
        {
            InitializeComponent();
            m_NumOfChances = GameConstants.k_MinGuessAttempts;
            updateNumOfChancesButton();
        }

        public int NumOfChances
        {
            get { return m_NumOfChances; }
        }

        private void NumOfChanceButton_Click(object sender, EventArgs e)
        {
            m_NumOfChances++;
            if (m_NumOfChances > GameConstants.k_MaxGuessAttempts)
            {
                m_NumOfChances = GameConstants.k_MinGuessAttempts;
            }

            updateNumOfChancesButton();
        }

        private void updateNumOfChancesButton()
        {
            NumOfChanceButton.Text = string.Format("Number of chances: {0}", m_NumOfChances);
        }

        private void StartButton_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
