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

namespace klee_game
{
    public partial class Form7 : Form
    {
        SqlConnection connection = Form6.connection;
        static public string username { get; set; }
        static public string password { get; set; }
        static public string repassword { get; set; }
        static public string mail { get; set; }






        public Form7()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox2.Text == textBox3.Text)
            {
                Form7.username = textBox1.Text;
                Form7.password = textBox2.Text;
                Form7.repassword = textBox3.Text;
                Form7.mail = textBox4.Text;

                connection.Open();

                SqlCommand command = new SqlCommand(
                    "Insert into users (username, password, repassword, mail) values ('" +
                    cryptology.cry(Form7.username, 2) + "', '" +
                    cryptology.cry(Form7.password, 2) + "', '" +
                    cryptology.cry(Form7.repassword, 2) + "', '" +
                    cryptology.cry(Form7.mail, 2) + "')",
                    connection);

                command.ExecuteNonQuery();
                connection.Close();
                this.Hide();
                Form6 form6 = new Form6();
                form6.Show();
            }
            else 
            {
                MessageBox.Show("Passwords do not match!", "Game");
            }
        }


        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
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

        private void Form7_MouseDown(object sender, MouseEventArgs e)
        {
            move = true;
            mousex = e.X;
            mousey = e.Y;
        }

        private void Form7_MouseUp(object sender, MouseEventArgs e)
        {
            move = false;
        }

        private void Form7_MouseMove(object sender, MouseEventArgs e)
        {
            if (move)
            {
                this.SetDesktopLocation(MousePosition.X - mousex, MousePosition.Y - mousey);
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
