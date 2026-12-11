using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace GestionBibliotheque
{
    /// <summary>F5 : gestion des livres + recherche multicritère + filtre « disponibles uniquement ».</summary>
    public partial class FormLivres : Form
    {
        private LivreBLL bll = new LivreBLL();
        private int idSelectionne = 0;

        public FormLivres()
        {
            InitializeComponent();
            Theme.StyliserGrille(dgvLivres);
            Theme.ActiverEchap(this);
            numAnnee.Maximum = DateTime.Today.Year;   // pas d'année dans le futur
        }

        private void FormLivres_Load(object sender, EventArgs e)
        {
            try
            {
                AuteurBLL auteurBll = new AuteurBLL();
                CategorieBLL categorieBll = new CategorieBLL();

                // Listes de la fiche
                RemplirListe(cmbAuteur, auteurBll.ListerPourListe(), "nom_complet", "id_auteur", null);
                RemplirListe(cmbCategorie, categorieBll.ListerPourListe(), "libelle", "id_categorie", null);

                // Listes de recherche, avec une première ligne "(Tous)"
                RemplirListe(cmbRechAuteur, auteurBll.ListerPourListe(), "nom_complet", "id_auteur", "(Tous)");
                RemplirListe(cmbRechCategorie, categorieBll.ListerPourListe(), "libelle", "id_categorie", "(Toutes)");

                ChargerLivres();
                ViderChamps();
            }
            catch (Exception ex)
            {
                Boite.Erreur(ex);
            }
        }

        // Remplit un ComboBox à partir d'un DataTable ; texteTous ajoute une ligne d'id 0 au début
        private void RemplirListe(ComboBox cmb, DataTable dt, string colonneTexte, string colonneId, string texteTous)
        {
            if (texteTous != null)
            {
                DataRow ligne = dt.NewRow();
                ligne[colonneId] = 0;
                ligne[colonneTexte] = texteTous;
                dt.Rows.InsertAt(ligne, 0);
            }
            cmb.DisplayMember = colonneTexte;
            cmb.ValueMember = colonneId;
            cmb.DataSource = dt;
        }

        private int IdChoisi(ComboBox cmb)
        {
            // TryParse : pendant le remplissage de la liste, SelectedValue peut ne pas encore être un nombre
            int id;
            return int.TryParse(Convert.ToString(cmb.SelectedValue), out id) ? id : 0;
        }

        private void ChargerLivres()
        {
            try
            {
                // Contrôle du format de l'année saisie
                int? annee = null;
                if (txtRechAnnee.Text.Trim() != "")
                {
                    int valeur;
                    if (!int.TryParse(txtRechAnnee.Text.Trim(), out valeur))
                    {
                        Boite.Attention("L'année de recherche doit être un nombre (exemple : 1949).");
                        return;
                    }
                    annee = valeur;
                }

                dgvLivres.DataSource = bll.Rechercher(txtRechTitre.Text, IdChoisi(cmbRechAuteur),
                                                      IdChoisi(cmbRechCategorie), annee, chkDisponibles.Checked);
                Theme.TitresColonnes(dgvLivres,
                    "id_livre", "N°", "titre", "Titre", "id_auteur", "", "auteur", "Auteur",
                    "id_categorie", "", "categorie", "Catégorie", "annee_publication", "Année",
                    "prix", "Prix (DH)", "nb_exemplaires", "Dispo.");
                dgvLivres.Columns["id_livre"].FillWeight = 35;
                dgvLivres.Columns["titre"].FillWeight = 220;
                dgvLivres.Columns["annee_publication"].FillWeight = 50;
                dgvLivres.Columns["nb_exemplaires"].FillWeight = 50;
                dgvLivres.Columns["prix"].DefaultCellStyle.Format = "N2";
            }
            catch (Exception ex)
            {
                Boite.Erreur(ex);
            }
        }

        private void btnReinitialiser_Click(object sender, EventArgs e)
        {
            txtRechTitre.Clear();
            txtRechAnnee.Clear();
            cmbRechAuteur.SelectedIndex = 0;
            cmbRechCategorie.SelectedIndex = 0;
            chkDisponibles.Checked = false;
            ChargerLivres();
        }

        private void dgvLivres_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow ligne = dgvLivres.Rows[e.RowIndex];
            idSelectionne = Convert.ToInt32(ligne.Cells["id_livre"].Value);
            txtTitre.Text = ligne.Cells["titre"].Value.ToString();
            cmbAuteur.SelectedValue = Convert.ToInt32(ligne.Cells["id_auteur"].Value);
            cmbCategorie.SelectedValue = Convert.ToInt32(ligne.Cells["id_categorie"].Value);

            object annee = ligne.Cells["annee_publication"].Value;
            numAnnee.Value = annee == DBNull.Value ? 0 : Convert.ToInt32(annee);
            numPrix.Value = Convert.ToDecimal(ligne.Cells["prix"].Value);
            numExemplaires.Value = Convert.ToInt32(ligne.Cells["nb_exemplaires"].Value);
        }

        private Livre LireFiche()
        {
            Livre l = new Livre();
            l.Id = idSelectionne;
            l.Titre = txtTitre.Text;
            l.IdAuteur = IdChoisi(cmbAuteur);
            l.IdCategorie = IdChoisi(cmbCategorie);
            l.AnneePublication = numAnnee.Value == 0 ? (int?)null : (int)numAnnee.Value;
            l.Prix = numPrix.Value;
            l.NbExemplaires = (int)numExemplaires.Value;
            return l;
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            try
            {
                Livre l = LireFiche();
                l.Id = 0;
                bll.Ajouter(l);
                Boite.Info("Livre ajouté avec succès !");
                ChargerLivres();
                ViderChamps();
            }
            catch (Exception ex)
            {
                Boite.Erreur(ex);
            }
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            try
            {
                bll.Modifier(LireFiche());
                Boite.Info("Livre modifié avec succès !");
                ChargerLivres();
                ViderChamps();
            }
            catch (Exception ex)
            {
                Boite.Erreur(ex);
            }
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            if (idSelectionne == 0)
            {
                Boite.Attention("Sélectionnez d'abord un livre dans la liste.");
                return;
            }
            if (!Boite.Confirmer("Voulez-vous vraiment supprimer le livre « " + txtTitre.Text + " » ?"))
                return;

            try
            {
                bll.Supprimer(idSelectionne);
                Boite.Info("Livre supprimé.");
                ChargerLivres();
                ViderChamps();
            }
            catch (Exception ex)
            {
                Boite.Erreur(ex);
            }
        }

        private void ViderChamps()
        {
            idSelectionne = 0;
            txtTitre.Clear();
            cmbAuteur.SelectedIndex = -1;
            cmbCategorie.SelectedIndex = -1;
            numAnnee.Value = 0;
            numPrix.Value = 0;
            numExemplaires.Value = 1;
            dgvLivres.ClearSelection();
            txtTitre.Focus();
        }

        private void btnNouveau_Click(object sender, EventArgs e)
        {
            ViderChamps();
        }

        private void btnRechercher_Click(object sender, EventArgs e)
        {
            ChargerLivres();
        }

        private void chkDisponibles_CheckedChanged(object sender, EventArgs e)
        {
            ChargerLivres();
        }
    }
}
