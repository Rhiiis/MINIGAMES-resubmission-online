using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniGames
{
    public partial class Registration : Form
    {
        public Registration()
        {
            InitializeComponent();
        }

        private void Registration_Load(object sender, EventArgs e)
        {
            passwordTextbox.UseSystemPasswordChar = true;
            passwordTextbox.MaxLength = 14;
        }

        private void signUpBtn_Click(object sender, EventArgs e)
        {
            string connectionString = @"Data Source=192.168.1.79,1433;Network Library=DBMSSOCN;Initial Catalog=LoginDB;User ID=projectuser;Password=av5Zw8;";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "INSERT INTO Users (Username, Password) VALUES(@username, @password);";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@username", userTextbox.Text);
                    cmd.Parameters.AddWithValue("@password", passwordTextbox.Text);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Registration was Successful");

                    userTextbox.Text = string.Empty;
                    passwordTextbox.Text = string.Empty;

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                finally
                {
                    if (conn.State == System.Data.ConnectionState.Open)
                    {
                        conn.Close();
                    }
                }
            }
        }

        private void signInBtn_Click(object sender, EventArgs e)
        {
            Login signInForm = new Login();
            signInForm.Show();
            this.Hide();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                passwordTextbox.UseSystemPasswordChar = false;
            }
            else if (!checkBox1.Checked)
            {
                passwordTextbox.UseSystemPasswordChar = true;
            }
        }
    }
}
