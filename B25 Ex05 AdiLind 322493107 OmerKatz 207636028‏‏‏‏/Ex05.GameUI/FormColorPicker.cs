using Ex05.GameLogic.Enums;
using Ex05.GameLogic.BL;

namespace Ex05.GameUI
{
    public partial class FormColorPicker : Form
    {
        private eGameColors m_SelectedColor;
        private eGameColors[] m_UsedColors;

        public FormColorPicker(eGameColors[] i_UsedColors)
        {
            InitializeComponent();
            m_UsedColors = i_UsedColors ?? new eGameColors[0];
            setupColorButtons();
        }

        public eGameColors SelectedColor
        {
            get { return m_SelectedColor; }
        }

        private void setupColorButtons()
        {
            Button[] colorButtons = { buttonColor1, buttonColor2, buttonColor3, buttonColor4,
                                    buttonColor5, buttonColor6, buttonColor7, buttonColor8 };

            for (int i = 0; i < colorButtons.Length; i++)
            {
                colorButtons[i].BackColor = ColorManager.GetColorForGameColor((eGameColors)i);
                colorButtons[i].Tag = (eGameColors)i;

                if (isColorUsed((eGameColors)i))
                {
                    colorButtons[i].Enabled = false;
                    colorButtons[i].Text = "X";
                    colorButtons[i].ForeColor = Color.Red;
                }
            }
        }

        private bool isColorUsed(eGameColors i_Color)
        {
            bool isUsed = false;

            foreach (eGameColors usedColor in m_UsedColors)
            {
                if (usedColor == i_Color)
                {
                    isUsed = true;
                }
            }
            return isUsed;
        }

        private void colorButton_Click(object sender, EventArgs e)
        {
            Button clickedButton = sender as Button;
            m_SelectedColor = (eGameColors)clickedButton.Tag;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void buttonColor1_Click(object sender, EventArgs e)
        {
            colorButton_Click(sender, e);
        }

        private void buttonColor2_Click(object sender, EventArgs e)
        {
            colorButton_Click(sender, e);
        }

        private void buttonColor3_Click(object sender, EventArgs e)
        {
            colorButton_Click(sender, e);
        }

        private void buttonColor4_Click(object sender, EventArgs e)
        {
            colorButton_Click(sender, e);
        }

        private void buttonColor5_Click(object sender, EventArgs e)
        {
            colorButton_Click(sender, e);
        }

        private void buttonColor6_Click(object sender, EventArgs e)
        {
            colorButton_Click(sender, e);
        }

        private void buttonColor7_Click(object sender, EventArgs e)
        {
            colorButton_Click(sender, e);
        }

        private void buttonColor8_Click(object sender, EventArgs e)
        {
            colorButton_Click(sender, e);
        }
    }
}