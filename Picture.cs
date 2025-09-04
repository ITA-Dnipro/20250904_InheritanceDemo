using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _20250904_InheritanceDemo
{
    public class Picture
    {
        //private Circle[] _circles;
        //private Rectangle[] _rectangles;
        // ...

        private List<Figure2D> _figures;

        public Picture(params Figure2D[] figures)
        {
            _figures = new List<Figure2D>(figures);
        }

        public void MoveAllFigures(int dx, int dy)
        {
            for (int i = 0; i < _figures.Count; i++)
            {
                _figures[i].Move(dx, dy);
            }
        }

        public void ResizeAllFigures(double delta)
        {
            for (int i = 0; i < _figures.Count; i++)
            {
                _figures[i].Resize(delta);
            }
        }

        public void Show()
        {
            Console.WriteLine("Pictures:");
            for (int i = 0; i < _figures.Count; i++)
            {
                Console.WriteLine(_figures[i]); 
            }
        }
    }
}
