using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SudokuOOP
{
    // คลาสแทนกระดาน Sudoku ขนาด 9x9 
    public class SudokuBoard
    {
        public SudokuCell[,] Cells { get; private set; }

        public SudokuBoard()
        {
            // สร้างช่องว่าง 9x9
            Cells = new SudokuCell[9, 9];

            for (int r = 0; r < 9; r++)
            {
                for (int c = 0; c < 9; c++)
                {
                    Cells[r, c] = new SudokuCell();
                }
            }
        }
        //เช็คว่าลงเลขในตำแหน่ง (row, col) ได้ไหม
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
        // เช็คว่ากระดานสมบูรณ์หรือยัง (ไม่มีช่องว่าง)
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
