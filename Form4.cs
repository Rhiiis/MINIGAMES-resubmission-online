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
    public partial class TicTacToe : Form
    {
        string playerPos;
        string cpuPos;
        int userWins = 0;
        int cpuWins = 0;
        Random random = new Random();
        Image xImage = Image.FromFile("..\\..\\XandO\\minigame_x.png"); // Path to X image
        Image oImage = Image.FromFile("..\\..\\XandO\\minigame_o.png"); // Path to O image

        List<Button> buttons;
        private object currentPlayer;

        // Load images once for efficiency
        Image playerXImage = Image.FromFile($"..\\..\\XandO\\minigame_x.png");
        Image playerOImage = Image.FromFile($"..\\..\\XandO\\minigame_o.png");

        public TicTacToe()
        {
            InitializeComponent();
            RestartGame();
        }

        private void MPmediumexitbutton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Tictactoestart_Click(object sender, EventArgs e)
        {
            InitializeButtons();
            playerMark = new Random().Next(2) == 0 ? "x" : "o";
            cpuMark = playerMark == "x" ? "o" : "x";
            MessageBox.Show("Player is " + playerMark + " And CPU is " + cpuMark);
        }

        private void TicTacToe_Load(object sender, EventArgs e)
        {
            // Accumulator for player wins and losses
            userWins = 0;
            cpuWins = 0;
        }

        private void CPUMove(object sender, EventArgs e)
        {
        
                // ADDED CODE IN THIS SECTION WJ_BEGIN
           if (buttons.Count > 0)
           {
                
                    int index = random.Next(buttons.Count);  // Random.Next instead of random.next?
                    buttons[index].Enabled = false;
                    //buttons[index].Text = currentPlayer.ToString();
                    buttons[index].BackColor = Color.DarkSalmon; // What color would yall prefer?
                    buttons.RemoveAt(index);
                    CheckGame();
                    CPUTimer.Stop();
           }
                // ADDED CODE IN THIS SECTION WJ_END

            
        }
       
        
        private void PlayerClickButton(object sender, EventArgs e)
        {
            var button = (Button)sender;

            button.Enabled = false;
            if (playerMark == "x")
            {
                button.BackgroundImage = Image.FromFile($"..\\..\\XandO\\minigame_x.png");
                button.BackgroundImageLayout = ImageLayout.Stretch;
            }
            else
            {
                button.BackgroundImage = Image.FromFile($"..\\..\\XandO\\minigame_x.png");
                button.BackgroundImageLayout = ImageLayout.Stretch;
            }
            buttons.Remove(button);

                //Check for end of game
                CheckGame();

                //start CPU timer
                CPUTimer.Start();
            }
        
        }
        
        private void CheckGame()
        {
            //buttons on the grid (btn1 to btn9)
            //Check for player win or loss
            //Patterns: Horizontal, Vertical, Diagonal

            // ADDED CODE IN THIS SECTION WJ_BEGIN
            if (btn1.Text == "x" && btn2.Text == "x" && btn3.Text == "x"
                || btn4.Text == "x" && btn5.Text == "x" && btn6.Text == "x"
                || btn7.Text == "x" && btn8.Text == "x" && btn9.Text == "x"
                || btn1.Text == "x" && btn4.Text == "x" && btn7.Text == "x"
                || btn2.Text == "x" && btn5.Text == "x" && btn8.Text == "x"
                || btn3.Text == "x" && btn6.Text == "x" && btn9.Text == "x"
                || btn1.Text == "x" && btn5.Text == "x" && btn9.Text == "x"
                || btn3.Text == "x" && btn5.Text == "x" && btn7.Text == "x"
                )
            {
                CPUTimer.Stop();
                MessageBox.Show("CPU Wins", "RTW Says");
                cpuWins++;
                label2.Text = "CPU Wins: " + cpuWins; // pointer? correct label?
                //RestartGame();
            }
            else if (btn1.Text == "o" && btn2.Text == "o" && btn3.Text == "o"
               || btn4.Text == "o" && btn5.Text == "o" && btn6.Text == "o"
               || btn7.Text == "o" && btn8.Text == "o" && btn9.Text == "o"
               || btn1.Text == "o" && btn4.Text == "o" && btn7.Text == "o"
               || btn2.Text == "o" && btn5.Text == "o" && btn8.Text == "o"
               || btn3.Text == "o" && btn6.Text == "o" && btn9.Text == "o"
               || btn1.Text == "o" && btn5.Text == "o" && btn9.Text == "o"
               || btn3.Text == "o" && btn5.Text == "o" && btn7.Text == "o"
               )
            {
                CPUTimer.Stop();
                MessageBox.Show("Player Wins", "RTW Says");
                userWins++;
                label1.Text = "Player Wins: " + userWins; // pointer? correct label?
                //RestartGame();
            }
            // ADDED CODE IN THIS SECTION WJ_END
        
        }


        private void InitializeButtons()
        {
            buttons = new List<Button>
    {
        btn1, btn2, btn3, // Replace with actual button names
        btn4, btn5, btn6,
        btn7, btn8, btn9
    };
        }

        private void RestartGame()
        {
            List<Button> buttons = new List<Button> { btn1, btn2, btn3, btn4, btn5, btn6, btn7, btn8, btn9 };

            foreach (Button x in buttons) 
            {
                x.Enabled = true;
                x.Text = "?";
                x.BackColor = DefaultBackColor;

         
            /* if (buttons != null)
            {
                foreach (Button button in buttons)
                {
                    button.Enabled = true;
                    button.Text = "";
                    button.BackgroundImage = null;
                }
                buttons.Clear(); */
            }
            currentPlayer = null;
            CPUTimer.Stop();
        }
    }
}