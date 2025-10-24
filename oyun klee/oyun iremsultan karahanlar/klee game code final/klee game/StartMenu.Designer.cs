namespace klee_game
{
    partial class StartMenu
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.PanTheCat = new System.Windows.Forms.PictureBox();
            this.Chicken = new System.Windows.Forms.PictureBox();
            this.MenuBack = new System.Windows.Forms.PictureBox();
            this.Klee = new System.Windows.Forms.PictureBox();
            this.Btn_Start = new System.Windows.Forms.PictureBox();
            this.Btn_Close = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.PanTheCat)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Chicken)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.MenuBack)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Klee)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Btn_Start)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Btn_Close)).BeginInit();
            this.SuspendLayout();
            // 
            // PanTheCat
            // 
            this.PanTheCat.BackColor = System.Drawing.Color.Navy;
            this.PanTheCat.BackgroundImage = global::klee_game.Properties.Resources.PanTheCat;
            this.PanTheCat.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.PanTheCat.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.PanTheCat.Image = global::klee_game.Properties.Resources.PanTheCat;
            this.PanTheCat.Location = new System.Drawing.Point(3, 399);
            this.PanTheCat.Name = "PanTheCat";
            this.PanTheCat.Size = new System.Drawing.Size(52, 49);
            this.PanTheCat.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.PanTheCat.TabIndex = 3;
            this.PanTheCat.TabStop = false;
            this.PanTheCat.Click += new System.EventHandler(this.PanTheCat_Click);
            // 
            // Chicken
            // 
            this.Chicken.BackColor = System.Drawing.Color.LightGray;
            this.Chicken.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.Chicken.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Chicken.Image = global::klee_game.Properties.Resources.Chicken;
            this.Chicken.Location = new System.Drawing.Point(430, 178);
            this.Chicken.Name = "Chicken";
            this.Chicken.Size = new System.Drawing.Size(34, 34);
            this.Chicken.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.Chicken.TabIndex = 2;
            this.Chicken.TabStop = false;
            this.Chicken.Click += new System.EventHandler(this.Chicken_Click);
            // 
            // MenuBack
            // 
            this.MenuBack.BackColor = System.Drawing.Color.Transparent;
            this.MenuBack.BackgroundImage = global::klee_game.Properties.Resources.GameMenuBackground;
            this.MenuBack.Location = new System.Drawing.Point(312, 138);
            this.MenuBack.Name = "MenuBack";
            this.MenuBack.Size = new System.Drawing.Size(200, 200);
            this.MenuBack.TabIndex = 1;
            this.MenuBack.TabStop = false;
            this.MenuBack.Click += new System.EventHandler(this.pictureBox2_Click);
            // 
            // Klee
            // 
            this.Klee.BackColor = System.Drawing.Color.LightGray;
            this.Klee.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.Klee.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Klee.Image = global::klee_game.Properties.Resources.klee;
            this.Klee.Location = new System.Drawing.Point(360, 178);
            this.Klee.Name = "Klee";
            this.Klee.Size = new System.Drawing.Size(34, 34);
            this.Klee.TabIndex = 0;
            this.Klee.TabStop = false;
            this.Klee.Click += new System.EventHandler(this.Klee_Click);
            // 
            // Btn_Start
            // 
            this.Btn_Start.BackColor = System.Drawing.Color.Transparent;
            this.Btn_Start.Image = global::klee_game.Properties.Resources.StartBtn;
            this.Btn_Start.Location = new System.Drawing.Point(363, 220);
            this.Btn_Start.Name = "Btn_Start";
            this.Btn_Start.Size = new System.Drawing.Size(101, 41);
            this.Btn_Start.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.Btn_Start.TabIndex = 4;
            this.Btn_Start.TabStop = false;
            this.Btn_Start.Click += new System.EventHandler(this.Btn_Start_Click);
            // 
            // Btn_Close
            // 
            this.Btn_Close.BackColor = System.Drawing.Color.Transparent;
            this.Btn_Close.Image = global::klee_game.Properties.Resources.ExitBtn;
            this.Btn_Close.Location = new System.Drawing.Point(363, 267);
            this.Btn_Close.Name = "Btn_Close";
            this.Btn_Close.Size = new System.Drawing.Size(101, 41);
            this.Btn_Close.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.Btn_Close.TabIndex = 5;
            this.Btn_Close.TabStop = false;
            this.Btn_Close.Click += new System.EventHandler(this.Btn_Close_Click);
            // 
            // StartMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::klee_game.Properties.Resources.starbackground;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.Btn_Close);
            this.Controls.Add(this.Btn_Start);
            this.Controls.Add(this.PanTheCat);
            this.Controls.Add(this.Chicken);
            this.Controls.Add(this.Klee);
            this.Controls.Add(this.MenuBack);
            this.Name = "StartMenu";
            this.Text = "StartMenu";
            ((System.ComponentModel.ISupportInitialize)(this.PanTheCat)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Chicken)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.MenuBack)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Klee)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Btn_Start)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Btn_Close)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox Klee;
        private System.Windows.Forms.PictureBox MenuBack;
        private System.Windows.Forms.PictureBox Chicken;
        private System.Windows.Forms.PictureBox PanTheCat;
        private System.Windows.Forms.PictureBox Btn_Start;
        private System.Windows.Forms.PictureBox Btn_Close;
    }
}