using System;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            int W = 1100;
            int H = 500;

            Bitmap bmp = new Bitmap(W, H);
            Graphics g = Graphics.FromImage(bmp);

            int stripeH = H / 3;        
            int redH = 5;

            Brush blue = new SolidBrush(Color.FromArgb(0, 173, 239));
            Brush white = new SolidBrush(Color.White);
            Brush green = new SolidBrush(Color.FromArgb(0, 146, 63));
            Brush red = new SolidBrush(Color.Red);

            g.FillRectangle(blue, 0, 0, W, stripeH);

            g.FillRectangle(red, 0, stripeH, W, redH);

            g.FillRectangle(white, 0, stripeH + redH, W, stripeH - redH);

            g.FillRectangle(red, 0, stripeH * 2, W, redH);

            g.FillRectangle(green, 0, stripeH * 2 + redH, W, stripeH - redH);

            g.FillEllipse(white, 60, 40, 90, 90);
            g.FillEllipse(blue, 80, 40, 90, 90);

            Brush star = new SolidBrush(Color.White);

            int startX = 180;
            int startY = 45;
            int dx = 35;
            int dy = 35;
            int r = 10;

            for (int row = 0; row < 3; row++)
            {
                for (int col = 0; col < 4; col++)
                {
                    g.FillEllipse(
                        star,
                        startX + col * dx,
                        startY + row * dy,
                        r,
                        r
                    );
                }
            }

            pictureBox1.Image = bmp;
        }
    }
}