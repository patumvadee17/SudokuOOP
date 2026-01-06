using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SudokuOOP
{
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
                                // ถ้าแก้ได้ = คือถูกทาง
                                if (Solve(board))
                                    return true;
                                // ถ้าตันให้ย้อนกลับ
                                board.Cells[r, c].Clear();
                            }
                        }

                        return false;// ไม่สามารถใส่ตัวเลขใดๆ ได้
                    }
                }
            }

            return true; // solved
        }
    }
}

