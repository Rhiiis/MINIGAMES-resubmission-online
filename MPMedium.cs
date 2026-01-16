using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniGames
{
    public partial class MPMedium : Form
    {

        private PictureBox firstClicked = null;
        private PictureBox secondClicked = null;
        private List<Image> images = new List<Image>();

        private Stopwatch gameTimer = new Stopwatch();

        public MPMedium()
        {
            InitializeComponent();

            MPmediumtimer.Interval = 1000;
            MPmediumtimer.Tick += MPmediumtimer_Tick;
        }

        private void MPmediumexitbutton_Click(object sender, EventArgs e)
        {
            this.Close();
            Form1 frm = new Form1();
            frm.Show();
        }

        private void MPmediumtimer_Tick(object sender, EventArgs e)
        {
            TimeSpan elapsed = gameTimer.Elapsed;
            label1.Text = $"Time: {elapsed.Minutes:00}:{elapsed.Seconds:00}";
        }

        private void LoadImages()
        {
            //12 images
            for (int i = 0; i < 6; i++)
            {
                Image image = Image.FromFile($"..\\..\\Images\\mp{i + 1}.png");
                images.Add(image);
                images.Add(image);
            }

            //Randomize images
            Random rnd = new Random();
            images = images.OrderBy(x => rnd.Next()).ToList();
        }

        private void AssignImagesToCards()
        {
            for (int i = 0; i < images.Count; i++)
            {
                //Issue here
                PictureBox picBox = this.Controls.Find($"pictureBox{i + 1}", true).FirstOrDefault() as PictureBox;

                if (picBox != null)
                {
                    picBox.Tag = images[i];
                    picBox.Image = null;          //Intially hide image
                    picBox.Click += PictureBox_Click;

                }
            }
        }

        private void PictureBox_Click(object sender, EventArgs e)
        {
            // Prevents clicking if two cards are already being compared
            if (firstClicked != null && secondClicked != null)
                return;

            // The sender object is the clicked PictureBox
            PictureBox clickedBox = sender as PictureBox;

            // Check if the PictureBox was already revealed (ignore if so)
            if (clickedBox == null || clickedBox.Image != null)
                return;

            // Reveal the clicked image by setting the PictureBox's Image to its Tag
            clickedBox.Image = (Image)clickedBox.Tag;

            // Check if this is the first or second card clicked
            if (firstClicked == null)
            {
                // First card selected
                firstClicked = clickedBox;
            }
            else if (secondClicked == null)
            {
                // Second card selected
                secondClicked = clickedBox;

                // Check for a match
                if (firstClicked.Tag == secondClicked.Tag)
                {
                    // Cards match; keep them visible and reset for the next turn
                    firstClicked = null;
                    secondClicked = null;

                    //Check if game is complete
                    GameFinished();
                }
                else
                {
                    // Cards don’t match; start a timer to hide them again
                    Timer timer = new Timer();
                    timer.Interval = 1000; // 1 second delay
                    timer.Tick += (s, args) =>
                    {
                        timer.Stop();
                        firstClicked.Image = null;
                        secondClicked.Image = null;
                        firstClicked = null;
                        secondClicked = null;
                    };
                    timer.Start();
                }
            }
        }

        private void MPhardstart_Click(object sender, EventArgs e)
        {
            gameTimer.Reset();
            gameTimer.Start();
            MPmediumtimer.Start();

            LoadImages();
            AssignImagesToCards();
        }

        private void GameFinished()
        {
            bool allMatched = this.Controls.OfType<PictureBox>().All(pb => pb.Image != null);

            if (allMatched)
            {
                gameTimer.Stop();
                MPmediumtimer.Stop();

                MessageBox.Show($"You have completed the game in {gameTimer.Elapsed.Minutes:00}:{gameTimer.Elapsed.Seconds:00}");
            }
        }
    }
}
