using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SudokuOOP
{
    //อัลกอริทึม Backtracking สำหรับแก้ปัญหา Sudoku
    public class BacktrackingSolver : ISudokuSolver
    {
        public bool Solve(SudokuBoard board)
        {
            for (int r = 0; r < 9; r++)
            {
                for (int c = 0; c < 9; c++)
                {
                    // ถ้าช่องว่าง
                    if (board.Cells[r, c].Value is null)
                    {
                        // ลองใส่ตัวเลข 1-9
                        for (int v = 1; v <= 9; v++)
                        {
                            if (board.IsValidMove(r, c, v))
                            {
                                board.Cells[r, c].Value = v;
                                // ถ้าเเก้ได้ คือ ทางที่ถูกต้อง
                                if (Solve(board))
                                    return true;
                                // ถ้าเเก้ไม่ได้ ให้ลบตัวเลขที่ใส่ไป
                                board.Cells[r, c].Clear();
                            }
                        }

                        return false;// ถ้าใส่ตัวเลข 1-9 ไม่ได้เลย เเสดงว่า ทางนี้ผิด
                    }
                }
            }

            return true; // solved
        }
    }
}

