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
            public static string Day = "Afternoon";
        }
        public Options()
        {
            InitializeComponent();
        }
        private void Options_Load(object sender, EventArgs e)
        {
            if (GameSettings.BirdColor == "Yellow")
            {
                checkBoxYellow.Checked=true;
            }
            else
            {
                checkBoxBlue.Checked=true;
            }

            if (GameSettings.Day == "Afternoon")
            {
                checkBoxAft.Checked = true;
                this.BackgroundImage = Properties.Resources.background_day672;
            }
            else
            {
                checkBoxNig.Checked = true;
                this.BackgroundImage = Properties.Resources.background_night;
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (checkBoxYellow.Checked)
            {
                GameSettings.BirdColor = "Yellow";
            }
            else if (checkBoxBlue.Checked)
            {
                GameSettings.BirdColor = "Blue";
            }
            
            if (checkBoxAft.Checked)
            {
                GameSettings.Day = "Afternoon";
            }
            else if (checkBoxNig.Checked)
            {
                GameSettings.Day = "Night";
            }
            if (checkBoxYellow.Checked == false && checkBoxBlue.Checked == false)
            {
                MessageBox.Show("НЕ ВЫБРАН ЦВЕТ ПТИЧКИ!!!", "Ты птичек уважаешь?", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (checkBoxAft.Checked == false && checkBoxNig.Checked == false)
            {
                MessageBox.Show("Не выбрано время(((", "尊重蜜蜂的人，不会打扰它们。", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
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

        private void checkBoxYellow_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxYellow.Checked)
            {
                checkBoxBlue.Checked = false;
                GameSettings.BirdColor = "Yellow";
            }
        }

        private void checkBoxBlue_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxBlue.Checked)
            {
                checkBoxYellow.Checked = false;
                GameSettings.BirdColor = "Blue";
            }
        }

        private void checkBoxAft_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxAft.Checked)
            {
                checkBoxNig.Checked = false;
                GameSettings.BirdColor = "Afternoon";
            }
        }

        private void checkBoxNig_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxNig.Checked)
            {
                checkBoxAft.Checked = false;
                GameSettings.BirdColor = "Night";
            }
        }
    }
}
