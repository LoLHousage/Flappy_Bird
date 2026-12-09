using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Flappy_Bird
{
    public partial class Options : Form
    {
        public static class GameSettings
        {
            public static string BirdColor = "Yellow";
        }
        public Options()
        {
            InitializeComponent();
        }
        private void Options_Load(object sender, EventArgs e)
        {
            if (GameSettings.BirdColor == "Yellow")
            {
                radioButtonYellow.Checked=true;
            }
            else
            {
                radioButtonBlue.Checked=true;
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (radioButtonYellow.Checked)
            {
                GameSettings.BirdColor = "Yellow";
            }
            else if (radioButtonBlue.Checked)
            {
                GameSettings.BirdColor = "Blue";
            }
            Form1 f1 = new Form1();
            this.Close();
            f1.Show();
        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            int volumeValue = trackBar1.Value;
            float normalizedVolume = volumeValue / 10.0f;
        }

    }
}
