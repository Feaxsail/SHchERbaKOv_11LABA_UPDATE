using System;
using System.Windows.Forms;

namespace WordTypingGame
{
    public partial class Form1 : Form
    {
        private string[] words = { "программа", "компьютер", "клавиатура", "монитор", "мышка", "процессор" };
        private Random random = new Random();
        private int correctCount = 0;
        private int incorrectCount = 0;

        public Form1()
        {
            InitializeComponent();
            ShowRandomWord();


            inputTextBox.Focus();
        }

        private void ShowRandomWord()
        {
            int index = random.Next(0, words.Length);
            wordLabel.Text = words[index];
        }

        private void inputTextBox_KeyDown(object sender, KeyEventArgs e)
        {

            if (e.KeyCode == Keys.Enter)
            {
                CheckWord();
                inputTextBox.Clear();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void CheckWord()
        {
            if (inputTextBox.Text.ToLower() == wordLabel.Text.ToLower())
            {
                correctCount++;
            }
            else
            {
                incorrectCount++;
            }

            correctLabel.Text = "Правильных слов: " + correctCount;
            incorrectLabel.Text = "Неправильных слов: " + incorrectCount;

            ShowRandomWord();


            inputTextBox.Focus();
        }


        private void Form1_Load(object sender, EventArgs e)
        {
            inputTextBox.Focus();
        }
    }
}

    