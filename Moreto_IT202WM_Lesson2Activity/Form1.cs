using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Moreto_IT202WM_Lesson2Activity
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

    

     
        

        private void label25_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            if (new OpenFileDialog().ShowDialog() == DialogResult.OK)
                pictureBox1.ImageLocation = new OpenFileDialog().FileName;
        }

        private void textBox21_TextChanged(object sender, EventArgs e)
        {

        }

        private void browseButton_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif|All Files|*.*";
            openFileDialog.Title = "Select an Image";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.ImageLocation = openFileDialog.FileName;
            }
        }

        private void total_units_TextChanged(object sender, EventArgs e)
        {

        }

        private void total_tuition_and_fees_TextChanged(object sender, EventArgs e)
        {

        }

        private void total_school_fees_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            comboBox1.Items.Add("Bachelor of Science in Electronics Engineering (BSECE");
            comboBox1.Items.Add("Bachelor of Science in Computer Engineering (BSCPE)");
            comboBox1.Items.Add("Bachelor of Science in Electrical Engineering (BSEE)");
            comboBox1.Items.Add("Bachelor of Science in Civil Engineering");
            comboBox1.Items.Add("Bachelor of Science in Industrial Engineering");
            comboBox1.Items.Add("Bachelor of Science in Mechanical Engineering");
            comboBox1.Items.Add("Bachelor of Science in Aeronotical Engineering");
        }

        private void new_or_cancelButton_Click(object sender, EventArgs e)
        {
          
                foreach (Control c in this.Controls)
                {
                    if (c is TextBox)
                    {
                        ((TextBox)c).Clear();

                    }
                }
          
        }

        private void submitButton_Click(object sender, EventArgs e)
        {
      
            List<string> rowData = new List<string>();
            foreach (Control c in this.Controls)
            {
                if (c is TextBox)
                {
                    rowData.Add(c.Text);
                }
            }

            if (rowData.Count > 0)
            {
                student_data.Rows.Add(rowData.ToArray());
                MessageBox.Show("Data submitted and saved to table successfully!");

          
                foreach (Control c in this.Controls)
                {
                    if (c is TextBox)
                    {
                        ((TextBox)c).Clear();
                    }
                }
            }
            else
            {
                MessageBox.Show("No data to submit!");
            }
        }
    }
}
