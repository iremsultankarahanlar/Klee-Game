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
using System.Net.Mail;
using System.Net;


namespace klee_game
{
    public partial class Form3 : Form
    {
        SqlConnection connection = Form6.connection;


        static Random random = new Random();
        int rnd = random.Next(100000, 999999);
        public Form3()
        {
            InitializeComponent();
        }

        bool move;
        int mousex;
        int mousey;
        private void Form3_MouseDown(object sender, MouseEventArgs e)
        {
            move = true;
            mousex = e.X;
            mousey = e.Y;
        }

        private void Form3_MouseUp(object sender, MouseEventArgs e)
        {
            move = false;
        }

        private void Form3_MouseMove(object sender, MouseEventArgs e)
        {
            if (move)
            {
                this.SetDesktopLocation(MousePosition.X - mousex, MousePosition.Y - mousey);
            }
        }

        private void textBox1_Enter(object sender, EventArgs e)
        {
            if (textBox1.Text == "Code")
            {
                textBox1.Text = "";
            }
        }
        

        private void textBox1_Leave(object sender, EventArgs e)
        {
            if (textBox1.Text == "")
            {
                textBox1.Text = "Code";
            }
        }

        
        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }



        private void sendmail()
        {
            try
            {
                SmtpClient client = new SmtpClient("smtp-mail.outlook.com", 587);
                client.Credentials = new NetworkCredential("kingdodoco@hotmail.com", "lvdixfepqhlzzvfs");
                client.EnableSsl = true;

                MailMessage message = new MailMessage();
                message.To.Add(Form7.mail);
                message.From = new MailAddress("kingdodoco@hotmail.com", "King Dodoco"); 
                message.Subject = "Your Dodo-code!";
                message.Body = "Your Dodo-code is " + rnd;

                client.Send(message);
                MessageBox.Show("Email sent successfully!", "Game");
            }
            catch (SmtpException ex)
            {
                MessageBox.Show("Failed to send email: " + ex.Message, "Error");
            }
        }


        private void button2_Click(object sender, EventArgs e)
        {

            if (textBox1.Text == rnd.ToString())
            {
                connection.Open();

                //SqlCommand command = new SqlCommand("Insert into users (username,password,repassword,mail) values ('" + textBox1.Text+ "','" + textBox2.Text + "','" + textBox3.Text + "','" + textBox4.Text + "')", connection);
                SqlCommand command = new SqlCommand("Insert into users (username,password,repassword,mail) values ('" + cryptology.cry(Form7.username, 2) + "','" + cryptology.cry(Form7.password, 2) + "','" + cryptology.cry(Form7.repassword, 2) + "','" + cryptology.cry(Form7.mail, 2) + "')", connection);
                command.ExecuteNonQuery();
                connection.Close();
                //MessageBox.Show("You signed up!", "Game");

                this.Hide();
                Form6 form6 = new Form6();
                form6.Show();
            }

            else
            {
                MessageBox.Show(":(", "Game");

            }


        }

        private void Form3_Load(object sender, EventArgs e)
        {
            sendmail();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
