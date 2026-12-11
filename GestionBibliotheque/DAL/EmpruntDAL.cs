using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;

namespace GestionBibliotheque
{
    public class EmpruntDAL
    {
        // Partie commune des requêtes de suivi : statut et jours de retard calculés par SQL Server
        private const string SelectSuivi = @"
            SELECT e.id_emprunt, e.id_livre, e.id_membre,
                   m.nom + ' ' + m.prenom AS membre, l.titre,
                   e.date_emprunt, e.date_retour_prevue, e.date_retour_effective,
                   CASE WHEN e.date_retour_effective IS NULL AND e.date_retour_prevue < CAST(GETDATE() AS DATE) THEN 'En retard'
                        WHEN e.date_retour_effective IS NULL THEN 'En cours'
                        WHEN e.date_retour_effective > e.date_retour_prevue THEN 'Rendu en retard'
                        ELSE 'Rendu' END AS statut,
                   CASE WHEN e.date_retour_effective IS NULL AND e.date_retour_prevue < CAST(GETDATE() AS DATE)
                             THEN DATEDIFF(DAY, e.date_retour_prevue, CAST(GETDATE() AS DATE))
                        WHEN e.date_retour_effective > e.date_retour_prevue
                             THEN DATEDIFF(DAY, e.date_retour_prevue, e.date_retour_effective)
                        ELSE 0 END AS jours_retard
            FROM Emprunts e
            INNER JOIN Membres m ON m.id_membre = e.id_membre
            INNER JOIN Livres l  ON l.id_livre  = e.id_livre ";

        // F8 : type = "encours", "retard" ou "historique" ; filtres facultatifs par période et par membre
        public DataTable Rechercher(string type, DateTime? debut, DateTime? fin, int idMembre)
        {
            string sql = SelectSuivi + @"
                WHERE (@idMembre = 0 OR e.id_membre = @idMembre)
                  AND (@debut IS NULL OR e.date_emprunt >= @debut)
                  AND (@fin IS NULL OR e.date_emprunt <= @fin) ";

            if (type == "encours")
                sql += " AND e.date_retour_effective IS NULL ";
            else if (type == "retard")
                sql += " AND e.date_retour_effective IS NULL AND e.date_retour_prevue < CAST(GETDATE() AS DATE) ";

            sql += " ORDER BY e.date_emprunt DESC";

            return BaseDonnees.ExecuterSelect(sql,
                BaseDonnees.Parametre("@idMembre", idMembre),
                BaseDonnees.Parametre("@debut", debut?.Date),
                BaseDonnees.Parametre("@fin", fin?.Date));
        }

        // Historique complet d'un membre (F2)
        public DataTable HistoriqueMembre(int idMembre)
        {
            return Rechercher("historique", null, null, idMembre);
        }

        // Emprunts non rendus d'un membre, sous forme d'objets (utilisé par les règles métier)
        public List<Emprunt> ListerEnCoursMembre(int idMembre)
        {
            string sql = @"SELECT * FROM Emprunts
                           WHERE id_membre = @id AND date_retour_effective IS NULL";
            DataTable dt = BaseDonnees.ExecuterSelect(sql, BaseDonnees.Parametre("@id", idMembre));

            List<Emprunt> liste = new List<Emprunt>();
            foreach (DataRow ligne in dt.Rows)
            {
                liste.Add(LigneVersEmprunt(ligne));
            }
            return liste;
        }

        public Emprunt ObtenirParId(int idEmprunt)
        {
            DataTable dt = BaseDonnees.ExecuterSelect("SELECT * FROM Emprunts WHERE id_emprunt = @id",
                BaseDonnees.Parametre("@id", idEmprunt));
            return dt.Rows.Count == 0 ? null : LigneVersEmprunt(dt.Rows[0]);
        }

        // F6 : insertion de l'emprunt + stock - 1, dans une transaction (tout ou rien)
        public bool Enregistrer(Emprunt e)
        {
            using (SqlConnection con = BaseDonnees.ObtenirConnexion())
            {
                con.Open();
                using (SqlTransaction transaction = con.BeginTransaction())
                {
                    try
                    {
                        SqlCommand cmdStock = new SqlCommand(
                            @"UPDATE Livres SET nb_exemplaires = nb_exemplaires - 1
                              WHERE id_livre = @idLivre AND nb_exemplaires > 0", con, transaction);
                        cmdStock.Parameters.Add(BaseDonnees.Parametre("@idLivre", e.IdLivre));

                        if (cmdStock.ExecuteNonQuery() == 0)
                        {
                            // plus d'exemplaire disponible
                            transaction.Rollback();
                            return false;
                        }

                        SqlCommand cmdInsert = new SqlCommand(
                            @"INSERT INTO Emprunts (id_livre, id_membre, date_emprunt, date_retour_prevue)
                              VALUES (@idLivre, @idMembre, @dateEmprunt, @dateRetourPrevue)", con, transaction);
                        cmdInsert.Parameters.Add(BaseDonnees.Parametre("@idLivre", e.IdLivre));
                        cmdInsert.Parameters.Add(BaseDonnees.Parametre("@idMembre", e.IdMembre));
                        cmdInsert.Parameters.Add(BaseDonnees.Parametre("@dateEmprunt", e.DateEmprunt.Date));
                        cmdInsert.Parameters.Add(BaseDonnees.Parametre("@dateRetourPrevue", e.DateRetourPrevue.Date));
                        cmdInsert.ExecuteNonQuery();

                        transaction.Commit();
                        return true;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        // F7 : date de retour effective + stock + 1, dans une transaction
        public void EnregistrerRetour(Emprunt e, DateTime dateRetour)
        {
            using (SqlConnection con = BaseDonnees.ObtenirConnexion())
            {
                con.Open();
                using (SqlTransaction transaction = con.BeginTransaction())
                {
                    try
                    {
                        SqlCommand cmdRetour = new SqlCommand(
                            @"UPDATE Emprunts SET date_retour_effective = @date
                              WHERE id_emprunt = @id AND date_retour_effective IS NULL", con, transaction);
                        cmdRetour.Parameters.Add(BaseDonnees.Parametre("@date", dateRetour.Date));
                        cmdRetour.Parameters.Add(BaseDonnees.Parametre("@id", e.Id));
                        cmdRetour.ExecuteNonQuery();

                        SqlCommand cmdStock = new SqlCommand(
                            "UPDATE Livres SET nb_exemplaires = nb_exemplaires + 1 WHERE id_livre = @idLivre",
                            con, transaction);
                        cmdStock.Parameters.Add(BaseDonnees.Parametre("@idLivre", e.IdLivre));
                        cmdStock.ExecuteNonQuery();

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        private Emprunt LigneVersEmprunt(DataRow ligne)
        {
            Emprunt e = new Emprunt();
            e.Id = Convert.ToInt32(ligne["id_emprunt"]);
            e.IdLivre = Convert.ToInt32(ligne["id_livre"]);
            e.IdMembre = Convert.ToInt32(ligne["id_membre"]);
            e.DateEmprunt = Convert.ToDateTime(ligne["date_emprunt"]);
            e.DateRetourPrevue = Convert.ToDateTime(ligne["date_retour_prevue"]);
            if (ligne["date_retour_effective"] != DBNull.Value)
                e.DateRetourEffective = Convert.ToDateTime(ligne["date_retour_effective"]);
            return e;
        }
    }
}
