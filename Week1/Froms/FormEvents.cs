using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Week1.Froms
{
    public partial class FormEvents : Form
    {
        public FormEvents()
        {
            InitializeComponent();
        }

        private void FormEvents_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.R)
            {
                BackColor = Color.Red;
            }
            else if (e.KeyCode == Keys.G)
            {
                BackColor = Color.Green;
            }
            else if (e.KeyCode == Keys.B)
            {
                BackColor = Color.Blue;
            }
        }

        private void FormEvents_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.R)
            {
                BackColor = Color.White;
            }
            else if (e.KeyCode == Keys.G)
            {
                BackColor = Color.White;
            }
            else if (e.KeyCode == Keys.B)
            {
                BackColor = Color.White;
            }
        }
    }
}