using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Drawing;
using System.Windows.Forms;
using Timer = System.Windows.Forms.Timer;

namespace klee_game
{
    class Particles
    {
        public string direction;
        public int particlesLeft;
        public int particlesTop;

        private int speed = 20;
        private PictureBox particles = new PictureBox();
        private Timer particlesTimer = new Timer();


        public void MakeParticles(Form form)
        {

            particles.BackColor = Color.White;
            particles.Size = new Size(5, 5);
            particles.Tag = "particles";
            particles.Left = particlesLeft;
            particles.Top = particlesTop;
            particles.BringToFront();

            form.Controls.Add(particles);


            particlesTimer.Interval = speed;
            particlesTimer.Tick += new EventHandler(ParticlesTimerEvent);
            particlesTimer.Start();

        }


        private void ParticlesTimerEvent(object sender, EventArgs e)
        {

            if (direction == "left")
            {
                particles.Left -= speed;
            }

            if (direction == "right")
            {
                particles.Left += speed;
            }

            if (direction == "up")
            {
                particles.Top -= speed;
            }

            if (direction == "down")
            {
                particles.Top += speed;
            }

            if (particles.Left < 10 || particles.Left > 860 || particles.Top < 10 || particles.Top > 600)
            {
                particlesTimer.Stop();
                particlesTimer.Dispose();
                particles.Dispose();
                particlesTimer = null;
                particles = null;
            }

        }

    }






}
