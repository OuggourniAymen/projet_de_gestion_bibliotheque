using System.Data;

namespace GestionBibliotheque
{
    public class CategorieDAL
    {
        public DataTable Lister()
        {
            string sql = @"SELECT c.id_categorie, c.libelle, COUNT(l.id_livre) AS nb_livres
                           FROM Categories c
                           LEFT JOIN Livres l ON l.id_categorie = c.id_categorie
                           GROUP BY c.id_categorie, c.libelle
                           ORDER BY c.libelle";
            return BaseDonnees.ExecuterSelect(sql);
        }

        public DataTable ListerPourListe()
        {
            return BaseDonnees.ExecuterSelect("SELECT id_categorie, libelle FROM Categories ORDER BY libelle");
        }

        public void Ajouter(Categorie c)
        {
            BaseDonnees.ExecuterCommande("INSERT INTO Categories (libelle) VALUES (@libelle)",
                BaseDonnees.Parametre("@libelle", c.Libelle));
        }

        public void Modifier(Categorie c)
        {
            BaseDonnees.ExecuterCommande("UPDATE Categories SET libelle = @libelle WHERE id_categorie = @id",
                BaseDonnees.Parametre("@libelle", c.Libelle),
                BaseDonnees.Parametre("@id", c.Id));
        }

        public void Supprimer(int id)
        {
            BaseDonnees.ExecuterCommande("DELETE FROM Categories WHERE id_categorie = @id",
                BaseDonnees.Parametre("@id", id));
        }

        public bool LibelleExiste(string libelle, int idExclu)
        {
            return BaseDonnees.CompterLignes(
                "SELECT COUNT(*) FROM Categories WHERE libelle = @libelle AND id_categorie <> @id",
                BaseDonnees.Parametre("@libelle", libelle),
                BaseDonnees.Parametre("@id", idExclu)) > 0;
        }

        public int CompterLivres(int idCategorie)
        {
            return BaseDonnees.CompterLignes("SELECT COUNT(*) FROM Livres WHERE id_categorie = @id",
                BaseDonnees.Parametre("@id", idCategorie));
        }
    }
}
