using System;
using System.Windows.Forms;

namespace GestionBibliotheque
{
    /// <summary>
    /// Formulaire principal : barre latérale + menu + chiffres clés + tuiles.
    /// Comme dans le TP, chaque bouton (ou menu) ouvre un autre formulaire.
    /// </summary>
    public partial class FormAccueil : Form
    {
        public bool Deconnecte = false;     // lu par FormConnexion après fermeture

        public FormAccueil(string login)
        {
            InitializeComponent();

            // Textes qui dépendent de l'utilisateur et de la date du jour
            lblBonjour.Text = "Bonjour, " + login;
            string date = DateTime.Today.ToString("dddd d MMMM yyyy");
            lblDate.Text = char.ToUpper(date[0]) + date.Substring(1) + "  ·  Bienvenue dans votre espace de gestion";
            lblUtilisateur.Text = "Connecté : " + login;

            Theme.StyliserMenu(menuPrincipal);
        }

        private void FormAccueil_Load(object sender, EventArgs e)
        {
            ActualiserChiffres();
        }

        private void ActualiserChiffres()
        {
            try
            {
                StatistiqueBLL stats = new StatistiqueBLL();
                carteLivres.Valeur = stats.NombreLivres().ToString();
                carteMembres.Valeur = stats.NombreMembres().ToString();
                carteEnCours.Valeur = stats.NombreEmpruntsEnCours().ToString();
                carteRetards.Valeur = stats.NombreEmpruntsEnRetard().ToString();
            }
            catch (Exception ex)
            {
                Boite.Erreur(ex);
            }
        }

        // Ouvre un formulaire en fenêtre modale puis met à jour les chiffres
        private void Ouvrir(Form formulaire)
        {
            formulaire.ShowDialog();
            ActualiserChiffres();
        }

        private void OuvrirTableauBord(object sender, EventArgs e) { Ouvrir(new FormTableauBord()); }
        private void OuvrirMembres(object sender, EventArgs e) { Ouvrir(new FormMembres()); }
        private void OuvrirAuteurs(object sender, EventArgs e) { Ouvrir(new FormAuteurs()); }
        private void OuvrirCategories(object sender, EventArgs e) { Ouvrir(new FormCategories()); }
        private void OuvrirLivres(object sender, EventArgs e) { Ouvrir(new FormLivres()); }
        private void OuvrirNouvelEmprunt(object sender, EventArgs e) { Ouvrir(new FormNouvelEmprunt()); }
        private void OuvrirRetour(object sender, EventArgs e) { Ouvrir(new FormRetour()); }
        private void OuvrirSuivi(object sender, EventArgs e) { Ouvrir(new FormSuiviEmprunts()); }

        private void Deconnexion(object sender, EventArgs e)
        {
            if (Boite.Confirmer("Voulez-vous vous déconnecter ?"))
            {
                Deconnecte = true;
                Close();
            }
        }

        private void Quitter(object sender, EventArgs e)
        {
            Close();
        }
    }
}
