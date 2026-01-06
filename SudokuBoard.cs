using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SudokuOOP
{
    public class SudokuBoard
    {
        public SudokuCell[,] Cells { get; private set; }

        public SudokuBoard()
        {
            // สร้างกระดาน Sudoku ขนาด 9x9
            Cells = new SudokuCell[9, 9];
            for (int r = 0; r < 9; r++)
            {
                for (int c = 0; c < 9; c++)
                {
                    Cells[r, c] = new SudokuCell();
                }
            }
        }
        // ตรวจสอบว่าการวางค่าที่ระบุในตำแหน่งที่ระบุถูกต้องตามกฎของ Sudoku หรือไม่
        public bool IsValidMove(int row, int col, int value)
        {
            // check row 
            for (int c = 0; c < 9; c++)
            {
                if (c != col && Cells[row, c].Value == value)
                    return false;
            }

            // check column
            for (int r = 0; r < 9; r++)
            {
                if (r != row && Cells[r, col].Value == value)
                    return false;
            }

            // check 3×3 box
            int sr = (row / 3) * 3;
            int sc = (col / 3) * 3;

            for (int r = sr; r < sr + 3; r++)
            {
                for (int c = sc; c < sc + 3; c++)
                {
                    if ((r != row || c != col) && Cells[r, c].Value == value)
                        return false;
                }
            }

            return true;
        }
        // ตรวจสอบว่ากระดาน Sudoku ถูกเติมเต็มครบถ้วนหรือไม่
        public bool IsComplete()
        {
            for (int r = 0; r < 9; r++)
                for (int c = 0; c < 9; c++)
                    if (Cells[r, c].Value is null)
                        return false;

            return true;
        }
    }
}   
