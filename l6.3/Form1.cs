namespace l6._3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            point p1 = new point() { x =1, y = 1 };
            point p2;
            p2.x = 2;
            p2.y = 3;

            label1.Text = p1.PrintCoordinates();
            label1.Text += "\n" + p2.PrintCoordinates();

            p1.Move(5, -3);
            p2.Move(5, -3);

            label1.Text += "\n" + p1.PrintCoordinates();
            label1.Text += "\n" + p2.PrintCoordinates();
        }
    }
    struct point
    {
        public int x;
        public int y;

        public void Move(int deltaX, int deltaY)
        {
            x += deltaX;
            y += deltaY;
        }

        public string PrintCoordinates()
        {
            return $"Точка: {x}, {y}";
        }
    }
}
