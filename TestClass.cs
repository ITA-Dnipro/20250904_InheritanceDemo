using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _20250904_InheritanceDemo
{
    public class TestClass : Circle
    {
        public TestClass(int x, int y, int r)
                   : base(x, y, r)
        {
        }

        public override void Resize(double delta)
        {

        }
    }
}
