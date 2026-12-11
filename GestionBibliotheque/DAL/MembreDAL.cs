using System.Data;

namespace GestionBibliotheque
{
    public class MembreDAL
    {
        // Liste des membres, filtrée par nom, prénom ou email
        public DataTable Lister(string recherche)
        {
            string sql = @"SELECT id_membre, nom, prenom, email, date_inscription
                           FROM Membres
                           WHERE @recherche = ''
                              OR nom    LIKE '%' + @recherche + '%'
                              OR prenom LIKE '%' + @recherche + '%'
                              OR email  LIKE '%' + @recherche + '%'
                           ORDER BY nom, prenom";
            return BaseDonnees.ExecuterSelect(sql, BaseDonnees.Parametre("@recherche", recherche));
        }

        // Pour les listes déroulantes : id + "Nom Prénom"
        public DataTable ListerPourListe()
        {
            string sql = @"SELECT id_membre, nom + ' ' + prenom AS nom_complet
                           FROM Membres ORDER BY nom, prenom";
            return BaseDonnees.ExecuterSelect(sql);
        }

        public void Ajouter(Membre m)
        {
            string sql = @"INSERT INTO Membres (nom, prenom, email, date_inscription)
                           VALUES (@nom, @prenom, @email, @date)";
            BaseDonnees.ExecuterCommande(sql,
                BaseDonnees.Parametre("@nom", m.Nom),
                BaseDonnees.Parametre("@prenom", m.Prenom),
                BaseDonnees.Parametre("@email", m.Email),
                BaseDonnees.Parametre("@date", m.DateInscription.Date));
        }

        public void Modifier(Membre m)
        {
            string sql = @"UPDATE Membres
                           SET nom = @nom, prenom = @prenom, email = @email, date_inscription = @date
                           WHERE id_membre = @id";
            BaseDonnees.ExecuterCommande(sql,
                BaseDonnees.Parametre("@nom", m.Nom),
                BaseDonnees.Parametre("@prenom", m.Prenom),
                BaseDonnees.Parametre("@email", m.Email),
                BaseDonnees.Parametre("@date", m.DateInscription.Date),
                BaseDonnees.Parametre("@id", m.Id));
        }

        public void Supprimer(int id)
        {
            BaseDonnees.ExecuterCommande("DELETE FROM Membres WHERE id_membre = @id",
                BaseDonnees.Parametre("@id", id));
        }

        // Vrai si un AUTRE membre utilise déjà cet email
        public bool EmailExiste(string email, int idExclu)
        {
            string sql = "SELECT COUNT(*) FROM Membres WHERE email = @email AND id_membre <> @id";
            return BaseDonnees.CompterLignes(sql,
                BaseDonnees.Parametre("@email", email),
                BaseDonnees.Parametre("@id", idExclu)) > 0;
        }

        public int CompterEmprunts(int idMembre)
        {
            return BaseDonnees.CompterLignes("SELECT COUNT(*) FROM Emprunts WHERE id_membre = @id",
                BaseDonnees.Parametre("@id", idMembre));
        }
    }
}
