using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace VisitorShapes
{
    public class BinaryExportVisitor : IShapeVisitor
    {
        private BinaryWriter writer;

        public BinaryExportVisitor(string filePath)
        {
            writer = new BinaryWriter(File.Open(filePath, FileMode.Create));
        }

        public void VisitCircle(Circle circle)
        {
            writer.Write("Circle");
            writer.Write(circle.X);
            writer.Write(circle.Y);
            writer.Write(circle.Radius);
        }

        public void VisitRectangle(RectangleShape rectangle)
        {
            writer.Write("Rectangle");
            writer.Write(rectangle.X);
            writer.Write(rectangle.Y);
            writer.Write(rectangle.Width);
            writer.Write(rectangle.Height);
        }

        public void VisitTriangle(Triangle triangle)
        {
            writer.Write("Triangle");
            writer.Write(triangle.X);
            writer.Write(triangle.Y);
            writer.Write(triangle.X2);
            writer.Write(triangle.Y2);
            writer.Write(triangle.X3);
            writer.Write(triangle.Y3);
        }

        public void Close()
        {
            writer.Close();
        }
    }
}