using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tic_Tac_Toe_Game.Properties;

namespace Tic_Tac_Toe_Game
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void lblPlayer_Click(object sender, EventArgs e)
        {

        }
        private void label5_Click(object sender, EventArgs e)
        {

        }
        private void label1_Paint(object sender, PaintEventArgs e)
        {

        }
        private void Form1_Paint(object sender, PaintEventArgs e)
        {
         
        }


        char ChangedPlayer = 'X';
        int PlayCount = 0;


        void GameOver()
        {
            MessageBox.Show("Winner :  " + lblWinner.Text, "Game Over", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            panel1.Enabled = false;
        }

        bool GetWinnerPlayer(Button btn1, Button btn2, Button btn3)
        {
            if (Convert.ToInt32(btn1.Tag) != 0 && Convert.ToInt32(btn2.Tag) != 0
                && Convert.ToInt32(btn3.Tag) != 0)
            {
                if (Convert.ToInt32(btn1.Tag) == 1 && Convert.ToInt32(btn2.Tag) == 1
                    && Convert.ToInt32(btn3.Tag) == 1)
                {
                    lblWinner.Text = "Player 1";
                    btn1.BackColor = Color.Blue;
                    btn2.BackColor = Color.Blue;
                    btn3.BackColor = Color.Blue;

                    GameOver();

                    return true;
                }

                else if (Convert.ToInt32(btn1.Tag) == 2 && Convert.ToInt32(btn2.Tag) == 2
                    && Convert.ToInt32(btn3.Tag) == 2)
                {
                    lblWinner.Text = "Player 2";
                    btn1.BackColor = Color.Blue;
                    btn2.BackColor = Color.Blue;
                    btn3.BackColor = Color.Blue;

                    GameOver();

                    return true;
                }
            }
            return false;
        }

        void WinnerPlayer()
        {
            if (GetWinnerPlayer(button1, button2, button3))
                return;
            if (GetWinnerPlayer(button4, button5, button6))
                return;
            if (GetWinnerPlayer(button7, button8, button9))
                return;


            if (GetWinnerPlayer(button1, button4, button7))
                return;
            if (GetWinnerPlayer(button2, button5, button8))
                return;
            if (GetWinnerPlayer(button3, button6, button9))
                return;


            if (GetWinnerPlayer(button1, button5, button9))
                return;
            if (GetWinnerPlayer(button3, button5, button7))
                return;

            else if (PlayCount == 9)
            {
                lblWinner.Text = "Draw";
                panel1.Enabled = false;
                return;
            }
        }

        void ChangedImageButton(Button btn)
        {
            if (Convert.ToInt32(btn.Tag) == 0)
            {
                if (ChangedPlayer == 'X')
                {
                    btn.Image = Resources.X;
                    btn.Tag = 1;
                    PlayCount++;
                    lblTurnPlayer.Text = "Player 2";
                    ChangedPlayer = 'O';
                }
                else
                {
                    btn.Image = Resources.O;
                    btn.Tag = 2;
                    PlayCount++;
                    lblTurnPlayer.Text = "Player 1";
                    ChangedPlayer = 'X';
                }
            }
            WinnerPlayer();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ChangedImageButton(button1);
        }
        private void button2_Click(object sender, EventArgs e)
        {
            ChangedImageButton(button2);
        }
        private void button3_Click(object sender, EventArgs e)
        {
            ChangedImageButton(button3);
        }
        private void button4_Click(object sender, EventArgs e)
        {
            ChangedImageButton(button4);
        }
        private void button5_Click(object sender, EventArgs e)
        {
            ChangedImageButton(button5);
        }
        private void button6_Click(object sender, EventArgs e)
        {
            ChangedImageButton(button6);
        }
        private void button7_Click(object sender, EventArgs e)
        {
            ChangedImageButton(button7);
        }
        private void button8_Click(object sender, EventArgs e)
        {
            ChangedImageButton(button8);
        }
        private void button9_Click(object sender, EventArgs e)
        {
            ChangedImageButton(button9);
        }

        private void btnRestartGame_Click(object sender, EventArgs e)
        {
            panel1.Enabled = true;
            ChangedPlayer = 'X';
            PlayCount = 0;

            lblTurnPlayer.Text = "Player 1";
            lblWinner.Text = "In Progress...";

            Button[] buttons =
            {
                button1 , button2 , button3 , button4 , button5 ,
                button6 , button7 , button8 , button9
            };

            foreach (Button btn in buttons)
            {
                btn.Image = Resources.question_mark_96;
                btn.Tag = 0;
                btn.BackColor = Color.Transparent;
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            Pen pen = new Pen(Color.White, 12);

            pen.StartCap = System.Drawing.Drawing2D.LineCap.Flat;
            pen.EndCap = System.Drawing.Drawing2D.LineCap.Flat;
            pen.LineJoin = System.Drawing.Drawing2D.LineJoin.Miter;

            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            int left = button1.Left;
            int top = button1.Top;

            int right = button3.Right;
            int bottom = button9.Bottom;

            int width = right - left;
            int height = bottom - top;

            int colWidth = (int)Math.Round(width / 3.0);
            int rowHeight = (int)Math.Round(height / 3.0);

            e.Graphics.DrawLine(pen, left + colWidth, top, left + colWidth, bottom);
            e.Graphics.DrawLine(pen, left + colWidth * 2, top, left + colWidth * 2, bottom);

            e.Graphics.DrawLine(pen, left, top + rowHeight, right, top + rowHeight);
            e.Graphics.DrawLine(pen, left, top + rowHeight * 2, right, top + rowHeight * 2);
        }
    }
}

