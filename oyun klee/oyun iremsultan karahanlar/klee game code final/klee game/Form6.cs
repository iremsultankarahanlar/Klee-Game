using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace klee_game
{
    public partial class Form6 : Form
    {

        public static SqlConnection connection = new SqlConnection("Data Source=SILLYKITTY; Initial Catalog=GAME; Integrated Security=TRUE");
                static public string username { get; set; }
        static public string password { get; set; }
        static public string repassword { get; set; }
        static public string mail { get; set; }

        public Form6()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text;
            string password = textBox2.Text;
            bool exists = false;

            connection.Open();
            SqlCommand command = new SqlCommand("Select *from users", connection);
            SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                if (username == cryptology.decry(reader["username"].ToString().TrimEnd(), 2) && password == cryptology.decry(reader["password"].ToString().TrimEnd(), 2))
                {
                    exists = true;
                    Form6.username = username;
                    break;
                }

                else
                {
                    exists = false;

                }
            }

            connection.Close();

            if (exists)
            {
                SqlCommand commandsms = new SqlCommand("Select phone from users where username = '" + cryptology.cry(username, 2) + "'");
                commandsms.Connection = connection;
                connection.Open();

                this.Hide();
                StartMenu startMenu = new StartMenu();
                startMenu.Show();



                connection.Close();


                //MessageBox.Show("Dodoco is happy to see you!", "Game");            t
            }

            else
            {
                MessageBox.Show("Oh no!", "Game");
            }


        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        bool move;
        int mousex;
        int mousey;
private void Form6_MouseDown(object sender, MouseEventArgs e)
        {
            move = true;
            mousex = e.X;
            mousey = e.Y;
        }

        private void Form6_MouseUp(object sender, MouseEventArgs e)
        {
            move = false;
        }

        private void Form6_MouseMove(object sender, MouseEventArgs e)
        {
            if (move)
            {
                this.SetDesktopLocation(MousePosition.X - mousex, MousePosition.Y - mousey);
            }
        }

        private void textBox1_Enter(object sender, EventArgs e)
        {
            if (textBox1.Text == "Username")
            {
                textBox1.Text = "";
            }
        }

        private void textBox1_Leave(object sender, EventArgs e)
        {
            if (textBox1.Text == "")
            {
                textBox1.Text = "Username";
            }
        }

        private void textBox2_Enter(object sender, EventArgs e)
        {
            if (textBox2.Text == "Password")
            {
                textBox2.Text = "";
                textBox2.PasswordChar = '*';

            }
        }

        char? none = null;
        private void textBox2_Leave(object sender, EventArgs e)
        {
            if (textBox2.Text == "")
            {
                textBox2.Text = "Password";
                textBox2.PasswordChar = Convert.ToChar(none);
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            Form7 form7 = new Form7();
            form7.Show();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
