using System;
using System.Security.Cryptography;
using System.Text;

namespace GestionBibliotheque
{
    public class UtilisateurBLL
    {
        private UtilisateurDAL dal = new UtilisateurDAL();

        // F1 : vrai si le login existe et si le hash du mot de passe saisi correspond
        public bool Authentifier(string login, string motDePasse)
        {
            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrEmpty(motDePasse))
                throw new RegleMetierException("Veuillez saisir l'identifiant et le mot de passe.");

            string hashEnBase = dal.ObtenirHash(login.Trim());
            if (hashEnBase == null)
                return false;

            return hashEnBase.Equals(Hacher(motDePasse), StringComparison.OrdinalIgnoreCase);
        }

        // Empreinte SHA-256 en hexadécimal (même résultat que HASHBYTES('SHA2_256', ...) dans SQL Server)
        public static string Hacher(string motDePasse)
        {
            byte[] octets = SHA256.HashData(Encoding.UTF8.GetBytes(motDePasse));
            return Convert.ToHexString(octets);
        }
    }
}
