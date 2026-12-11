using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace GestionBibliotheque
{
    /// <summary>F6 : enregistrement d'un emprunt (le stock du livre diminue de 1).</summary>
    public partial class FormNouvelEmprunt : Form
    {
        private EmpruntBLL bll = new EmpruntBLL();

        public FormNouvelEmprunt()
        {
            InitializeComponent();

            // Rappel des règles (les valeurs viennent de Parametres.cs)
            lblRegles.Text =
                "•  Un livre ne peut être emprunté que s'il reste au moins un exemplaire en rayon.\n\n" +
                "•  Un membre peut avoir au maximum " + Parametres.MaxEmpruntsEnCours + " emprunts en cours.\n\n" +
                "•  Un membre qui a un emprunt en retard doit d'abord rendre le livre.\n\n" +
                "•  La durée d'un emprunt est de " + Parametres.DureeEmpruntJours + " jours : la date de retour " +
                "prévue se calcule toute seule quand vous changez la date d'emprunt.\n\n" +
                "•  Le stock du livre diminue de 1 à l'enregistrement.";
        }

        private void FormNouvelEmprunt_Load(object sender, EventArgs e)
        {
            try
            {
                DataTable membres = new MembreBLL().ListerPourListe();
                DataRow ligne = membres.NewRow();
                ligne["id_membre"] = 0;
                ligne["nom_complet"] = "(Choisir un membre)";
                membres.Rows.InsertAt(ligne, 0);
                cmbMembre.DisplayMember = "nom_complet";
                cmbMembre.ValueMember = "id_membre";
                cmbMembre.DataSource = membres;

                ChargerLivres();

                dtpEmprunt.Value = DateTime.Today;
                dtpRetourPrevue.Value = bll.CalculerDateRetourPrevue(DateTime.Today);
            }
            catch (Exception ex)
            {
                Boite.Erreur(ex);
            }
        }

        private void ChargerLivres()
        {
            DataTable livres = new LivreBLL().ListerDisponibles();
            DataRow ligne = livres.NewRow();
            ligne["id_livre"] = 0;
            ligne["libelle"] = "(Choisir un livre)";
            livres.Rows.InsertAt(ligne, 0);
            cmbLivre.DisplayMember = "libelle";
            cmbLivre.ValueMember = "id_livre";
            cmbLivre.DataSource = livres;
        }

        // Règle 4 : la date de retour prévue suit automatiquement la date d'emprunt (+14 jours)
        private void dtpEmprunt_ValueChanged(object sender, EventArgs e)
        {
            dtpRetourPrevue.Value = bll.CalculerDateRetourPrevue(dtpEmprunt.Value);
        }

        // Affiche la situation du membre choisi (emprunts en cours, retards)
        private void cmbMembre_SelectedIndexChanged(object sender, EventArgs e)
        {
            int idMembre = IdChoisi(cmbMembre);
            if (idMembre == 0)
            {
                lblSituation.Visible = false;
                return;
            }
            try
            {
                lblSituation.Text = bll.SituationMembre(idMembre);
                Color couleur = lblSituation.Text.Contains("retard") ? Theme.Danger : Theme.Succes;
                lblSituation.ForeColor = couleur;
                lblSituation.BackColor = Theme.Eclaircir(couleur, 0.88f);
                lblSituation.Visible = true;
            }
            catch (Exception ex)
            {
                Boite.Erreur(ex);
            }
        }

        private int IdChoisi(ComboBox cmb)
        {
            // TryParse : pendant le remplissage de la liste, SelectedValue peut ne pas encore être un nombre
            int id;
            return int.TryParse(Convert.ToString(cmb.SelectedValue), out id) ? id : 0;
        }

        private void btnEnregistrer_Click(object sender, EventArgs e)
        {
            try
            {
                bll.Enregistrer(IdChoisi(cmbMembre), IdChoisi(cmbLivre), dtpEmprunt.Value, dtpRetourPrevue.Value);
                Boite.Info("Emprunt enregistré !\nRetour prévu le " + dtpRetourPrevue.Value.ToString("dd/MM/yyyy") + ".");

                // Le stock a changé : on recharge la liste des livres et la situation du membre
                ChargerLivres();
                cmbMembre_SelectedIndexChanged(null, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                Boite.Erreur(ex);
            }
        }

        private void btnFermer_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
