using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;

namespace ORMS.UI.Helpers
{
    public static class Helper
    {
        public static void NumericOnly(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            { 
                e.Handled = true; return;
            }
        }
        public static void BlockPaste(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.V)
            {
                e.SuppressKeyPress = true;
            }
        }
    }
}
