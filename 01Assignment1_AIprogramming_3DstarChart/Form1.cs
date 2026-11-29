using System.Diagnostics;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        Bitmap myBitmap;
        bool mouseDown = false;

        public Form1()
        {
            InitializeComponent();

            myBitmap = new Bitmap(640, 480);
        }

        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            if (mouseDown == false)
                return;

            Graphics g = Graphics.FromImage(myBitmap);
            Pen p = new Pen(Color.Black, 2);

            g.DrawLine(p, e.X, e.Y, e.X + 1, e.Y + 1);

            Debug.Write("+");

            Refresh();
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.DrawImageUnscaled(myBitmap, 0, 0);
        }

        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            mouseDown = true;
        }

        private void Form1_MouseUp(object sender, MouseEventArgs e)
        {
            mouseDown = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Refresh();
        }
    }
}