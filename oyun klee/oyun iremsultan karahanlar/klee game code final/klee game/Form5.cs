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
    public partial class Form5 : Form
    {
        SqlConnection connection = Form6.connection;

        public Form5()
        {
            InitializeComponent();
            DisplayHighScores(); 
        }

        bool move;
        int mousex;
        int mousey;
        int CharSelect;

        private void GameOver_MouseDown(object sender, MouseEventArgs e)
        {
            move = true;
            mousex = e.X;
            mousey = e.Y;
        }

        private void GameOver_MouseUp(object sender, MouseEventArgs e)
        {
            move = false;
        }

        private void GameOver_MouseMove(object sender, MouseEventArgs e)
        {
            if (move)
            {
                this.SetDesktopLocation(MousePosition.X - mousex, MousePosition.Y - mousey);
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            StartMenu startMenu = new StartMenu();
            startMenu.Show();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        public string DecryptUsername(string encryptedUsername)
        {
            int key = 2; 
            return cryptology.decry(encryptedUsername, key);
        }
        private void DisplayHighScores()
        {
            try
            {
                connection.Open();
                SqlCommand command = new SqlCommand(
                    "SELECT username, highscore FROM users WHERE highscore IS NOT NULL ORDER BY highscore DESC", connection);
                SqlDataReader reader = command.ExecuteReader();

                DataTable dataTable = new DataTable();
                dataTable.Load(reader);

                foreach (DataRow row in dataTable.Rows)
                {
                    row["username"] = DecryptUsername(row["username"].ToString());
                }

                dataGridView1.DataSource = dataTable;

                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading high scores: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                connection.Close();
            }
        }

    }
}
