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
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void InitializeMyControl()
        {
        
            passwordTextbox.UseSystemPasswordChar = true;

            // The control will allow no more than 14 characters.
            passwordTextbox.MaxLength = 14;
        }

        private void signInBtn_Click(object sender, EventArgs e)
        {
            string connectionString = @"Data Source=192.168.1.79,1433;Network Library=DBMSSOCN;Initial Catalog=LoginDB;User ID=projectuser;Password=av5Zw8;";

            using (SqlConnection conn = new SqlConnection(connectionString))

            {
                try
                {
                    conn.Open();
                    string query = "SELECT COUNT(1) FROM Users WHERE Username=@username AND Password=@password;";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue(@"username", userTextbox.Text);
                    cmd.Parameters.AddWithValue(@"password", passwordTextbox.Text);

                    int result = (int)cmd.ExecuteScalar();
                    if (result == 1)
                    {
                        MessageBox.Show("Login Successful");
                        Form1 home = new Form1();
                        home.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Username or password is invalid");
                    }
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

        private void Login_Load(object sender, EventArgs e)
        {
            InitializeMyControl();
        }

        //Registration Form
        private void signUpBtn_Click(object sender, EventArgs e)
        {
            Registration signUpForm = new Registration();
            signUpForm.Show();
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
