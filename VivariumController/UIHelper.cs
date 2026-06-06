using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VivariumController.Helper
{
    public static class UIHelper
    {
        public static Label MakeLabel(string text, int x, int y)
        {
            return new Label
            {
                Text = text,
                AutoSize = true,
                Location = new Point(x, y)
            };
        }

        public static void SetupCombo(
           ComboBox cb, int x, int y, int width)
        {
            cb.Location = new Point(x, y - 3);
            cb.Width = width;
            cb.DropDownStyle = ComboBoxStyle.DropDownList;
        }
    }
}
