using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Hues
{
    public partial class FormMain : Form
    {
        public readonly string VER = "20260403";
        public readonly string apppath;
        public readonly string appname;
        public readonly string appdir;
        private readonly string cfgFile;
        private bool goexit = false;
        private ListViewItem dragMove;

        public FlowLayoutPanel panelButton;
        public MyTabControl tabControl;
        public AppState state;

        public FormMain()
        {
            apppath = Application.ExecutablePath;
            appdir = AppDomain.CurrentDomain.BaseDirectory;
            appname = System.IO.Path.GetFileNameWithoutExtension(apppath);
            cfgFile = $"{appdir}{appname}.xml";
            InitializeComponent();
            panelButton = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                AutoSize = false,
                WrapContents = false,
                FlowDirection = FlowDirection.LeftToRight,
                Padding = new Padding(0),
                Margin = new Padding(0),
                BackColor = Color.Transparent,
                AutoScroll = false
            };
            tabControl = new MyTabControl { ContextMenuStrip = contextMenuStripMain };
            Controls.Add(tabControl);
            Controls.Add(panelButton);
            Load += FormMain_Load;
            Shown += FormMain_Shown;
            FormClosing += FormMain_FormClosing;
            MouseDown += FormMain_MouseDown;
            panelButton.MouseDown += FormMain_MouseDown;
            ReadCfg();
            string icofile = $"{appdir}{appname}.ico";
            if (System.IO.File.Exists(icofile))
            {
                try { notifyIcon.Icon = new Icon(icofile); } catch { }
            }
            Icon = notifyIcon.Icon;
        }

        #region CFG & HotKey
        private void SaveCfg()
        {
            if (state.IsChange)
            {
                state.Title = Text;
                state.WindowHeight = Height;
                state.WindowWidth = Width;
                state.WindowX = Location.X;
                state.WindowY = Location.Y;
                state.Taskbar = ShowInTaskbar;
                state.WindowIcon = ShowIcon;
                state.TopMost = TopMost;
                state.LabelLocation = (int)panelButton.Dock;
                state.CurrentPageIndex = tabControl.SelectedIndex;

                ManageCFG.WriteXML(state, cfgFile);
                state.IsChange = false;
            }
        }

        private void ReadCfg()
        {
            bool failed = false;
            string cfgbak = cfgFile + ".bak";
            AppState appstate;
            try
            {
                appstate = ManageCFG.LoadXml(cfgFile);
                System.IO.File.Copy(cfgFile, cfgbak, true);
            }
            catch (Exception)
            {
                try
                {
                    appstate = ManageCFG.LoadXml(cfgbak);
                    appstate.IsChange = true;
                }
                catch (Exception)
                {
                    failed = true;
                    appstate = new AppState(Text) { IsChange = true };
                }
            }
            state = appstate;
            if (failed)
            {
                Text = appname;
                StartPosition = FormStartPosition.CenterScreen;
            }
            else
            {
                Text = state.Title;
                Size = new Size(state.WindowWidth, state.WindowHeight);
                Location = new Point(state.WindowX, state.WindowY);
                ShowInTaskbar = state.Taskbar;
                ShowIcon = state.WindowIcon;
                TopMost = state.TopMost;
            }
            notifyIcon.Text = Text.Length < 64 ? Text : Text.Substring(0, 63);
            int iLoc = state.LabelLocation;
            panelButton.Dock = (DockStyle)iLoc;
            panelButton.FlowDirection = state.LabelRev ? (FlowDirection)(((iLoc - 1) / 2) + 2) : (FlowDirection)((iLoc - 1) / 2);
            panelButton.Height = state.TabHeight;
            panelButton.Width = state.TabWidth;
            tabControl.TabPages.Clear();
            foreach (var page in state.Pages) AddPage(page);
            tabControl.SelectedIndex = state.CurrentPageIndex;
            panelButton.BackColor = state.ColorB1;
            FitButton();
            if (state.HotKeyEnabled) OnHotKey();
        }


        private void OnHotKey()
        {
            uint cobk = KeySev.GetKCob(state.HotKey1);
            Keys hotKey = KeySev.GetKeys(state.HotKey2);
            if (!DllUse.RegisterHotKey(Handle, 1, cobk, hotKey))
            {
                MessageBox.Show("热键配置失败！可能该热键被其他应用所占用，已为您关闭热键功能。");
                state.HotKeyEnabled = false;
                return;
            }
        }
        protected override void WndProc(ref Message m)
        {
            const int WM_SYSCOMMAND = 0x0112;
            const int SC_MINIMIZE = 0xF020;

            if (!ShowInTaskbar && m.Msg == WM_SYSCOMMAND && (int)m.WParam == SC_MINIMIZE)
            {
                Hide();
                return;
            }

            const int WM_HOTKEY = 0x0312;
            if (m.Msg == WM_HOTKEY)
            {
                if (m.WParam.ToString().Equals("1"))
                {
                    if (ActiveControl.Focused)
                    {
                        Hide();
                    }
                    else
                    {
                        Show();
                        if (WindowState == FormWindowState.Minimized)
                        {
                            WindowState = FormWindowState.Normal;
                        }
                        Activate();
                    }
                }
            }

            base.WndProc(ref m);
        }

        #endregion

        #region Form
        private void FormMain_Shown(object sender, EventArgs e)
        {
            ResizeEnd += FormMain_ResizeEnd;
            LocationChanged += FormMain_LocationChanged;
            Deactivate += (s2, e2) => SaveCfg();
            GC.Collect();
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            if (state.HideOnStart)
            {
                WindowState = FormWindowState.Minimized;
                BeginInvoke(new System.Threading.ThreadStart(Hide));
            }
            SetIcoSpacing();
            SetBackImg();
        }


        private void FormMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!state.NoExit || goexit || e.CloseReason != CloseReason.UserClosing)
            {
                if (state.CurrentPageIndex != tabControl.SelectedIndex) state.IsChange = true;
                SaveCfg();
                DllUse.UnregisterHotKey(Handle, 1);
            }
            else
            {
                e.Cancel = true;
                Hide();
            }
        }

        private void FormMain_ResizeEnd(object sender, EventArgs e)
        {
            if (WindowState == FormWindowState.Normal && (state.WindowWidth != Size.Width || state.WindowHeight != Size.Height))
            {
                state.WindowWidth = Size.Width;
                state.WindowHeight = Size.Height;
                state.IsChange = true;
            }
        }

        private void FormMain_LocationChanged(object sender, EventArgs e)
        {
            if (WindowState == FormWindowState.Normal && (state.WindowX != Location.X || state.WindowY != Location.Y))
            {
                state.WindowX = Location.X;
                state.WindowY = Location.Y;
                state.IsChange = true;
            }
        }

        private void FormMain_MouseDown(object sender, MouseEventArgs e)
        {
            DllUse.ReleaseCapture();
            DllUse.SendMessage(Handle, 0x0112, 0xF010 + 0x0002, 0);
        }

        private void NotifyIcon_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Show();
                if (WindowState == FormWindowState.Minimized)
                {
                    WindowState = FormWindowState.Normal;
                }
                Activate();
            }
        }

        #endregion

        #region Page
        private void SetBackImg()
        {
            foreach (var page in state.Pages)
            {
                if (page.BackImageOn && System.IO.File.Exists(page.BackImage))
                {
                    try
                    {
                        using (Image image = Image.FromFile(page.BackImage))
                        {
                            page.MainView.BackgroundImage = new Bitmap(image);
                        }
                    }
                    catch { }
                }
            }
        }

        public void SetIcoSpacing()
        {
            foreach (MyPage page in state.Pages)
            {
                DllUse.SendMessage(page.MainView.Handle, 0x1035, 0, (0x10000 * state.IconSpacingY) + state.IconSpacingX);
            }
            Refresh();
        }

        public void FitButton()
        {
            for (int i = 0; i < state.Pages.Count; i++)
            {
                Button button = state.Pages[i].TabButton;
                if (i == tabControl.SelectedIndex)
                {
                    button.ForeColor = state.ColorF2;
                    button.BackColor = state.ColorB2;
                }
                else
                {
                    button.ForeColor = state.ColorF1;
                    button.BackColor = Color.Transparent;
                }
                button.FlatAppearance.BorderColor = state.ColorB2;
            }
        }

        private void Button_Click(object sender, EventArgs e)
        {
            int bi = 0;
            for (int i = 0; i < state.Pages.Count; i++)
            {
                if (state.Pages[i].TabButton == sender)
                {
                    bi = i;
                    break;
                }
            }
            if (bi != tabControl.SelectedIndex)
            {
                tabControl.SelectedIndex = bi;
                FitButton();
            }
        }

        private void AddPage(MyPage page)
        {
            page.MainView.DragDrop += ListViews_DragDrop;
            page.MainView.DragOver += ListView_DragOver;
            page.MainView.ItemDrag += ListView_ItemDrag;
            page.MainView.MouseClick += ListViews_MouseClick;
            page.MainView.DoubleClick += ListView_DoubleClick;
            page.MainView.MouseDown += ListView_MouseDown;
            page.MainView.KeyDown += ListView_KeyDown;
            tabControl.TabPages.Add(page.Tab);
            page.TabButton.Size = new Size(state.TabWidth, state.TabHeight);
            page.TabButton.Click += new EventHandler(Button_Click);
            panelButton.Controls.Add(page.TabButton);
        }

        private void AddPage(string pgname)
        {
            MyPage mypage = new MyPage(pgname);
            AddPage(mypage);
            state.Pages.Add(mypage);
        }

        private void RemovePage(int i)
        {
            var page = state.Pages[i];
            state.Pages.RemoveAt(i);
            tabControl.TabPages.RemoveAt(i);
            panelButton.Controls.Remove(page.TabButton);
            page.Dispose();
            FitButton();
        }

        #endregion

        #region ListViews
        private void ListViews_MouseClick(object sender, MouseEventArgs e)
        {
            if (!state.DoubleClickRun && e.Button == MouseButtons.Left && state.Pages[tabControl.SelectedIndex].MainView.SelectedItems.Count == 1)
                RunItem();
        }

        private void ListView_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (((ListView)sender).SelectedItems.Count > 0) RunItem();
                e.Handled = true;
            }
        }

        private void ListView_DoubleClick(object sender, EventArgs e)
        {
            if (state.DoubleClickRun) RunItem();
        }

        private void ListView_MouseDown(object sender, MouseEventArgs e)
        {
            Point p = ((ListView)sender).PointToClient(MousePosition);
            ListViewItem toitem = ((ListView)sender).GetItemAt(p.X, p.Y);
            if (toitem == null)
            {
                DllUse.ReleaseCapture();
                DllUse.SendMessage(Handle, 0x0112, 0xF010 + 0x0002, 0);
            }
        }

        private void ListView_ItemDrag(object sender, ItemDragEventArgs e) => ((ListView)sender).DoDragDrop(e.Item, DragDropEffects.Move);

        private void ListView_DragOver(object sender, DragEventArgs e)
        {
            e.Effect = DragDropEffects.Move;
            Point p = ((ListView)sender).PointToClient(MousePosition);
            ListViewItem item = ((ListView)sender).GetItemAt(p.X, p.Y);
            if (item != null && !item.Selected)
            {
                dragMove = item;
            }
        }

        private void ListViews_DragDrop(object sender, DragEventArgs e)
        {
            string[] s = (string[])e.Data.GetData(DataFormats.FileDrop);
            if (s != null && s.Length > 0)
            {
                AddFiles(s);
            }
            else
            {
                if (((ListView)sender).SelectedItems.Count == 0) return;
                Point p = ((ListView)sender).PointToClient(MousePosition);
                ListViewItem toitem = ((ListView)sender).GetItemAt(p.X, p.Y);
                ListViewItem fritem = ((ListView)sender).SelectedItems[0];
                if (dragMove != null && toitem != null && fritem != toitem)
                {
                    ((ListView)sender).BeginUpdate();
                    if (fritem.Index > toitem.Index)
                    {
                        ((ListView)sender).Items.RemoveAt(fritem.Index);
                        ((ListView)sender).Items.Insert(toitem.Index, fritem);
                    }
                    else if (fritem.Index < toitem.Index)
                    {
                        ((ListView)sender).Items.RemoveAt(fritem.Index);
                        ((ListView)sender).Items.Insert(toitem.Index + 1, fritem);
                    }
                    View view = ((ListView)sender).View;
                    if (view != View.Details && view != View.List)
                    {
                        ((ListView)sender).View = View.Details;
                        ((ListView)sender).View = view;
                    }
                    ((ListView)sender).EndUpdate();
                }
            }
        }

        private void RunItem()
        {
            var slitem = state.Pages[tabControl.SelectedIndex].MainView.SelectedItems[0];
            string path = slitem.SubItems[1].Text;
            string arg = slitem.SubItems[2].Text;
            bool runas = slitem.SubItems[3].Text.ToLower() == "true";
            try
            {
                RunIcon(path, arg, runas);
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message);
                return;
            }
            if (state.HideOnRun == !(ModifierKeys == Keys.Control))
            {
                Hide();
            }
        }

        private void RunIcon(string path, string arg, bool runas)
        {
            path = CheckPath(path).Trim('"');
            string dir = System.IO.Path.GetDirectoryName(path);
            if (path.Contains(" "))
            {
                path = $"\"{path}\"";
            }
            using (System.Diagnostics.Process p = new System.Diagnostics.Process())
            {
                if (runas)
                {
                    p.StartInfo.Verb = "runas";
                }
                p.StartInfo.UseShellExecute = true;
                p.StartInfo.FileName = path;
                p.StartInfo.Arguments = arg;
                p.StartInfo.WorkingDirectory = dir;
                p.Start();
                p.Close();
            }
        }

        private string CheckPath(string path)
        {
            if (System.IO.File.Exists($"{appdir}{path}") || System.IO.Directory.Exists($"{appdir}{path}")) return $"{appdir}{path}";
            return path;
        }

        private void AddFiles(string[] files)
        {
            MyPage page = state.Pages[tabControl.SelectedIndex];
            foreach (string item in files)
            {
                if (state.NoReadLnk == (ModifierKeys == Keys.Control) && item.ToLower().EndsWith(".lnk"))
                {
                    try
                    {
                        AddLink(item);
                    }
                    catch (Exception)
                    {
                        ManageCFG.AddFileInfoToPage(page, new IcoFileInfo(item));
                    }
                }
                else
                {
                    ManageCFG.AddFileInfoToPage(page, new IcoFileInfo(item));
                }
            }
            state.IsChange = true;
        }

        private void AddLink(string item)
        {
            MyPage page = state.Pages[tabControl.SelectedIndex];
            Type shellType = Type.GetTypeFromProgID("WScript.Shell");
            dynamic shell = Activator.CreateInstance(shellType);
            dynamic shortcut = shell.CreateShortcut(item);
            string path = shortcut.TargetPath;
            string args = shortcut.Arguments;
            System.Runtime.InteropServices.Marshal.ReleaseComObject(shortcut);
            System.Runtime.InteropServices.Marshal.ReleaseComObject(shell);
            IcoFileInfo icoFileInfolk = new IcoFileInfo(item)
            {
                Args = args
            };
            if (System.IO.File.Exists(path) || System.IO.Directory.Exists(path))
            {
                IcoFileInfo icoFileInfo = new IcoFileInfo(path)
                {
                    Name = icoFileInfolk.Name,
                    Args = args
                };
                ManageCFG.AddFileInfoToPage(page, icoFileInfo);
            }
            else
            {
                ManageCFG.AddFileInfoToPage(page, icoFileInfolk);
            }
        }

        #endregion

        #region MENU
        private void ContextMenuStripMain_Opening(object sender, CancelEventArgs e)
        {
            bool b = state.Pages.Count > 0 && state.Pages[tabControl.SelectedIndex].MainView.SelectedItems.Count > 0;
            RunAsAdminToolStripMenuItem.Visible = b;
            RemoveToolStripMenuItem.Visible = b;
            ShowFileToolStripMenuItem.Visible = b;
            EditToolStripMenuItem.Visible = b;
            bool haspg = tabControl.TabPages.Count > 0;
            toolStripMenuItem1.Visible = haspg;
            RemovePageToolStripMenuItem.Visible = haspg;
            ViewToolStripMenuItem.Visible = haspg;
            AddToolStripMenuItem.Visible = haspg;
            ClearToolStripMenuItem.Visible = haspg && state.Pages[tabControl.SelectedIndex].MainView.Items.Count > 0;
            EditPageToolStripMenuItem.Visible = haspg;
        }

        private void BigIconsToolStripMenuItem_Click(object sender, EventArgs e) => state.Pages[tabControl.SelectedIndex].MainView.View = View.LargeIcon;
        private void SmallIconsToolStripMenuItem_Click(object sender, EventArgs e) => state.Pages[tabControl.SelectedIndex].MainView.View = View.SmallIcon;
        private void DetailToolStripMenuItem_Click(object sender, EventArgs e) => state.Pages[tabControl.SelectedIndex].MainView.View = View.Details;
        private void ListToolStripMenuItem_Click(object sender, EventArgs e) => state.Pages[tabControl.SelectedIndex].MainView.View = View.List;
        private void TileToolStripMenuItem_Click(object sender, EventArgs e) => state.Pages[tabControl.SelectedIndex].MainView.View = View.Tile;

        private void AddFileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Multiselect = true;
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    AddFiles(openFileDialog.FileNames);
                    state.IsChange = true;
                }
            }
        }

        private void AddDirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog folder = new FolderBrowserDialog())
            {
                if (folder.ShowDialog() == DialogResult.OK)
                {
                    AddFiles(new string[] { folder.SelectedPath });
                    state.IsChange = true;
                }
            }
        }

        private void AddNewToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (EditIco editIco = new EditIco(new IcoFileInfo("")))
            {
                editIco.TopMost = TopMost;
                if (editIco.ShowDialog() == DialogResult.OK)
                {
                    ManageCFG.AddFileInfoToPage(state.Pages[tabControl.SelectedIndex], editIco.f);
                    state.IsChange = true;
                }
            }
        }

        private void RemoveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MyPage page = state.Pages[tabControl.SelectedIndex];
            int j = page.MainView.SelectedItems[0].Index;
            if (page.MainView.SelectedItems.Count > 0)
            {
                if (MessageBox.Show(this, "确定要删除选择的项目吗？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                {
                    page.MainView.Items.RemoveAt(j);
                    page.LargeImageList.Images[j].Dispose();
                    page.SmallImageList.Images[j].Dispose();
                    if (j < page.MainView.Items.Count)
                    {
                        page.MainView.Items[j].Selected = true;
                    }
                    else if (page.MainView.Items.Count > 0)
                    {
                        page.MainView.Items[j - 1].Selected = true;
                    }
                    state.IsChange = true;
                }
            }
        }

        private void ShowFileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ListView lv = state.Pages[tabControl.SelectedIndex].MainView;
            if (lv.SelectedItems.Count > 0)
            {
                using (System.Diagnostics.Process p = new System.Diagnostics.Process())
                {
                    string ffull = lv.SelectedItems[0].SubItems[1].Text;
                    if (ffull.Contains(" "))
                    {
                        ffull = $"\"{ffull}\"";
                    }
                    p.StartInfo.FileName = "Explorer.exe";
                    p.StartInfo.Arguments = $"/e,/select,{ffull}";
                    p.Start();
                    p.Close();
                }
            }
        }

        private void ClearToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MyPage page = state.Pages[tabControl.SelectedIndex];
            if (page.MainView.Items.Count >= 1 && MessageBox.Show(this, "确定要删除所有项目？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
            {
                page.MainView.Items.Clear();
                page.LargeImageList.Images.Clear();
                page.SmallImageList.Images.Clear();
            }
        }

        private void RunAsAdminToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var lv = state.Pages[tabControl.SelectedIndex].MainView;
            int i = lv.SelectedItems[0].Index;
            if (lv.SelectedItems.Count == 1)
            {
                string path = lv.Items[i].SubItems[1].Text;
                string arg = lv.Items[i].SubItems[2].Text;
                try
                {
                    RunIcon(path, arg, true);
                }
                catch (Exception exception)
                {
                    MessageBox.Show(exception.Message);
                    return;
                }
                if (state.HideOnRun)
                {
                    Hide();
                }
            }
        }

        private void EditToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var page = state.Pages[tabControl.SelectedIndex];
            if (page.MainView.SelectedItems.Count > 0)
            {
                int i = page.MainView.SelectedItems[0].Index;
                IcoFileInfo f1 = new IcoFileInfo(page.MainView.SelectedItems[0].SubItems[1].Text)
                {
                    Name = page.MainView.SelectedItems[0].Text,
                    Args = page.MainView.SelectedItems[0].SubItems[2].Text,
                    RunAsA = page.MainView.SelectedItems[0].SubItems[3].Text.ToLower() == "true"
                };
                using (EditIco editIco = new EditIco(f1))
                {
                    editIco.TopMost = TopMost;
                    if (editIco.ShowDialog() == DialogResult.OK)
                    {
                        if (page.MainView.Items[i].SubItems[1].Text != editIco.f.FullName)
                        {
                            page.SmallImageList.Images[page.MainView.Items[i].ImageIndex] = FilesystemIcons.GiveIcon(editIco.f.FullName, true).ToBitmap();
                            page.LargeImageList.Images[page.MainView.Items[i].ImageIndex] = FilesystemIcons.GiveIcon(editIco.f.FullName, false).ToBitmap();
                        }
                        page.MainView.Items[i].Text = editIco.f.Name;
                        page.MainView.Items[i].SubItems[1].Text = editIco.f.FullName;
                        page.MainView.Items[i].SubItems[2].Text = editIco.f.Args;
                        page.MainView.Items[i].SubItems[3].Text = editIco.f.RunAsA.ToString();
                        string tip = $"{editIco.f.Name}\n链接：{editIco.f.FullName}";
                        if (!string.IsNullOrEmpty(editIco.f.Args))
                        {
                            tip += $"\n参数：{editIco.f.Args}";
                        }
                        page.MainView.Items[i].ToolTipText = tip;
                        state.IsChange = true;
                    }
                }
            }
        }

        private void EditPageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (EditPage editPage = new EditPage(this, tabControl.SelectedIndex))
            {
                editPage.ShowDialog();
                state.IsChange = true;
            }
        }

        private void ManagePagesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (ManagePages managePage = new ManagePages(this))
            {
                if (managePage.ShowDialog() == DialogResult.OK)
                {
                    SuspendLayout();
                    List<MyPage> oldPage = new List<MyPage>();
                    for (int i = 0; i < state.Pages.Count; i++)
                    {
                        oldPage.Add(state.Pages[i]);
                    }

                    tabControl.TabPages.Clear();
                    panelButton.Controls.Clear();
                    state.Pages.Clear();

                    List<int> ints = new List<int>();
                    for (int i = 0; i < managePage.listView.Items.Count; i++)
                    {
                        if (string.IsNullOrEmpty(managePage.listView.Items[i].Text))
                        {
                            AddPage(managePage.listView.Items[i].SubItems[1].Text);
                        }
                        else
                        {
                            int oldi = int.Parse(managePage.listView.Items[i].Text);
                            ints.Add(oldi);
                            state.Pages.Add(oldPage[oldi]);
                            tabControl.TabPages.Add(oldPage[oldi].Tab);
                            panelButton.Controls.Add(oldPage[oldi].TabButton);
                        }
                    }
                    for (int i = 0; i < oldPage.Count; i++)
                    {
                        if (!ints.Contains(i))
                        {
                            oldPage[i].Dispose();
                        }
                    }
                    FitButton();
                    ResumeLayout();
                    state.IsChange = true;
                }
            }
        }

        private void AddPageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (InputName nameTab = new InputName(null))
            {
                nameTab.TopMost = TopMost;
                if (nameTab.ShowDialog() == DialogResult.OK)
                {
                    AddPage(nameTab.name);
                    tabControl.SelectedIndex = tabControl.TabPages.Count - 1;
                    FitButton();
                    state.IsChange = true;
                }
            }
        }

        private void RemovePageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int i = tabControl.SelectedIndex;
            if (i > -1 && MessageBox.Show(this, "确定要删除选择的项目吗？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
            {
                RemovePage(i);
                state.IsChange = true;
            }
        }

        private void SettingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (Setting setting = new Setting(this))
            {
                if (sender == SettingToolStripMenuItem)
                {
                    setting.StartPosition = FormStartPosition.CenterParent;
                }
                setting.ShowDialog();
            }
            SetIcoSpacing();
            Activate();
            state.IsChange = true;
            notifyIcon.Text = Text.Length < 64 ? Text : Text.Substring(0, 63);
            DllUse.UnregisterHotKey(Handle, 1);
            if (state.HotKeyEnabled) OnHotKey();
        }

        private void ExitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            goexit = true;
            Close();
        }
        #endregion
    }


    public class IcoFileInfo
    {
        public IcoFileInfo(string filename)
        {
            FullName = filename;
            Args = "";
            RunAsA = false;
            NameWithEx = System.IO.Path.GetFileName(filename);
            if (System.IO.Directory.Exists(filename))
            {
                Name = System.IO.Path.GetFileName(filename);
            }
            else
            {
                Name = System.IO.Path.GetFileNameWithoutExtension(filename);
            }
        }
        public string Name { get; set; }
        public string NameWithEx { get; set; }
        public string FullName { set; get; }
        public string Args { set; get; }
        public bool RunAsA { set; get; }
    }

    public class MyTabControl : TabControl
    {
        public MyTabControl()
        {
            Dock = DockStyle.Fill;
            Alignment = TabAlignment.Bottom;
            Multiline = true;
            SizeMode = TabSizeMode.Fixed;
            Margin = new Padding(0);
            Padding = new Point(0, 0);
            ItemSize = new Size(0, 1);
            TabStop = false;
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == 0x1328 && !DesignMode)
            {
                m.Result = (IntPtr)1;
                return;
            }
            base.WndProc(ref m);
        }
    }

    public class MyPage
    {
        public MyPage(string pageName)
        {
            LargeImageList = new ImageList()
            {
                ImageSize = new Size(32, 32),
                ColorDepth = ColorDepth.Depth32Bit
            };
            SmallImageList = new ImageList
            {
                ImageSize = new Size(16, 16),
                ColorDepth = ColorDepth.Depth32Bit
            };
            MainView = new ListView()
            {
                LargeImageList = LargeImageList,
                SmallImageList = SmallImageList,
                AllowDrop = true,
                BorderStyle = BorderStyle.None,
                Dock = DockStyle.Fill,
                HideSelection = false,
                Location = new Point(0, 0),
                Margin = new Padding(0),
                Padding = new Padding(0),
                MultiSelect = false,
                ShowItemToolTips = true
            };
            MainView.Columns.Add("名称", 100, HorizontalAlignment.Left);
            MainView.Columns.Add("路径", 300, HorizontalAlignment.Left);
            MainView.Columns.Add("参数", 100, HorizontalAlignment.Left);
            MainView.Columns.Add("管理员权限", 100, HorizontalAlignment.Left);
            Tab = new TabPage
            {
                Location = new Point(0),
                Margin = new Padding(0),
                Padding = new Padding(0),
            };
            Tab.Controls.Add(MainView);
            TabButton = new Button()
            {
                FlatStyle = FlatStyle.Flat,
                Margin = new Padding(0),
                Padding = new Padding(0),
                Text = pageName,
                UseVisualStyleBackColor = false
            };
        }
        public string Name
        {
            get => TabButton.Text;
            set => TabButton.Text = value;
        }
        public string BackImage { get; set; } = "";
        public bool BackImageOn { get; set; } = false;
        public TabPage Tab { get; set; }
        public ListView MainView { get; set; }
        public Button TabButton { get; set; }
        public ImageList LargeImageList { get; set; }
        public ImageList SmallImageList { get; set; }
        public void Dispose()
        {
            MainView?.BackgroundImage?.Dispose();
            MainView?.Dispose();
            LargeImageList?.Dispose();
            SmallImageList?.Dispose();
            Tab?.Dispose();
            TabButton?.Dispose();
        }
    }
}
