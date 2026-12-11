using System.Data;

namespace GestionBibliotheque
{
    public class AuteurDAL
    {
        // Liste des auteurs avec le nombre de livres de chacun (F3)
        public DataTable Lister()
        {
            string sql = @"SELECT a.id_auteur, a.nom, a.prenom, a.nationalite,
                                  COUNT(l.id_livre) AS nb_livres
                           FROM Auteurs a
                           LEFT JOIN Livres l ON l.id_auteur = a.id_auteur
                           GROUP BY a.id_auteur, a.nom, a.prenom, a.nationalite
                           ORDER BY a.nom, a.prenom";
            return BaseDonnees.ExecuterSelect(sql);
        }

        public DataTable ListerPourListe()
        {
            return BaseDonnees.ExecuterSelect(
                "SELECT id_auteur, nom + ' ' + prenom AS nom_complet FROM Auteurs ORDER BY nom, prenom");
        }

        public void Ajouter(Auteur a)
        {
            string sql = @"INSERT INTO Auteurs (nom, prenom, nationalite)
                           VALUES (@nom, @prenom, @nationalite)";
            BaseDonnees.ExecuterCommande(sql,
                BaseDonnees.Parametre("@nom", a.Nom),
                BaseDonnees.Parametre("@prenom", a.Prenom),
                BaseDonnees.Parametre("@nationalite", a.Nationalite));
        }

        public void Modifier(Auteur a)
        {
            string sql = @"UPDATE Auteurs SET nom = @nom, prenom = @prenom, nationalite = @nationalite
                           WHERE id_auteur = @id";
            BaseDonnees.ExecuterCommande(sql,
                BaseDonnees.Parametre("@nom", a.Nom),
                BaseDonnees.Parametre("@prenom", a.Prenom),
                BaseDonnees.Parametre("@nationalite", a.Nationalite),
                BaseDonnees.Parametre("@id", a.Id));
        }

        public void Supprimer(int id)
        {
            BaseDonnees.ExecuterCommande("DELETE FROM Auteurs WHERE id_auteur = @id",
                BaseDonnees.Parametre("@id", id));
        }

        public int CompterLivres(int idAuteur)
        {
            return BaseDonnees.CompterLignes("SELECT COUNT(*) FROM Livres WHERE id_auteur = @id",
                BaseDonnees.Parametre("@id", idAuteur));
        }
    }
}
