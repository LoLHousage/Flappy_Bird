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
        public Options()
        {
            InitializeComponent();
        }
        private void Options_Load(object sender, EventArgs e)
        {
            label1.BackColor = Color.FromArgb(78, 192, 202);
            pictureBox1.BackColor = Color.FromArgb(78, 192, 202);
            pictureBox2.BackColor = Color.FromArgb(78, 192, 202);
            radioButton1.BackColor = Color.FromArgb(78, 192, 202);
            radioButton2.BackColor = Color.FromArgb(78, 192, 202);
            radioButton3.BackColor = Color.FromArgb(78, 192, 202);
            radioButton4.BackColor = Color.FromArgb(78, 192, 202);
            label2.BackColor = Color.FromArgb(78, 192, 202);
            label3.BackColor = Color.FromArgb(78, 192, 202);
        }

        private void button4_Click(object sender, EventArgs e)
        {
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
