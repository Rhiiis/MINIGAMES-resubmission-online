using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniGames
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        //Radio button Selection
        private void SelectBtn_Click(object sender, EventArgs e)
        {
           

            if (rb1.Checked)
            {
                MPEasy MPEasy = new MPEasy();
                this.Hide();
                MPEasy.Show();
            }

            else if (rb2.Checked)
            {
                MPMedium MPMedium = new MPMedium();
                this.Hide();
                MPMedium.Show();

            }
            else if (rb3.Checked)
            {
                MPHard MPHard = new MPHard();
                this.Hide();
                MPHard.Show();

            }
        }
    }
}
