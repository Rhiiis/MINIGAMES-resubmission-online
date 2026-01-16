using System;
using System.Collections.Generic;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniGames
{
    internal class CustomFont
    {

        public static void CustomLabelFont()
        {

            PrivateFontCollection pixelSansBold = new PrivateFontCollection();
            pixelSansBold.AddFontFile("PixelifySans-Bold.ttf");

            PrivateFontCollection pixelSansMed = new PrivateFontCollection();
            pixelSansMed.AddFontFile("PixelifySans-Medium.ttf");

            PrivateFontCollection pixelSansReg = new PrivateFontCollection();
            pixelSansReg.AddFontFile("PixelifySans-Regular.ttf");

            PrivateFontCollection pixelSansSemiBold = new PrivateFontCollection();
            pixelSansSemiBold.AddFontFile("PixelifySans-SemiBold.ttf");

            PrivateFontCollection pressStart = new PrivateFontCollection();
            pressStart.AddFontFile("PressStart2P-Regular.ttf");
        }
    }
}
