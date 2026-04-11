using System;
using System.Windows.Forms;

namespace CricketTournamentManagementSystem
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new LoginForm()); // LoginForm pehle aayega
        }
    }
}