using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Pigeon_in_a_maze
{

    public class Row
    {
        public List<Rectangle> Cells = new List<Rectangle>();
        public List<bool> isSafe = new List<bool>();
    }

    //Builds the map
    public class Map
    {
        public List<Row> Grid = new List<Row>();
        public List<bool> isSafe = new List<bool>();

        public int Rows;
        public int Cols;

        public int CellSize;

        public int xHero, yHero;
        public int xGoal, yGoal;

        public List<Point> Path = new List<Point>();

        public Bitmap Himg;
        public Bitmap Timg;

        //ZEROS represents a WALL and ONES represents a PATH so you can create your own maze
        public int[,] fixedMaze =
    {
    {0,0,0,0,0,0,0,0,0,0},
    {0,1,1,1,1,1,1,1,1,0},
    {0,1,0,1,1,1,0,0,1,0},
    {0,1,0,1,1,1,0,1,1,0},
    {0,1,0,0,0,1,0,1,0,0},
    {0,1,1,1,0,1,1,1,0,0},
    {0,1,0,0,0,0,0,1,1,0},
    {0,1,1,1,1,1,0,1,0,0},
    {0,1,0,0,0,1,1,1,1,0},
    {0,1,1,1,1,1,0,0,0,0},
    {0,0,0,0,0,0,0,0,0,0}
    };

    }

    public partial class Form1 : Form
    {
        Bitmap off;
        Timer tt = new Timer();
        Map map = new Map();
        int rows;
        int cols;
        int cellSize = 50;
        int stage = 0;
        Stack<Map> possible = new Stack<Map>();
        List<List<Point>> successfulPaths = new List<List<Point>>();
        HashSet<string> uniquePathKeys = new HashSet<string>();
        Bitmap pigeonUp, pigeonDown, pigeonLeft, pigeonRight;
        Bitmap trailUp, trailDown, trailLeft, trailRight;
        bool autoRun = false;
        int autoStepDelay = 0;
        int AUTO_STEP_RATE = 3; // lower = faster
        Panel controlPanel;
        Label statusLabel;
        Label solutionCountLabel;
        ListBox solutionsListBox;

        Button stepButton;
        Button autoButton;
        Button resetButton;
        Button viewSolutionButton;

        Bitmap breadImage;
        Bitmap groundImage;
        Bitmap wallImage;

        Map CloneMap(Map source)
        {
            Map copy = new Map();

            copy.Grid = source.Grid;
            copy.Rows = source.Rows;
            copy.Cols = source.Cols;
            copy.CellSize = source.CellSize;

            copy.xHero = source.xHero;
            copy.yHero = source.yHero;
            copy.xGoal = source.xGoal;
            copy.yGoal = source.yGoal;

            copy.Himg = source.Himg;
            copy.Timg = source.Timg;

            copy.fixedMaze = CloneMaze(source.fixedMaze);
            copy.Path = new List<Point>(source.Path);

            return copy;
        }

        readonly int[,] originalMaze =
        {
           {0,0,0,0,0,0,0,0,0,0},
           {0,1,1,1,1,1,1,1,1,0},
           {0,1,0,1,1,1,0,0,1,0},
           {0,1,0,1,1,1,0,1,1,0},
           {0,1,0,0,0,1,0,1,0,0},
           {0,1,1,1,0,1,1,1,0,0},
           {0,1,0,0,0,0,0,1,1,0},
           {0,1,1,1,1,1,0,1,0,0},
           {0,1,0,0,0,1,1,1,1,0},
           {0,1,1,1,1,1,0,0,0,0},
           {0,0,0,0,0,0,0,0,0,0}
        };


        public Form1()
        {
            this.ClientSize = new Size(820, 550);
            this.Text = "Pigeon in a Maze - Backtracking Visualizer";
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.KeyPreview = true;
            this.SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
            this.UpdateStyles();
            this.Load += Form1_Load;
            this.Paint += Form1_Paint;
            this.KeyDown += Form1_KeyDown;
            this.MouseDown += Form1_MouseDown;
            tt.Tick += Tt_Tick;
            tt.Interval = 30;
        }

        private void StepButton_Click(object sender, EventArgs e)
        {
            autoRun = false;
            autoButton.Text = "Start Auto";

            PerformNextSearchStep();
        }

        private void AutoButton_Click(object sender, EventArgs e)
        {
            if (stage < 2)
            {
                MessageBox.Show(
                    "Please select the pigeon and bread positions first."
                );

                return;
            }

            autoRun = !autoRun;
            autoButton.Text = autoRun ? "Pause Auto" : "Start Auto";
        }

        private void ResetButton_Click(object sender, EventArgs e)
        {
            ResetMaze();
        }
        void ResetMaze()
        {
            autoRun = false;
            autoStepDelay = 0;
            stage = 0;

            possible.Clear();
            successfulPaths.Clear();
            uniquePathKeys.Clear();

            map = new Map();
            map.fixedMaze = CloneMaze(originalMaze);

            rows = map.fixedMaze.GetLength(0);
            cols = map.fixedMaze.GetLength(1);

            map.Rows = rows;
            map.Cols = cols;
            map.CellSize = cellSize;
            map.Himg = pigeonDown;

            map.Grid.Clear();

            for (int r = 0; r < rows; r++)
            {
                Row row = new Row();

                for (int c = 0; c < cols; c++)
                {
                    Rectangle cell = new Rectangle(
                        c * cellSize,
                        r * cellSize,
                        cellSize,
                        cellSize
                    );

                    row.Cells.Add(cell);
                    row.isSafe.Add(map.fixedMaze[r, c] == 1);
                }

                map.Grid.Add(row);
            }

            if (solutionsListBox != null)
                solutionsListBox.Items.Clear();

            if (solutionCountLabel != null)
                solutionCountLabel.Text = "Solutions found: 0";

            if (autoButton != null)
                autoButton.Text = "Start Auto";

            if (statusLabel != null)
                statusLabel.Text = "Select the pigeon position.";

            RedrawMaze();
        }

        private void ViewSolutionButton_Click(object sender, EventArgs e)
        {
            if (solutionsListBox.SelectedIndex < 0)
            {
                MessageBox.Show("Please select a solution first.");
                return;
            }

            ShowSolution(solutionsListBox.SelectedIndex);
        }
        void ShowSolution(int solutionIndex)
        {
            if (solutionIndex < 0 ||
                solutionIndex >= successfulPaths.Count)
            {
                return;
            }

            List<Point> selectedPath =
                successfulPaths[solutionIndex];

            map.fixedMaze = CloneMaze(originalMaze);

            for (int i = 0; i < selectedPath.Count - 1; i++)
            {
                Point current = selectedPath[i];
                Point next = selectedPath[i + 1];

                int trailValue;

                if (next.X > current.X)
                    trailValue = 7;
                else if (next.X < current.X)
                    trailValue = 6;
                else if (next.Y > current.Y)
                    trailValue = 5;
                else
                    trailValue = 4;

                map.fixedMaze[current.Y, current.X] =
                    trailValue;
            }

            Point goal =
                selectedPath[selectedPath.Count - 1];

            map.fixedMaze[goal.Y, goal.X] = 3;

            map.xGoal = goal.Y;
            map.yGoal = goal.X;

            statusLabel.Text =
                $"Viewing Path {solutionIndex + 1}: " +
                $"{selectedPath.Count - 1} moves.";

            RedrawMaze();
        }

        //Selects the Hero and Goal position
        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            int x = e.X;
            int y = e.Y;
            int r = 0;
            int c = 0;
            foreach (Row row in map.Grid)
            {
                c = 0;
                foreach (Rectangle cell in row.Cells)
                {
                    if (y > cell.Y && y < cell.Y + cell.Height)
                    {
                        if (x > cell.X && x < cell.X + cell.Width)
                        {
                            if (map.fixedMaze[r, c] == 1)
                            {
                                switch (stage)
                                {
                                    case 0:
                                        initHero(r, c);
                                        stage = 1;
                                        statusLabel.Text = "Now select the bread position.";
                                        RedrawMaze();
                                        break;

                                    case 1:
                                        initGoal(r, c);
                                        stage = 2;
                                        possible.Push(CloneMap(map));
                                        statusLabel.Text = "Ready. Click Next Step or Start Auto.";
                                        RedrawMaze();
                                        break;
                                }
                            }
                            if (map.fixedMaze[r, c] == 0)
                            {
                                MessageBox.Show("please select a valid cell!");
                            }

                        }
                    }
                    c++;
                }
                r++;
            }
        }

        private void Tt_Tick(object sender, EventArgs e)
        {
            if (!autoRun)
                return;

            autoStepDelay++;

            if (autoStepDelay >= AUTO_STEP_RATE)
            {
                autoStepDelay = 0;
                PerformNextSearchStep();
            }
        }

        //Pops the children
        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Space:
                    autoRun = false;
                    autoButton.Text = "Start Auto";
                    PerformNextSearchStep();
                    break;

                case Keys.Y:
                    AutoButton_Click(sender, EventArgs.Empty);
                    break;

                case Keys.R:
                    ResetMaze();
                    break;
            }
        }



        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            DrawDubb(e.Graphics);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            pigeonUp = new Bitmap(@"Assets\pigeonUP.png");
            pigeonDown = new Bitmap(@"Assets\pigeonDOWN.png");
            pigeonLeft = new Bitmap(@"Assets\pigeonLEFT.png");
            pigeonRight = new Bitmap(@"Assets\pigeonRIGHT.png");

            trailUp = new Bitmap(@"Assets\trailUP.png");
            trailDown = new Bitmap(@"Assets\trailDOWN.png");
            trailLeft = new Bitmap(@"Assets\trailLEFT.png");
            trailRight = new Bitmap(@"Assets\trailRIGHT.png");

            breadImage = new Bitmap(@"Assets\BreadSmoke.png");
            groundImage = new Bitmap(@"Assets\ground.png");
            wallImage = new Bitmap(@"Assets\wall.png");

            initMap();

            off = new Bitmap(cols * cellSize, rows * cellSize);

            CreateControlPanel();

            tt.Start();
        }
        void CreateControlPanel()
        {
            controlPanel = new Panel
            {
                Location = new Point(550, 0),
                Size = new Size(270, 550),
                BackColor = Color.FromArgb(35, 45, 55)
            };

            Label titleLabel = new Label
            {
                Text = "Pigeon Maze Solver",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(18, 20)
            };

            Label instructionsLabel = new Label
            {
                Text =
                    "1. Click a ground tile for the pigeon.\n" +
                    "2. Click another ground tile for the bread.\n" +
                    "3. Step manually or start automatic search.",
                ForeColor = Color.WhiteSmoke,
                Font = new Font("Segoe UI", 9),
                Size = new Size(230, 75),
                Location = new Point(18, 62)
            };

            stepButton = new Button
            {
                Text = "Next Step",
                Location = new Point(18, 145),
                Size = new Size(105, 36),

                BackColor = Color.FromArgb(60, 75, 90),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            stepButton.FlatAppearance.BorderColor =
                Color.FromArgb(90, 110, 130);

            autoButton = new Button
            {
                Text = "Start Auto",
                Location = new Point(135, 145),
                Size = new Size(105, 36),

                BackColor = Color.FromArgb(60, 75, 90),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            autoButton.FlatAppearance.BorderColor =
                Color.FromArgb(90, 110, 130);

            resetButton = new Button
            {
                Text = "Reset Maze",
                Location = new Point(18, 192),
                Size = new Size(222, 36),

                BackColor = Color.FromArgb(60, 75, 90),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            resetButton.FlatAppearance.BorderColor =
                Color.FromArgb(90, 110, 130);

            solutionCountLabel = new Label
            {
                Text = "Solutions found: 0",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(18, 247)
            };

            solutionsListBox = new ListBox
            {
                Location = new Point(18, 278),
                Size = new Size(222, 155),

                BackColor = Color.FromArgb(48, 60, 72),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            viewSolutionButton = new Button
            {
                Text = "View Selected Path",
                Location = new Point(18, 445),
                Size = new Size(222, 36),

                BackColor = Color.FromArgb(60, 75, 90),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            viewSolutionButton.FlatAppearance.BorderColor =
                Color.FromArgb(90, 110, 130);

            statusLabel = new Label
            {
                Text = "Select the pigeon position.",
                ForeColor = Color.LightGoldenrodYellow,
                Font = new Font("Segoe UI", 9),
                Size = new Size(230, 45),
                Location = new Point(18, 493)
            };

            stepButton.Click += StepButton_Click;
            autoButton.Click += AutoButton_Click;
            resetButton.Click += ResetButton_Click;
            viewSolutionButton.Click += ViewSolutionButton_Click;

            controlPanel.Controls.Add(titleLabel);
            controlPanel.Controls.Add(instructionsLabel);
            controlPanel.Controls.Add(stepButton);
            controlPanel.Controls.Add(autoButton);
            controlPanel.Controls.Add(resetButton);
            controlPanel.Controls.Add(solutionCountLabel);
            controlPanel.Controls.Add(solutionsListBox);
            controlPanel.Controls.Add(viewSolutionButton);
            controlPanel.Controls.Add(statusLabel);

            Controls.Add(controlPanel);
            controlPanel.BringToFront();
        }
        void PerformNextSearchStep()
        {
            if (stage < 2)
            {
                statusLabel.Text = "Select the pigeon and bread first.";
                return;
            }

            if (possible.Count > 0)
            {
                map = possible.Pop();
                createChildren();

                statusLabel.Text =
                    $"States remaining: {possible.Count}";
            }
            else
            {
                autoRun = false;
                autoButton.Text = "Start Auto";

                statusLabel.Text =
                    $"Search complete. {successfulPaths.Count} unique paths found.";
            }

            RedrawMaze();
        }
        //Creates the 4 children (up,down,left,right)
        void createChildren()
        {
            for (int i = 0; i < 4; i++)
            {
                Map pnn = new Map();

                //  pnn.fixedMaze[pnn.xHero, pnn.yHero] = 4;
                switch (i)
                {
                    case 0:
                        pnn.Grid = map.Grid;
                        pnn.xHero = map.xHero;
                        pnn.yHero = map.yHero;
                        pnn.fixedMaze = CloneMaze(map.fixedMaze);
                        pnn.Cols = map.Cols;
                        pnn.Rows = map.Rows;
                        pnn.CellSize = map.CellSize;
                        pnn.Himg = pigeonLeft;
                        pnn.Timg = trailLeft;


                        pnn.Path = new List<Point>(map.Path);
                        pnn.fixedMaze[pnn.xHero, pnn.yHero] = 6;

                        pnn.yHero--;

                        if (!IsInsideMaze(pnn.xHero, pnn.yHero))
                        {
                            break;
                        }

                        pnn.Path.Add(new Point(pnn.yHero, pnn.xHero));

                        if (CheckSafe(pnn))
                        {
                            // MessageBox.Show("pushed");
                            pnn.fixedMaze[pnn.xHero, pnn.yHero] = 2;
                            possible.Push(pnn);
                        }
                        break;
                    case 1:
                        pnn.Grid = map.Grid;
                        pnn.xHero = map.xHero;
                        pnn.yHero = map.yHero;
                        pnn.fixedMaze = CloneMaze(map.fixedMaze);
                        pnn.Cols = map.Cols;
                        pnn.Rows = map.Rows;
                        pnn.CellSize = map.CellSize;
                        pnn.Himg = pigeonRight;
                        pnn.Timg = trailRight;

                        pnn.Path = new List<Point>(map.Path);
                        pnn.fixedMaze[pnn.xHero, pnn.yHero] = 7;

                        pnn.yHero++;

                        if (!IsInsideMaze(pnn.xHero, pnn.yHero))
                        {
                            break;
                        }

                        pnn.Path.Add(new Point(pnn.yHero, pnn.xHero));

                        if (CheckSafe(pnn))
                        {
                            pnn.fixedMaze[pnn.xHero, pnn.yHero] = 2;
                            possible.Push(pnn);
                        }
                        break;
                    case 2:
                        pnn.Grid = map.Grid;
                        pnn.xHero = map.xHero;
                        pnn.yHero = map.yHero;
                        pnn.fixedMaze = CloneMaze(map.fixedMaze);
                        pnn.Cols = map.Cols;
                        pnn.Rows = map.Rows;
                        pnn.CellSize = map.CellSize;
                        pnn.Himg = pigeonUp;
                        pnn.Timg = trailUp;

                        pnn.Path = new List<Point>(map.Path);
                        pnn.fixedMaze[pnn.xHero, pnn.yHero] = 4;

                        pnn.xHero--;

                        if (!IsInsideMaze(pnn.xHero, pnn.yHero))
                        {
                            break;
                        }

                        pnn.Path.Add(new Point(pnn.yHero, pnn.xHero));

                        if (CheckSafe(pnn))
                        {
                            pnn.fixedMaze[pnn.xHero, pnn.yHero] = 2;
                            possible.Push(pnn);
                        }
                        break;
                    case 3:
                        pnn.Grid = map.Grid;
                        pnn.xHero = map.xHero;
                        pnn.yHero = map.yHero;
                        pnn.fixedMaze = CloneMaze(map.fixedMaze);
                        pnn.Cols = map.Cols;
                        pnn.Rows = map.Rows;
                        pnn.CellSize = map.CellSize;
                        pnn.Himg = pigeonDown;
                        pnn.Timg = trailDown;

                        pnn.Path = new List<Point>(map.Path);
                        pnn.fixedMaze[pnn.xHero, pnn.yHero] = 5;

                        pnn.xHero++;

                        if (!IsInsideMaze(pnn.xHero, pnn.yHero))
                        {
                            break;
                        }

                        pnn.Path.Add(new Point(pnn.yHero, pnn.xHero));

                        if (CheckSafe(pnn))
                        {
                            pnn.fixedMaze[pnn.xHero, pnn.yHero] = 2;
                            possible.Push(pnn);
                        }
                        break;
                }
            }
        }

        int[,] CloneMaze(int[,] src)
        {
            int r = src.GetLength(0);
            int c = src.GetLength(1);
            int[,] copy = new int[r, c];

            for (int i = 0; i < r; i++)
                for (int j = 0; j < c; j++)
                    copy[i, j] = src[i, j];

            return copy;
        }

        bool IsInsideMaze(int row, int column)
        {
            return row >= 0 &&
                   row < rows &&
                   column >= 0 &&
                   column < cols;
        }

        void SaveSuccessfulPath(List<Point> path)
        {
            string pathKey = string.Join(
                "|",
                path.Select(point => $"{point.X},{point.Y}")
            );

            if (!uniquePathKeys.Add(pathKey))
            {
                return;
            }

            successfulPaths.Add(new List<Point>(path));

            UpdateSolutionDisplay();
        }
        void UpdateSolutionDisplay()
        {
            int pathIndex = successfulPaths.Count - 1;
            int moveCount = successfulPaths[pathIndex].Count - 1;

            solutionsListBox.Items.Add(
                $"Path {pathIndex + 1} - {moveCount} moves"
            );

            solutionCountLabel.Text =
                $"Solutions found: {successfulPaths.Count}";
        }

        //Checks if the movement is legal (if colides with a wall or not) also checks if goal is reached
        bool CheckSafe(Map nextState)
        {
            int destinationValue =
                map.fixedMaze[nextState.xHero, nextState.yHero];

            // Wall or already visited cell
            if (destinationValue == 0 ||
                destinationValue == 4 ||
                destinationValue == 5 ||
                destinationValue == 6 ||
                destinationValue == 7 ||
                destinationValue == 2)
            {
                return false;
            }

            // Goal reached
            if (destinationValue == 3)
            {
                SaveSuccessfulPath(nextState.Path);
                return false;
            }

            return true;
        }

        //initializes the map
        void initMap()
        {
            rows = map.fixedMaze.GetLength(0);
            cols = map.fixedMaze.GetLength(1);
            map = new Map();
            map.Rows = rows;
            map.Cols = cols;
            map.CellSize = cellSize;
            map.Grid.Clear();

            for (int r = 0; r < rows; r++)
            {
                Row row = new Row();

                for (int c = 0; c < cols; c++)
                {
                    Rectangle cell = new Rectangle(
                        c * cellSize,
                        r * cellSize,
                        cellSize,
                        cellSize
                    );

                    row.Cells.Add(cell);
                    row.isSafe.Add(map.fixedMaze[r, c] == 1);
                }

                map.Grid.Add(row);
            }
        }
        //initializes the heros position
        void initHero(int r, int c)
        {
            map.fixedMaze[r, c] = 2; map.xHero = r; map.yHero = c;
            map.Himg = pigeonDown;

            map.Path.Clear();
            map.Path.Add(new Point(c, r));
        }
        //initializes the goals position
        void initGoal(int r, int c)
        {
            map.fixedMaze[r, c] = 3;
            map.xGoal = r; map.yGoal = c;
        }
        void DrawScene(Graphics g)
        {
            g.Clear(Color.CadetBlue);

            if (map == null) return;
            
            int j = 0;
            int i = 0;
            foreach (Row row in map.Grid)
            {

                j = 0;
                foreach (Rectangle cell in row.Cells)
                {

                    if (row.isSafe[j] == true)
                    {
                        g.DrawImage(groundImage, cell);
                    }
                    if (row.isSafe[j] == false)
                    {
                        g.DrawImage(wallImage, cell);
                    }
                    if (map.fixedMaze[i, j] == 2)
                    {
                        g.DrawImage(map.Himg, cell);
                    }
                    if (map.fixedMaze[i, j] == 3)
                    {
                        g.DrawImage(breadImage, cell);
                    }
                    if (map.fixedMaze[i, j] == 4)
                    {
                        g.DrawImage(trailUp, cell);
                    }
                    if (map.fixedMaze[i, j] == 5)
                    {
                        g.DrawImage(trailDown, cell);
                    }
                    if (map.fixedMaze[i, j] == 6)
                    {
                        g.DrawImage(trailLeft, cell);
                    }
                    if (map.fixedMaze[i, j] == 7)
                    {
                        g.DrawImage(trailRight, cell);
                    }
                    j++;
                }
                i++;
            }
        }

        void RedrawMaze()
        {
            Invalidate(
                new Rectangle(
                    0,
                    0,
                    cols * cellSize,
                    rows * cellSize
                )
            );
        }


        void DrawDubb(Graphics g)
        {
            Graphics g2 = Graphics.FromImage(off);
            DrawScene(g2);
            g.DrawImage(off, 0, 0);
        }

    }
}