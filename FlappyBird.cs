using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;

namespace FlappyBird
{
    public partial class FlappyBirdGame : Form
    {
        // Oyun değişkenleri
        private System.Windows.Forms.Timer gameTimer;
        private int birdX = 100;
        private int birdY = 200;
        private int birdVelocity = 0;
        private int gravity = 1;
        private int jumpStrength = -8;
        private int pipeWidth = 50;
        private int pipeGap = 140;
        private int pipeSpeed = 4;
        private int pipeSpacing = 150; // Borular arası sabit mesafe - daha sık
        private int pipeSpacingIncrease = 3; // Her boru için mesafe artışı
        private int lastPipeX = 0; // Son boru X pozisyonu
        private List<Pipe> pipes = new List<Pipe>();
        private Random random = new Random();
        private int score = 0;
        private bool gameOver = false;
        private bool gameStarted = false;
        private bool scored = false;

        // 8-bit klasik renkler
        private Brush birdBrush = new SolidBrush(Color.FromArgb(255, 255, 0)); // Sarı
        private Brush pipeBrush = new SolidBrush(Color.FromArgb(0, 255, 0)); // Yeşil
        private Brush backgroundBrush = new SolidBrush(Color.FromArgb(135, 206, 235)); // Açık mavi
        private Brush groundBrush = new SolidBrush(Color.FromArgb(139, 69, 19)); // Kahverengi zemin
        private Brush scoreBrush = new SolidBrush(Color.FromArgb(0, 0, 0)); // Siyah skor
        
        // Atmosfer öğeleri
        private List<Cloud> clouds = new List<Cloud>();
        private List<Tree> trees = new List<Tree>();
        private Sun sun;
        
        // Liderlik tablosu
        private List<LeaderboardEntry> leaderboard = new List<LeaderboardEntry>();
        private bool showNameInput = false;
        private bool showLeaderboard = false;
        private string playerName = "";
        
        
        // Atmosfer sınıfları
        public class Cloud
        {
            public int X { get; set; }
            public int Y { get; set; }
            public int Size { get; set; }
            public int Speed { get; set; }
        }
        
        public class Tree
        {
            public int X { get; set; }
            public int Y { get; set; }
            public int Height { get; set; }
            public int Speed { get; set; }
            public int Width { get; set; }
        }
        
        public class LeaderboardEntry
        {
            public string Name { get; set; }
            public int Score { get; set; }
        }
        
        public class Sun
        {
            public int X { get; set; }
            public int Y { get; set; }
            public int Size { get; set; }
        }

        // Pipe sınıfı
        public class Pipe
        {
            public int X { get; set; }
            public int TopHeight { get; set; }
            public int BottomY { get; set; }
            public int Width { get; set; }
            public bool Scored { get; set; }
        }

        public FlappyBirdGame()
        {
            InitializeComponent();
            InitializeGame();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            
            // Form ayarları
            this.Text = "Flappy Bird - C#";
            this.Size = new Size(400, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.LightBlue;
            this.DoubleBuffered = true;

            // Oyun timer'ı
            gameTimer = new System.Windows.Forms.Timer();
            gameTimer.Interval = 16; // 60 FPS - daha hızlı
            gameTimer.Tick += GameTimer_Tick;

            this.ResumeLayout(false);
        }

        private void InitializeGame()
        {
            // İlk boruları oluştur - sabit mesafe ile
            lastPipeX = this.ClientSize.Width;
            AddPipe();
            AddPipe();
            AddPipe();
            
            // Atmosfer öğelerini başlat
            InitializeAtmosphere();
            
            // Liderlik tablosunu başlat
            InitializeLeaderboard();
        }
        
        private void InitializeAtmosphere()
        {
            // Güneş - orijinal Flappy Bird tarzında
            sun = new Sun
            {
                X = this.ClientSize.Width - 80,
                Y = 30,
                Size = 30
            };
            
            // Bulutlar - daha basit ve orijinal tarzda
            for (int i = 0; i < 3; i++)
            {
                clouds.Add(new Cloud
                {
                    X = random.Next(0, this.ClientSize.Width),
                    Y = random.Next(30, 120),
                    Size = random.Next(20, 35),
                    Speed = random.Next(1, 2)
                });
            }
            
            // Ağaçlar - orijinal Flappy Bird tarzında basit
            for (int i = 0; i < 4; i++)
            {
                trees.Add(new Tree
                {
                    X = random.Next(0, this.ClientSize.Width),
                    Y = this.ClientSize.Height - 50,
                    Height = random.Next(30, 50),
                    Speed = random.Next(1, 2),
                    Width = random.Next(8, 15)
                });
            }
            
        }
        
        
        private void InitializeLeaderboard()
        {
            // 25 hayali oyuncu ile liderlik tablosunu başlat
            string[] names = { "Ace Pilot", "Sky Master", "Bird Legend", "Flap King", "Wind Rider", 
                             "Cloud Jumper", "Sky Walker", "Air Champion", "Flight Pro", "Wing Master",
                             "Sky Hunter", "Flap Master", "Bird Ninja", "Wind Dancer", "Cloud Surfer",
                             "Sky Warrior", "Flap Hero", "Bird Ace", "Wind Master", "Cloud King",
                             "Sky Legend", "Flap Warrior", "Bird Master", "Wind Ace", "Cloud Hero" };
            int[] scores = { 85, 78, 72, 68, 65, 62, 59, 56, 53, 50, 47, 44, 41, 38, 35, 32, 29, 26, 23, 20, 17, 14, 11, 8, 5 };
            
            leaderboard.Clear();
            for (int i = 0; i < 25; i++)
            {
                leaderboard.Add(new LeaderboardEntry
                {
                    Name = names[i],
                    Score = scores[i]
                });
            }
        }
        
        private void AddPipe()
        {
            int groundHeight = 50;
            int screenHeight = this.ClientSize.Height;
            int availableHeight = screenHeight - groundHeight;
            
            // Sabit mesafe kullan - her zaman aynı sıklıkta
            int pipeX = lastPipeX + pipeSpacing;
            lastPipeX = pipeX;
            
            // Güvenli aralık hesapla - her zaman geçilebilir boşluk
            int minTopHeight = 100;  // En az 100px üst boru
            int maxTopHeight = availableHeight - pipeGap - 100;  // En az 100px alt boru için yer bırak
            
            // Eğer hesaplama yanlışsa, güvenli değerler kullan
            if (maxTopHeight <= minTopHeight)
            {
                minTopHeight = 120;
                maxTopHeight = availableHeight - pipeGap - 120;
            }
            
            // Güvenli aralıkta rastgele yükseklik seç
            int topHeight = random.Next(minTopHeight, maxTopHeight);
            int bottomY = topHeight + pipeGap;
            
            pipes.Add(new Pipe
            {
                X = pipeX,
                TopHeight = topHeight,
                BottomY = bottomY,
                Width = pipeWidth,
                Scored = false
            });
        }

        private void GameTimer_Tick(object sender, EventArgs e)
        {
            if (!gameOver && gameStarted)
            {
                // Kuş fiziği
                birdVelocity += gravity;
                birdY += birdVelocity;

                // Boruları hareket ettir
                for (int i = pipes.Count - 1; i >= 0; i--)
                {
                    Pipe pipe = pipes[i];
                    pipe.X -= pipeSpeed;

                    // Skor kontrolü - kuş boruyu geçti mi?
                    if (!pipe.Scored && pipe.X + pipe.Width < birdX)
                    {
                        pipe.Scored = true;
                        score++;
                    }

                    // Ekrandan çıkan boruları kaldır
                    if (pipe.X + pipe.Width < 0)
                    {
                        pipes.RemoveAt(i);
                    }
                }

                // Yeni boru ekle - sabit mesafe ile
                if (pipes.Count == 0 || (pipes.Count > 0 && pipes[pipes.Count - 1].X < this.ClientSize.Width - pipeSpacing))
                {
                    AddPipe();
                }
                
                // Atmosfer animasyonları
                AnimateAtmosphere();

                // Çarpışma kontrolü
                CheckCollisions();

                // Zemin ve tavan kontrolü
                int groundY = this.ClientSize.Height - 50;
                if (birdY >= groundY - 20 || birdY <= 0)
                {
                    GameOver();
                }
            }

            this.Invalidate(); // Ekranı yeniden çiz
        }

        private void AnimateAtmosphere()
        {
            // Bulutları hareket ettir
            for (int i = clouds.Count - 1; i >= 0; i--)
            {
                Cloud cloud = clouds[i];
                cloud.X -= cloud.Speed;
                
                // Ekrandan çıkan bulutları kaldır ve yenilerini ekle
                if (cloud.X + cloud.Size < 0)
                {
                    clouds.RemoveAt(i);
                    clouds.Add(new Cloud
                    {
                        X = this.ClientSize.Width + 50,
                        Y = random.Next(20, 150),
                        Size = random.Next(30, 60),
                        Speed = random.Next(1, 3)
                    });
                }
            }
            
            // Ağaçları hareket ettir
            for (int i = trees.Count - 1; i >= 0; i--)
            {
                Tree tree = trees[i];
                tree.X -= tree.Speed;
                
                // Ekrandan çıkan ağaçları kaldır ve yenilerini ekle
                if (tree.X + tree.Width < 0)
                {
                    trees.RemoveAt(i);
                    trees.Add(new Tree
                    {
                        X = this.ClientSize.Width + 50,
                        Y = this.ClientSize.Height - 50,
                        Height = random.Next(40, 80),
                        Speed = random.Next(1, 3),
                        Width = random.Next(12, 20)
                    });
                }
            }
        }
        
        private void CheckCollisions()
        {
            // Kuş için daha büyük çarpışma alanı
            Rectangle birdRect = new Rectangle(birdX, birdY - 8, 32, 26);

            foreach (Pipe pipe in pipes)
            {
                // Üst boru
                Rectangle topPipe = new Rectangle(pipe.X, 0, pipe.Width, pipe.TopHeight);
                // Alt boru
                Rectangle bottomPipe = new Rectangle(pipe.X, pipe.BottomY, pipe.Width, this.ClientSize.Height - pipe.BottomY - 50);

                if (birdRect.IntersectsWith(topPipe) || birdRect.IntersectsWith(bottomPipe))
                {
                    GameOver();
                    return;
                }
            }
        }

        private void GameOver()
        {
            gameOver = true;
            gameTimer.Stop();
            
            // Liderlik tablosu kontrolü
            if (score > leaderboard[24].Score)
            {
                showNameInput = true;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.None; // 8-bit pixelated görünüm

            // Arka plan
            g.FillRectangle(backgroundBrush, 0, 0, this.ClientSize.Width, this.ClientSize.Height);
            
            // Güneş - orijinal Flappy Bird tarzında basit
            if (sun != null)
            {
                g.FillEllipse(new SolidBrush(Color.Yellow), sun.X, sun.Y, sun.Size, sun.Size);
            }
            
            // Bulutlar - orijinal Flappy Bird tarzında basit
            foreach (Cloud cloud in clouds)
            {
                // Basit bulut şekli
                g.FillEllipse(new SolidBrush(Color.White), cloud.X, cloud.Y, cloud.Size, cloud.Size / 2);
                g.FillEllipse(new SolidBrush(Color.White), cloud.X + cloud.Size / 3, cloud.Y - cloud.Size / 4, cloud.Size / 2, cloud.Size / 2);
            }
            
            // Zemin
            int groundY = this.ClientSize.Height - 50;
            g.FillRectangle(groundBrush, 0, groundY, this.ClientSize.Width, 50);
            
            // Ağaçlar - orijinal Flappy Bird tarzında basit
            foreach (Tree tree in trees)
            {
                // Ağaç gövdesi - basit
                g.FillRectangle(new SolidBrush(Color.FromArgb(101, 67, 33)), tree.X, tree.Y - tree.Height, tree.Width, tree.Height);
                
                // Ağaç yaprakları - basit yuvarlak
                int leafSize = tree.Width + 4;
                g.FillEllipse(new SolidBrush(Color.FromArgb(34, 139, 34)), tree.X - 2, tree.Y - tree.Height - 10, leafSize, 15);
            }
            

            if (showLeaderboard)
            {
                // Liderlik tablosu ekranı - gelişmiş tasarım
                Font titleFont = new Font("Arial", 20, FontStyle.Bold);
                Font leaderboardFont = new Font("Arial", 9, FontStyle.Regular);
                Font instructionFont = new Font("Arial", 12, FontStyle.Regular);
                
                // Ana arka plan paneli
                g.FillRectangle(new SolidBrush(Color.FromArgb(245, 245, 245)), 10, 10, this.ClientSize.Width - 20, this.ClientSize.Height - 20);
                g.DrawRectangle(new Pen(Color.FromArgb(70, 130, 180), 4), 10, 10, this.ClientSize.Width - 20, this.ClientSize.Height - 20);
                
                // İç panel
                g.FillRectangle(new SolidBrush(Color.FromArgb(255, 255, 255)), 20, 20, this.ClientSize.Width - 40, this.ClientSize.Height - 40);
                g.DrawRectangle(new Pen(Color.FromArgb(100, 149, 237), 2), 20, 20, this.ClientSize.Width - 40, this.ClientSize.Height - 40);
                
                // Başlık - 2D
                g.DrawString("LİDERLİK TABLOSU", titleFont, new SolidBrush(Color.FromArgb(25, 25, 112)), 
                    this.ClientSize.Width / 2 - 90, 30);
                
                // Liderlik tablosu - 2 sütun halinde
                int startY = 80;
                int leftColumnX = 40;
                int rightColumnX = this.ClientSize.Width / 2 + 20;
                int lineHeight = 20;
                
                for (int i = 0; i < leaderboard.Count; i++)
                {
                    int column = i < 13 ? 0 : 1; // İlk 13 sol sütun, sonraki 12 sağ sütun
                    int row = i < 13 ? i : i - 13;
                    
                    int x = column == 0 ? leftColumnX : rightColumnX;
                    int y = startY + row * lineHeight;
                    
                    // Sıra numarası için özel renk
                    Color rankColor = i < 3 ? Color.FromArgb(255, 215, 0) : // Altın ilk 3
                                     i < 10 ? Color.FromArgb(192, 192, 192) : // Gümüş ilk 10
                                     Color.FromArgb(205, 127, 50); // Bronz geri kalan
                    
                    // Sıra numarası
                    g.DrawString($"{i + 1}.", leaderboardFont, new SolidBrush(rankColor), x, y);
                    
                    // İsim ve skor
                    string nameScore = $"{leaderboard[i].Name} - {leaderboard[i].Score}";
                    g.DrawString(nameScore, leaderboardFont, new SolidBrush(Color.FromArgb(50, 50, 50)), x + 25, y);
                }
                
                // Alt panel - talimatlar için
                g.FillRectangle(new SolidBrush(Color.FromArgb(240, 240, 240)), 30, this.ClientSize.Height - 60, this.ClientSize.Width - 60, 40);
                g.DrawRectangle(new Pen(Color.FromArgb(200, 200, 200), 1), 30, this.ClientSize.Height - 60, this.ClientSize.Width - 60, 40);
                
                // Talimatlar
                g.DrawString("ESC - Ana Menüye Dön", instructionFont, new SolidBrush(Color.FromArgb(0, 100, 0)), 
                    this.ClientSize.Width / 2 - 80, this.ClientSize.Height - 45);
            }
            else if (!gameStarted)
            {
                // Ana menü ekranı - gelişmiş tasarım
                Font titleFont = new Font("Arial", 28, FontStyle.Bold);
                Font instructionFont = new Font("Arial", 14, FontStyle.Bold);
                Font subInstructionFont = new Font("Arial", 11, FontStyle.Regular);
                
                // Ana arka plan paneli - gradient efekti
                g.FillRectangle(new SolidBrush(Color.FromArgb(240, 248, 255)), 20, 20, this.ClientSize.Width - 40, this.ClientSize.Height - 40);
                g.DrawRectangle(new Pen(Color.FromArgb(70, 130, 180), 4), 20, 20, this.ClientSize.Width - 40, this.ClientSize.Height - 40);
                
                // İç panel - daha detaylı
                g.FillRectangle(new SolidBrush(Color.FromArgb(255, 255, 255)), 40, 40, this.ClientSize.Width - 80, this.ClientSize.Height - 80);
                g.DrawRectangle(new Pen(Color.FromArgb(100, 149, 237), 2), 40, 40, this.ClientSize.Width - 80, this.ClientSize.Height - 80);
                
                // Başlık - 2D
                g.DrawString("FLAPPY BIRD", titleFont, new SolidBrush(Color.FromArgb(25, 25, 112)), 
                    this.ClientSize.Width / 2 - 90, 80);
                
                // Menü butonları - daha güzel tasarım
                int buttonY = 180;
                int buttonWidth = 200;
                int buttonHeight = 35;
                int buttonX = this.ClientSize.Width / 2 - buttonWidth / 2;
                
                // SPACE butonu
                g.FillRectangle(new SolidBrush(Color.FromArgb(50, 205, 50)), buttonX, buttonY, buttonWidth, buttonHeight);
                g.DrawRectangle(new Pen(Color.FromArgb(0, 128, 0), 2), buttonX, buttonY, buttonWidth, buttonHeight);
                g.DrawString("SPACE - Oyunu Başlat", instructionFont, new SolidBrush(Color.White), 
                    buttonX + 20, buttonY + 8);
                
                // L butonu
                buttonY += 50;
                g.FillRectangle(new SolidBrush(Color.FromArgb(30, 144, 255)), buttonX, buttonY, buttonWidth, buttonHeight);
                g.DrawRectangle(new Pen(Color.FromArgb(0, 100, 200), 2), buttonX, buttonY, buttonWidth, buttonHeight);
                g.DrawString("L - Liderlik Tablosu", instructionFont, new SolidBrush(Color.White), 
                    buttonX + 20, buttonY + 8);
                
                // ESC butonu
                buttonY += 50;
                g.FillRectangle(new SolidBrush(Color.FromArgb(220, 20, 60)), buttonX, buttonY, buttonWidth, buttonHeight);
                g.DrawRectangle(new Pen(Color.FromArgb(180, 0, 0), 2), buttonX, buttonY, buttonWidth, buttonHeight);
                g.DrawString("ESC - Çıkış", instructionFont, new SolidBrush(Color.White), 
                    buttonX + 20, buttonY + 8);
                
                // Alt bilgi
                g.DrawString("Oyunu kontrol etmek için SPACE tuşunu kullanın", subInstructionFont, 
                    new SolidBrush(Color.FromArgb(100, 100, 100)), this.ClientSize.Width / 2 - 120, this.ClientSize.Height - 60);
            }
            else if (!gameOver)
            {
                // Boruları çiz
                int groundLevel = this.ClientSize.Height - 50;
                foreach (Pipe pipe in pipes)
                {
                    // Üst boru
                    g.FillRectangle(pipeBrush, pipe.X, 0, pipe.Width, pipe.TopHeight);
                    // Alt boru
                    g.FillRectangle(pipeBrush, pipe.X, pipe.BottomY, pipe.Width, groundLevel - pipe.BottomY);
                    
                    // Boru kenarları
                    g.DrawRectangle(Pens.DarkGreen, pipe.X, 0, pipe.Width, pipe.TopHeight);
                    g.DrawRectangle(Pens.DarkGreen, pipe.X, pipe.BottomY, pipe.Width, groundLevel - pipe.BottomY);
                }

                // Kuşu çiz - gerçekçi stil
                // Ana vücut
                g.FillEllipse(birdBrush, birdX, birdY, 24, 18);
                
                // Kafa
                g.FillEllipse(birdBrush, birdX + 16, birdY - 8, 16, 16);
                
                // Göz
                g.FillEllipse(new SolidBrush(Color.White), birdX + 20, birdY - 4, 6, 6);
                g.FillEllipse(scoreBrush, birdX + 22, birdY - 2, 3, 3);
                
                // Gaga
                g.FillEllipse(new SolidBrush(Color.Orange), birdX + 30, birdY - 2, 8, 4);
                
                // Kanat (hareket eden)
                int wingOffset = (int)(Math.Sin(DateTime.Now.Millisecond * 0.01) * 2);
                g.FillEllipse(new SolidBrush(Color.FromArgb(255, 200, 0)), birdX + 8, birdY + 2 + wingOffset, 12, 8);
                
                // Kuyruk
                g.FillEllipse(birdBrush, birdX - 4, birdY + 6, 8, 6);

                // Skoru göster - gelişmiş göstergeler
                Font scoreFont = new Font("Arial", 16, FontStyle.Bold);
                Font infoFont = new Font("Arial", 10, FontStyle.Regular);
                
                // Ana skor paneli
                g.FillRectangle(new SolidBrush(Color.FromArgb(255, 255, 255, 220)), 5, 5, 120, 40);
                g.DrawRectangle(new Pen(Color.FromArgb(0, 100, 200), 2), 5, 5, 120, 40);
                
                // Skor - 2D
                g.DrawString($"SKOR: {score}", scoreFont, new SolidBrush(Color.FromArgb(0, 0, 0)), 7, 7);
                
                // Ek bilgiler
                g.DrawString("L - Liderlik Tablosu", infoFont, new SolidBrush(Color.FromArgb(0, 0, 0)), 5, 50);
                g.DrawString("ESC - Menü", infoFont, new SolidBrush(Color.FromArgb(0, 0, 0)), 5, 62);
            }
            else
            {
                if (showNameInput)
                {
                    // Ad girişi ekranı
                    Font titleFont = new Font("Arial", 14, FontStyle.Bold);
                    Font instructionFont = new Font("Arial", 10, FontStyle.Regular);
                    Font inputFont = new Font("Arial", 12, FontStyle.Regular);
                    
                    // Arka plan paneli
                    g.FillRectangle(new SolidBrush(Color.FromArgb(255, 248, 220)), 30, 80, this.ClientSize.Width - 60, 200);
                    g.DrawRectangle(new Pen(Color.FromArgb(139, 69, 19), 3), 30, 80, this.ClientSize.Width - 60, 200);
                    
                    // Başlık - daha kısa metin
                    g.DrawString("TEBRİKLER! LİDERLİK TABLOSUNA GİRDİNİZ!", titleFont, new SolidBrush(Color.FromArgb(0, 100, 0)), 
                        this.ClientSize.Width / 2 - 120, 100);
                    g.DrawString($"Skorunuz: {score}", instructionFont, new SolidBrush(Color.FromArgb(0, 0, 0)), 
                        this.ClientSize.Width / 2 - 30, 130);
                    g.DrawString("Adınızı girin (ENTER ile onaylayın):", instructionFont, new SolidBrush(Color.FromArgb(0, 0, 0)), 
                        this.ClientSize.Width / 2 - 80, 160);
                    
                    // Ad girişi alanı
                    g.FillRectangle(new SolidBrush(Color.White), this.ClientSize.Width / 2 - 60, 180, 120, 25);
                    g.DrawRectangle(new Pen(Color.Black, 2), this.ClientSize.Width / 2 - 60, 180, 120, 25);
                    g.DrawString(playerName + "_", inputFont, new SolidBrush(Color.FromArgb(0, 0, 0)), 
                        this.ClientSize.Width / 2 - 50, 185);
                }
                else
                {
                    // Oyun bitti ekranı - gelişmiş tasarım
                    Font gameOverFont = new Font("Arial", 20, FontStyle.Bold);
                    Font scoreFont = new Font("Arial", 16, FontStyle.Bold);
                    Font restartFont = new Font("Arial", 14, FontStyle.Bold);
                    Font instructionFont = new Font("Arial", 12, FontStyle.Regular);
                    
                    // Ana arka plan paneli
                    g.FillRectangle(new SolidBrush(Color.FromArgb(255, 240, 240)), 30, 120, this.ClientSize.Width - 60, 200);
                    g.DrawRectangle(new Pen(Color.FromArgb(220, 20, 60), 4), 30, 120, this.ClientSize.Width - 60, 200);
                    
                    // İç panel
                    g.FillRectangle(new SolidBrush(Color.FromArgb(255, 255, 255)), 40, 130, this.ClientSize.Width - 80, 180);
                    g.DrawRectangle(new Pen(Color.FromArgb(255, 99, 71), 2), 40, 130, this.ClientSize.Width - 80, 180);
                    
                    // Başlık - 2D
                    g.DrawString("OYUN BİTTİ!", gameOverFont, new SolidBrush(Color.FromArgb(220, 20, 60)), 
                        this.ClientSize.Width / 2 - 70, 150);
                    
                    // Skor paneli
                    g.FillRectangle(new SolidBrush(Color.FromArgb(240, 248, 255)), this.ClientSize.Width / 2 - 60, 180, 120, 30);
                    g.DrawRectangle(new Pen(Color.FromArgb(70, 130, 180), 2), this.ClientSize.Width / 2 - 60, 180, 120, 30);
                    g.DrawString($"SKOR: {score}", scoreFont, new SolidBrush(Color.FromArgb(25, 25, 112)), 
                        this.ClientSize.Width / 2 - 40, 185);
                    
                    // Tekrar oyna butonu
                    int buttonX = this.ClientSize.Width / 2 - 80;
                    int buttonY = 230;
                    g.FillRectangle(new SolidBrush(Color.FromArgb(50, 205, 50)), buttonX, buttonY, 160, 35);
                    g.DrawRectangle(new Pen(Color.FromArgb(0, 128, 0), 2), buttonX, buttonY, 160, 35);
                    g.DrawString("R - Tekrar Oyna", restartFont, new SolidBrush(Color.White), 
                        buttonX + 20, buttonY + 8);
                    
                    // Alt talimatlar
                    g.DrawString("ESC - Ana Menüye Dön", instructionFont, new SolidBrush(Color.FromArgb(100, 100, 100)), 
                        this.ClientSize.Width / 2 - 70, 280);
                }
            }
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (showNameInput)
            {
                if (e.KeyCode == Keys.Enter && !string.IsNullOrEmpty(playerName))
                {
                    // Liderlik tablosuna ekle
                    leaderboard.Add(new LeaderboardEntry { Name = playerName, Score = score });
                    leaderboard.Sort((a, b) => b.Score.CompareTo(a.Score));
                    if (leaderboard.Count > 25)
                        leaderboard.RemoveAt(25);
                    
                    showNameInput = false;
                    showLeaderboard = true; // Liderlik tablosunu göster
                    playerName = "";
                    this.Invalidate();
                }
                else if (e.KeyCode == Keys.Back && playerName.Length > 0)
                {
                    playerName = playerName.Substring(0, playerName.Length - 1);
                    this.Invalidate();
                }
                else if (e.KeyValue >= 65 && e.KeyValue <= 90) // A-Z
                {
                    playerName += e.KeyCode.ToString();
                    this.Invalidate();
                }
            }
            else if (showLeaderboard)
            {
                if (e.KeyCode == Keys.Escape)
                {
                    showLeaderboard = false;
                    // Eğer oyun başlamışsa devam ettir
                    if (gameStarted && !gameOver)
                    {
                        gameTimer.Start();
                    }
                    this.Invalidate();
                }
            }
            else if (e.KeyCode == Keys.Space)
            {
                if (!gameStarted)
                {
                    gameStarted = true;
                    gameTimer.Start();
                }
                else if (!gameOver)
                {
                    birdVelocity = jumpStrength;
                }
            }
            else if (e.KeyCode == Keys.L && !gameStarted && !gameOver)
            {
                showLeaderboard = true;
                this.Invalidate();
            }
            else if (e.KeyCode == Keys.L && gameStarted && !gameOver)
            {
                // Oyun sırasında liderlik tablosunu göster (oyunu duraklat)
                gameTimer.Stop();
                showLeaderboard = true;
                this.Invalidate();
            }
            else if (e.KeyCode == Keys.Escape && gameStarted && !gameOver)
            {
                // Oyun sırasında ESC ile menüye dön
                gameTimer.Stop();
                gameStarted = false;
                gameOver = false;
                this.Invalidate();
            }
            else if (e.KeyCode == Keys.R && gameOver && !showNameInput)
            {
                RestartGame();
            }
            else if (e.KeyCode == Keys.Escape && gameOver && !showNameInput)
            {
                // Oyun bitti ekranından ana menüye dön
                gameOver = false;
                gameStarted = false;
                showNameInput = false;
                showLeaderboard = false;
                playerName = "";
                this.Invalidate();
            }
            else if (e.KeyCode == Keys.Escape && !gameStarted && !gameOver && !showLeaderboard)
            {
                // Ana menüde ESC tuşu - oyunu ve .bat dosyasını kapat
                this.Close();
                Environment.Exit(0);
            }
        }

        private void RestartGame()
        {
            gameOver = false;
            gameStarted = false;
            showNameInput = false;
            showLeaderboard = false;
            playerName = "";
            birdY = 200;
            birdVelocity = 0;
            score = 0;
            pipes.Clear();
            pipeSpacing = 150; // Boru mesafesini sıfırla
            lastPipeX = 0; // Son boru pozisyonunu sıfırla
            
            // Sadece oyun öğelerini başlat, liderlik tablosunu sıfırlama
            lastPipeX = this.ClientSize.Width;
            AddPipe();
            AddPipe();
            AddPipe();
            InitializeAtmosphere();
            
            this.Invalidate();
        }
    }

    // Ana program
    public class Program
    {
        [STAThread]
        public static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FlappyBirdGame());
        }
    }
}

