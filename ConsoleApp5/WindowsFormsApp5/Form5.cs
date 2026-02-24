using System;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp5
{
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
        }

        private void Form5_Load(object sender, EventArgs e)
        {
            int W = 1100;
            int H = 500;

            Bitmap bmp = new Bitmap(W, H);
            Graphics g = Graphics.FromImage(bmp);

            Brush red = new SolidBrush(Color.FromArgb(178, 34, 52));
            Brush blue = new SolidBrush(Color.FromArgb(0, 40, 104));
            Brush white = new SolidBrush(Color.White);

            g.FillRectangle(white, 0, 0, W, H);
            g.FillRectangle(red, 0, H / 2, W, H / 2);

            int bx = W / 3;
            int by = H / 2;

            g.FillRectangle(red, 0, 0, bx, by);
            g.FillRectangle(blue, bx, 0, W - bx, by / 2);

            int d = by / 6;

            Point[] w1 =
            {
                new Point(0, d),
                new Point(d, 0),
                new Point(bx, by - d),
                new Point(bx - d, by)
            };
            g.FillPolygon(white, w1);

            Point[] w2 =
            {
                new Point(bx - d, 0),
                new Point(bx, d),
                new Point(d, by),
                new Point(0, by - d)
            };
            g.FillPolygon(white, w2);

            int r = d / 2;

            Point[] b1 =
            {
                new Point(0, d + r),
                new Point(d + r, 0),
                new Point(bx, by - d - r),
                new Point(bx - d - r, by)
            };
            g.FillPolygon(blue, b1);

            Point[] b2 =
            {
                new Point(bx - d - r, 0),
                new Point(bx, d + r),
                new Point(d + r, by),
                new Point(0, by - d - r)
            };
            g.FillPolygon(blue, b2);

            pictureBox1.Image = bmp;
        }
    }
}