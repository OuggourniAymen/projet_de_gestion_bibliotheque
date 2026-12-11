using System.Net.Mail;

namespace GestionBibliotheque
{
    /// <summary>Petites méthodes de contrôle de saisie réutilisées par les classes métier (règle 8).</summary>
    public static class Validation
    {
        public static void Obligatoire(string valeur, string nomChamp)
        {
            if (string.IsNullOrWhiteSpace(valeur))
                throw new RegleMetierException("Le champ « " + nomChamp + " » est obligatoire.");
        }

        public static void LongueurMax(string valeur, int max, string nomChamp)
        {
            if (valeur != null && valeur.Length > max)
                throw new RegleMetierException("Le champ « " + nomChamp + " » ne doit pas dépasser " + max + " caractères.");
        }

        // Règle 6 : format de l'email
        public static bool EmailValide(string email)
        {
            if (string.IsNullOrWhiteSpace(email) || !email.Contains("@") || !email.Contains("."))
                return false;
            try
            {
                MailAddress adresse = new MailAddress(email);
                return adresse.Address == email;
            }
            catch
            {
                return false;
            }
        }
    }
}
