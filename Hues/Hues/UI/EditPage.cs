using System;
using System.Drawing;
using System.Windows.Forms;

namespace Hues
{
    public partial class EditPage : Form
    {
        readonly FormMain f1;
        readonly MyPage page;
        public EditPage(FormMain form1, int i)
        {
            InitializeComponent();
            f1 = form1;
            page = f1.state.Pages[i];
            checkBoxBG.Checked = page.MainView.BackgroundImage != null;
            TopMost = f1.TopMost;
            textBoxImg.Text = page.BackImage;
            checkBoxTiled.Checked = page.MainView.BackgroundImageTiled;
            textBoxImg.Enabled = checkBoxBG.Checked;
            checkBoxTiled.Enabled = checkBoxBG.Checked;
            linkLabelBKImage.Enabled = checkBoxBG.Checked;
            textBoxTitle.Text = page.Name;
            pictureBoxFore.BackColor = page.MainView.ForeColor;
            pictureBoxBack.BackColor = page.MainView.BackColor;
        }

        private void TextBoxTitle_TextChanged(object sender, EventArgs e) => page.Name = textBoxTitle.Text;

        private void CheckBoxBG_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxBG.Checked)
            {
                SetBKImage(textBoxImg.Text);
            }
            else
            {
                var old = page.MainView.BackgroundImage;
                page.MainView.BackgroundImage = null;
                old?.Dispose();
            }
            textBoxImg.Enabled = checkBoxBG.Checked;
            checkBoxTiled.Enabled = checkBoxBG.Checked;
            linkLabelBKImage.Enabled = checkBoxBG.Checked;
        }

        private void LinkLabelBKImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "图片文件|*.jpg;*.jpeg;*.png;*.bmp;*.gif;*.wmf|所有文件|*",
                Multiselect = false
            })
            {
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    textBoxImg.Text = openFileDialog.FileName;
                    SetBKImage(openFileDialog.FileName);
                }
            }
        }

        private void TextBoxImg_DragDrop(object sender, DragEventArgs e)
        {
            ((TextBox)sender).Text = ((string[])e.Data.GetData(DataFormats.FileDrop))[0];
            SetBKImage(((TextBox)sender).Text);
        }

        private void TextBoxImg_DragEnter(object sender, DragEventArgs e) => e.Effect = e.Data.GetDataPresent(DataFormats.FileDrop) ? DragDropEffects.All : DragDropEffects.None;

        private void TextBoxImg_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Return)
            {
                if (!string.IsNullOrWhiteSpace(textBoxImg.Text))
                {
                    SetBKImage(textBoxImg.Text.Trim());
                }
                e.Handled = true;
            }
        }

        private void SetBKImage(string imgfile)
        {
            if (System.IO.File.Exists(imgfile))
            {
                try
                {
                    using (Image image = Image.FromFile(imgfile))
                    {
                        var old = page.MainView.BackgroundImage;
                        page.MainView.BackgroundImage = new Bitmap(image);
                        old?.Dispose();
                    }
                    page.BackImage = imgfile;
                }
                catch (Exception)
                {
                    MessageBox.Show(this, "文件读取错误！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else if (!string.IsNullOrWhiteSpace(imgfile))
            {
                MessageBox.Show(this, $"文件{imgfile}不存在！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CheckBoxTiled_CheckedChanged(object sender, EventArgs e) => page.MainView.BackgroundImageTiled = checkBoxTiled.Checked;

        private void PictureBoxFore_Click(object sender, EventArgs e)
        {
            using (ColorDialog colorDialog = new ColorDialog())
            {
                if (colorDialog.ShowDialog() == DialogResult.OK)
                {
                    pictureBoxFore.BackColor = colorDialog.Color;
                    page.MainView.ForeColor = colorDialog.Color;
                }
            }
        }

        private void PictureBoxBack_Click(object sender, EventArgs e)
        {
            using (ColorDialog colorDialog = new ColorDialog())
            {
                if (colorDialog.ShowDialog() == DialogResult.OK)
                {
                    pictureBoxBack.BackColor = colorDialog.Color;
                    page.MainView.BackColor = colorDialog.Color;
                }
            }
        }
    }
}
