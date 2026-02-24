using System;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            int W = 1100;
            int H = 500;

            Bitmap bmp = new Bitmap(W, H);
            Graphics g = Graphics.FromImage(bmp);

            Brush blue = new SolidBrush(Color.FromArgb(1, 33, 105));
            Brush white = new SolidBrush(Color.White);
            Brush red = new SolidBrush(Color.FromArgb(200, 16, 46));

            g.FillRectangle(blue, 0, 0, W, H);

            int cross = H / 5;
            int diag = H / 10;

            g.FillPolygon(white, new Point[]
            {
                new Point(0,0), new Point(diag,0), new Point(W, H-diag), new Point(W,H),
                new Point(W-diag,H), new Point(0,diag)
            });

            g.FillPolygon(white, new Point[]
            {
                new Point(W,0), new Point(W-diag,0), new Point(0,H-diag), new Point(0,H),
                new Point(diag,H), new Point(W,diag)
            });

            int r = diag / 2;
            g.FillPolygon(red, new Point[]
            {
                new Point(0,0), new Point(r,0), new Point(W, H-r), new Point(W,H),
                new Point(W-r,H), new Point(0,r)
            });

            g.FillPolygon(red, new Point[]
            {
                new Point(W,0), new Point(W-r,0), new Point(0,H-r), new Point(0,H),
                new Point(r,H), new Point(W,r)
            });

            g.FillRectangle(white, W / 2 - cross, 0, cross * 2, H);
            g.FillRectangle(white, 0, H / 2 - cross, W, cross * 2);

            g.FillRectangle(red, W / 2 - cross / 2, 0, cross, H);
            g.FillRectangle(red, 0, H / 2 - cross / 2, W, cross);

            pictureBox1.Image = bmp;
        }
    }
}