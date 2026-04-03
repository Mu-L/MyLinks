using System.Drawing;
using System.Windows.Forms;
using System.Xml;

namespace Hues
{
    public static class ManageCFG
    {
        public static void WriteXML(AppState state, string cfgFile)
        {
            XmlDocument doc = new XmlDocument();
            doc.AppendChild(doc.CreateXmlDeclaration("1.0", "utf-8", null));
            doc.AppendChild(doc.CreateElement("Config"));
            doc.SelectSingleNode("Config").AppendChild(doc.CreateElement("Setting"));
            doc.SelectSingleNode("Config/Setting").AppendChild(doc.CreateElement("Title")).InnerText = state.Title;
            doc.SelectSingleNode("Config/Setting").AppendChild(doc.CreateElement("Height")).InnerText = state.WindowHeight.ToString();
            doc.SelectSingleNode("Config/Setting").AppendChild(doc.CreateElement("Width")).InnerText = state.WindowWidth.ToString();
            doc.SelectSingleNode("Config/Setting").AppendChild(doc.CreateElement("LocationX")).InnerText = state.WindowX.ToString();
            doc.SelectSingleNode("Config/Setting").AppendChild(doc.CreateElement("LocationY")).InnerText = state.WindowY.ToString();
            doc.SelectSingleNode("Config/Setting").AppendChild(doc.CreateElement("StatusBar")).InnerText = state.Taskbar.ToString();
            doc.SelectSingleNode("Config/Setting").AppendChild(doc.CreateElement("WindowIcon")).InnerText = state.WindowIcon.ToString();
            doc.SelectSingleNode("Config/Setting").AppendChild(doc.CreateElement("HideStart")).InnerText = state.HideOnStart.ToString();
            doc.SelectSingleNode("Config/Setting").AppendChild(doc.CreateElement("HideRun")).InnerText = state.HideOnRun.ToString();
            doc.SelectSingleNode("Config/Setting").AppendChild(doc.CreateElement("TopMost")).InnerText = state.TopMost.ToString();
            doc.SelectSingleNode("Config/Setting").AppendChild(doc.CreateElement("NotExit")).InnerText = state.NoExit.ToString();
            doc.SelectSingleNode("Config/Setting").AppendChild(doc.CreateElement("NoReadLnk")).InnerText = state.NoReadLnk.ToString();
            doc.SelectSingleNode("Config/Setting").AppendChild(doc.CreateElement("DoubleClickRun")).InnerText = state.DoubleClickRun.ToString();
            doc.SelectSingleNode("Config/Setting").AppendChild(doc.CreateElement("LineSpacing")).InnerText = state.IconSpacingX.ToString();
            doc.SelectSingleNode("Config/Setting").AppendChild(doc.CreateElement("ColumnSpacing")).InnerText = state.IconSpacingY.ToString();
            doc.SelectSingleNode("Config/Setting").AppendChild(doc.CreateElement("LabelLocation")).InnerText = state.LabelLocation.ToString();
            doc.SelectSingleNode("Config/Setting").AppendChild(doc.CreateElement("LabelRev")).InnerText = state.LabelRev.ToString();
            doc.SelectSingleNode("Config/Setting").AppendChild(doc.CreateElement("LabelBackColor1")).InnerText = state.ColorB1.ToArgb().ToString();
            doc.SelectSingleNode("Config/Setting").AppendChild(doc.CreateElement("LabelBackColor2")).InnerText = state.ColorB2.ToArgb().ToString();
            doc.SelectSingleNode("Config/Setting").AppendChild(doc.CreateElement("LabelForeColor1")).InnerText = state.ColorF1.ToArgb().ToString();
            doc.SelectSingleNode("Config/Setting").AppendChild(doc.CreateElement("LabelForeColor2")).InnerText = state.ColorF2.ToArgb().ToString();
            doc.SelectSingleNode("Config/Setting").AppendChild(doc.CreateElement("PageIndex")).InnerText = state.CurrentPageIndex.ToString();
            doc.SelectSingleNode("Config/Setting").AppendChild(doc.CreateElement("LabelWidth")).InnerText = state.TabWidth.ToString();
            doc.SelectSingleNode("Config/Setting").AppendChild(doc.CreateElement("LabelHeight")).InnerText = state.TabHeight.ToString();
            doc.SelectSingleNode("Config/Setting").AppendChild(doc.CreateElement("HotKeyOn")).InnerText = state.HotKeyEnabled.ToString();
            doc.SelectSingleNode("Config/Setting").AppendChild(doc.CreateElement("HotKey1")).InnerText = state.HotKey1.ToString();
            doc.SelectSingleNode("Config/Setting").AppendChild(doc.CreateElement("HotKey2")).InnerText = state.HotKey2.ToString();

            doc.SelectSingleNode("Config").AppendChild(doc.CreateElement("Pages"));
            foreach (MyPage page in state.Pages)
            {
                XmlElement tab = doc.CreateElement("Page");
                tab.SetAttribute("Name", page.Name);
                tab.SetAttribute("ListForeColor", page.MainView.ForeColor.ToArgb().ToString());
                tab.SetAttribute("ListBackColor", page.MainView.BackColor.ToArgb().ToString());

                XmlElement bk = doc.CreateElement("BackImage");
                bk.SetAttribute("On", (page.MainView.BackgroundImage != null).ToString());
                bk.SetAttribute("Tiled", page.MainView.BackgroundImageTiled.ToString());
                bk.SetAttribute("File", page.BackImage);
                tab.AppendChild(bk);
                foreach (ListViewItem item in page.MainView.Items)
                {
                    XmlElement data = doc.CreateElement("Data");
                    data.SetAttribute("Name", item.Text);
                    data.SetAttribute("FullPath", item.SubItems[1].Text);
                    data.SetAttribute("Args", item.SubItems[2].Text);
                    data.SetAttribute("RunAs", item.SubItems[3].Text);
                    tab.AppendChild(data);
                }
                doc.SelectSingleNode("Config/Pages").AppendChild(tab);
            }
            doc.Save(cfgFile);
        }

        internal static AppState LoadXml(string xmlFile)
        {
            AppState state = new AppState();
            XmlDocument doc = new XmlDocument();
            doc.Load(xmlFile);
            state.Title = doc.SelectSingleNode("Config/Setting/Title").InnerText;
            state.WindowHeight = int.Parse(doc.SelectSingleNode("Config/Setting/Height").InnerText);
            state.WindowWidth = int.Parse(doc.SelectSingleNode("Config/Setting/Width").InnerText);
            int lx = int.Parse(doc.SelectSingleNode("Config/Setting/LocationX").InnerText);
            int ly = int.Parse(doc.SelectSingleNode("Config/Setting/LocationY").InnerText);
            if (lx + state.WindowWidth <= 0) lx = 0;
            if (lx >= Screen.PrimaryScreen.Bounds.Width) lx = Screen.PrimaryScreen.Bounds.Width - state.WindowWidth;
            if (ly + state.WindowHeight <= 0) ly = 0;
            if (ly >= Screen.PrimaryScreen.Bounds.Height) ly = Screen.PrimaryScreen.Bounds.Height - state.WindowHeight;
            state.WindowX = lx;
            state.WindowY = ly;
            state.Taskbar = bool.Parse(doc.SelectSingleNode("Config/Setting/StatusBar").InnerText);
            state.WindowIcon = bool.Parse(doc.SelectSingleNode("Config/Setting/WindowIcon").InnerText);
            state.HideOnStart = bool.Parse(doc.SelectSingleNode("Config/Setting/HideStart").InnerText);
            state.HideOnRun = bool.Parse(doc.SelectSingleNode("Config/Setting/HideRun").InnerText);
            state.TopMost = bool.Parse(doc.SelectSingleNode("Config/Setting/TopMost").InnerText);
            state.NoExit = bool.Parse(doc.SelectSingleNode("Config/Setting/NotExit").InnerText);
            state.NoReadLnk = bool.Parse(doc.SelectSingleNode("Config/Setting/NoReadLnk").InnerText);
            state.DoubleClickRun = bool.Parse(doc.SelectSingleNode("Config/Setting/DoubleClickRun").InnerText);
            state.IconSpacingX = int.Parse(doc.SelectSingleNode("Config/Setting/LineSpacing").InnerText);
            state.IconSpacingY = int.Parse(doc.SelectSingleNode("Config/Setting/ColumnSpacing").InnerText);
            state.TabWidth = int.Parse(doc.SelectSingleNode("Config/Setting/LabelWidth").InnerText);
            state.TabHeight = int.Parse(doc.SelectSingleNode("Config/Setting/LabelHeight").InnerText);
            try { state.LabelRev = bool.Parse(doc.SelectSingleNode("Config/Setting/LabelRev").InnerText); }
            catch { }
            state.LabelLocation = int.Parse(doc.SelectSingleNode("Config/Setting/LabelLocation").InnerText);

            state.ColorB1 = Color.FromArgb(int.Parse(doc.SelectSingleNode("Config/Setting/LabelBackColor1").InnerText));
            state.ColorB2 = Color.FromArgb(int.Parse(doc.SelectSingleNode("Config/Setting/LabelBackColor2").InnerText));
            state.ColorF1 = Color.FromArgb(int.Parse(doc.SelectSingleNode("Config/Setting/LabelForeColor1").InnerText));
            state.ColorF2 = Color.FromArgb(int.Parse(doc.SelectSingleNode("Config/Setting/LabelForeColor2").InnerText));

            state.HotKeyEnabled = bool.Parse(doc.SelectSingleNode("Config/Setting/HotKeyOn").InnerText);
            state.HotKey1 = doc.SelectSingleNode("Config/Setting/HotKey1").InnerText;
            state.HotKey2 = doc.SelectSingleNode("Config/Setting/HotKey2").InnerText;
            using (XmlNodeList tabs = doc.SelectNodes("Config/Pages/Page"))
            {
                foreach (XmlNode tab in tabs)
                {
                    MyPage page = new MyPage(tab.Attributes["Name"].Value);
                    page.MainView.ForeColor = Color.FromArgb(int.Parse(tab.Attributes["ListForeColor"].Value));
                    page.MainView.BackColor = Color.FromArgb(int.Parse(tab.Attributes["ListBackColor"].Value));
                    page.BackImage = tab.SelectSingleNode("BackImage").Attributes["File"].Value;
                    page.BackImageOn = bool.Parse(tab.SelectSingleNode("BackImage").Attributes["On"].Value) && System.IO.File.Exists(page.BackImage);
                    page.MainView.BackgroundImageTiled = bool.Parse(tab.SelectSingleNode("BackImage").Attributes["Tiled"].Value);
                    XmlNodeList items = tab.SelectNodes("Data");
                    foreach (XmlNode item in items)
                    {
                        IcoFileInfo icoFileInfo = new IcoFileInfo(item.Attributes["FullPath"].Value)
                        {
                            Name = item.Attributes["Name"].Value,
                            Args = item.Attributes["Args"].Value,
                            RunAsA = item.Attributes["RunAs"].Value.ToLower() == "true"
                        };
                        AddFileInfoToPage(page, icoFileInfo);
                    }
                    state.Pages.Add(page);
                }
            }
            state.CurrentPageIndex = int.Parse(doc.SelectSingleNode("Config/Setting/PageIndex").InnerText);
            return state;
        }

        public static void AddFileInfoToPage(MyPage page, IcoFileInfo icoFileInfo)
        {
            page.SmallImageList.Images.Add(FilesystemIcons.GiveIcon(icoFileInfo.FullName, true));
            page.LargeImageList.Images.Add(FilesystemIcons.GiveIcon(icoFileInfo.FullName, false));
            ListViewItem item = new ListViewItem
            {
                Text = icoFileInfo.Name,
                ImageIndex = page.LargeImageList.Images.Count - 1
            };
            item.SubItems.Add(icoFileInfo.FullName);
            item.SubItems.Add(icoFileInfo.Args);
            item.SubItems.Add(icoFileInfo.RunAsA.ToString());
            string tip = $"{icoFileInfo.Name}\n链接：{icoFileInfo.FullName}";
            if (!string.IsNullOrEmpty(icoFileInfo.Args)) tip += $"\n参数：{icoFileInfo.Args}";
            item.ToolTipText = tip;
            page.MainView.Items.Add(item);
        }
    }
}
