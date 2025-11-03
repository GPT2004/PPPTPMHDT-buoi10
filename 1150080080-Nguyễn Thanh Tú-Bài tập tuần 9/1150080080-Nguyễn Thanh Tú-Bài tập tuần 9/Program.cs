using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _1150080080_Nguyễn_Thanh_Tú_Bài_tập_tuần_9
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            //Application.Run(new Thuchanh1());
            //Application.Run(new Thuchanh2());
            //Application.Run(new Thuchanh3());
            Application.Run(new Thuchanh4());
        }
    }
}
