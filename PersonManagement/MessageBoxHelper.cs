using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PersonManagement
{
    internal class MessageBoxHelper
    {
        public static DialogResult Question(string message)
        {
            return MessageBox.Show(message, "مطمئنید؟", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        }

        public static void Error(string message, string caption = "خطا")
        {
            MessageBox.Show(message, caption, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
