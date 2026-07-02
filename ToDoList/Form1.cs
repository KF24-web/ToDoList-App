using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ToDoList
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            if (File.Exists("tasks.txt"))
            {
                string[] tasks = File.ReadAllLines("tasks.txt");
                lstItems.Items.AddRange(tasks);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (btnAdd.Enabled)
            {
                string task = txtAdd.Text;
                if (!string.IsNullOrWhiteSpace(task))
                {
                    lstItems.Items.Add(task); 
                    txtAdd.Clear();
                }
                else
                {
                    MessageBox.Show("Please enter a task.");
                }
            }
        }

        private void txtAdd_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (lstItems.SelectedItem != null)
            {
                lstItems.Items.Remove(lstItems.SelectedItem);
            }
            else
            {
                MessageBox.Show("Please select a task to remove.");
            }
        }
        private void btnClear_Click(object sender, EventArgs e)
        {
            lstItems.Items.Clear();
            lstItems.Focus();
        }

        

        private void btnClose_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to exit?","Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Close();
            }
        }
    }
}
