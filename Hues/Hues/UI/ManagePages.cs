using System;
using System.Windows.Forms;

namespace Hues
{
    public partial class ManagePages : Form
    {
        private readonly FormMain f1;
        private bool IsChanged = false;

        public ManagePages(FormMain form1)
        {
            InitializeComponent();
            f1 = form1;
            TopMost = f1.TopMost;
            listView.Columns.Add("序号", 40, HorizontalAlignment.Right);
            listView.Columns.Add("名称", 170, HorizontalAlignment.Left);
            for (int i = 0; i < f1.state.Pages.Count; i++)
            {
                ListViewItem lvitem = new ListViewItem { Text = i.ToString() };
                lvitem.SubItems.Add(f1.state.Pages[i].Name);
                listView.Items.Add(lvitem);
            }
            buttonAdd.Click += ButtonListView_Click;
            buttonInsert.Click += ButtonListView_Click;
            buttonUp.Click += ButtonListView_Click;
            buttonDown.Click += ButtonListView_Click;
            buttonRemove.Click += ButtonListView_Click;
            buttonClear.Click += ButtonListView_Click;
            buttonOK.Click += ButtonOK_Click;
            IsChanged = false;
        }


        private void ButtonOK_Click(object sender, EventArgs e) => DialogResult = IsChanged ? DialogResult.OK : DialogResult.Cancel;

        private void ButtonListView_Click(object sender, EventArgs e)
        {
            if (sender == buttonAdd)
            {
                using (InputName nameTab = new InputName(null))
                {
                    nameTab.TopMost = TopMost;
                    if (nameTab.ShowDialog() == DialogResult.OK)
                    {
                        ListViewItem item = new ListViewItem();
                        item.SubItems.Add(nameTab.name);
                        listView.Items.Add(item);
                        listView.Items[listView.Items.Count - 1].Selected = true;
                        IsChanged = true;
                    }
                }
            }
            else if (sender == buttonClear)
            {
                if (listView.Items.Count > 0 && MessageBox.Show(this, "确定要清空所有页面吗？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                {
                    listView.Items.Clear();
                    IsChanged = true;
                }
            }
            else if (listView.SelectedItems.Count > 0)
            {
                if (sender == buttonInsert)
                {
                    using (InputName nameTab = new InputName(null))
                    {
                        nameTab.TopMost = TopMost;
                        if (nameTab.ShowDialog() == DialogResult.OK)
                        {
                            ListViewItem item = new ListViewItem();
                            item.SubItems.Add(nameTab.name);
                            listView.Items.Insert(listView.SelectedItems[0].Index, item);
                            IsChanged = true;
                        }
                    }
                }
                else if (sender == buttonUp)
                {
                    int i = listView.SelectedItems[0].Index;
                    if (i > 0)
                    {
                        ListViewItem listViewItem = listView.SelectedItems[0];
                        listView.Items.RemoveAt(i);
                        listView.Items.Insert(i - 1, listViewItem);
                        IsChanged = true;
                    }
                }
                else if (sender == buttonDown)
                {
                    int i = listView.SelectedItems[0].Index;
                    if (listView.SelectedItems[0].Index < listView.Items.Count - 1)
                    {
                        ListViewItem listViewItem = listView.SelectedItems[0];
                        listView.Items.RemoveAt(i);
                        listView.Items.Insert(i + 1, listViewItem);
                        IsChanged = true;
                    }
                }
                else if (sender == buttonRemove && MessageBox.Show(this, "确定要移除所选项目吗？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                {
                    int i = listView.SelectedItems[0].Index;
                    listView.SelectedItems[0].Remove();
                    if (i < listView.Items.Count)
                    {
                        listView.Items[i].Selected = true;
                    }
                    else if (listView.Items.Count > 0)
                    {
                        listView.Items[i - 1].Selected = true;
                    }
                    IsChanged = true;
                }
            }
        }
    }
}
