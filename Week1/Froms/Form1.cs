using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Week1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void الطلابToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void اضافةطالبجديToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmHome frmHome = new FrmHome();
            frmHome.ShowDialog();
        }

        private void MnuListStudents_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBox1.SelectAll();
            textBox1.Copy();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //textBox2.SelectAll();
            textBox2.Paste();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            textBox1.SelectAll();
        }
    }
}
