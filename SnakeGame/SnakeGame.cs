using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SnakeGame
{
    public partial class SnakeGame : Form
    {   // Timer pentru joc: declanșează actualizări regulate
        private System.Windows.Forms.Timer gameTimer;
        // Lista cu toate punctele care formează corpul șarpelui
        private List<Point> snake;
        // Punctul în care se află mâncarea
        private Point food;
        private int gridSize = 20;
        private string direction = "right";
        // Generator random pentru poziția mâncării
        private Random rand;
        // Scorul curent și cel mai mare scor
        private int score = 0;
        private int highScore = 0;
        private bool gameRunning = false;

        // Zona de joc, în celule
        private int PlayAreaWidthCells => (this.ClientSize.Width - 20) / gridSize; // 20px padding
        private int PlayAreaHeightCells => (this.ClientSize.Height - 60) / gridSize; // 60px for UI area

        // UI elements position
        private const int UIHeight = 50;
        private const int UIPadding = 10;

        //Constructorul ferestrei jocului
        public SnakeGame()
        {
            InitializeComponent();

            this.Text = "Snake Game";
            this.ClientSize = new Size(400, 450); // Adjusted height for UI
            this.DoubleBuffered = true; // evită flickering
            this.BackColor = Color.Black;
            this.KeyDown += OnKeyDown; // atașează handlerul pentru taste
            this.KeyPreview = true; // Ensure form receives key events

            // Inițializare șarpe și mâncare
            snake = new List<Point> { new Point(5, 5) };
            rand = new Random();
            GenerateFood();

            // Inițializare timer
            gameTimer = new System.Windows.Forms.Timer();
            gameTimer.Interval = 100;
            gameTimer.Tick += GameTick;
        }

        // Actualizează labelurile pentru scor și highscore
        private void UpdateScoreLabels()
        {
            labelScore.Text = "Score: " + score;
            labelHighScore.Text = "Highscore: " + highScore;
        }

        // Start a new game
        private void StartGame()
        {
            snake = new List<Point> { new Point(5, 5) };
            direction = "right";
            score = 0;
            gameRunning = true;
            GenerateFood();
            UpdateScoreLabels();
            gameTimer.Start();
        }

        // Se execută la fiecare tick de timer (100ms)
        // Actualizează poziția șarpelui, scorul și detectează coliziuni
        private void GameTick(object sender, EventArgs e)
        {
            if (!gameRunning) return;

            Point head = snake[0];
            Point newHead = head;

            switch (direction)
            {
                case "up": newHead.Y -= 1; break;
                case "down": newHead.Y += 1; break;
                case "left": newHead.X -= 1; break;
                case "right": newHead.X += 1; break;
            }

            // Verificăm coliziunea folosind zona de joc corectă
            if (newHead.X < 0 || newHead.Y < 0 ||
                newHead.X >= PlayAreaWidthCells ||
                newHead.Y >= PlayAreaHeightCells ||
                snake.Contains(newHead)) // coliziune cu corpul șarpelui
            {
                gameRunning = false;
                gameTimer.Stop();
                MessageBox.Show("Game Over! Score: " + score);
                startButton.Enabled = true;
            }

            snake.Insert(0, newHead); // noul cap al șarpelui

            if (newHead == food)  // Dacă noua poziție a capului (newHead) este exact poziția mâncării (food), înseamnă că șarpele a mâncat.
            {
                score++;
                if (score > highScore)
                    highScore = score;

                GenerateFood();
            }
            else
            {
                snake.RemoveAt(snake.Count - 1); // elimină coada șarpelui dacă nu a mâncat
            }

            UpdateScoreLabels();
            this.Invalidate(); // redesenează ecranul
        }

        // Reacționează la tastele apăsate pentru a schimba direcția
        private void OnKeyDown(object sender, KeyEventArgs e)
        {
            if (!gameRunning) return;

            if (e.KeyCode == Keys.Up && direction != "down") direction = "up";
            if (e.KeyCode == Keys.Down && direction != "up") direction = "down";
            if (e.KeyCode == Keys.Left && direction != "right") direction = "left";
            if (e.KeyCode == Keys.Right && direction != "left") direction = "right";
        }

        // Start button click handler
        private void StartButton_Click(object sender, EventArgs e)
        {
            startButton.Enabled = false;
            StartGame();
        }

        // Generează mâncare într-o poziție aleatoare, dar care nu e pe șarpe
        private void GenerateFood()
        {
            do
            {
                food = new Point(
                    rand.Next(PlayAreaWidthCells),
                    rand.Next(PlayAreaHeightCells)
                );
            } while (snake.Contains(food));
        }

        // Redesenarea completă a șarpelui și a mâncării
        // Redesenarea completă a șarpelui și a mâncării
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            if (gameRunning)
            {
                Graphics g = e.Graphics;
                Brush snakeBrush = Brushes.Lime;
                Brush foodBrush = Brushes.Red;
                Brush headBrush = Brushes.LightGreen; // Culoare diferită pentru cap

                int offsetY = UIHeight; // offset în pixeli pentru UI
                int padding = UIPadding;

                // Desenăm corpul șarpelui
                for (int i = 0; i < snake.Count; i++)
                {
                    Point p = snake[i];
                    Rectangle rect = new Rectangle(p.X * gridSize + padding, p.Y * gridSize + offsetY, gridSize, gridSize);

                    if (i == 0) // Capul - desenăm ca cerc
                    {
                        g.FillEllipse(headBrush, rect);

                        // Ochii pentru cap
                        int eyeSize = gridSize / 4;
                        g.FillEllipse(Brushes.Black,
                            new Rectangle(
                                p.X * gridSize + padding + gridSize / 3,
                                p.Y * gridSize + offsetY + gridSize / 4,
                                eyeSize, eyeSize));
                        g.FillEllipse(Brushes.Black,
                            new Rectangle(
                                p.X * gridSize + padding + 2 * gridSize / 3 - eyeSize,
                                p.Y * gridSize + offsetY + gridSize / 4,
                                eyeSize, eyeSize));
                    }
                    else if (i == snake.Count - 1) // Coada - desenăm ca cerc mai mic
                    {
                        int tailSize = gridSize * 2 / 3;
                        int tailOffset = (gridSize - tailSize) / 2;
                        g.FillEllipse(snakeBrush,
                            new Rectangle(
                                p.X * gridSize + padding + tailOffset,
                                p.Y * gridSize + offsetY + tailOffset,
                                tailSize, tailSize));
                    }
                    else // Corpul - păstrăm dreptunghiul
                    {
                        // Rotunjim colțurile corpului
                        int curve = 5; // Gradul de rotunjire
                        g.FillRectangle(snakeBrush, rect);

                       
                    }
                }

                // Desenăm mâncarea ca un cerc roșu cu detalii
                g.FillEllipse(foodBrush,
                    new Rectangle(
                        food.X * gridSize + padding,
                        food.Y * gridSize + offsetY,
                        gridSize, gridSize));

                // Adăugăm detalii la mâncare
                int foodDetail = gridSize / 3;
                g.FillEllipse(Brushes.White,
                    new Rectangle(
                        food.X * gridSize + padding + foodDetail / 2,
                        food.Y * gridSize + offsetY + foodDetail / 2,
                        foodDetail, foodDetail));
            }
        }

       
      

        // Dacă redimensionezi fereastra, totul se redesenează
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            this.Invalidate();
        }
    }
}