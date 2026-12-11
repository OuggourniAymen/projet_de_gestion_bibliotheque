namespace GestionBibliotheque
{
    /// <summary>
    /// Paramètres généraux de l'application (un seul endroit à modifier).
    /// </summary>
    public static class Parametres
    {
        // À ADAPTER : remplacez localhost\DS2 par le nom de VOTRE serveur,
        // tel qu'il s'affiche dans la fenêtre de connexion de SSMS.
        public const string ChaineConnexion =
            @"Server=localhost\DS2;Database=BibliothequeGI2;Integrated Security=True;TrustServerCertificate=True;";

        // Règle de gestion 2 : nombre maximum d'emprunts en cours par membre (valeur paramétrable)
        public static int MaxEmpruntsEnCours = 3;

        // Règle de gestion 4 : durée d'un emprunt par défaut (en jours)
        public static int DureeEmpruntJours = 14;
    }
}
