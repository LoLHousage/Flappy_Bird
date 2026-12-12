using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Flappy_Bird.Options;

namespace Flappy_Bird
{
    public partial class Game : Form
    {
        // Переменные
        Image birdUp;
        Image birdMid;
        Image birdDown;
        bool IsGameStarted = false;
        int birdVelocity = 0;
        int score = 0;
        int gravity = 1;
        Image pipeImageUp;
        Image pipeImageDown;
        int maxPipes = 3;
        int gap = 150;
        int currentSpeed = 5;
        PictureBox currentCoin = null; // Сама монетка 
        bool spawnCoinOnNextPipe = false; // Флаг: создать ли монетку на следующей трубе
        string activeBonus = ""; // Текущий бонус ("Shield", "x2", "Mini")
        int bonusTimer = 0; // Таймер действия бонуса
        int originalBirdWidth; // Для возврата размера
        int originalBirdHeight;

        // Списки для хранения труб
        List<PictureBox> topPipes = new List<PictureBox>();
        List<PictureBox> bottomPipes = new List<PictureBox>();

        /// <summary>
        /// Конструктор игровой формы. Настраивает фон, сложность и запускает музыку.
        /// </summary>
        public Game()
        {
            InitializeComponent();
            if (GlobalSettings.Current.Day == "Afternoon")
            {
                this.BackgroundImage = Properties.Resources.background_day672;
            }
            else if (GlobalSettings.Current.Day == "Night")
            {
                this.BackgroundImage = Properties.Resources.background_night;
            }
            if (GlobalSettings.Current.Level == "Easy")
            {
                gap = 150;
                currentSpeed = 5;
                bonusTimer = 900;
            }
            else if (GlobalSettings.Current.Level == "Middle")
            {
                gap = 130;
                currentSpeed = 6;
                bonusTimer = 700;
            }
            else if (GlobalSettings.Current.Level == "Hard")
            {
                gap = 100;
                currentSpeed = 8;
                bonusTimer = 500;
            }
            pictureBox1.Visible = false;
            LoadBirdImages();
            originalBirdWidth = pictureBox_bird.Width;
            originalBirdHeight = pictureBox_bird.Height;
            this.MouseDown += new MouseEventHandler(Game_MouseDown);
            this.DoubleBuffered = true;
            pictureBox_GameOver.Visible = false;
            button1.Visible = false;
            button2.Visible = false;
            pictureBox_bird.Top = this.ClientSize.Height / 2;
            pictureBox_bird.Left = 100;
            pipeImageUp = Properties.Resources.pipe_green_up;
            pipeImageDown = Properties.Resources.pipe_green_down;
            CreateInitialPipes();
            pictureBoxMessage.Visible = true;
            pictureBoxMessage.BringToFront();
            IsGameStarted = false;
            gameTimer.Stop();
            GlobalSound.Manager.StartMusic();
        }

        /// <summary>
        /// Обработчик клика мыши. Птица прыгает. Если игра не начата, запускает таймер.
        /// </summary>
        private void Game_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                if (!IsGameStarted)
                {
                    IsGameStarted = true;
                    pictureBoxMessage.Visible = false;
                    this.ActiveControl = null;
                    gameTimer.Start();
                    birdVelocity = -8;
                    GlobalSound.Manager.Play("fly");
                }
                else
                {

                    birdVelocity = -8;
                    GlobalSound.Manager.Play("fly");
                }
            }
        }

        /// <summary>
        /// Обработчик нажатия клавиш. Пробел заставляет птицу прыгнуть, Esc выходит в меню.
        /// </summary>
        private void Game_KeyDown(object sender, KeyEventArgs e)
        {
        
            if (e.KeyCode == Keys.Space)
            {
                if (!IsGameStarted)
                {
                    IsGameStarted = true;
                    pictureBoxMessage.Visible = false;
                    this.ActiveControl = null;
                    gameTimer.Start();
                    birdVelocity = -8;
                    GlobalSound.Manager.Play("fly");
                }
                else 
                { 
                    birdVelocity = -8;
                    GlobalSound.Manager.Play("fly");
                }
            }
            if (e.KeyCode == Keys.Escape)
            {
                Form1 menu = new Form1();
                this.Hide();
                menu.ShowDialog();

            }
        }

        /// <summary>
        /// Загружает картинки птицы в зависимости от выбранного цвета.
        /// </summary>
        private void LoadBirdImages()
        {
            if (GlobalSettings.Current.BirdColor == "Yellow")
            {
                birdUp = Properties.Resources.Image_1;
                birdMid = Properties.Resources.Image_2;
                birdDown = Properties.Resources.Image_3;
            }
            else
            {
                birdUp = Properties.Resources.bluebird_downflap;
                birdMid = Properties.Resources.bluebird_midflap;
                birdDown = Properties.Resources.bluebird_upflap;
            }
        }

        /// <summary>
        /// Создает начальный набор труб на экране.
        /// </summary>
        private void CreateInitialPipes()
        {
            Random rnd = new Random();
            int spacing = 250; // Расстояние между трубами по горизонтали   

            for (int i = 0; i < maxPipes; i++)
            {
                // Верхняя
                PictureBox top = new PictureBox();
                top.Image = pipeImageUp;
                top.BackColor = Color.Transparent;
                top.SizeMode = PictureBoxSizeMode.StretchImage;
                top.Width = 60;
                top.Left = this.ClientSize.Width + (i * spacing); 

                // Нижняя
                PictureBox bottom = new PictureBox();
                bottom.Image = pipeImageDown;
                bottom.BackColor = Color.Transparent;
                bottom.SizeMode = PictureBoxSizeMode.StretchImage;
                bottom.Width = 60;
                bottom.Left = top.Left; 

                // Задаем высоты 
                SetPipeHeight(top, bottom, rnd, gap);

                this.Controls.Add(top);
                this.Controls.Add(bottom);
                //top.BringToFront(); //С этими параметрами столбцы не перекрываются, а как то разрезаются между текстом
                //bottom.BringToFront();

                topPipes.Add(top);
                bottomPipes.Add(bottom);
                top.Tag= false;
                bottom.Tag = false;
            }
        }

        /// <summary>
        /// Устанавливает случайную высоту для пары труб, создавая проход.
        /// </summary>
        private void SetPipeHeight(PictureBox top, PictureBox bottom, Random rnd, int gap)
        {
            int minTopHeight = 65;
            int maxTopHeight = this.ClientSize.Height - gap - minTopHeight - 50; // 50 - земля
            int topHeight = rnd.Next(minTopHeight, maxTopHeight);

            top.Top = 0;
            top.Height = topHeight;

            bottom.Top = topHeight + gap;
            bottom.Height = this.ClientSize.Height - bottom.Top - 50;
        }

        /// <summary>
        /// Создает монетку в проходе между трубами.
        /// </summary>
        private void SpawnCoin(int pipeIndex, int pipeLeft, int bottomPipeTop, int gapHeight)
        {
            if (currentCoin != null) return;

            currentCoin = new PictureBox();
            currentCoin.Image = Properties.Resources.coin; 
            currentCoin.SizeMode = PictureBoxSizeMode.StretchImage;
            currentCoin.Width = 40;
            currentCoin.Height = 40;
            currentCoin.BackColor = Color.Transparent;

            currentCoin.Left = pipeLeft + (60 / 2) - (currentCoin.Width / 2);

            currentCoin.Top = bottomPipeTop - (gapHeight / 2) - (currentCoin.Height / 2);

            currentCoin.Tag = pipeIndex;

            this.Controls.Add(currentCoin);
            currentCoin.BringToFront();
        }

        /// <summary>
        /// Активирует случайный бонус (Щит, x2 очки, Мини-птица).
        /// </summary>
        private void ActivateRandomBonus()
        {
            Random rnd = new Random();
            int bonusType = rnd.Next(1, 4); // 1, 2, 3

            if (GlobalSettings.Current.Level == "Easy") 
            {
                bonusTimer = 400;
            }
            else if (GlobalSettings.Current.Level == "Middle") 
            { 
                bonusTimer = 300; 
            }
            else if (GlobalSettings.Current.Level == "Hard") 
            { 
                bonusTimer = 200;
            }

            if (bonusType == 1)
            {
                activeBonus = "Shield"; // Щит
                pictureBox_bird.BackColor = Color.LightBlue; // Визуальный эффект
            }
            else if (bonusType == 2)
            {
                activeBonus = "x2"; // Двойные очки
                pictureBox_bird.BackColor = Color.Gold;
            }
            else if (bonusType == 3)
            {
                activeBonus = "Mini"; // Уменьшение
                pictureBox_bird.Width = originalBirdWidth / 2;
                pictureBox_bird.Height = originalBirdHeight / 2;
            }
        }

        /// <summary>
        /// Главный игровой цикл (вызывается таймером). Обрабатывает физику, движение труб и бонусы.
        /// </summary>
        private void timer1_Tick(object sender, EventArgs e)
        {
            birdVelocity += gravity;
            pictureBox_bird.Top += birdVelocity;
            lblScore.BringToFront();
            if (birdVelocity > 0)
            {
                pictureBox_bird.Image = birdDown;
            }
            else if (birdVelocity < 0)
            {
                pictureBox_bird.Image = birdUp;
            }
            else
            {
                pictureBox_bird.Image = birdMid;
            }

            if (pictureBox_bird.Top < 0)
            {
                pictureBox_bird.Top = 0;
                birdVelocity = 0;
            }
            int groundHeight = 52;

            if (pictureBox_bird.Bottom >= this.ClientSize.Height - groundHeight)
            {
                pictureBox_bird.Top = this.ClientSize.Height - groundHeight - pictureBox_bird.Height;
                birdVelocity = 0;
                GameOver();
                return;
            }

            pictureBoxGround.Left -= currentSpeed;
            if (pictureBoxGround.Right <= this.ClientSize.Width)
            {
                pictureBoxGround.Left = -5;
            }

            Random rnd = new Random();
            int spacing = 250;


            for (int i = 0; i < topPipes.Count; i++)
            {
                // Двигаем обе трубы
                topPipes[i].Left -= currentSpeed;
                bottomPipes[i].Left -= currentSpeed;

                if (pictureBox_bird.Left > topPipes[i].Right && (bool)topPipes[i].Tag == false)
                {
                    if (activeBonus == "x2")
                    {
                        score += 2;
                    }
                    else
                    {
                        score += 1;
                    }
                    lblScore.Text = score.ToString();
                    topPipes[i].Tag = true;
                    bottomPipes[i].Tag = true;

                    if (score % 10 == 7)
                    {
                        spawnCoinOnNextPipe = true;
                    }
                }

                // Проверка на столкновение
                if (pictureBox_bird.Bounds.IntersectsWith(topPipes[i].Bounds) || pictureBox_bird.Bounds.IntersectsWith(bottomPipes[i].Bounds))
                {
                    if (activeBonus != "Shield") // Если щита нет, умираем
                    {
                        GameOver();
                        return;
                    }
                }

                if (topPipes[i].Left < -topPipes[i].Width)
                {
                    int maxRight = 0;
                    for (int j = 0; j < topPipes.Count; j++)
                    {
                        if (topPipes[j].Left > maxRight)
                            maxRight = topPipes[j].Left;
                    }

                    // Переносим трубу
                    int newLeft = maxRight + spacing;
                    topPipes[i].Left = newLeft;
                    bottomPipes[i].Left = newLeft;
                    topPipes[i].Tag = false;
                    bottomPipes[i].Tag = false;

                    // Меняем высоту
                    SetPipeHeight(topPipes[i], bottomPipes[i], rnd, gap);

                    if (spawnCoinOnNextPipe)
                    {
                        SpawnCoin(i, topPipes[i].Left, bottomPipes[i].Top, gap);
                        spawnCoinOnNextPipe = false; // Сбрасываем флаг
                    }
                }
                if (currentCoin != null && (int)currentCoin.Tag == i)
                {
                    currentCoin.Left -= currentSpeed;

                    // Если подобрали
                    if (pictureBox_bird.Bounds.IntersectsWith(currentCoin.Bounds))
                    {
                        ActivateRandomBonus();
                        GlobalSound.Manager.Play("coin");
                        this.Controls.Remove(currentCoin);
                        currentCoin.Dispose();
                        currentCoin = null;
                    }
                    // Если ушла за экран
                    else if (currentCoin.Right < 0)
                    {
                        this.Controls.Remove(currentCoin);
                        currentCoin.Dispose();
                        currentCoin = null;
                    }
                }
            }
            if (bonusTimer > 0)
            {
                bonusTimer--;
                if (bonusTimer == 0)
                {
                    if (activeBonus == "Mini")
                    {
                        pictureBox_bird.Width = originalBirdWidth;
                        pictureBox_bird.Height = originalBirdHeight;
                    }
                    pictureBox_bird.BackColor = Color.Transparent;
                    activeBonus = "";
                }
            }

        }

        /// <summary>
        /// Обработчик конца игры. Останавливает таймер, музыку, выводит экран Game Over.
        /// </summary>
        private void GameOver()
        {
            gameTimer.Stop();
            GlobalSound.Manager.StopMusic();
            GlobalSound.Manager.Play("die");
            pictureBox_GameOver.Left = (this.ClientSize.Width - pictureBox_GameOver.Width) / 2;
            if (GlobalSettings.Current.Language == "English")
            {
                lblres.Text = "Your score:";
                if (score < 5)
                {
                    label3.Text = "Very bad, bro...";
                }
                else if (score < 10)
                {
                    label3.Text = "Nice result bro";
                }
                else 
                {
                    label3.Text = "You very cool brooo";
                }
                
            }
            else
            {
                lblres.Text = "Твой результат:";
                if (score < 5)
                {
                    label3.Text = "Очень плохо брат!";
                }
                else if (score < 10)
                {
                    label3.Text = "Неплохо брат!";
                }
                else
                {
                    label3.Text = "Да ты легенда брат!";
                }
            }
            this.Focus();
            pictureBox1.Visible = true;
            lblres.Left = (this.ClientSize.Width - lblres.Width) / 2;
            lblres.BringToFront();
            label2.Left = (this.ClientSize.Width - label2.Width) / 2;
            label2.BringToFront();
            label3.Left = (this.ClientSize.Width - label3.Width) / 2;
            label3.BringToFront();
            lblScore.Visible = false;
            lblres.Visible = true;
            label2.Text = score.ToString();
            label2.Visible = true;
            label3.Visible = true;
            pictureBox_GameOver.Visible = true;
            pictureBox_GameOver.Parent = this;
            pictureBox_GameOver.BringToFront();
            button1.Enabled = true;
            button1.BringToFront();
            button2.Enabled = true;
            button2.BringToFront();
            button1.Visible = true;
            button2.Visible = true;

        }

        private void Game_KeyUp(object sender, KeyEventArgs e)
        {
            gravity = 1;
        }

        /// <summary>
        /// Обработчик кнопки "Играть снова". Сбрасывает состояние игры и запускает её заново.
        /// </summary>
        private void button1_Click(object sender, EventArgs e)
        {
            pictureBox_GameOver.Visible=false;
            lblScore.Visible = true;
            pictureBox1.Visible = false;
            button1.Enabled=false;
            button2.Enabled=false;
            button1.Visible=false;
            button2.Visible=false;
            score = 0;
            lblScore.Text = score.ToString();
            lblres.Visible = false;
            label2.Visible = false;
            label3.Visible = false;
            pictureBox_bird.Top = this.ClientSize.Height / 2;
            pictureBox_bird.Left = 100;
            birdVelocity = 0;
            foreach (var pipe in topPipes)
            {
                this.Controls.Remove(pipe);
                pipe.Dispose();
            }
            foreach (var pipe in bottomPipes)
            {
                this.Controls.Remove(pipe);
                pipe.Dispose();
            }
            topPipes.Clear();
            bottomPipes.Clear();
            if (currentCoin != null) { this.Controls.Remove(currentCoin); currentCoin.Dispose(); currentCoin = null; }
            spawnCoinOnNextPipe = false;
            activeBonus = "";
            bonusTimer = 0;
            pictureBox_bird.Width = originalBirdWidth;
            pictureBox_bird.Height = originalBirdHeight;
            pictureBox_bird.BackColor = Color.Transparent;
            if (GlobalSettings.Current.Level == "Easy")
            {
                gap = 150;
                currentSpeed = 5;   
            }
            else if (GlobalSettings.Current.Level == "Middle")
            {
                gap = 130;
                currentSpeed = 6;
            }
            else if (GlobalSettings.Current.Level == "Hard")
            {
                gap = 100;
                currentSpeed = 8;
            }
            this.ActiveControl = null;
            this.Focus();
            LoadBirdImages();
            pictureBoxGround.Left = 0;
            CreateInitialPipes();
            GlobalSound.Manager.StartMusic();
            gameTimer.Start();
        }
        /// <summary>
        /// Кнопка выхода в главное меню
        /// </summary>
        private void button2_Click(object sender, EventArgs e)
        {
            Form1 f1 = new Form1();
            this.Close();
            f1.Show();
        }

        /// <summary>
        /// Начальное сообщение при запуске игры
        /// </summary>
        private void pictureBoxMessage_Click(object sender, EventArgs e)
        {
            IsGameStarted = true;
            pictureBoxMessage.Visible = false;
            this.ActiveControl = null;
            gameTimer.Start();
            birdVelocity = -8;
            GlobalSound.Manager.Play("fly");
        }
    }
    /// <summary>
    /// Глобальный статический класс для доступа к менеджеру звука.
    /// </summary>
    public static class GlobalSound
    {
        public static SoundManager Manager = new SoundManager();
    }
    /// <summary>
    /// Глобальный статический класс для доступа ко всем параметрам.
    /// </summary>
    public static class GlobalSettings
    {
        public static GameSettings Current = GameSettings.Load();
    }
}
