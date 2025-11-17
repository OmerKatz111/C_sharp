using Ex05.GameLogic.Enums;

namespace Ex05.GameUI
{
    public class GuessButtonInfo
    {
        public Point Position { get; }
        public eGameColors? SelectedColor { get; set; }

        public GuessButtonInfo(int i_Row,int i_Col)
        {
            Position = new Point(i_Row, i_Col);
            SelectedColor = null; 
        }

        public bool HasColor
        {
            get { return SelectedColor.HasValue; }
        }
    }
}