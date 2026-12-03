using System;
using System.Windows.Forms;
using Bai3_SupermarketMDI.Forms;

namespace Bai3_SupermarketMDI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new frmMain("admin"));
        }
    }
}
