namespace GestionBibliotheque
{
    public class UtilisateurDAL
    {
        // Renvoie l'empreinte (hash) du mot de passe du login, ou null si le login n'existe pas
        public string ObtenirHash(string login)
        {
            string sql = "SELECT mot_de_passe_hash FROM Utilisateurs WHERE login = @login";
            object resultat = BaseDonnees.ExecuterScalaire(sql, BaseDonnees.Parametre("@login", login));
            return resultat == null ? null : resultat.ToString();
        }
    }
}
