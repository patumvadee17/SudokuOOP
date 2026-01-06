using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SudokuOOP
{
    // ระดับความยากของเกม
    public enum Difficulty
    {
        Easy,
        Medium,
        Hard
    }
    //สุ่มโจทย์/บังคับการเล่นเกม/ระดับความยาก
    public class GameController
    {
        public SudokuBoard Board { get; private set; }
        private readonly ISudokuSolver _solver;

        // เก็บระดับความยากปัจจุบัน
        public Difficulty CurrentDifficulty { get; set; }

        // constructor ปกติ (ค่าเริ่มต้นเป็น Medium)
        public GameController() : this(Difficulty.Medium)
        {
        }

        // constructor ที่กำหนดความยากได้
        public GameController(Difficulty difficulty)
        {
            Board = new SudokuBoard();
            _solver = new BacktrackingSolver();
            CurrentDifficulty = difficulty;
            GenerateNewPuzzle();
        }
        // สร้างโจทย์ Sudoku ใหม่
        public void GenerateNewPuzzle()
        {
            // รีเซ็ตบอร์ดใหม่ทุกครั้งก่อนสร้างโจทย์
            Board = new SudokuBoard();

            // สร้างคำตอบเต็มทั้งกระดานก่อน
            _solver.Solve(Board);

            // กำหนดจำนวนช่องที่จะลบตามระดับความยาก
            int removeCount;

            switch (CurrentDifficulty)
            {
                case Difficulty.Easy:
                    removeCount = 30; // โจทย์ง่าย ลบออกน้อย
                    break;
                case Difficulty.Hard:
                    removeCount = 50; // โจทย์ยาก ลบออกเยอะ
                    break;
                case Difficulty.Medium:
                default:
                    removeCount = 40; // ค่า default
                    break;
            }

            Random rand = new Random();
            int removed = 0;

            // ลบค่าบางช่องออก
            while (removed < removeCount)
            {
                int r = rand.Next(0, 9);
                int c = rand.Next(0, 9);

                if (Board.Cells[r, c].Value.HasValue && !Board.Cells[r, c].IsFixed)
                {
                    Board.Cells[r, c].Value = null;
                    removed++;
                }
            }

            // ช่องที่เหลือถือว่าเป็นโจทย์ (แก้ไม่ได้)
            for (int r = 0; r < 9; r++)
            {
                for (int c = 0; c < 9; c++)
                {
                    if (Board.Cells[r, c].Value.HasValue)
                    {
                        Board.Cells[r, c].SetFixed(Board.Cells[r, c].Value.Value);
                    }
                }
            }
        }
        //ผู้เล่นใส่ค่าในช่อง
        public bool TrySetValue(int row, int col, int value)
        {
            var cell = Board.Cells[row, col];

            if (cell.IsFixed)
                return false;

            if (Board.IsValidMove(row, col, value))
            {
                cell.Value = value;
                return true;
            }

            return false;
        }
        // ล้างค่าช่อง
        public void ClearCell(int row, int col)
        {
            Board.Cells[row, col].Clear();
        }

        public bool IsSolved()
        {
            return Board.IsComplete();
        }

        public void SolveAll()
        {
            _solver.Solve(Board);
        }
    }
}
