using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Flappy_Bird.Options;

namespace Flappy_Bird
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            GlobalSound.Manager.StartMusic();
            if (GlobalSettings.Current.Day == "Afternoon")
            {
                this.BackgroundImage = Properties.Resources.background_day672;
            }
            else if (GlobalSettings.Current.Day == "Night")
            {
                this.BackgroundImage = Properties.Resources.background_night;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            GlobalSound.Manager.StopMusic();
            Application.Exit();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Options op = new Options();
            this.Hide();
            op.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Game ga = new Game();
            this.Hide();
            ga.ShowDialog();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            GlobalSettings.Current.Save();
        }
    }
}
