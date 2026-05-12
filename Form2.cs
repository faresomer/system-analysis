using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
            dataGridView1.DataSource = DatabaseHelper.GetAllStudents();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Form form3 = new Form3();
            this.Hide();
            form3.ShowDialog();
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
                string.IsNullOrWhiteSpace(textBox2.Text) ||
                string.IsNullOrWhiteSpace(textBox3.Text) ||
                string.IsNullOrWhiteSpace(textBox4.Text))
            {
                MessageBox.Show("all fields are required", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (DatabaseHelper.StudentExists(textBox3.Text.Trim()))
            {
                MessageBox.Show("id already exists", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DatabaseHelper.AddStudent(
                textBox1.Text.Trim(),
                textBox2.Text.Trim(),
                textBox3.Text.Trim(),
                textBox4.Text.Trim());

            dataGridView1.DataSource = DatabaseHelper.GetAllStudents();
            MessageBox.Show("saved");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox3.Text))
            {
                MessageBox.Show("enter id first", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int rowsAffected = DatabaseHelper.DeleteStudent(textBox3.Text.Trim());
            dataGridView1.DataSource = DatabaseHelper.GetAllStudents();

            if (rowsAffected == 0)
            {
                MessageBox.Show("id not found", "info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form form4 = new Form4();
            form4.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
