using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VisitorShapes
{
    public partial class MainForm : Form
    {
        private List<Shape> shapes = new List<Shape>();
        private Random random = new Random();

        public MainForm()
        {
            InitializeComponent();

            drawingPanel.EnableDoubleBuffering();
        }


        private void btnAddCircle_Click(object sender, EventArgs e)
        {
            int radius = random.Next(20, 60);

            float x = random.Next(0, drawingPanel.ClientSize.Width - radius * 2);
            float y = random.Next(0, drawingPanel.ClientSize.Height - radius * 2);

            shapes.Add(new Circle(x, y, radius));
            drawingPanel.Invalidate();
        }

        private void btnAddRectangle_Click(object sender, EventArgs e)
        {
            int width = random.Next(40, 120);
            int height = random.Next(40, 120);

            float x = random.Next(0, drawingPanel.ClientSize.Width - width);
            float y = random.Next(0, drawingPanel.ClientSize.Height - height);

            shapes.Add(new RectangleShape(x, y, width, height));
            drawingPanel.Invalidate();
        }

        private void btnAddTriangle_Click(object sender, EventArgs e)
        {
            float x1 = random.Next(0, drawingPanel.ClientSize.Width - 80);
            float y1 = random.Next(0, drawingPanel.ClientSize.Height - 80);

            float x2 = x1 + random.Next(20, 80);
            float y2 = y1 + random.Next(20, 80);

            float x3 = x1 + random.Next(-40, 40);
            float y3 = y1 + random.Next(20, 80);

            shapes.Add(new Triangle(x1, y1, x2, y2, x3, y3));
            drawingPanel.Invalidate();
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            if (shapes.Count == 0)
            {
                MessageBox.Show("No shapes to export.");
                return;
            }

            SaveFileDialog dialog = new SaveFileDialog();
            dialog.Filter = "Binary file (*.bin)|*.bin";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                var visitor = new BinaryExportVisitor(dialog.FileName);

                foreach (var shape in shapes)
                {
                    shape.Accept(visitor);
                }

                visitor.Close();

                MessageBox.Show("Export completed!");
            }

        }
     

        private void drawingPanel_Paint(object sender, PaintEventArgs e)
        {
            foreach (var shape in shapes)
            {
                shape.Draw(e.Graphics);
            }
        }
    }
}
