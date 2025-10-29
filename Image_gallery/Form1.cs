using System;
using System.Drawing;
using System.Windows.Forms;

namespace Image_gallery
{
    public partial class Form1 : Form
    {
        private int currentIndex = 0;
        private Image[] images;

        public Form1()
        {
            InitializeComponent();
            InitializeImages();
            ShowImage();
        }

        private void InitializeImages()
        {
            // Загружаем изображения из ресурсов
            images = new Image[]
            {
                Properties.Resources.anime,  // Ваши изображения из ресурсов
                Properties.Resources.animee,
                Properties.Resources.orel,
                Properties.Resources.tiger
            };
        }

        private void ShowImage()
        {
            if (images.Length > 0 && currentIndex >= 0 && currentIndex < images.Length)
            {
                pictureBox1.Image = images[currentIndex];
            }
        }

        private void buttonNext_Click(object sender, EventArgs e)
        {
            currentIndex++;
            if (currentIndex >= images.Length)
                currentIndex = 0;
            ShowImage();
        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
            currentIndex--;
            if (currentIndex < 0)
                currentIndex = images.Length - 1;
            ShowImage();
        }

        private void buttonNext_Click_1(object sender, EventArgs e)
        {

        }

        private void buttonBack_Click_1(object sender, EventArgs e)
        {

        }
    }
}
