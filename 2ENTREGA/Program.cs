using System;
using System.Windows.Forms;

namespace _2ENTREGA
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            //Login-a ireki
            Application.Run(new Login());
        }
    }
}
