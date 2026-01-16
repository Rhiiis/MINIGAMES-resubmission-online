using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

//times are only saved from Hard difficulty
namespace MiniGames
{
    public partial class Form3 : Form
    {
        private List<TimeSpan> times;
        private string scoreFilePath = $"..\\..\\highscores.txt";

        //Default constructor
        public Form3()
        {
            InitializeComponent();
            times = LoadScoresFromFile();
            displayScores();
        }
   
        public Form3(List<TimeSpan> times)
        {
            InitializeComponent();
            this.times = times;

             times.Sort();


             int rank = 1;

             foreach(var time in times.Take(3))
             {
                 Label rankLabel = new Label
                 {
                     Text = $"#{rank}",
                     AutoSize = true,
                     Anchor = AnchorStyles.Left | AnchorStyles.Right,
                     TextAlign = ContentAlignment.MiddleCenter
                 };
                 tableLayoutPanel1.Controls.Add(rankLabel, 0, rank - 1);

                 // Create and add time label
                 Label timeLabel = new Label
                 {
                     Text = $"{time.TotalSeconds:F2} seconds",
                     AutoSize = true,
                     Anchor = AnchorStyles.Left | AnchorStyles.Right,
                     TextAlign = ContentAlignment.MiddleCenter
                 };
                 tableLayoutPanel1.Controls.Add(timeLabel, 1, rank - 1);

                 rank++;
             }
            
        }

        private List<TimeSpan> LoadScoresFromFile()
        {
            List<TimeSpan> scores = new List<TimeSpan>();

            if (File.Exists(scoreFilePath))
            {
                foreach (var line in File.ReadAllLines(scoreFilePath))
                {
                    if (double.TryParse(line, out double seconds))
                    {
                        scores.Add(TimeSpan.FromSeconds(seconds));
                    }
                }
            }

            return scores;
        }

        private void displayScores()
        {
            if (times.Count == 0)
            {
                Label noDataLabel = new Label
                {
                    Text = "No scores available.",
                    AutoSize = true,
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleCenter
                };
                tableLayoutPanel1.Controls.Add(noDataLabel, 0, 0);
                tableLayoutPanel1.SetColumnSpan(noDataLabel, 2); // Span across both columns
            }
            else
            {
                int rank = 1;
                foreach (var score in times.Take(3)) // Display top 3 scores
                {
                    // Create and add rank label
                    Label rankLabel = new Label
                    {
                        Text = $"#{rank}",
                        AutoSize = true,
                        Anchor = AnchorStyles.Left | AnchorStyles.Right,
                        TextAlign = ContentAlignment.MiddleCenter
                    };
                    tableLayoutPanel1.Controls.Add(rankLabel, 0, rank - 1);

                    // Create and add time label
                    Label timeLabel = new Label
                    {
                        Text = $"{score.TotalSeconds:F2} seconds",
                        AutoSize = true,
                        Anchor = AnchorStyles.Left | AnchorStyles.Right,
                        TextAlign = ContentAlignment.MiddleCenter
                    };
                    tableLayoutPanel1.Controls.Add(timeLabel, 1, rank - 1);

                    rank++;
                }
            }
        }

        private void scoreexit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}
