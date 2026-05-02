using System.Drawing;

namespace NPC_Browser_V2
{
    public static class Theme
    {
        //Backgrounds
        public static Color AppBackground = Color.FromArgb(24, 24, 26);
        public static Color TabBar = Color.FromArgb(32, 32, 32);
        public static Color TabBack = Color.FromArgb(45, 45, 48);
        public static Color TabHover = Color.FromArgb(62, 62, 66);
        public static Color TabActive = Color.FromArgb(70, 70, 75);
        public static Color SurfaceRaised = Color.FromArgb(38, 38, 42);
        public static Color SurfaceOverlay = Color.FromArgb(48, 48, 52);

        //Borders
        public static Color BorderSubtle = Color.FromArgb(55, 55, 62);
        public static Color BorderDefault = Color.FromArgb(60, 60, 65);
        public static Color BorderStrong = Color.FromArgb(65, 65, 75);
        public static Color BorderActive = Color.FromArgb(100, 100, 110);

        //Text
        public static Color TextPrimary = Color.FromArgb(220, 220, 225);
        public static Color TextSecondary = Color.FromArgb(115, 115, 128);
        public static Color TextMuted = Color.FromArgb(100, 100, 112);
        public static Color TextPlaceholder = Color.FromArgb(110, 110, 115);
        public static Color TextWhite = Color.White;

        //Accent
        public static Color AccentPrimary = Color.FromArgb(110, 110, 215);
        public static Color AccentHover = Color.FromArgb(130, 130, 235);
        public static Color AccentPressed = Color.FromArgb(90, 90, 190);
        public static Color AccentSubtle = Color.FromArgb(80, 110, 110, 215);

        //Controls
        public static Color ControlDefault = Color.FromArgb(160, 160, 160);
        public static Color ControlDisabled = Color.FromArgb(60, 60, 63);
    }
}