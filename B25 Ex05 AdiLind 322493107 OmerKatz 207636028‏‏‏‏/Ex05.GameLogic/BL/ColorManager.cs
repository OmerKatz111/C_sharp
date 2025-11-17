using Ex05.GameLogic.Enums;
using System.Drawing;

namespace Ex05.GameLogic.BL
{
    public static class ColorManager
    {
        private static readonly Color[] sr_GameColors = {
            Color.Purple,
            Color.Red,
            Color.Green,
            Color.Orange,
            Color.Blue,
            Color.Yellow,
            Color.Brown,
            Color.White
        };

        public static Color GetColorForGameColor(eGameColors i_GameColor)
        {
            return sr_GameColors[(int)i_GameColor];
        }
    }
}