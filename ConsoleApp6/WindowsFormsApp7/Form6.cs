using System;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp6
{
    public partial class Form6 : Form
    {
        public Form6()
        {
            InitializeComponent();
        }

        private void Form6_Load(object sender, EventArgs e)
        {
            int W = 1100;
            int H = 500;

            Bitmap bmp = new Bitmap(W, H);
            Graphics g = Graphics.FromImage(bmp);

            Brush green = new SolidBrush(Color.FromArgb(0, 119, 73));
            Brush black = new SolidBrush(Color.Black);
            Brush gold = new SolidBrush(Color.FromArgb(255, 209, 0));

            g.FillRectangle(green, 0, 0, W, H);

            Point[] gold1 =
            {
                new Point(0, H * 1 / 8),
                new Point(W * 1 / 8, 0),
                new Point(W, H * 7 / 8),
                new Point(W * 7 / 8, H)
            };
            g.FillPolygon(gold, gold1);

            Point[] gold2 =
            {
                new Point(W * 7 / 8, 0),
                new Point(W, H * 1 / 8),
                new Point(W * 1 / 8, H),
                new Point(0, H * 7 / 8)
            };
            g.FillPolygon(gold, gold2);

            Point[] black1 =
            {
                new Point(0, 0),
                new Point(W / 2, H / 2),
                new Point(0, H)
            };
            g.FillPolygon(black, black1);

            Point[] black2 =
            {
                new Point(W, 0),
                new Point(W / 2, H / 2),
                new Point(W, H)
            };
            g.FillPolygon(black, black2);

            pictureBox1.Image = bmp;
        }
    }
}