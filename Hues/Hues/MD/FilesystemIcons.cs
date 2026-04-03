using System;
using System.Drawing;
using System.Runtime.InteropServices;
using static Hues.DllUse;

namespace Hues
{
    public static class FilesystemIcons
    {
        private const int SHGFI_ICON = 0x100;
        private const int SHGFI_SMALLICON = 0x1;
        private const int SHGFI_LARGEICON = 0x0;

        public static Icon GiveIcon(string pfad, bool IsSmall)
        {
            Icon defico = ExtractIconFromFileXIs16(@"C:\Windows\system32\shell32.dll", 0, IsSmall);
            if (string.IsNullOrEmpty(pfad)) return defico;
            if (!System.IO.File.Exists(pfad) && !System.IO.Directory.Exists(pfad))
            {
                if (Uri.TryCreate(pfad, UriKind.Absolute, out Uri uriResult) && (uriResult.Scheme == Uri.UriSchemeHttp || uriResult.Scheme == Uri.UriSchemeHttps))
                    return ExtractIconFromFileXIs16(@"C:\Windows\system32\shell32.dll", 220, IsSmall);
            }
            try { return GetIcon(pfad, IsSmall) ?? defico; }
            catch { return defico; }
        }

        private static Icon GetIcon(string pfad, bool IsSmall)
        {
            int SHGFI_SLICON = IsSmall ? SHGFI_SMALLICON : SHGFI_LARGEICON;
            SHFILEINFO shinfo = new SHFILEINFO
            {
                szDisplayName = new string((char)0, 260),
                szTypeName = new string((char)0, 80)
            };
            SHGetFileInfo(pfad, 0, ref shinfo, Marshal.SizeOf(shinfo), SHGFI_ICON | SHGFI_SLICON);
            return Icon.FromHandle(shinfo.hIcon);
        }

        private static Icon ExtractIconFromFileXIs16(string file, int iconindex, bool IsSmall)
        {
            try
            {
                ExtractIconEx(file, iconindex, out IntPtr large, out IntPtr small, 1);
                return IsSmall ? Icon.FromHandle(small) : Icon.FromHandle(large);
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}
