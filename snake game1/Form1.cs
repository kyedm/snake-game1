using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using snake_game1.Properties;


namespace snake_game1
{
    public partial class Form1 : Form
    {
        private List<Circle> Snake = new List<Circle>();
        private Circle food = new Circle();
        private int maxWidth, maxHeight;
        private string direction = "right";
        private int score = 0;
        private Random rand = new Random();
        public Form1()
        {
            InitializeComponent();
            new Settings(); // Ayarları başlat
            gameTimer.Tick += UpdateScreen;
            this.Paint += DrawGame;
            this.KeyDown += OnKeyDown;
            StartGame();
        }
        public class Circle
        {
            public int X { get; set; }
            public int Y { get; set; }
        }
        public class Settings
        {
            public static int Width { get; set; }
            public static int Height { get; set; }
            public static string Direction { get; set; }
            public static int Speed { get; set; }
            public static int Score { get; set; }
            public static bool GameOver { get; set; }

            public Settings()
            {
                Width = 16;
                Height = 16;
                Speed = 10;
                Score = 0;
                Direction = "right";
                GameOver = false;
            }
        }
        private void StartGame()
        {
            new Settings();
            Snake.Clear();
            Circle head = new Circle { X = 10, Y = 5 };
            Snake.Add(head);
            food = new Circle { X = rand.Next(0, 30), Y = rand.Next(0, 20) };
            direction = "right";
            score = 0;
            gameTimer.Interval = 100;
            gameTimer.Start();
        }
        private void UpdateScreen(object sender, EventArgs e)
        {
            if (Settings.GameOver)
            {
                gameTimer.Stop();
                DialogResult result = MessageBox.Show("Oyun Bitti! Skor: " + score + "\nYeniden başlatmak ister misin?", "Game Over", MessageBoxButtons.YesNo);

                if (result == DialogResult.Yes)
                {
                    StartGame();
                }
                else
                {
                    Application.Exit(); // veya formu kapatmak için: this.Close();
                }
                return;
            }

            MoveSnake();
            this.Invalidate(); // Ekranı yeniden çiz
        }

        private void MoveSnake()
        {
            for (int i = Snake.Count - 1; i >= 0; i--)
            {
                if (i == 0)
                {
                    switch (direction)
                    {
                        case "left":
                            Snake[i].X--;
                            break;
                        case "right":
                            Snake[i].X++;
                            break;
                        case "up":
                            Snake[i].Y--;
                            break;
                        case "down":
                            Snake[i].Y++;
                            break;
                    }

                    if (Snake[i].X < 0 || Snake[i].Y < 0 || Snake[i].X > 30 || Snake[i].Y > 20)
                    {
                        Settings.GameOver = true;
                    }

                    for (int j = 1; j < Snake.Count; j++)
                    {
                        if (Snake[i].X == Snake[j].X && Snake[i].Y == Snake[j].Y)
                        {
                            Settings.GameOver = true;
                        }
                    }

                    if (Snake[i].X == food.X && Snake[i].Y == food.Y)
                    {
                        EatFood();
                    }
                }
                else
                {
                    Snake[i].X = Snake[i - 1].X;
                    Snake[i].Y = Snake[i - 1].Y;
                }
            }
        }
        private void EatFood()
        {
            score += 10;
            Circle part = new Circle
            {
                X = Snake[Snake.Count - 1].X,
                Y = Snake[Snake.Count - 1].Y
            };
            Snake.Add(part);
            food = new Circle { X = rand.Next(0, 30), Y = rand.Next(0, 20) };
        }

        private void DrawGame(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Brush snakeColor;

            for (int i = 0; i < Snake.Count; i++)
            {
                snakeColor = i == 0 ? Brushes.Black : Brushes.Green;
                g.FillRectangle(snakeColor, new Rectangle(Snake[i].X * 20, Snake[i].Y * 20, 20, 20));
            }

            g.FillEllipse(Brushes.Red, new Rectangle(food.X * 20, food.Y * 20, 20, 20));
        }

        private void OnKeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Left:
                    if (direction != "right") direction = "left";
                    break;
                case Keys.Right:
                    if (direction != "left") direction = "right";
                    break;
                case Keys.Up:
                    if (direction != "down") direction = "up";
                    break;
                case Keys.Down:
                    if (direction != "up") direction = "down";
                    break;
            }
        }


        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
