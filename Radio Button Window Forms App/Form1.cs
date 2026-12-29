using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Radio_Button_Window_Forms_App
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

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(radioButton1.Checked == true)
            {
                MessageBox.Show("you selected "+ radioButton1.Text);
            }
            else if (radioButton2.Checked == true)
            {
                MessageBox.Show("you selected " + radioButton2.Text);
            }

            else if (radioButton3.Checked == true)
            {
                MessageBox.Show("you selected " + radioButton3.Text);
            }

            else
            {
                MessageBox.Show("You have not selected any country");
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (radioButton4.Checked==true)
            {
                groupBox1.BackColor = Color.Blue;
            }
            else if (radioButton5.Checked== true)
            {
                groupBox1.BackColor = Color.Green;
            }
            else if (radioButton6.Checked == true)
            {
                groupBox1.BackColor = Color.Red;
            }
            else
            {
                MessageBox.Show("select one color");
            }
        }

        private void label2_Click_1(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (radioButton7.Checked == true)
            {
                this.BackColor = System.Drawing.Color.Blue;
            }
            else if (radioButton8.Checked == true)
            {
                this.BackColor = System.Drawing.Color.Red;
            }
            else if (radioButton9.Checked == true)
            {
                this.BackColor = System.Drawing.Color.Green;
            }
            else
            {
                MessageBox.Show("select one color");
            }

        }
    }
}
