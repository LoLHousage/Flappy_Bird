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
            public static string Language = "English";
            public static string Level = "Easy";
            public static int Volume = 50;
        }
        public Options()
        {
            InitializeComponent();
        }
        private void Options_Load(object sender, EventArgs e)
        {
            trackBar1.Value = GameSettings.Volume;
            CheckBox clicked = sender as CheckBox;
            if (clicked == null) return;

            if (clicked.Checked)
            {
                if (GameSettings.BirdColor == "Yellow")
                {
                    checkBoxYellow.Checked=true;
                }
                else
                {
                    checkBoxBlue.Checked=true;
                }


            }
            else if (!checkBoxYellow.Checked && !checkBoxBlue.Checked)
            {
                clicked.Checked = true;
            }
            if (clicked.Checked)
            {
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
            else if (!checkBoxAft.Checked && !checkBoxNig.Checked)
            {
                clicked.Checked = true;
            }
            if (clicked.Checked)
            {
                if (GameSettings.Language == "English")
                {
                    checkBoxEng.Checked = true;
                    label1.Text = "Music settings";
                    label2.Text = "Bird";
                    label3.Text = "Time";
                    label4.Text = "Language";
                    label5.Text = "(Only in options)";
                    label6.Text = "Level";
                    checkBoxYellow.Text = "Yellow";
                    checkBoxBlue.Text = "Blue";
                    checkBoxAft.Text = "Afternoon";
                    checkBoxNig.Text = "Night";
                    checkBoxEng.Text = "English";
                    checkBoxRus.Text = "Russian";
                    checkBoxEasy.Text = "Easy";
                    checkBoxMid.Text = "Middle";
                    checkBoxHard.Text = "Hard";
                }
                else
                {
                    checkBoxRus.Checked = true;
                    label1.Text = "Настройка музыки";
                    label1.Left = 435;
                    label2.Text = "Птички";
                    label3.Text = "Время";
                    label4.Text = "Язык";
                    label4.Left = 650;
                    label5.Text = "(Только в параметрах)";
                    label5.Left = 530;
                    label6.Text = "Уровень";
                    checkBoxYellow.Text = "Желтый";
                    checkBoxBlue.Text = "Синий";
                    checkBoxAft.Text = "День";
                    checkBoxNig.Text = "Ночь";
                    checkBoxEng.Text = "Английский";
                    checkBoxRus.Text = "Россия";
                    checkBoxEasy.Text = "Легкий";
                    checkBoxMid.Text = "Средний";
                    checkBoxHard.Text = "Сложный";
                }
            }
            else if (!checkBoxEng.Checked && !checkBoxRus.Checked)
            {
                clicked.Checked = true;
            }
            if (clicked.Checked)
            {
                
                if (GameSettings.Level == "Easy")
                {
                    checkBoxEasy.Checked = true;
                }
                else if (GameSettings.Level == "Middle")
                {
                    checkBoxMid.Checked = true;
                }
                else if (GameSettings.Level == "Hard")
                {
                    checkBoxHard.Checked = true;
                }
            }
            else if (!checkBoxEasy.Checked && !checkBoxMid.Checked && !checkBoxHard.Checked)
            {
                clicked.Checked = true;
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
            if (checkBoxEng.Checked)
            {
                GameSettings.Language = "English";
            }
            else if (checkBoxRus.Checked)
            {
                GameSettings.Language = "Russian";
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
            if (checkBoxEng.Checked == false && checkBoxRus.Checked == false)
            {
                MessageBox.Show("Не выбран язык!!!", "Ну, можно и на таком, 你明白了嗎?", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (checkBoxEasy.Checked == false && checkBoxMid.Checked == false && checkBoxHard.Checked == false)
            {
                MessageBox.Show("Не выбрана сложность!!!", "Ты что, не хочешь играть?", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            Form1 f1 = new Form1();
            this.Close();
            f1.Show();
        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            GameSettings.Volume = trackBar1.Value;
            GlobalSound.Manager.UpdateVolume();
        }

        private void checkBoxYellow_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxYellow.Checked)
            {
                checkBoxBlue.Checked = false;
                GameSettings.BirdColor = "Yellow";
            }
            else 
            {
                if (!checkBoxBlue.Checked)
                {
                    checkBoxYellow.Checked = true; 
                }
            }
        }

        private void checkBoxBlue_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxBlue.Checked)
            {
                checkBoxYellow.Checked = false;
                GameSettings.BirdColor = "Blue";
            }
            else
            {
                if (!checkBoxYellow.Checked)
                {
                    checkBoxBlue.Checked = true;
                }
            }
        }

        private void checkBoxAft_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxAft.Checked)
            {
                checkBoxNig.Checked = false;
                GameSettings.Day = "Afternoon";
            }
            else
            {
                if (!checkBoxNig.Checked) checkBoxAft.Checked = true;
            }
        }

        private void checkBoxNig_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxNig.Checked)
            {
                checkBoxAft.Checked = false;
                GameSettings.Day = "Night";
            }
            else
            {
                if (!checkBoxAft.Checked) checkBoxNig.Checked = true;
            }
        }
        private void checkBoxEng_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxEng.Checked)
            {
                checkBoxRus.Checked = false;
                GameSettings.Language = "English";
            }
            else
            {
                if (!checkBoxRus.Checked) checkBoxEng.Checked = true;
            }
        }
        private void checkBoxRus_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxRus.Checked)
            {
                checkBoxEng.Checked = false;
                GameSettings.Language = "Russian";
            }
            else
            {
                if (!checkBoxEng.Checked) checkBoxRus.Checked = true;
            }
        }
        private void checkBoxEasy_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxEasy.Checked)
            {
                checkBoxMid.Checked = false;
                checkBoxHard.Checked = false;
                GameSettings.Level = "Easy";
            }
            else
            {
                if (!checkBoxMid.Checked && !checkBoxHard.Checked) checkBoxEasy.Checked = true;
            }
        }
        private void checkBoxMid_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxMid.Checked)
            {
                checkBoxEasy.Checked = false;
                checkBoxHard.Checked = false;
                GameSettings.Level = "Middle";
            }
            else
            {
                if (!checkBoxEasy.Checked && !checkBoxHard.Checked) checkBoxMid.Checked = true;
            }
        }
        private void checkBoxHard_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxHard.Checked)
            {
                checkBoxMid.Checked = false;
                checkBoxEasy.Checked = false;
                GameSettings.Level = "Hard";
            }
            else
            {
                if (!checkBoxMid.Checked && !checkBoxEasy.Checked) checkBoxHard.Checked = true;
            }
        }
    }
}
