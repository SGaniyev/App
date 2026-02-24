using System;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp4
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            int W = 1100;
            int H = 500;

            Bitmap bmp = new Bitmap(W, H);
            Graphics g = Graphics.FromImage(bmp);

            Brush red = new SolidBrush(Color.FromArgb(222, 56, 49));
            Brush blue = new SolidBrush(Color.FromArgb(0, 35, 149));
            Brush green = new SolidBrush(Color.FromArgb(0, 122, 77));
            Brush white = new SolidBrush(Color.White);
            Brush yellow = new SolidBrush(Color.FromArgb(255, 184, 28));
            Brush black = new SolidBrush(Color.Black);

            g.FillRectangle(red, 0, 0, W, H / 2);
            g.FillRectangle(blue, 0, H / 2, W, H / 2);

            Point[] whiteY =
            {
                new Point(0, H/2 - 70),
                new Point(W*2/5, H/2 - 70),
                new Point(W*2/3, 0),
                new Point(W, 0),
                new Point(W, 70),
                new Point(W*2/3, H/2),
                new Point(W, H-70),
                new Point(W, H),
                new Point(W*2/3, H),
                new Point(W*2/5, H/2 + 70),
                new Point(0, H/2 + 70)
            };
            g.FillPolygon(white, whiteY);

            Point[] greenY =
            {
                new Point(0, H/2 - 50),
                new Point(W*2/5, H/2 - 50),
                new Point(W*2/3, 20),
                new Point(W, 20),
                new Point(W, 120),
                new Point(W*2/3, H/2),
                new Point(W, H-120),
                new Point(W, H-20),
                new Point(W*2/3, H-20),
                new Point(W*2/5, H/2 + 50),
                new Point(0, H/2 + 50)
            };
            g.FillPolygon(green, greenY);

            Point[] yellowTri =
            {
                new Point(0, H/2 - 90),
                new Point(W/3, H/2),
                new Point(0, H/2 + 90)
            };
            g.FillPolygon(yellow, yellowTri);

            Point[] blackTri =
            {
                new Point(0, H/2 - 70),
                new Point(W/3 - 30, H/2),
                new Point(0, H/2 + 70)
            };
            g.FillPolygon(black, blackTri);

            pictureBox1.Image = bmp;
        }
    }
}