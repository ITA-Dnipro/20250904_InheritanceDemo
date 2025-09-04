using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _20250904_InheritanceDemo
{
    public /*sealed*/ class Circle : Figure2D  /*, ...interfaces... */
    {
        private int _r;

        public Circle(int x, int y, int r)
            : base(x, y)
        {
            //_x = x;
            //_y = y;
            _r = r;
        }

        public override string ToString()
        {
            return $"({_x},{_y}), r = {_r}";
        }

        public /*sealed*/ override void Resize(double delta)
        {
            _r = (int)(_r * delta);
        }
    }
}