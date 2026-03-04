using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

namespace VisitorShapes
{
    public class Triangle : Shape
    {
        public float X2 { get; set; }
        public float Y2 { get; set; }
        public float X3 { get; set; }
        public float Y3 { get; set; }

        public Triangle(float x1, float y1, float x2, float y2, float x3, float y3)
            : base(x1, y1)
        {
            X2 = x2;
            Y2 = y2;
            X3 = x3;
            Y3 = y3;
        }

        public override void Accept(IShapeVisitor visitor)
        {
            visitor.VisitTriangle(this);
        }

        public override void Draw(Graphics g)
        {
            PointF[] points = {
                new PointF(X, Y),
                new PointF(X2, Y2),
                new PointF(X3, Y3)
            };

            g.DrawPolygon(Pens.Green, points);
        }
    }
}
