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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {

        }

        private void toolStripButton1_Click_1(object sender, EventArgs e)
        {

        }

        private void toolStripButton1_Click_2(object sender, EventArgs e)
        {
            this.Hide(); //esconder o form principal
            Form2 OutroForm = new Form2();
            OutroForm.ShowDialog();
        }

        private void toolStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

            
        }

        private void toolStripButton3_Click(object sender, EventArgs e)
        {

            this.Hide(); //esconder o form principal
            Form4 OutroForm = new Form4();
            OutroForm.ShowDialog();
        }

        private void toolStripButton4_Click(object sender, EventArgs e)
        {

            this.Hide(); //esconder o form principal
            Form5 OutroForm = new Form5();
            OutroForm.ShowDialog();
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            this.Hide(); //esconder o form principal
            Form3 OutroForm = new Form3();
            OutroForm.ShowDialog();
        }
    }
}
