using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SudokuOOP
{
    public partial class Form1 : Form
    {
        private GameController _game; // ตัวควบคุมกระดานเกม
        private TextBox[,] _grid = new TextBox[9, 9]; //ช่องUI 9x9
        private int _selectedRow = -1;
        private int _selectedCol = -1;
        private int? _selectedValue = null;
        private bool _isRefreshing = false;

        private System.Windows.Forms.Timer _timer;
        private int _elapsedSeconds = 0;

        public Form1()
        {
            InitializeComponent();

            // Position pnlBoard
            pnlBoard.Location = new Point(10, 10);
            pnlBoard.Size = new Size(390, 390);

            // Position pnlSide
            pnlSide.Location = new Point(420, 10);
            pnlSide.Size = new Size(250, 390);

            // Title Label
            lblTitle.Location = new Point(20, 20);

            // Time Label
            lblTime.Location = new Point(20, 70);

            // Buttons
            btnNewGame.Location = new Point(20, 120);
            btnNewGame.Size = new Size(200, 40);

            btnSolve.Location = new Point(20, 180);
            btnSolve.Size = new Size(200, 40);

            btnReset.Location = new Point(20, 240);
            btnReset.Size = new Size(200, 40);

            btnColorInfo.Location = new Point(165, 15);
            btnColorInfo.Size = new Size(70, 40);

            // ตั้งค่า Difficulty ComboBox
            cmbDifficulty.Items.Clear();
            cmbDifficulty.Items.Add("Easy");
            cmbDifficulty.Items.Add("Medium");
            cmbDifficulty.Items.Add("Hard");
            cmbDifficulty.SelectedIndex = 1; // เริ่มที่ Medium

            // แล้วค่อยสร้างเกมกับกริด
            _game = new GameController();  // default = Medium อยู่แล้วจาก GameController
            CreateGrid();                  // สร้าง TextBox 9x9
            RefreshBoard();                // อัปเดต UI ให้ตรงกับเกม

            // ตั้งค่า Timer
            _timer = new System.Windows.Forms.Timer();
            _timer.Interval = 1000; // 1 วินาที
            _timer.Tick += Timer_Tick;
            _elapsedSeconds = 0;
            UpdateTimeLabel();
            _timer.Start();
        }
        //สร้างกริด 9x9 ด้วย TextBox
        private void CreateGrid()
        {
            int size = 40; // ขนาดช่อง

            for (int r = 0; r < 9; r++)
            {
                for (int c = 0; c < 9; c++)
                {
                    TextBox tb = new TextBox();
                    tb.Width = size;
                    tb.Height = size;
                    tb.Font = new Font("Segoe UI", 18);
                    tb.TextAlign = HorizontalAlignment.Center;
                    tb.MaxLength = 1;

                    // กำหนดตำแหน่งบนฟอร์ม
                    tb.Location = new Point(5 + c * size, 5 + r * size);

                    // เก็บตำแหน่ง row, col ไว้ใน Tag
                    tb.Tag = new Point(r, c); //เก็บตำแหน่งในช่อง

                    // ผูก event เวลา Text เปลี่ยน
                    tb.TextChanged += CellChanged; //กรอกเลขในช่อง

                    // ผูก event เวลาโฟกัสมาที่ช่อง
                    tb.Enter += Cell_Enter; //เลือกช่อง = ไฮไลท์               

                    // เปลี่ยนมาเพิ่มใน panel แทน form
                    pnlBoard.Controls.Add(tb);

                    // เก็บอ้างอิงไว้ใน array
                    _grid[r, c] = tb;
                }
            }
        }
        //เมื่อเลือกช่อง = เก็บตำเเหน่ง
        private void Cell_Enter(object sender, EventArgs e)
        {
            TextBox tb = (TextBox)sender;
            Point p = (Point)tb.Tag;

            _selectedRow = p.X;
            _selectedCol = p.Y;

            if (int.TryParse(tb.Text, out int v))
                _selectedValue = v;
            else
                _selectedValue = null;

            RefreshBoard();
        }
        //อัปเดต UI ของกระดานให้ตรงกับสถานะเกมปัจจุบัน
        private void RefreshBoard()
        {
            // ถ้ายังไม่ได้สร้าง grid เลย ยังไม่ต้อง refresh
            if (_grid[0, 0] == null)
                return;

            _isRefreshing = true;   // บอกว่ากำลังอัปเดต UI อยู่

            for (int r = 0; r < 9; r++)
            {
                for (int c = 0; c < 9; c++)
                {
                    var cell = _game.Board.Cells[r, c];
                    var tb = _grid[r, c];

                    tb.Text = cell.Value?.ToString() ?? "";
                    // กำหนดสีตามกล่อง 3x3
                    bool isAltBox = ((r / 3) + (c / 3)) % 2 == 0;
                    Color baseColor;

                    if (cell.IsFixed)
                    {
                        baseColor = isAltBox ? Color.LightGray : Color.Silver;
                        tb.ReadOnly = true;
                        tb.Font = new Font(tb.Font, FontStyle.Bold);
                    }
                    else
                    {
                        baseColor = isAltBox ? Color.White : Color.Gainsboro;
                        tb.ReadOnly = false;
                        tb.Font = new Font(tb.Font, FontStyle.Regular);
                    }

                    tb.BackColor = baseColor;
                    // ไฮไลท์แถว/คอลัมน์ของช่องที่เลือก
                    if (_selectedRow == r || _selectedCol == c)
                    {
                        if (cell.IsFixed)
                            tb.BackColor = Color.Khaki;
                        else
                            tb.BackColor = Color.LightYellow;
                    }
                    // ไฮไลท์ช่องที่มีค่าเดียวกับช่องที่เลือก
                    if (_selectedValue.HasValue && cell.Value.HasValue &&
                        cell.Value.Value == _selectedValue.Value)
                    {
                        tb.BackColor = Color.LightSkyBlue;
                    }
                }
            }

            _isRefreshing = false;  // อัปเดตจบแล้ว
        }
        //เมื่อเปลี่ยนค่าในช่อง
        private void CellChanged(object sender, EventArgs e)
        {
            if (_isRefreshing) return;   // ถ้าแค่ Refresh UI อยู่ ไม่ต้องทำอะไร

            TextBox tb = (TextBox)sender;
            Point p = (Point)tb.Tag;

            if (tb.Text == "")//ลบค่า
            {
                _game.ClearCell(p.X, p.Y);
                tb.BackColor = Color.White;
                return;
            }
            //ถ้าใส่ค่าไม่ถูกต้อง (ไม่ใช่ 1-9) ก็ลบค่าออก
            if (!int.TryParse(tb.Text, out int value) || value < 1 || value > 9)
            {
                tb.Text = "";
                return;
            }

            bool ok = _game.TrySetValue(p.X, p.Y, value);
            //ผูกสีถ้าใส่ค่าผิดกติกา
            if (!ok)
            {
                tb.BackColor = Color.Pink;
            }
            else
            {
                tb.BackColor = Color.White;
            }

            if (_game.IsSolved())
            {
                _timer.Stop();
                MessageBox.Show("Sudoku Completed!");
            }
        }
        private void btnNewGame_Click(object sender, EventArgs e)
        {
            // เอาความยากจาก ComboBox ไปสร้าง GameController ใหม่
            _game = new GameController(GetSelectedDifficulty());// สร้างเกมใหม่
            _selectedRow = -1;
            _selectedCol = -1;
            _selectedValue = null;

            _elapsedSeconds = 0;// รีเซ็ตเวลา
            UpdateTimeLabel();// อัปเดตป้ายเวลา
            _timer.Start();//   เริ่มจับเวลาใหม่

            RefreshBoard();// อัปเดต UI
        }

        private void btnSolve_Click(object sender, EventArgs e)
        {
            _game.SolveAll();// สั่งให้เกมแก้ปัญหา
            RefreshBoard();// อัปเดต UI
            _timer.Stop();// หยุดเวลา
            MessageBox.Show("Sudoku Completed!");
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            for (int r = 0; r < 9; r++)// ล้างค่าทั้งกระดาน ยกเว้นช่องที่กำหนดค่าไว้
                for (int c = 0; c < 9; c++)// ลูปทุกช่อง
                    if (!_game.Board.Cells[r, c].IsFixed)// ถ้าไม่ใช่ช่องที่กำหนดค่าไว้
                        _game.ClearCell(r, c);// ล้างค่า

            RefreshBoard();
        }
        private void Timer_Tick(object sender, EventArgs e)
        {
            _elapsedSeconds++;// เพิ่มเวลา 1 วินาที
            UpdateTimeLabel();// อัปเดตป้ายเวลา
        }

        private void UpdateTimeLabel()
        {
            int minutes = _elapsedSeconds / 60;
            int seconds = _elapsedSeconds % 60;
            lblTime.Text = $"Time: {minutes:00}:{seconds:00}";
        }
        private Difficulty GetSelectedDifficulty()
        {
            string text = cmbDifficulty.SelectedItem as string;// ดึงข้อความที่เลือกจาก ComboBox

            switch (text)
            {
                case "Easy":
                    return Difficulty.Easy;
                case "Hard":
                    return Difficulty.Hard;
                case "Medium":
                default:
                    return Difficulty.Medium;
            }
        }

        private void cmbDifficulty_SelectedIndexChanged(object sender, EventArgs e)
        {
            // ถ้ายังกริดยังไม่ถูกสร้างก็ยังไม่ต้องทำอะไร
            if (_grid[0, 0] == null)
                return;

            _game = new GameController(GetSelectedDifficulty());// สร้างเกมใหม่
            _selectedRow = -1;
            _selectedCol = -1;
            _selectedValue = null;
            _elapsedSeconds = 0;
            UpdateTimeLabel();
            _timer.Start();
            RefreshBoard();
        }

        private void btnColorInfo_Click(object sender, EventArgs e)
        {
            string msg =
                "ความหมายของสีในเกม Sudoku:\n\n" +
                "• เทา / เงิน (Gray / Silver) = ช่องโจทย์ แก้ไม่ได้\n" +
                "• ขาว (White) = ช่องที่ผู้เล่นกรอกเลขได้\n" +
                "• เหลืองอ่อน (LightYellow) = แถว/คอลัมน์ของช่องที่เลือกอยู่ตอนนี้\n" +
                "• ฟ้าอ่อน (LightSkyBlue) = ช่องที่มีเลขเดียวกับช่องที่เลือก\n" +
                "• ชมพู (Pink) = เลขผิดกติกา Sudoku (ซ้ำแถว/คอลัมน์/บล็อก)\n";

            MessageBox.Show(msg, "Color Legend",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
    