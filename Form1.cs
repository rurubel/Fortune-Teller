using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Fortune_Teller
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

        private void 내열불러오기ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormHistory formHistory = new FormHistory();
            form.Show();
        }
    }
}
