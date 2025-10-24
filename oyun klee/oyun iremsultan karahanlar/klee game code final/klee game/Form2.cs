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
    public partial class Form2 : Form
    {
        //SqlConnection connection = Form1.connection;

        static public string username { get; set; }
        static public string password { get; set; }
        static public string repassword { get; set; }
        static public string mail { get; set; }


        public Form2()
        {
            InitializeComponent();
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

        private void textBox2_Leave(object sender, EventArgs e)
        {
            char? none = null;
            if (textBox2.Text == "")
            {
                textBox2.Text = "Password";
                textBox2.PasswordChar = Convert.ToChar(none);
            }
        }

        private void textBox3_Enter(object sender, EventArgs e)
        {

            if (textBox3.Text == "Password")
            {
                textBox3.Text = "";
                textBox3.PasswordChar = '*';

            }
        }

        private void textBox3_Leave(object sender, EventArgs e)
        {
            char? none = null;
            if (textBox3.Text == "")
            {
                textBox3.Text = "Password";
                textBox3.PasswordChar = Convert.ToChar(none);
            }
        }

        private void textBox4_Enter(object sender, EventArgs e)
        {
            if (textBox4.Text == "Mail")
            {
                textBox4.Text = "";
            }
        }

        private void textBox4_Leave(object sender, EventArgs e)
        {
            if (textBox4.Text == "")
            {
                textBox4.Text = "Mail";
            }
        }
        bool move;
        int mousex;
        int mousey;
        private void Form2_MouseDown(object sender, MouseEventArgs e)
        {
            move = true;
            mousex = e.X;
            mousey = e.Y;
        }

        private void Form2_MouseUp(object sender, MouseEventArgs e)
        {
            move = false;
        }

        private void Form2_MouseMove(object sender, MouseEventArgs e)
        {
            if (move)
            {
                this.SetDesktopLocation(MousePosition.X - mousex, MousePosition.Y - mousey);
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button2_Click(object sender, EventArgs e)
        {

            if (textBox2.Text == textBox3.Text)
            {
                /* connection.Open();

                 //SqlCommand command = new SqlCommand("Insert into users (username,password,repassword,mail) values ('" + textBox1.Text+ "','" + textBox2.Text + "','" + textBox3.Text + "','" + textBox4.Text + "')", connection);
                 SqlCommand command = new SqlCommand("Insert into users (username,password,repassword,mail) values ('" + cryptology.cry(textBox1.Text, 2) + "','" + cryptology.cry(textBox2.Text, 2) + "','" + cryptology.cry(textBox3.Text, 2) + "','" + cryptology.cry(textBox4.Text, 2) + "')", connection);
                 command.ExecuteNonQuery();
                 connection.Close();
                 //MessageBox.Show("You signed up!", "Game");*/

                username = textBox1.Text;
                password = textBox2.Text;
                repassword = textBox3.Text;
                mail = textBox4.Text; 

                this.Hide();
                Form3 form3 = new Form3();
                form3.Show();
            }
            else
            {
                MessageBox.Show("Passwords do not match!", "Game");
            }

        }

        
    }
}
