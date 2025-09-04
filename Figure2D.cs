using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _20250904_InheritanceDemo
{
    public abstract class Figure2D
    {
        //private int _x;
        //private int _y;

        protected int _x;
        protected int _y;

        //public Figure2D() : this(0, 0)
        //{

        //}

        public Figure2D(int x, int y)
        {
            _x = x;
            _y = y;
        }

        public virtual void Move(int dx, int dy)
        { 
            _x += dx;
            _y += dy;
        }

        //public virtual void Resize(double delta)
        //{            
        //}

        public abstract void Resize(double delta);
    }
}
