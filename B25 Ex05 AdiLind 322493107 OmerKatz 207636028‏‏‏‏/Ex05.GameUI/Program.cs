namespace Ex05.GameUI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            bool playAgain = true;
            while (playAgain)
            {
                FormGameSettings gameSettingsForm = new FormGameSettings();
                if (gameSettingsForm.ShowDialog() == DialogResult.OK)
                {
                    int numOfChances = gameSettingsForm.NumOfChances;
                    FormGameBoard gameForm = new FormGameBoard(numOfChances);
                    DialogResult gameResult = gameForm.ShowDialog();

                    playAgain = (gameResult == DialogResult.Retry);
                }
                else
                {
                    playAgain = false;
                }
            }  
        }
    }
}