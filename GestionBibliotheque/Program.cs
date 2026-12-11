using System;
using System.Windows.Forms;

namespace GestionBibliotheque
{
    internal static class Program
    {
        /// <summary>
        /// Point d'entrée de l'application : on commence par l'écran de connexion.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new FormConnexion());
        }
    }
}
