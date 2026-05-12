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

namespace WindowsFormsApp1
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Email.Text) || string.IsNullOrWhiteSpace(Password.Text))
            {
                MessageBox.Show("email and password are required", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string txt = Email.Text + "@" + Password.Text;

            File.WriteAllText(DatabaseHelper.GetUserFilePath(), txt);

            MessageBox.Show("The password has been changed successfully", "saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }
    }
}
