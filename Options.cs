using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Xml.Serialization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Flappy_Bird
{
    public partial class Options : Form
    {
        public class GameSettings
        {
            public string BirdColor { get; set; } = "Yellow";
            public string Day { get; set; } = "Afternoon";
            public string Language { get; set; } = "English";
            public string Level { get; set; } = "Easy";
            public int Volume { get; set; } = 50;

            // Скрытый путь к файлу настроек в папке с игрой
            private static readonly string filePath = Path.Combine(Application.StartupPath, "settings.xml");

            // МЕТОД СОХРАНЕНИЯ
            public void Save()
            {
                try
                {
                    using (FileStream fs = new FileStream(filePath, FileMode.Create))
                    {
                        XmlSerializer serializer = new XmlSerializer(typeof(GameSettings));
                        serializer.Serialize(fs, this);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка сохранения: " + ex.Message);
                }
            }

            // ЗАГРУЗКА ИЗ XML
            public static GameSettings Load()
            {
                if (File.Exists(filePath))
                {
                    try
                    {
                        using (FileStream fs = new FileStream(filePath, FileMode.Open))
                        {
                            XmlSerializer serializer = new XmlSerializer(typeof(GameSettings));
                            return (GameSettings)serializer.Deserialize(fs);
                        }
                    }
                    catch
                    {
                        return new GameSettings(); // Если файл битый — возвращаем настройки по умолчанию
                    }
                }
                return new GameSettings();
            }
        }
        public Options()
        {
            InitializeComponent();
            GlobalSound.Manager.StartMusic();
        }
        private void Options_Load(object sender, EventArgs e)
        {
            // 1. Загружаем громкость
            trackBar1.Value = GlobalSettings.Current.Volume;

            // 2. Загружаем цвет птицы
            if (GlobalSettings.Current.BirdColor == "Yellow")
                checkBoxYellow.Checked = true;
            else
                checkBoxBlue.Checked = true;

            // 3. Загружаем время суток
            if (GlobalSettings.Current.Day == "Afternoon")
                checkBoxAft.Checked = true;
            else
                checkBoxNig.Checked = true;

            // 4. Загружаем язык
            if (GlobalSettings.Current.Language == "English")
                checkBoxEng.Checked = true;
            else
                checkBoxRus.Checked = true;

            // 5. Загружаем сложность
            if (GlobalSettings.Current.Level == "Easy")
                checkBoxEasy.Checked = true;
            else if (GlobalSettings.Current.Level == "Middle")
                checkBoxMid.Checked = true;
            else if (GlobalSettings.Current.Level == "Hard")
                checkBoxHard.Checked = true;

            // 6. Обновляем фон формы и текст в зависимости от языка
            if (GlobalSettings.Current.Day == "Afternoon")
                this.BackgroundImage = Properties.Resources.background_day672;
            else
                this.BackgroundImage = Properties.Resources.background_night;

            if (GlobalSettings.Current.Language == "Russian")
            {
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
            else
            {
                label1.Text = "Music settings";
                label1.Left = 435; // Верни исходное значение, если нужно
                label2.Text = "Bird";
                label3.Text = "Time";
                label4.Text = "Language";
                label4.Left = 650;
                label5.Text = "(Only in options)";
                label5.Left = 530;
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
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (checkBoxYellow.Checked)
            {
                GlobalSettings.Current.BirdColor = "Yellow";
            }
            else if (checkBoxBlue.Checked)
            {
                GlobalSettings.Current.BirdColor = "Blue";
            }
            
            if (checkBoxAft.Checked)
            {
                GlobalSettings.Current.Day = "Afternoon";
            }
            else if (checkBoxNig.Checked)
            {
                GlobalSettings.Current.Day = "Night";
            }
            if (checkBoxEng.Checked)
            {
                GlobalSettings.Current.Language = "English";
            }
            else if (checkBoxRus.Checked)
            {
                GlobalSettings.Current.Language = "Russian";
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
            GlobalSettings.Current.Save();
            Form1 f1 = new Form1();
            this.Close();
            f1.Show();
        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            GlobalSettings.Current.Volume = trackBar1.Value;
            GlobalSound.Manager.UpdateVolume();
            GlobalSettings.Current.Save();
        }

        private void checkBoxYellow_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxYellow.Checked)
            {
                checkBoxBlue.Checked = false;
                GlobalSettings.Current.BirdColor = "Yellow";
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
                GlobalSettings.Current.BirdColor = "Blue";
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
                GlobalSettings.Current.Day = "Afternoon";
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
                GlobalSettings.Current.Day = "Night";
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
                GlobalSettings.Current.Language = "English";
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
                GlobalSettings.Current.Language = "Russian";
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
                GlobalSettings.Current.Level = "Easy";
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
                GlobalSettings.Current.Level = "Middle";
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
                GlobalSettings.Current.Level = "Hard";
            }
            else
            {
                if (!checkBoxMid.Checked && !checkBoxEasy.Checked) checkBoxHard.Checked = true;
            }
        }


    }
}
