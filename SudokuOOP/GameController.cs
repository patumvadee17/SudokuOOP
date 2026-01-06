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
    // สุ่มโจทย์/บังคับกติกา/ความยาก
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
            Board = new SudokuBoard();// สร้างกระดาน Sudoku ใหม่
            _solver = new BacktrackingSolver();// สร้างตัวแก้ปัญหา Sudoku
            CurrentDifficulty = difficulty;// กำหนดระดับความยาก
            GenerateNewPuzzle();// สร้างโจทย์ Sudoku ใหม่
        }
        // สร้างโจทย์ Sudoku ใหม่
        public void GenerateNewPuzzle()
        {
            // รีเซ็ตบอร์ดใหม่ทุกครั้งก่อนสร้างโจทย์
            Board = new SudokuBoard();

            // สร้างคำตอบเต็มทั้งกระดานก่อน
            _solver.Solve(Board);// สร้างคำตอบเต็มทั้งกระดาน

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

            Random rand = new Random();// ตัวช่วยสุ่มเลข
            int removed = 0;

            // ลบค่าบางช่องออก
            while (removed < removeCount)
            {
                int r = rand.Next(0, 9);// สุ่มแถว
                int c = rand.Next(0, 9);// สุ่มคอลัมน์

                if (Board.Cells[r, c].Value.HasValue && !Board.Cells[r, c].IsFixed)
                {
                    Board.Cells[r, c].Value = null;
                    removed++;
                }
            }

            // ช่องที่เหลือถือว่าเป็นโจทย์ (แก้ไม่ได้)
            for (int r = 0; r < 9; r++)// วนลูปแถว
            {
                for (int c = 0; c < 9; c++)// วนลูปคอลัมน์
                {
                    if (Board.Cells[r, c].Value.HasValue)// ถ้าช่องนั้นมีค่า
                    {
                        Board.Cells[r, c].SetFixed(Board.Cells[r, c].Value.Value);// ตั้งให้เป็นช่องโจทย์
                    }
                }
            }
        }
        // พยายามใส่ค่าลงในช่อง
        public bool TrySetValue(int row, int col, int value)
        {
            var cell = Board.Cells[row, col];// ดึงช่องที่ต้องการใส่ค่า

            if (cell.IsFixed)// ถ้าเป็นช่องโจทย์
                return false;// ไม่สามารถเปลี่ยนค่าได้

            if (Board.IsValidMove(row, col, value))// ตรวจสอบว่าค่าที่ใส่ถูกต้องตามกติกาไหม
            {
                cell.Value = value;// ใส่ค่าลงในช่อง
                return true;// ใส่สำเร็จ
            }

            return false;// ใส่ไม่สำเร็จ
        }

        public void ClearCell(int row, int col)// ล้างค่าช่อง
        {
            Board.Cells[row, col].Clear();// ล้างค่าช่องถ้าไม่ใช่ช่องโจทย์
        }

        public bool IsSolved()// ตรวจสอบว่ากระดานสมบูรณ์หรือยัง
        {
            return Board.IsComplete();// คืนค่าผลลัพธ์การตรวจสอบ
        }

        public void SolveAll()// แก้ปัญหา Sudoku ทั้งกระดาน
        {
            _solver.Solve(Board);// เรียกใช้ตัวแก้ปัญหา
        }
    }
}
