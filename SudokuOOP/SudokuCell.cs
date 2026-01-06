using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SudokuOOP
{
    //คลาสแทน 1 ช่องในกระดาน Sudoku เก็บข้อมูลของเเต่ละช่อง
    public class SudokuCell
    {
        private int? _value;// ค่าเลขในช่อง (1-9) หรือ null ถ้ายังไม่มีค่า
        public bool IsFixed { get; private set; }

        public int? Value
        {
            get { return _value; }
            set
            {
                if (IsFixed)// ถ้าเป็นช่องที่กำหนดค่าไว้แล้ว ห้ามเปลี่ยนแปลง
                    throw new InvalidOperationException("Cannot change fixed cell");
                _value = value;
            }
        }
        // constructor ตั้งค่าช่อง
        public SudokuCell(int? value = null, bool isFixed = false)
        {
            _value = value;
            IsFixed = isFixed;
        }
        //ทำให้ช่องนี้เป็นโจทย์ (ไม่สามารถเปลี่ยนค่าได้)
        public void SetFixed(int value)
        {
            _value = value;
            IsFixed = true;
        }
        //ล้างค่าช่อง (ถ้าไม่ใช่ช่องที่กำหนดค่าไว้)
        public void Clear()
        {
            if (!IsFixed)
                _value = null;
        }
    }
}
