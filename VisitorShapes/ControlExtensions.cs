using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;
using System.Windows.Forms;

namespace VisitorShapes
{
    public static class ControlExtensions
    {
        public static void EnableDoubleBuffering(this Control control)
        {
            typeof(Control).GetProperty("DoubleBuffered",
                BindingFlags.NonPublic | BindingFlags.Instance)
                ?.SetValue(control, true, null);
        }
    }
}
