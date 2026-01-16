using System;
using System.Windows.Forms;
using System.Drawing.Text;

namespace MiniGames
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void tictactoebutton_Click(object sender, EventArgs e)
        {
            this.Hide();
            TicTacToe frm = new TicTacToe();
            frm.ShowDialog();
            this.Show();
        }


        private void matchingpairbutton_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form2 frm = new Form2();
            frm.ShowDialog();
        }

        private void exitbutton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Scoreboardbutton_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form3 frm = new Form3();
            frm.ShowDialog();
            this.Show();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //label3.Font = new Font("PixelifySans-Bold.ttf");
            //CustomFont.CustomLabelFont()
        }
    }
}
