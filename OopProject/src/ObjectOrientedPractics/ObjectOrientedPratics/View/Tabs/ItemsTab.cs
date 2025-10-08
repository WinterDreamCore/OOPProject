using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ObjectOrientedPratics.Model;

namespace ObjectOrientedPratics.View.Tabs
{
    public partial class ItemsTab : UserControl
    {

        public ItemsTab()
        {

            InitializeComponent();
        }
        private List<Item> items = new List<Item>();
        private void AddButton_Click(object sender, EventArgs e)
        {
            string name = NameTextBox.Text;
            string info = DescriptionTextBox.Text;
            float cost = float.Parse(CostTextBox.Text);
            Item newitem = new Item(name, info, cost);
            items.Add(newitem);
            ItemsListBox.Items.Add(newitem.Name);
        }

        private void RemoveButton_Click(object sender, EventArgs e)
        {
            if (ItemsListBox.SelectedIndex != -1)
            {
                ItemsListBox.Items.RemoveAt(ItemsListBox.SelectedIndex);
            }
        }

        private void CostTextBox_TextChanged(object sender, EventArgs e)
        {
            if (ItemsListBox.SelectedIndex != -1)
            {
                int index = ItemsListBox.SelectedIndex;
                float cost = items[index].Cost;
                items[index].Cost = float.Parse(CostTextBox.Text);
            }
        }

        private void NameTextBox_TextChanged(object sender, EventArgs e)
        {
            if (ItemsListBox.SelectedIndex != -1)
            {
                int index = ItemsListBox.SelectedIndex;
                string name = items[index].Name;
                items[index].Name = NameTextBox.Text;
            }
        }

        private void DescriptionTextBox_TextChanged(object sender, EventArgs e)
        {
            if (ItemsListBox.SelectedIndex != -1)
            {
                int index = ItemsListBox.SelectedIndex;
                string info = items[index].Info;
                items[index].Info = DescriptionTextBox.Text;
            }
        }

        private void LabelForName_Click(object sender, EventArgs e)
        {

        }

        private void ItemsListBox_SelectedIndexChanged(object sender, EventArgs e)  
        {
            if (ItemsListBox.SelectedIndex != -1)
            {
                int index = ItemsListBox.SelectedIndex;
                IDTextBox.Text = items[index].Id.ToString();
                CostTextBox.Text = items[index].Cost.ToString();
                DescriptionTextBox.Text = items[index].Info;
                NameTextBox.Text = items[index].Name;

            }
        }
    }
}
