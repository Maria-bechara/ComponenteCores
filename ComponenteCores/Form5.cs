using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ComponenteCores
{
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.Text == "Laranja")
            {
                this.BackColor = Color.Orange;
            }
            else if (comboBox1.SelectedIndex == 1)
            {
                this.BackColor = Color.Yellow;
            }
            else if (comboBox1.SelectedIndex == 2)
            {
                this.BackColor = Color.Green;
            }
            else
            {
                this.BackColor = Color.Blue;
            }



        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
            Form1 form1 = new Form1();
            form1.Show();
        }
    }
}
