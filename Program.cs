using System;
using System.Windows.Forms;

namespace Tic_Tac_Toe
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Application.Run(new frmTicTacToe());
        }
    }
}