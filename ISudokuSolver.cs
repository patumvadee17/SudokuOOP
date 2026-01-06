using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SudokuOOP
{
    // อินเทอร์เฟซสำหรับตัวแก้ปัญหา Sudoku
    public interface ISudokuSolver
    {
        bool Solve(SudokuBoard board);
    }
}
