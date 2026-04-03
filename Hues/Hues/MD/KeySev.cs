using System.Windows.Forms;

namespace Hues
{
    internal class KeySev
    {
        public static uint GetKCob(string hotkey1)
        {
            switch (hotkey1)
            {
                case "Ctr": return 2;
                case "Shift": return 4;
                case "Alt": return 1;
                case "Ctr+Shift": return 6;
                case "Ctr+Alt": return 3;
                case "Alt+Shift": return 5;
                case "Ctr+Shift+Alt": return 7;
                default: return 0;
            }
        }

        public static Keys GetKeys(string keyName)
        {
            switch (keyName)
            {
                case "BACKSPACE 键": return Keys.Back;
                case "TAB 键": return Keys.Tab;
                case "ENTER 键": return Keys.Enter;
                case "PAUSE 键": return Keys.Pause;
                case "CAPS LOCK 键": return Keys.CapsLock;
                case "ESC 键": return Keys.Escape;
                case "SPACEBAR 键": return Keys.Space;
                case "PAGE UP 键": return Keys.PageUp;
                case "PAGE DOWN 键": return Keys.PageDown;
                case "END 键": return Keys.End;
                case "HOME 键": return Keys.Home;
                case "LEFT ARROW 键": return Keys.Left;
                case "UP ARROW 键": return Keys.Up;
                case "RIGHT ARROW 键": return Keys.Right;
                case "DOWN ARROW 键": return Keys.Down;
                case "PRINT SCREEN 键": return Keys.PrintScreen;
                case "INSERT 键": return Keys.Insert;
                case "DELETE 键": return Keys.Delete;
                case "0 键": return Keys.D0;
                case "1 键": return Keys.D1;
                case "2 键": return Keys.D2;
                case "3 键": return Keys.D3;
                case "4 键": return Keys.D4;
                case "5 键": return Keys.D5;
                case "6 键": return Keys.D6;
                case "7 键": return Keys.D7;
                case "8 键": return Keys.D8;
                case "9 键": return Keys.D9;
                case "A 键": return Keys.A;
                case "B 键": return Keys.B;
                case "C 键": return Keys.C;
                case "D 键": return Keys.D;
                case "E 键": return Keys.E;
                case "F 键": return Keys.F;
                case "G 键": return Keys.G;
                case "H 键": return Keys.H;
                case "I 键": return Keys.I;
                case "J 键": return Keys.J;
                case "K 键": return Keys.K;
                case "L 键": return Keys.L;
                case "M 键": return Keys.M;
                case "N 键": return Keys.N;
                case "O 键": return Keys.O;
                case "P 键": return Keys.P;
                case "Q 键": return Keys.Q;
                case "R 键": return Keys.R;
                case "S 键": return Keys.S;
                case "T 键": return Keys.T;
                case "U 键": return Keys.U;
                case "V 键": return Keys.V;
                case "W 键": return Keys.W;
                case "X 键": return Keys.X;
                case "Y 键": return Keys.Y;
                case "Z 键": return Keys.Z;
                case "数字键盘上的 0 键": return Keys.NumPad0;
                case "数字键盘上的 1 键": return Keys.NumPad1;
                case "数字键盘上的 2 键": return Keys.NumPad2;
                case "数字键盘上的 3 键": return Keys.NumPad3;
                case "数字键盘上的 4 键": return Keys.NumPad4;
                case "数字键盘上的 5 键": return Keys.NumPad5;
                case "数字键盘上的 6 键": return Keys.NumPad6;
                case "数字键盘上的 7 键": return Keys.NumPad7;
                case "数字键盘上的 8 键": return Keys.NumPad8;
                case "数字键盘上的 9 键": return Keys.NumPad9;
                case "数字键盘上的乘号键": return Keys.Multiply;
                case "数字键盘上的加号键": return Keys.Add;
                case "数字键盘上的减号键": return Keys.Subtract;
                case "数字键盘上的除号键": return Keys.Divide;
                case "F1 键": return Keys.F1;
                case "F2 键": return Keys.F2;
                case "F3 键": return Keys.F3;
                case "F4 键": return Keys.F4;
                case "F5 键": return Keys.F5;
                case "F6 键": return Keys.F6;
                case "F7 键": return Keys.F7;
                case "F8 键": return Keys.F8;
                case "F9 键": return Keys.F9;
                case "F10 键": return Keys.F10;
                case "F11 键": return Keys.F11;
                case "F12 键": return Keys.F12;
                case "NUM LOCK 键": return Keys.NumLock;
                case "SCROLL LOCK 键": return Keys.Scroll;
                case "分号键": return Keys.OemSemicolon;
                case "等于号键": return Keys.Oemplus;
                case "逗号键": return Keys.Oemcomma;
                case "减号键": return Keys.OemMinus;
                case "句号键": return Keys.OemPeriod;
                case "问号键": return Keys.OemQuestion;
                case "颚化符键": return Keys.Oemtilde;
                case "左中括号键": return Keys.OemOpenBrackets;
                case "管道符键": return Keys.OemPipe;
                case "右中括号键": return Keys.OemCloseBrackets;
                case "引号键": return Keys.OemQuotes;
                default: return Keys.None;
            }
        }
    }
}
