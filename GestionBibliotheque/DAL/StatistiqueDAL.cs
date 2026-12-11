using System.Data;

namespace GestionBibliotheque
{
    /// <summary>Requêtes du tableau de bord (F9).</summary>
    public class StatistiqueDAL
    {
        public int NombreLivres()
        {
            return BaseDonnees.CompterLignes("SELECT COUNT(*) FROM Livres");
        }

        public int NombreMembres()
        {
            return BaseDonnees.CompterLignes("SELECT COUNT(*) FROM Membres");
        }

        public int NombreEmpruntsEnCours()
        {
            return BaseDonnees.CompterLignes("SELECT COUNT(*) FROM Emprunts WHERE date_retour_effective IS NULL");
        }

        public int NombreEmpruntsEnRetard()
        {
            return BaseDonnees.CompterLignes(
                @"SELECT COUNT(*) FROM Emprunts
                  WHERE date_retour_effective IS NULL AND date_retour_prevue < CAST(GETDATE() AS DATE)");
        }

        public DataTable Top5Livres()
        {
            string sql = @"SELECT TOP 5 l.titre, a.nom + ' ' + a.prenom AS auteur, COUNT(e.id_emprunt) AS nb_emprunts
                           FROM Emprunts e
                           INNER JOIN Livres l  ON l.id_livre  = e.id_livre
                           INNER JOIN Auteurs a ON a.id_auteur = l.id_auteur
                           GROUP BY l.id_livre, l.titre, a.nom, a.prenom
                           ORDER BY nb_emprunts DESC, l.titre";
            return BaseDonnees.ExecuterSelect(sql);
        }

        public DataTable LivresParCategorie()
        {
            string sql = @"SELECT c.libelle, COUNT(l.id_livre) AS nb_livres
                           FROM Categories c
                           LEFT JOIN Livres l ON l.id_categorie = c.id_categorie
                           GROUP BY c.libelle
                           ORDER BY nb_livres DESC, c.libelle";
            return BaseDonnees.ExecuterSelect(sql);
        }
    }
}
