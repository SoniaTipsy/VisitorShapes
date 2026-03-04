using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

namespace VisitorShapes
{
    public class Circle : Shape
    {
        public float Radius { get; set; }

        public Circle(float x, float y, float radius) : base(x, y)
        {
            Radius = radius;
        }

        public override void Accept(IShapeVisitor visitor)
        {
            visitor.VisitCircle(this);
        }

        public override void Draw(Graphics g)
        {
            g.DrawEllipse(Pens.Blue, X, Y, Radius * 2, Radius * 2);
        }
    }
}
