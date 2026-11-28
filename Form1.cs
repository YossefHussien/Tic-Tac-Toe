
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Tic_Tac_Toe
{
    public partial class frmTicTacToe : Form
    {
        private WoodenBoard gameBoard;

        private Label lblTurn;
        private Label lblWinner;

        private Label lblXScore;
        private Label lblOScore;
        private Label lblDrawScore;

        private int xWins = 0;
        private int oWins = 0;
        private int draws = 0;

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        public frmTicTacToe()
        {
            InitializeComponent();
            BuildInterface();
        }

        // =========================
        // BUILD THE INTERFACE
        // =========================

        private void BuildInterface()
        {
            this.Controls.Clear();

            this.Text = "Wooden XO";
            this.Size = new Size(900, 950);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            this.BackColor = Color.FromArgb(245, 240, 231);

            // Main title
            Label lblTitle = new Label();

            lblTitle.Text = "WOODEN XO";
            lblTitle.Font = new Font(
                "Georgia", 30, FontStyle.Bold);

            lblTitle.ForeColor = Color.FromArgb(90, 57, 35);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;

            lblTitle.Location = new Point(100, 25);
            lblTitle.Size = new Size(700, 60);

            this.Controls.Add(lblTitle);

            

            // Player turn
            lblTurn = new Label();

            lblTurn.Text = "PLAYER X'S TURN";
            lblTurn.Font = new Font(
                "Georgia", 17, FontStyle.Bold);

            lblTurn.ForeColor = Color.FromArgb(120, 75, 45);
            lblTurn.TextAlign = ContentAlignment.MiddleCenter;

            lblTurn.Location = new Point(200, 95);
            lblTurn.Size = new Size(500, 40);

            this.Controls.Add(lblTurn);

            // Game board
            gameBoard = new WoodenBoard();

            gameBoard.Location = new Point(180, 150);
            gameBoard.Size = new Size(540, 540);

            gameBoard.MoveMade += GameBoard_MoveMade;

            this.Controls.Add(gameBoard);

            // Winner / result
            lblWinner = new Label();

            lblWinner.Text = "";
            lblWinner.Font = new Font(
                "Georgia", 19, FontStyle.Bold);

            lblWinner.ForeColor = Color.FromArgb(90, 57, 35);
            lblWinner.TextAlign = ContentAlignment.MiddleCenter;

            lblWinner.Location = new Point(150, 695);
            lblWinner.Size = new Size(600, 40);

            this.Controls.Add(lblWinner);

            // Scoreboard title
            Label lblScoreTitle = new Label();

            lblScoreTitle.Text = "GAME SCORE";
            lblScoreTitle.Font = new Font(
                "Georgia", 15, FontStyle.Bold);

            lblScoreTitle.ForeColor = Color.FromArgb(120, 85, 60);
            lblScoreTitle.TextAlign = ContentAlignment.MiddleCenter;

            lblScoreTitle.Location = new Point(250, 725);
            lblScoreTitle.Size = new Size(400, 35);

            this.Controls.Add(lblScoreTitle);

            // Score labels
            lblXScore = CreateScoreLabel("X: 0", 240);
            lblOScore = CreateScoreLabel("O: 0", 400);
            lblDrawScore = CreateScoreLabel("Draws: 0", 560);

            this.Controls.Add(lblXScore);
            this.Controls.Add(lblOScore);
            this.Controls.Add(lblDrawScore);

            // New game button
            Button btnNewGame = new Button();

            btnNewGame.Text = "NEW GAME";
            btnNewGame.Font = new Font(
                "Georgia", 14, FontStyle.Bold);

            btnNewGame.ForeColor = Color.FromArgb(250, 245, 235);
            btnNewGame.BackColor = Color.FromArgb(105, 67, 42);

            btnNewGame.FlatStyle = FlatStyle.Flat;
            btnNewGame.FlatAppearance.BorderSize = 0;

            btnNewGame.Size = new Size(220, 55);
            btnNewGame.Location = new Point(340, 825);

            btnNewGame.Cursor = Cursors.Hand;

            btnNewGame.Click += (s, e) =>
            {
                gameBoard.ResetBoard();
                lblWinner.Text = "";
                UpdateTurnLabel();
            };

            this.Controls.Add(btnNewGame);

            UpdateTurnLabel();
        }

        // =========================
        // SCORE LABEL
        // =========================

        private Label CreateScoreLabel(string text, int x)
        {
            Label lbl = new Label();

            lbl.Text = text;
            lbl.Font = new Font(
                "Georgia", 15, FontStyle.Bold);

            lbl.ForeColor = Color.FromArgb(105, 67, 42);
            lbl.TextAlign = ContentAlignment.MiddleCenter;

            lbl.Location = new Point(x, 775);
            lbl.Size = new Size(120, 40);

            return lbl;
        }

        // =========================
        // GAME LOGIC
        // =========================

        private void GameBoard_MoveMade(object sender, EventArgs e)
        {
            if (gameBoard.Winner != '\0')
            {
                lblWinner.Text = "WINNER: " + gameBoard.Winner;

                if (gameBoard.Winner == 'X')
                    xWins++;
                else
                    oWins++;

                UpdateScores();
                return;
            }

            if (gameBoard.IsDraw)
            {
                lblWinner.Text = "IT'S A DRAW!";
                draws++;

                UpdateScores();
                return;
            }

            UpdateTurnLabel();
        }

        private void UpdateTurnLabel()
        {
            lblTurn.Text = "PLAYER " +
                gameBoard.CurrentPlayer + "'S TURN";

            if (gameBoard.CurrentPlayer == 'X')
                lblTurn.ForeColor = Color.FromArgb(65, 130, 155);
            else
                lblTurn.ForeColor = Color.FromArgb(175, 110, 65);
        }

        private void UpdateScores()
        {
            lblXScore.Text = "X: " + xWins;
            lblOScore.Text = "O: " + oWins;
            lblDrawScore.Text = "Draws: " + draws;
        }

        private void frmTicTacToe_Load(object sender, EventArgs e)
        {
        }
    }


    // =====================================
    // CUSTOM WOODEN TIC TAC TOE BOARD
    // =====================================

    public class WoodenBoard : Control
    {
        private char[,] board = new char[3, 3];

        private char currentPlayer = 'X';

        private bool gameOver = false;

        public char CurrentPlayer
        {
            get { return currentPlayer; }
        }

        public char Winner { get; private set; } = '\0';

        public bool IsDraw { get; private set; } = false;

        public event EventHandler MoveMade;

        private Color woodDark =
            Color.FromArgb(75, 43, 25);

        private Color woodLight =
            Color.FromArgb(165, 112, 72);

        private Color ivory =
            Color.FromArgb(247, 240, 224);

        public WoodenBoard()
        {
            DoubleBuffered = true;

            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.UserPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.SupportsTransparentBackColor,
                true);

            BackColor = Color.Transparent;

            Cursor = Cursors.Hand;
        }

        // =========================
        // DRAW THE BOARD
        // =========================

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;

            g.SmoothingMode = SmoothingMode.AntiAlias;

            int boardSize = Math.Min(Width, Height) - 30;

            Rectangle outer = new Rectangle(
                10, 10, boardSize, boardSize);

            // Board shadow
            using (SolidBrush shadow = new SolidBrush(
                Color.FromArgb(55, 40, 25, 15)))
            {
                g.FillRectangle(
                    shadow,
                    outer.X + 9,
                    outer.Y + 12,
                    outer.Width,
                    outer.Height);
            }

            // Wooden board
            using (GraphicsPath path = RoundedRectangle(
                outer, 20))
            using (LinearGradientBrush wood = new LinearGradientBrush(
                outer,
                woodLight,
                woodDark,
                45f))
            {
                g.FillPath(wood, path);

                using (Pen border = new Pen(
                    Color.FromArgb(65, 35, 20), 5))
                {
                    g.DrawPath(border, path);
                }
            }

            // Wooden inner border
            int padding = 24;
            int gap = 9;

            int cellSize = (boardSize -
                (padding * 2) - (gap * 2)) / 3;

            for (int row = 0; row < 3; row++)
            {
                for (int col = 0; col < 3; col++)
                {
                    int x = outer.X + padding +
                        col * (cellSize + gap);

                    int y = outer.Y + padding +
                        row * (cellSize + gap);

                    Rectangle cell = new Rectangle(
                        x, y, cellSize, cellSize);

                    DrawCell(g, cell, row, col);
                }
            }
        }

        private void DrawCell(
            Graphics g, Rectangle cell, int row, int col)
        {
            Rectangle shadowRect = new Rectangle(
                cell.X + 3,
                cell.Y + 4,
                cell.Width,
                cell.Height);

            using (SolidBrush shadow = new SolidBrush(
                Color.FromArgb(80, 35, 20, 10)))
            {
                g.FillRectangle(shadow, shadowRect);
            }

            using (LinearGradientBrush cellWood =
                new LinearGradientBrush(
                    cell,
                    Color.FromArgb(105, 65, 39),
                    Color.FromArgb(70, 42, 26),
                    45f))
            {
                g.FillRectangle(cellWood, cell);
            }

            using (Pen border = new Pen(
                Color.FromArgb(190, 135, 90), 2))
            {
                g.DrawRectangle(
                    border,
                    cell.X,
                    cell.Y,
                    cell.Width,
                    cell.Height);
            }

            if (board[row, col] == 'X')
                DrawX(g, cell);
            else if (board[row, col] == 'O')
                DrawO(g, cell);
        }

        // =========================
        // DRAW X
        // =========================

        private void DrawX(Graphics g, Rectangle cell)
        {
            int margin = cell.Width / 4;

            Point p1 = new Point(
                cell.Left + margin,
                cell.Top + margin);

            Point p2 = new Point(
                cell.Right - margin,
                cell.Bottom - margin);

            Point p3 = new Point(
                cell.Right - margin,
                cell.Top + margin);

            Point p4 = new Point(
                cell.Left + margin,
                cell.Bottom - margin);

            using (Pen shadow = new Pen(
                Color.FromArgb(100, 20, 15, 10), 20))
            {
                shadow.StartCap = LineCap.Round;
                shadow.EndCap = LineCap.Round;

                g.DrawLine(shadow,
                    p1.X + 3, p1.Y + 4,
                    p2.X + 3, p2.Y + 4);

                g.DrawLine(shadow,
                    p3.X + 3, p3.Y + 4,
                    p4.X + 3, p4.Y + 4);
            }

            using (Pen piece = new Pen(ivory, 19))
            {
                piece.StartCap = LineCap.Round;
                piece.EndCap = LineCap.Round;

                g.DrawLine(piece, p1, p2);
                g.DrawLine(piece, p3, p4);
            }

            using (Pen highlight = new Pen(
                Color.White, 3))
            {
                highlight.StartCap = LineCap.Round;
                highlight.EndCap = LineCap.Round;

                g.DrawLine(highlight,
                    p1.X, p1.Y + 2,
                    p2.X, p2.Y + 2);
            }
        }

        // =========================
        // DRAW O
        // =========================

        private void DrawO(Graphics g, Rectangle cell)
        {
            int margin = cell.Width / 4;

            Rectangle circle = new Rectangle(
                cell.Left + margin,
                cell.Top + margin,
                cell.Width - (margin * 2),
                cell.Height - (margin * 2));

            Rectangle shadow = new Rectangle(
                circle.X + 3,
                circle.Y + 4,
                circle.Width,
                circle.Height);

            using (Pen shadowPen = new Pen(
                Color.FromArgb(100, 20, 15, 10), 19))
            {
                g.DrawEllipse(shadowPen, shadow);
            }

            using (Pen piece = new Pen(ivory, 19))
            {
                g.DrawEllipse(piece, circle);
            }

            using (Pen highlight = new Pen(
                Color.White, 3))
            {
                g.DrawArc(
                    highlight,
                    circle,
                    205,
                    100);
            }
        }

        // =========================
        // HANDLE PLAYER CLICKS
        // =========================

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);

            if (gameOver)
                return;

            int boardSize = Math.Min(Width, Height) - 30;

            int padding = 24;
            int gap = 9;

            int cellSize = (boardSize -
                (padding * 2) - (gap * 2)) / 3;

            int localX = e.X - 10 - padding;
            int localY = e.Y - 10 - padding;

            if (localX < 0 || localY < 0)
                return;

            int col = localX / (cellSize + gap);
            int row = localY / (cellSize + gap);

            if (row < 0 || row > 2 ||
                col < 0 || col > 2)
                return;

            int insideX = localX % (cellSize + gap);
            int insideY = localY % (cellSize + gap);

            if (insideX >= cellSize || insideY >= cellSize)
                return;

            if (board[row, col] != '\0')
            {
                MessageBox.Show(
                    "Wrong Answer",
                    "Invalid Move",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            board[row, col] = currentPlayer;

            if (CheckWinner())
            {
                Winner = currentPlayer;
                gameOver = true;
            }
            else if (CheckDraw())
            {
                IsDraw = true;
                gameOver = true;
            }
            else
            {
                currentPlayer =
                    currentPlayer == 'X' ? 'O' : 'X';
            }

            Invalidate();

            MoveMade?.Invoke(this, EventArgs.Empty);
        }

        // =========================
        // WINNER CHECK
        // =========================

        private bool CheckWinner()
        {
            for (int i = 0; i < 3; i++)
            {
                if (board[i, 0] != '\0' &&
                    board[i, 0] == board[i, 1] &&
                    board[i, 1] == board[i, 2])
                    return true;

                if (board[0, i] != '\0' &&
                    board[0, i] == board[1, i] &&
                    board[1, i] == board[2, i])
                    return true;
            }

            if (board[0, 0] != '\0' &&
                board[0, 0] == board[1, 1] &&
                board[1, 1] == board[2, 2])
                return true;

            if (board[0, 2] != '\0' &&
                board[0, 2] == board[1, 1] &&
                board[1, 1] == board[2, 0])
                return true;

            return false;
        }

        // =========================
        // DRAW CHECK
        // =========================

        private bool CheckDraw()
        {
            for (int row = 0; row < 3; row++)
            {
                for (int col = 0; col < 3; col++)
                {
                    if (board[row, col] == '\0')
                        return false;
                }
            }

            return true;
        }

        // =========================
        // RESET BOARD
        // =========================

        public void ResetBoard()
        {
            Array.Clear(board, 0, board.Length);

            currentPlayer = 'X';

            Winner = '\0';
            IsDraw = false;
            gameOver = false;

            Invalidate();

            MoveMade?.Invoke(this, EventArgs.Empty);
        }

        // Rounded rectangle helper
        private GraphicsPath RoundedRectangle(
            Rectangle bounds, int radius)
        {
            GraphicsPath path = new GraphicsPath();

            int diameter = radius * 2;

            path.AddArc(
                bounds.X, bounds.Y,
                diameter, diameter, 180, 90);

            path.AddArc(
                bounds.Right - diameter,
                bounds.Y,
                diameter, diameter, 270, 90);

            path.AddArc(
                bounds.Right - diameter,
                bounds.Bottom - diameter,
                diameter, diameter, 0, 90);

            path.AddArc(
                bounds.X,
                bounds.Bottom - diameter,
                diameter, diameter, 90, 90);

            path.CloseFigure();

            return path;
        }
    }
}
