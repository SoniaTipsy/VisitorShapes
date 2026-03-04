using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

namespace VisitorShapes
{
    public abstract class Shape
    {
        public float X { get; set; }
        public float Y { get; set; }

        protected Shape(float x, float y)
        {
            X = x;
            Y = y;
        }

        public abstract void Accept(IShapeVisitor visitor);
        public abstract void Draw(Graphics g);
    }
}
