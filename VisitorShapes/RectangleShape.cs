using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

namespace VisitorShapes
{
    public class RectangleShape : Shape
    {
        public float Width { get; set; }
        public float Height { get; set; }

        public RectangleShape(float x, float y, float width, float height)
            : base(x, y)
        {
            Width = width;
            Height = height;
        }

        public override void Accept(IShapeVisitor visitor)
        {
            visitor.VisitRectangle(this);
        }

        public override void Draw(Graphics g)
        {
            g.DrawRectangle(Pens.Red, X, Y, Width, Height);
        }
    }
}
