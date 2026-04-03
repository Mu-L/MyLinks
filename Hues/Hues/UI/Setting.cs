using Microsoft.Win32;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Hues
{
    public partial class Setting : Form
    {
        private readonly FormMain f1;
        private readonly AppState state;
        public Setting(FormMain form1)
        {
            InitializeComponent();
            f1 = form1;
            state = f1.state;
            labelVer.Text += f1.VER;
            TopMost = f1.TopMost;
            textBoxTitle.Text = f1.Text;
            checkBoxHideStart.Checked = state.HideOnStart;
            checkBoxHideRun.Checked = state.HideOnRun;
            checkBoxTopmost.Checked = f1.TopMost;
            checkBoxNotExit.Checked = state.NoExit;
            checkBoxNoReadLnk.Checked = state.NoReadLnk;
            checkBoxDClick.Checked = state.DoubleClickRun;
            checkBoxStateBar.Checked = f1.ShowInTaskbar;
            checkBoxFormIcon.Checked = f1.ShowIcon;
            checkBoxAutoStart.Checked = IsAutoStart(null);
            numericUpDownC.Value = state.IconSpacingX;
            numericUpDownL.Value = state.IconSpacingY;
            numericUpDownLabW.Value = state.TabWidth;
            numericUpDownLabH.Value = state.TabHeight;
            comboBoxTabLoac.SelectedIndex = (int)(f1.panelButton.Dock - 1);
            checkBoxRev.Checked = state.LabelRev;
            pictureBoxB1.BackColor = state.ColorB1;
            pictureBoxB2.BackColor = state.ColorB2;
            pictureBoxF1.BackColor = state.ColorF1;
            pictureBoxF2.BackColor = state.ColorF2;
            checkBoxAutoStart.Click += CheckBoxAutoStart_Click;
            checkBoxHideStart.CheckedChanged += CheckBoxHideStart_CheckedChanged;
            checkBoxTopmost.CheckedChanged += CheckBoxTopmost_CheckedChanged;
            checkBoxDClick.CheckedChanged += CheckBoxDClick_CheckedChanged;
            checkBoxHideRun.CheckedChanged += CheckBoxHideRun_CheckedChanged;
            checkBoxNotExit.CheckedChanged += CheckBoxNotExit_CheckedChanged;
            checkBoxNoReadLnk.CheckedChanged += CheckBoxNoReadLnk_CheckedChanged;
            checkBoxFormIcon.CheckedChanged += CheckBoxFormIcon_CheckedChanged;
            checkBoxRev.CheckedChanged += CheckBoxRev_CheckedChanged;
            comboBoxTabLoac.SelectedIndexChanged += ComboBoxTabLoac_SelectedIndexChanged;
            numericUpDownLabW.ValueChanged += NumericUpDownLab_ValueChanged;
            numericUpDownLabH.ValueChanged += NumericUpDownLab_ValueChanged;
            numericUpDownL.ValueChanged += NumericUpDown_ValueChanged;
            numericUpDownC.ValueChanged += NumericUpDown_ValueChanged;
            FormClosing += Setting_FormClosing;
            checkBoxHotKey.Checked = state.HotKeyEnabled;
            comboBoxKey1.Text = state.HotKey1;
            comboBoxKey2.Text = state.HotKey2;
            comboBoxKey1.Enabled = checkBoxHotKey.Checked;
            comboBoxKey2.Enabled = checkBoxHotKey.Checked;
            checkBoxHotKey.CheckedChanged += CheckBoxHotKey_CheckedChanged;
            linkLabelHome.LinkClicked += (s, e) => System.Diagnostics.Process.Start("https://github.com/GuiWonder/Hues");
        }

        private void CheckBoxHotKey_CheckedChanged(object sender, EventArgs e)
        {
            comboBoxKey1.Enabled = checkBoxHotKey.Checked;
            comboBoxKey2.Enabled = checkBoxHotKey.Checked;
        }

        private bool IsAutoStart(bool? isOn)
        {
            string appPath = f1.apppath;
            string appName = f1.appname;
            if (appPath.Contains(" "))
            {
                appPath = $"\"{appPath}\"";
            }
            RegistryKey rgk = Registry.CurrentUser.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run", true)
                ?? Registry.CurrentUser.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run");
            if (isOn == true)
            {
                rgk.SetValue(appName, appPath);
            }
            if (isOn == false)
            {
                rgk.DeleteValue(appName, false);
            }
            return rgk.GetValue(appName) != null;
        }

        private void Setting_FormClosing(object sender, FormClosingEventArgs e)
        {
            f1.ShowInTaskbar = checkBoxStateBar.Checked;
            state.HotKeyEnabled = checkBoxHotKey.Checked;
            state.HotKey1 = comboBoxKey1.Text;
            state.HotKey2 = comboBoxKey2.Text;
        }
        private void CheckBoxHideStart_CheckedChanged(object sender, EventArgs e) => state.HideOnStart = checkBoxHideStart.Checked;
        private void CheckBoxHideRun_CheckedChanged(object sender, EventArgs e) => state.HideOnRun = checkBoxHideRun.Checked;
        private void CheckBoxTopmost_CheckedChanged(object sender, EventArgs e) => f1.TopMost = checkBoxTopmost.Checked;
        private void CheckBoxNotExit_CheckedChanged(object sender, EventArgs e) => state.NoExit = checkBoxNotExit.Checked;
        private void TextBoxTitle_TextChanged(object sender, EventArgs e) => f1.Text = textBoxTitle.Text;
        private void CheckBoxNoReadLnk_CheckedChanged(object sender, EventArgs e) => state.NoReadLnk = checkBoxNoReadLnk.Checked;
        private void CheckBoxDClick_CheckedChanged(object sender, EventArgs e) => state.DoubleClickRun = checkBoxDClick.Checked;
        private void CheckBoxFormIcon_CheckedChanged(object sender, EventArgs e) => f1.ShowIcon = checkBoxFormIcon.Checked;

        private void CheckBoxAutoStart_Click(object sender, EventArgs e)
        {
            try
            {
                IsAutoStart(checkBoxAutoStart.Checked);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        private void CheckBoxRev_CheckedChanged(object sender, EventArgs e)
        {
            int i = comboBoxTabLoac.SelectedIndex;
            state.LabelRev = checkBoxRev.Checked;
            f1.panelButton.FlowDirection = checkBoxRev.Checked ? (FlowDirection)((i / 2) + 2) : (FlowDirection)(i / 2);
        }


        private void ComboBoxTabLoac_SelectedIndexChanged(object sender, EventArgs e)
        {
            int i = comboBoxTabLoac.SelectedIndex;
            f1.panelButton.Dock = (DockStyle)(i + 1);
            f1.panelButton.FlowDirection = checkBoxRev.Checked ? (FlowDirection)((i / 2) + 2) : (FlowDirection)(i / 2);
            f1.FitButton();
        }

        private void PictureBox_Click(object sender, EventArgs e)
        {
            using (ColorDialog colorDialog = new ColorDialog())
            {
                if (colorDialog.ShowDialog() == DialogResult.OK)
                {
                    ((PictureBox)sender).BackColor = colorDialog.Color;
                }
            }
            FitColor();
        }

        private void FitColor()
        {
            state.ColorB1 = pictureBoxB1.BackColor;
            state.ColorB2 = pictureBoxB2.BackColor;
            state.ColorF1 = pictureBoxF1.BackColor;
            state.ColorF2 = pictureBoxF2.BackColor;
            f1.panelButton.BackColor = pictureBoxB1.BackColor;
            f1.FitButton();
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("确定要载入预设值？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
            {
                pictureBoxB1.BackColor = Color.White;
                pictureBoxB2.BackColor = Color.LightBlue;
                pictureBoxF1.BackColor = Color.Black;
                pictureBoxF2.BackColor = Color.Black;
                FitColor();
            }
        }

        private void NumericUpDown_ValueChanged(object sender, EventArgs e)
        {
            state.IconSpacingX = (int)numericUpDownC.Value;
            state.IconSpacingY = (int)numericUpDownL.Value;
            f1.SetIcoSpacing();
        }

        private void NumericUpDownLab_ValueChanged(object sender, EventArgs e)
        {
            state.TabWidth = (int)numericUpDownLabW.Value;
            state.TabHeight = (int)numericUpDownLabH.Value;
            Size size = new Size(state.TabWidth, state.TabHeight);
            foreach (var page in state.Pages)
            {
                page.TabButton.Size = size;
            }
            f1.panelButton.Size = size;
        }
    }
}
