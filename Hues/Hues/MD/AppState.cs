using System.Collections.Generic;
using System.Drawing;

namespace Hues
{
    public class AppState
    {
        public AppState() { }
        public AppState(string title) => Title = title;
        public List<MyPage> Pages { get; set; } = new List<MyPage>();

        public string Title { get; set; } = "";
        public int CurrentPageIndex { get; set; } = 0;
        public bool IsChange { get; set; } = false;

        public int WindowWidth { get; set; } = 600;
        public int WindowHeight { get; set; } = 400;
        public int WindowX { get; set; } = 10;
        public int WindowY { get; set; } = 10;

        public bool Taskbar { get; set; } = true;
        public bool WindowIcon { get; set; } = true;
        public bool TopMost { get; set; } = false;

        public bool NoExit { get; set; } = false;
        public bool NoReadLnk { get; set; } = false;
        public bool HideOnStart { get; set; } = false;
        public bool HideOnRun { get; set; } = false;
        public bool DoubleClickRun { get; set; } = false;

        public int TabWidth { get; set; } = 55;
        public int TabHeight { get; set; } = 23;

        public int LabelLocation { get; set; } = 2;
        public bool LabelRev { get; set; } = false;

        public int IconSpacingX { get; set; } = 75;
        public int IconSpacingY { get; set; } = 75;

        public bool HotKeyEnabled { get; set; } = false;
        public string HotKey1 { get; set; } = "Ctr";
        public string HotKey2 { get; set; } = "F2 键";

        public Color ColorB1 { get; set; } = Color.White;
        public Color ColorB2 { get; set; } = Color.LightBlue;
        public Color ColorF1 { get; set; } = Color.Black;
        public Color ColorF2 { get; set; } = Color.Black;

    }

}
