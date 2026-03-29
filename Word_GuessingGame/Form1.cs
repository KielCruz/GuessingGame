using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Word_GuessingGame
{
    public partial class Form1 : Form
    {

        private string secretword = "";
        private char[] displayword;
        private ArrayList wrongGuesses = new ArrayList();
        private ArrayList guessedLetters = new ArrayList();
        private int maxWrongGuesses = 3;
        private bool gameOver = false;


        private string[] wordbank = new string[]
        {
            "ONION", "PIZZA", "STEAK", "SALAD", "SUSHI",
            "TACOS", "TOAST", "CHIPS", "CURRY", "DONUT",
            "PASTA", "JUICE"
        };





        public Form1()
        {
            InitializeComponent();
            StartNewGame();
        }

        private void StartNewGame()
        {
            lblWord.TextAlign = ContentAlignment.MiddleCenter;

            Random rng = new Random();
            secretword = wordbank[rng.Next(wordbank.Length)];

            displayword = new char[secretword.Length];
            for (int i = 0; i < displayword.Length; i++)
                displayword[i] = '_';


            int hints = 3;
            List<int> positions = new List<int>();
            for (int i = 0; i < secretword.Length; i++)
                positions.Add(i);

            for (int h = 0; h < hints; h++)
            {
                int randIndex = rng.Next(positions.Count);
                int pos = positions[randIndex];
                positions.RemoveAt(randIndex);

                displayword[pos] = secretword[pos];

                char hintletter = secretword[pos];
                if (!guessedLetters.Contains(hintletter))
                    guessedLetters.Add(hintletter);
            }

            wrongGuesses.Clear();
            guessedLetters.Clear();
            gameOver = false;

            txtLetter.Clear();
            txtLetter.Enabled = true;
            btnGuess.Enabled = true;

            UpdateWordDisplay();
            UpdateWrongGuessesPanel();
            UpdateGuessedLettersPanel();
        }



        private void txtLetter_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnGuess_Click(sender, e);
                e.SuppressKeyPress = true;
            }
        }

        private void btnGuess_Click(object sender, EventArgs e)
        {
            if (gameOver) return;

            string input = txtLetter.Text.Trim().ToUpper();
            txtLetter.Clear();

            if (input.Length != 1 || !char.IsLetter(input[0]))
            {
                UpdateStatusPanel("Please enter a single letter.", Color.FromArgb(255, 200, 150));
                return;
            }

            char letter = input[0];

            if (guessedLetters.Contains(letter))
            {
                UpdateStatusPanel("You already guessed '" + letter + "'. Try another letter.", Color.FromArgb(255, 220, 180));
                
                return;
            }

            guessedLetters.Add(letter);
            UpdateGuessedLettersPanel();

            if (secretword.IndexOf(letter) >= 0)
            {

                // Correct guess - reveal matching positions    
                for (int i = 0; i < secretword.Length; i++)
                {
                    if (secretword[i] == letter)
                        displayword[i] = letter;
                }

                UpdateWordDisplay();
                UpdateStatusPanel("'" + letter + "' is in the word!", Color.FromArgb(180, 255, 180));
                

                // Check  win: no underscores left in the displayword
                bool won = true;

                for (int i = 0; i < displayword.Length; i++)
                {
                    if (displayword[i] == '_')
                    {
                        won = false;
                        break;
                    }
                }

                if (won)
                {
                    gameOver = true;
                    UpdateStatusPanel("You WIN! The word was: " + secretword, Color.FromArgb(150, 255, 150));
                    
                    txtLetter.Enabled = false;
                    btnGuess.Enabled = false;

                }
            }
            else
            {
                // wrong guess - add to wrongGuesses ArrayList
                wrongGuesses.Add(letter);
                UpdateWrongGuessesPanel();
                UpdateStatusPanel("'" + letter + "' is NOT in the word. Wrong guesses: " + wrongGuesses.Count + "/" + maxWrongGuesses, Color.FromArgb(255, 180, 180));
                
                // Check Lose

                if (wrongGuesses.Count >= maxWrongGuesses)
                {
                    gameOver = true;
                    UpdateStatusPanel("GAME OVER! The word was: " + secretword, Color.FromArgb(255, 120, 120));
                    
                    lblWord.Text = secretword;
                    txtLetter.Enabled = false;
                    btnGuess.Enabled = false;

                }
            }
        }

        private void btnNewGame_Click(object sender, EventArgs e)
        {
            StartNewGame();
        }


        private void UpdateWordDisplay()
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < displayword.Length; i++)
            {
                if (displayword[i] == '_')
                    sb.Append(" _ ");
                else
                    sb.Append(displayword[i]);

                if (i < displayword.Length - 1)
                    sb.Append("   ");
            }
            lblWord.Text = sb.ToString();
        }

        private void UpdateWrongGuessesPanel()
        {
            if (wrongGuesses.Count == 0)
            {
                lblWrongGuess.Text = "(not yet)";
                return;
            }

            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < wrongGuesses.Count; i++)
            {
                sb.Append((char)wrongGuesses[i]);
                if (i < wrongGuesses.Count - 1)
                    sb.Append(", ");
            }
            lblWrongGuess.Text = sb.ToString();
        }

        private void UpdateGuessedLettersPanel()
        {
            if (guessedLetters.Count == 0)
            {
                lblGuessedLetter.Text = "(none yet)";
                return;
            }

            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < guessedLetters.Count; i++)
            {
                sb.Append((char)guessedLetters[i]);
                if (i < guessedLetters.Count - 1)
                {
                    sb.Append(", ");
                }
                lblGuessedLetter.Text = sb.ToString();
            }
        }

        private void UpdateStatusPanel(string message, Color bgColor)
        {
            label7.Text = message;
            label7.TextAlign = ContentAlignment.MiddleCenter;
            panelStatus.BackColor = bgColor == Color.Transparent
                ? Color.FromArgb(255, 235, 205)
                : bgColor;
        }
    }
}
