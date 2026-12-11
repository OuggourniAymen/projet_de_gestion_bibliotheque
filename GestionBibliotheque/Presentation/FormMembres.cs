using System;
using System.Windows.Forms;

namespace GestionBibliotheque
{
    /// <summary>F2 : gestion des membres (ajouter, modifier, supprimer, rechercher, historique).</summary>
    public partial class FormMembres : Form
    {
        private MembreBLL bll = new MembreBLL();
        private int idSelectionne = 0;     // 0 = aucun membre sélectionné

        public FormMembres()
        {
            InitializeComponent();
            Theme.StyliserGrille(dgvMembres);
            Theme.ActiverEchap(this);
        }

        private void FormMembres_Load(object sender, EventArgs e)
        {
            ChargerMembres();
            ViderChamps();
        }

        private void ChargerMembres()
        {
            try
            {
                dgvMembres.DataSource = bll.Lister(txtRecherche.Text);
                Theme.TitresColonnes(dgvMembres,
                    "id_membre", "N°", "nom", "Nom", "prenom", "Prénom",
                    "email", "Email", "date_inscription", "Inscrit le");
                dgvMembres.Columns["id_membre"].FillWeight = 30;
                dgvMembres.Columns["email"].FillWeight = 170;
            }
            catch (Exception ex)
            {
                Boite.Erreur(ex);
            }
        }

        // Clic sur une ligne : on remplit la fiche
        private void dgvMembres_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow ligne = dgvMembres.Rows[e.RowIndex];
            idSelectionne = Convert.ToInt32(ligne.Cells["id_membre"].Value);
            txtNom.Text = ligne.Cells["nom"].Value.ToString();
            txtPrenom.Text = ligne.Cells["prenom"].Value.ToString();
            txtEmail.Text = ligne.Cells["email"].Value.ToString();
            dtpInscription.Value = Convert.ToDateTime(ligne.Cells["date_inscription"].Value);
        }

        // Construit un objet Membre à partir des champs du formulaire
        private Membre LireFiche()
        {
            Membre m = new Membre();
            m.Id = idSelectionne;
            m.Nom = txtNom.Text;
            m.Prenom = txtPrenom.Text;
            m.Email = txtEmail.Text;
            m.DateInscription = dtpInscription.Value;
            return m;
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            try
            {
                Membre m = LireFiche();
                m.Id = 0;
                bll.Ajouter(m);
                Boite.Info("Membre ajouté avec succès !");
                ChargerMembres();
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
                Boite.Info("Membre modifié avec succès !");
                ChargerMembres();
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
                Boite.Attention("Sélectionnez d'abord un membre dans la liste.");
                return;
            }
            if (!Boite.Confirmer("Voulez-vous vraiment supprimer le membre " + txtNom.Text + " " + txtPrenom.Text + " ?"))
                return;

            try
            {
                bll.Supprimer(idSelectionne);
                Boite.Info("Membre supprimé.");
                ChargerMembres();
                ViderChamps();
            }
            catch (Exception ex)
            {
                Boite.Erreur(ex);
            }
        }

        private void btnHistorique_Click(object sender, EventArgs e)
        {
            if (idSelectionne == 0)
            {
                Boite.Attention("Sélectionnez d'abord un membre dans la liste.");
                return;
            }
            FormHistoriqueMembre form = new FormHistoriqueMembre(idSelectionne, txtNom.Text + " " + txtPrenom.Text);
            form.ShowDialog();
        }

        private void ViderChamps()
        {
            idSelectionne = 0;
            txtNom.Clear();
            txtPrenom.Clear();
            txtEmail.Clear();
            dtpInscription.Value = DateTime.Today;
            dgvMembres.ClearSelection();
            txtNom.Focus();
        }

        private void btnNouveau_Click(object sender, EventArgs e)
        {
            ViderChamps();
        }

        private void txtRecherche_TextChanged(object sender, EventArgs e)
        {
            ChargerMembres();
        }
    }
}
