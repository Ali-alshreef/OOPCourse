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
    public partial class FrmHome : Form
    {
        public FrmHome()
        {
            InitializeComponent();
            string s = this.Text;
            this.Text = " dfhfghfgt";
            this.BackColor = Color.White;
        }

        public void Print()
        {

        }
        Form1 f;
        private void button1_Click(object sender, EventArgs e)
        {
            f = new Form1();
            f.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            f.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void FrmHome_Click(object sender, EventArgs e)
        {
            Color c = this.BackColor;
            if (c == Color.White)
            {
                this.BackColor = Color.Red;
            }

        }

        private void FrmHome_Load(object sender, EventArgs e)
        {

        }

        private void FrmHome_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
            {

            }
            else if (e.KeyCode == Keys.Enter)
            {

            }
        }
    }
}
