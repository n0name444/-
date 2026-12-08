using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace DarkSoulsClicker
{
    public partial class MainForm : Form
    {
        private int maxHp = 100;
        private int hp = 100;

        public MainForm()
        {
            InitializeComponent();
            hpPanel.BackColor = Color.FromArgb(45, 45, 45);
            // подключение события Paint
            hpPanel.Paint += hpPanel_Paint;

            // подключение кнопки
            clickerButton.Click += clickerButton_Click;
        }

        private void hpPanel_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;   // ← сглаживание углов

            int radius = 8;                              // радиус закругления
            int width = hpPanel.Width;
            int height = hpPanel.Height;

            // ---- 1. ФОН (тёмная пустая часть) с закруглёнными углами ----
            using (GraphicsPath bgPath = RoundedRect(0, 0, width, height, radius))
            using (SolidBrush bgBrush = new SolidBrush(Color.FromArgb(45, 45, 45)))
            {
                g.FillPath(bgBrush, bgPath);
            }

            // ---- 2. ЗАЛИВКА HP: градиент + закруглённые углы ----
            float ratio = (float)hp / maxHp;
            int fillWidth = (int)(width * ratio);

            if (fillWidth > 0)
            {
                using (GraphicsPath hpPath = RoundedRect(0, 0, fillWidth, height, radius))
                {
                    // градиент: тёмно-красный слева → ярко-красный справа
                    using (LinearGradientBrush hpBrush = new LinearGradientBrush(
                            new Rectangle(0, 0, fillWidth, height),
                            Color.FromArgb(90, 0, 0),      // тёмный край
                            Color.FromArgb(180, 20, 20),   // светлый край
                            LinearGradientMode.Horizontal))
                    {
                        g.FillPath(hpBrush, hpPath);
                    }
                }
            }

            // ---- 3. РАМКА (тоже закруглённая) ----
            using (GraphicsPath borderPath = RoundedRect(0, 0, width, height, radius))
            using (Pen pen = new Pen(Color.Black, 1))
            {
                g.DrawPath(pen, borderPath);
            }

            // ---- 4. ТЕКСТ по центру ----
            string text = hp + " / " + maxHp;
            using (Font font = new Font("Times New Roman", 10, FontStyle.Bold))
            using (StringFormat sf = new StringFormat())
            using (SolidBrush whiteBrush = new SolidBrush(Color.White))
            {
                sf.Alignment = StringAlignment.Center;
                sf.LineAlignment = StringAlignment.Center;

                g.DrawString(text, font, whiteBrush,
                    new RectangleF(0, 0, width, height), sf);
            }
        }

        // ---- Вспомогательный метод: путь закруглённого прямоугольника ----
        private GraphicsPath RoundedRect(int x, int y, int w, int h, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int d = radius * 2;

            // если прямоугольник слишком узкий — не закругляем
            if (d > w) d = w;
            if (d > h) d = h;

            path.AddArc(x, y, d, d, 180, 90);                 // левый верх
            path.AddArc(x + w - d, y, d, d, 270, 90);         // правый верх
            path.AddArc(x + w - d, y + h - d, d, d, 0, 90);   // правый низ
            path.AddArc(x, y + h - d, d, d, 90, 90);          // левый низ
            path.CloseFigure();

            return path;
        }
        

        private void clickerButton_Click(object sender, EventArgs e)
        {
            hp -= 1;
            if (hp < 0) hp = 0;

            hpPanel.Invalidate();   // перерисовать полосу

            if (hp == 0)
            {
                MessageBox.Show("Убит");
                hp = maxHp;          // сброс
                hpPanel.Invalidate();
            }
        }
    }
}
