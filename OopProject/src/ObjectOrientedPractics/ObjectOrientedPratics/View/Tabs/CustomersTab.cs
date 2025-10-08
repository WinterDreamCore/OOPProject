using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using ObjectOrientedPratics.Model;

namespace ObjectOrientedPratics.View.Tabs
{
    public partial class CustomersTab : UserControl
    {
        public CustomersTab()
        {
            
            InitializeComponent();
        }
        private List<Customer> customers = new List<Customer>();
        private void CustomerAddButon_Click(object sender, EventArgs e)
        {
            string fullname = CustomerFullNameTextBox.Text;
            string adress = CustomerAdressTextBox.Text;

            Customer newCustomer = new Customer(fullname,adress);
            customers.Add(newCustomer);

            CustomersListBox.Items.Add(newCustomer.FullName);
        }

        private void CustomerRemoveButton_Click(object sender, EventArgs e)
        {
            if (CustomersListBox.SelectedIndex != -1)
            {
                CustomersListBox.Items.RemoveAt(CustomersListBox.SelectedIndex);
            }
        }
        private void CustomerFullNameTextBox_TextChanged(object sender, EventArgs e)
        {
            if (CustomersListBox.SelectedIndex != -1)
            {
                int index = CustomersListBox.SelectedIndex;
                string fullname = customers[index].FullName;
                fullname = CustomersListBox.Text;
            }
        }

        private void CustomerAdressTextBox_TextChanged(object sender, EventArgs e)
        {
            if (CustomersListBox.SelectedIndex != -1)
            {
                int index = CustomersListBox.SelectedIndex;
                string info = customers[index].Address;
                info = CustomerAdressTextBox.Text;
            }
        }

        private void CustomersListBox_Click(object sender, EventArgs e)
        {
            if (CustomersListBox.SelectedIndex != -1)
            {
                int index = CustomersListBox.SelectedIndex;
                string adress = customers[index].Address;
                string fullname = customers[index].FullName;

                CustomerAdressTextBox.Text = adress;
                CustomerFullNameTextBox.Text = fullname;
                CustomerIDTextBox.Text = customers[index].Id.ToString();

            }
        }

        private void splitContainerForCustomers_Panel2_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
