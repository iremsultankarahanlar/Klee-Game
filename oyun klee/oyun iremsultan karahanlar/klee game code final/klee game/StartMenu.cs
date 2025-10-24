using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace klee_game
{
    public partial class StartMenu : Form
    {

        int CharSelect = 0;

        public StartMenu()
        {
            InitializeComponent();
        }

        private void Klee_Click(object sender, EventArgs e)
        {
            CharSelect = 1;
            CharChanged();
        }

        private void Chicken_Click(object sender, EventArgs e)
        {
            CharSelect = 2;
            CharChanged();
        }

        private void PanTheCat_Click(object sender, EventArgs e)
        {
            CharSelect = 3;
            CharChanged();
        }

        private void Btn_Start_Click(object sender, EventArgs e)
        {
            MenuBack.Hide();



            this.Hide();
            kleegame.Form4 f = new kleegame.Form4(CharSelect);
            f.Show();


        }

        private void Btn_Close_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        void CharChanged()
        {

            if (CharSelect == 1)
            {
                Klee.BackColor = Color.Gold;
                Chicken.BackColor = Color.LightGray;

                Klee.BorderStyle = BorderStyle.Fixed3D;
                Chicken.BorderStyle = BorderStyle.FixedSingle;



            }
            else if (CharSelect == 2)
            {
                Chicken.BackColor = Color.Gold;
                Klee.BackColor = Color.LightGray;

                Chicken.BorderStyle = BorderStyle.Fixed3D;
                Klee.BorderStyle = BorderStyle.FixedSingle;

            }

            else if (CharSelect == 3)
            {
                Chicken.BackColor = Color.Red;
                Klee.BackColor = Color.Red;
                PanTheCat.BackColor = Color.Navy;

                Chicken.BorderStyle = BorderStyle.FixedSingle;
                Klee.BorderStyle = BorderStyle.FixedSingle;

            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }
    }
}
