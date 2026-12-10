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
            if (GameSettings.Day == "Afternoon")
            {
                this.BackgroundImage = Properties.Resources.background_day672;
            }
            else if (GameSettings.Day == "Night")
            {
                this.BackgroundImage = Properties.Resources.background_night;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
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
    }
}
