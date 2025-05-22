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
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(listBox1.SelectedIndex == 0)
            {
                this.BackColor = Color.Pink;
                listBox1.ForeColor = Color.Black;
            }
            else if (listBox1.SelectedIndex == 1)
            {
                this.BackColor = Color.Purple;
                listBox1.ForeColor = Color.Black;
            }
            else if (listBox1.SelectedIndex == 2)
            {
                this.BackColor = Color.Cyan;
                listBox1.ForeColor = Color.Black;
            }
            else
            {
                this.BackColor = Color.Yellow;
                listBox1.ForeColor = Color.Black;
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
