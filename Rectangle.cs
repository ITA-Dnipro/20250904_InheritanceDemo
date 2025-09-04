using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _20250904_InheritanceDemo
{
    public class Rectangle : Figure2D
    {
        private int _x2;
        private int _y2;

        public Rectangle(int x, int y, int x2, int y2)
            : base(x, y)
        {
            _x2 = x2;
            _y2 = y2;
        }

        public override string ToString()
        {
            return $"({_x},{_y}) - ({_x2},{_y2})";
        }

        public override void Move(int dx, int dy)
        {
            base.Move(dx, dy);
            //_x += dx;
            //_y += dy;
            _x2 += dx;
            _y2 += dy;
        }

        public override void Resize(double delta)
        {
            int width = _x2 - _x;
            int height = _y2 - _y;

            width = (int)(width * delta);
            height = (int)(height * delta);

            _x2 = _x + width;
            _y2 = _y + height;
        }

    }
}