using System;
using System.Windows.Forms;

namespace GestionBibliotheque
{
    /// <summary>F3 : gestion des auteurs + nombre de livres par auteur.</summary>
    public partial class FormAuteurs : Form
    {
        private AuteurBLL bll = new AuteurBLL();
        private int idSelectionne = 0;

        public FormAuteurs()
        {
            InitializeComponent();
            Theme.StyliserGrille(dgvAuteurs);
            Theme.ActiverEchap(this);
        }

        private void ChargerAuteurs()
        {
            try
            {
                dgvAuteurs.DataSource = bll.Lister();
                Theme.TitresColonnes(dgvAuteurs,
                    "id_auteur", "N°", "nom", "Nom", "prenom", "Prénom",
                    "nationalite", "Nationalité", "nb_livres", "Nombre de livres");
                dgvAuteurs.Columns["id_auteur"].FillWeight = 35;
            }
            catch (Exception ex)
            {
                Boite.Erreur(ex);
            }
        }

        private void dgvAuteurs_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow ligne = dgvAuteurs.Rows[e.RowIndex];
            idSelectionne = Convert.ToInt32(ligne.Cells["id_auteur"].Value);
            txtNom.Text = ligne.Cells["nom"].Value.ToString();
            txtPrenom.Text = ligne.Cells["prenom"].Value.ToString();
            cmbNationalite.Text = ligne.Cells["nationalite"].Value.ToString();
        }

        private Auteur LireFiche()
        {
            Auteur a = new Auteur();
            a.Id = idSelectionne;
            a.Nom = txtNom.Text;
            a.Prenom = txtPrenom.Text;
            a.Nationalite = cmbNationalite.Text;
            return a;
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            try
            {
                Auteur a = LireFiche();
                a.Id = 0;
                bll.Ajouter(a);
                Boite.Info("Auteur ajouté avec succès !");
                ChargerAuteurs();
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
                Boite.Info("Auteur modifié avec succès !");
                ChargerAuteurs();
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
                Boite.Attention("Sélectionnez d'abord un auteur dans la liste.");
                return;
            }
            if (!Boite.Confirmer("Voulez-vous vraiment supprimer l'auteur " + txtNom.Text + " " + txtPrenom.Text + " ?"))
                return;

            try
            {
                bll.Supprimer(idSelectionne);
                Boite.Info("Auteur supprimé.");
                ChargerAuteurs();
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
            txtNom.Clear();
            txtPrenom.Clear();
            cmbNationalite.SelectedIndex = -1;
            cmbNationalite.Text = "";
            dgvAuteurs.ClearSelection();
            txtNom.Focus();
        }

        private void btnNouveau_Click(object sender, EventArgs e)
        {
            ViderChamps();
        }

        private void FormAuteurs_Load(object sender, EventArgs e)
        {
            ChargerAuteurs();
            ViderChamps();
        }
    }
}
