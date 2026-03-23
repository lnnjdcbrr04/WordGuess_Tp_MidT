using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WordGuess_Tp_MidT
{
    public partial class Form1 : Form
    {
        string correctWord = "coordinator";
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            StringBuilder hiddenWord = new StringBuilder(correctWord);

            for (int i = 1; i < hiddenWord.Length - 1; i++)
            {
                hiddenWord[i] = '?';
            }

            lblWord.Text = hiddenWord.ToString();
        }

        private void btnGuess_Click(object sender, EventArgs e)
        {
            string guess = txtGuess.Text;

            if (guess.ToLower() == correctWord.ToLower())
            {
                lblWord.Text = correctWord;
                MessageBox.Show("Correct guess!");
            }
            else
            {
                lstWrong.Items.Add(guess);
                MessageBox.Show("Wrong guess! Try again.");
            }

            txtGuess.Clear();
        }
    }
}
