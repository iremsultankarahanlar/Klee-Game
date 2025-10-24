using klee_game;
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
using static System.Windows.Forms.DataFormats;

namespace kleegame
{
    public partial class Form4 : Form

    {
        private string currentUsername;
        SqlConnection connection = Form6.connection;

        bool goLeft, goRight, goUp, goDown, gameOver;
        string facing = "up";
        int playerHealth = 100;

        int speed = 10;
        int particles = 10;


        int slimeSpeed = 3;
        Random randNum = new Random();
        int score;


        int CharSelect;

        List<PictureBox> slimesList = new List<PictureBox>();


        public Form4(int choice)
        {
            InitializeComponent();
            //MessageBox.Show("Username in Form4: " + currentUsername);
            RestartGame();
            lbl_value.Text = klee_game.Properties.Settings.Default.h_score;
            CharSelect = choice;

        }








        private void Form4_Load(object sender, EventArgs e)
        {
            int highScore = Int32.Parse(klee_game.Properties.Settings.Default.h_score);
            lbl_value.Text = highScore.ToString();

            string decryptedUsername = cryptology.decry(Form6.username, 2); 

            if (CharSelect == 1)
            {
                Klee.Image = klee_game.Properties.Resources.klee;
            }
            else if (CharSelect == 2)
            {
                Klee.Image = klee_game.Properties.Resources.Chicken;
            }
            else if (CharSelect == 3)
            {
                Klee.Image = klee_game.Properties.Resources.PanTheCat;
            }
        }

        private void SaveHighScore()
        {
            try
            {
                connection.Open();

                string encryptedUsername = cryptology.cry(Form6.username, 2);

                SqlCommand checkCommand = new SqlCommand(
                    "SELECT highscore FROM users WHERE username = @username", connection);
                checkCommand.Parameters.AddWithValue("@username", encryptedUsername);

                object result = checkCommand.ExecuteScalar();

                if (result != DBNull.Value && result != null)
                {
                    int existingHighScore = Convert.ToInt32(result);

                    if (score > existingHighScore)
                    {
                        SqlCommand updateCommand = new SqlCommand(
                            "UPDATE users SET highscore = @highscore WHERE username = @username", connection);
                        updateCommand.Parameters.AddWithValue("@highscore", score);
                        updateCommand.Parameters.AddWithValue("@username", encryptedUsername);
                        updateCommand.ExecuteNonQuery();
                    }
                }
                else
                {
                    SqlCommand insertCommand = new SqlCommand(
                        "INSERT INTO users (username, highscore) VALUES (@username, @highscore)", connection);
                    insertCommand.Parameters.AddWithValue("@username", encryptedUsername);
                    insertCommand.Parameters.AddWithValue("@highscore", score);
                    insertCommand.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving high score: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                connection.Close();
            }
        }





        private void MainTimerEvent(object sender, EventArgs e)
        {
            if (playerHealth > 1)
            {
                healthBar.Value = playerHealth;
            }
            else
            {
                gameOver = true;
                Klee.Image = klee_game.Properties.Resources.RIP;
                GameTimer.Stop();
                SaveHighScore();

                int a = Int32.Parse(lbl_value.Text);
                if (score > a)
                {
                    lbl_value.Text = score.ToString();
                    klee_game.Properties.Settings.Default.h_score = lbl_value.Text;
                    klee_game.Properties.Settings.Default.Save();
                }


                //---
                this.Hide();
                klee_game.Form5 f = new klee_game.Form5();
                f.Show();

                //----


            }

            txtParticles.Text = "Particles: " + particles;
            txtScore.Text = "Score: " + score;

            //--

            if (goLeft == true && Klee.Left > 0)
            {
                Klee.Left -= speed;
            }
            if (goRight == true && Klee.Left + Klee.Width < this.ClientSize.Width)
            {
                Klee.Left += speed;
            }
            if (goUp == true && Klee.Top > 45)
            {
                Klee.Top -= speed;
            }
            if (goDown == true && Klee.Top + Klee.Height < this.ClientSize.Height)
            {
                Klee.Top += speed;
            }



            foreach (Control x in this.Controls)
            {
                if (x is PictureBox && (string)x.Tag == "energy")
                {
                    if (Klee.Bounds.IntersectsWith(x.Bounds))
                    {
                        this.Controls.Remove(x);
                        ((PictureBox)x).Dispose();
                        particles += 15;

                    }
                }

                //------

                if (x is PictureBox && (string)x.Tag == "Health")
                {
                    if (Klee.Bounds.IntersectsWith(x.Bounds))
                    {
                        this.Controls.Remove(x);
                        ((PictureBox)x).Dispose();
                        playerHealth += 100 - playerHealth;

                    }
                }
                //-------

                if (x is PictureBox && (string)x.Tag == "bombgoboom")
                {
                    if (Klee.Bounds.IntersectsWith(x.Bounds))
                    {
                        this.Controls.Remove(x);
                        ((PictureBox)x).Dispose();

                        foreach (PictureBox i in slimesList)
                        {
                            this.Controls.Remove(i);
                        }

                        slimesList.Clear();


                        for (int i = 0; i < 5; i++)
                        {
                            MakeSlimes();
                        }

                        score += 5;

                    }
                }




                //-------


                if (x is PictureBox && (string)x.Tag == "slimePyro")
                {

                    if (Klee.Bounds.IntersectsWith(x.Bounds))
                    {
                        playerHealth -= 1;
                    }


                    if (x.Left > Klee.Left)
                    {
                        x.Left -= slimeSpeed;
                        ((PictureBox)x).Image = klee_game.Properties.Resources.slimePyro;
                    }
                    if (x.Left < Klee.Left)
                    {
                        x.Left += slimeSpeed;
                        ((PictureBox)x).Image = klee_game.Properties.Resources.slimePyro;

                    }
                    if (x.Top > Klee.Top)
                    {
                        x.Top -= slimeSpeed;
                        ((PictureBox)x).Image = klee_game.Properties.Resources.slimePyro;
                    }
                    if (x.Top < Klee.Top)
                    {
                        x.Top += slimeSpeed;
                        ((PictureBox)x).Image = klee_game.Properties.Resources.slimePyro;
                    }

                    foreach (Control j in this.Controls)
                    {
                        if (j is PictureBox && (string)j.Tag == "particles" && x is PictureBox && (string)x.Tag == "slimePyro")
                        {
                            if (x.Bounds.IntersectsWith(j.Bounds))
                            {
                                score++;

                                this.Controls.Remove(j);
                                ((PictureBox)j).Dispose();
                                this.Controls.Remove(x);
                                ((PictureBox)x).Dispose();
                                slimesList.Remove(((PictureBox)x));
                                MakeSlimes();
                            }
                        }
                    }
                }




            }
        }



        private void Keyisdown(object sender, KeyEventArgs e)
        {
            if (CharSelect == 1)
            {

                if (e.KeyCode == Keys.Left)
                {
                    goLeft = true;
                    facing = "left";
                    Klee.Image = klee_game.Properties.Resources.klee;
                }

                if (e.KeyCode == Keys.Right)
                {
                    goRight = true;
                    facing = "right";
                    Klee.Image = klee_game.Properties.Resources.klee;
                }

                if (e.KeyCode == Keys.Up)
                {
                    goUp = true;
                    facing = "up";
                    Klee.Image = klee_game.Properties.Resources.klee;
                }

                if (e.KeyCode == Keys.Down)
                {
                    goDown = true;
                    facing = "down";
                    Klee.Image = klee_game.Properties.Resources.klee;
                }



            }
            else if (CharSelect == 2)
            {
                if (e.KeyCode == Keys.Left)
                {
                    goLeft = true;
                    facing = "left";
                    Klee.Image = klee_game.Properties.Resources.Chicken;
                }

                if (e.KeyCode == Keys.Right)
                {
                    goRight = true;
                    facing = "right";
                    Klee.Image = klee_game.Properties.Resources.Chicken;
                }

                if (e.KeyCode == Keys.Up)
                {
                    goUp = true;
                    facing = "up";
                    Klee.Image = klee_game.Properties.Resources.Chicken;
                }

                if (e.KeyCode == Keys.Down)
                {
                    goDown = true;
                    facing = "down";
                    Klee.Image = klee_game.Properties.Resources.Chicken;
                }
            }

            else if (CharSelect == 3)
            {
                if (e.KeyCode == Keys.Left)
                {
                    goLeft = true;
                    facing = "left";
                    Klee.Image = klee_game.Properties.Resources.PanTheCat;
                }

                if (e.KeyCode == Keys.Right)
                {
                    goRight = true;
                    facing = "right";
                    Klee.Image = klee_game.Properties.Resources.PanTheCat;
                }

                if (e.KeyCode == Keys.Up)
                {
                    goUp = true;
                    facing = "up";
                    Klee.Image = klee_game.Properties.Resources.PanTheCat;
                }

                if (e.KeyCode == Keys.Down)
                {
                    goDown = true;
                    facing = "down";
                    Klee.Image = klee_game.Properties.Resources.PanTheCat;
                }
            }




         /*  if (e.KeyCode == Keys.Left)
            {
                goLeft = true;
                facing = "left";
                Klee.Image = klee_game.Properties.Resources.klee;
            }

            if (e.KeyCode == Keys.Right)
            {
                goRight = true;
                facing = "right";
                Klee.Image = klee_game.Properties.Resources.klee;
            }

            if (e.KeyCode == Keys.Up)
            {
                goUp = true;
                facing = "up";
                Klee.Image = klee_game.Properties.Resources.klee;
            }

            if (e.KeyCode == Keys.Down)
            {
                goDown = true;
                facing = "down";
                Klee.Image = klee_game.Properties.Resources.klee;
            } */
        }

        private void Keyisup(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left)
            {
                goLeft = false;
            }

            if (e.KeyCode == Keys.Right)
            {
                goRight = false;
            }

            if (e.KeyCode == Keys.Up)
            {
                goUp = false;
            }

            if (e.KeyCode == Keys.Down)
            {
                goDown = false;
            }

            if (e.KeyCode == Keys.Space && particles > 0 && gameOver == false)
            {
                particles--;
                ShootParticles(facing);

                if (particles < 1)
                {
                    DropEnergy();
                }

                if (playerHealth < 80)
                {
                    DropHealth();
                }

                if (score % 10 == 0)
                {
                    DropBomb();
                    score++;

                }




            }




            if (e.KeyCode == Keys.Enter && gameOver == true)
            {
                RestartGame();
            }














        }


        private void ShootParticles(string direction)
        {
            klee_game.Particles shootParticles = new klee_game.Particles();
            shootParticles.direction = direction;
            shootParticles.particlesLeft = Klee.Left + (Klee.Width / 2);
            shootParticles.particlesTop = Klee.Top + (Klee.Height / 2);
            shootParticles.MakeParticles(this);
        }

        private void MakeSlimes()
        {
            PictureBox slimePyro = new PictureBox();
            slimePyro.BackColor = Color.Transparent;

            slimePyro.Tag = "slimePyro";
            slimePyro.Image = klee_game.Properties.Resources.slimePyro;
            slimePyro.Left = randNum.Next(0, 900);
            slimePyro.Top = randNum.Next(0, 800);
            slimePyro.SizeMode = PictureBoxSizeMode.AutoSize;
            slimesList.Add(slimePyro);
            this.Controls.Add(slimePyro);
            Klee.BringToFront();


        }

        private void healthBar_Click(object sender, EventArgs e)
        {

        }

        private void txtScore_Click(object sender, EventArgs e)
        {

        }

        private void Klee_Click(object sender, EventArgs e)
        {

        }

        private void DropEnergy()
        {

            PictureBox energy = new PictureBox();
            energy.Image = klee_game.Properties.Resources.energy;
            energy.SizeMode = PictureBoxSizeMode.AutoSize;
            energy.Left = randNum.Next(10, this.ClientSize.Width - energy.Width);
            energy.Top = randNum.Next(60, this.ClientSize.Height - energy.Height);
            energy.Tag = "energy";
            this.Controls.Add(energy);

            energy.BringToFront();
            Klee.BringToFront();

        }

        private void DropHealth()
        {

            PictureBox Health = new PictureBox();
            Health.Image = klee_game.Properties.Resources.Health;
            Health.SizeMode = PictureBoxSizeMode.AutoSize;
            Health.Left = randNum.Next(10, this.ClientSize.Width - Health.Width);
            Health.Top = randNum.Next(60, this.ClientSize.Height - Health.Height);
            Health.Tag = "Health";
            this.Controls.Add(Health);

            Health.BringToFront();
            Klee.BringToFront();


        }

        private void DropBomb()
        {

            PictureBox bombgoboom = new PictureBox();
            bombgoboom.Image = klee_game.Properties.Resources.bombgoboom;
            bombgoboom.SizeMode = PictureBoxSizeMode.AutoSize;
            bombgoboom.Left = randNum.Next(10, this.ClientSize.Width - bombgoboom.Width);
            bombgoboom.Top = randNum.Next(60, this.ClientSize.Height - bombgoboom.Height);
            bombgoboom.Tag = "bombgoboom";
            this.Controls.Add(bombgoboom);

            bombgoboom.BringToFront();
            Klee.BringToFront();


        }


        private void RestartGame()
        {
            if (CharSelect == 1)
            {

                Klee.Image = klee_game.Properties.Resources.klee;



            }
            else if (CharSelect == 2)
            {
                Klee.Image = klee_game.Properties.Resources.Chicken;
            }

            else if (CharSelect == 3)
            {
                Klee.Image = klee_game.Properties.Resources.PanTheCat;
            }

            foreach (PictureBox i in slimesList)
            {
                this.Controls.Remove(i);
            }

            slimesList.Clear();

            for (int i = 0; i < 5; i++)
            {
                MakeSlimes();
            }

            goUp = false;
            goDown = false;
            goLeft = false;
            goRight = false;
            gameOver = false;

            playerHealth = 100;
            score = 0;
            particles = 10;


            GameTimer.Start();
        }


    }
}
