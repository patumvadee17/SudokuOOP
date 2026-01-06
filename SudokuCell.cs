using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SudokuOOP
{
    //คลาสแทน 1 ช่องในกระดาน Sudoku
    public class SudokuCell
    {
        private int? _value; // ค่าในช่อง (1-9) หรือ (null ถ้าว่าง)
        public bool IsFixed { get; private set; } 

        public int? Value
        {
            get { return _value; }
            set
            {
                //ถ้าเป็นช่องที่กำหนดค่าไว้แล้ว จะไม่สามารถเปลี่ยนค่าได้
                if (IsFixed)
                    throw new InvalidOperationException("Cannot change fixed cell");
                _value = value;
            }
        }

        public SudokuCell(int? value = null, bool isFixed = false)
        {
            _value = value;
            IsFixed = isFixed;
        }
        // กำหนดค่าคงที่ให้กับช่อง (ล็อคค่า)
        public void SetFixed(int value)
        {
            _value = value;
            IsFixed = true;
        }
        // ล้างค่าของช่องถ้าไม่ใช่ช่องที่กำหนดค่าไว้
        public void Clear()
        {
            if (!IsFixed)
                _value = null;
        }
    }
}
