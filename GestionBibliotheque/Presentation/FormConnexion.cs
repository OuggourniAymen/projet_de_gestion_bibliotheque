using System;
using System.Windows.Forms;

namespace GestionBibliotheque
{
    /// <summary>F1 : écran de connexion du bibliothécaire.</summary>
    public partial class FormConnexion : Form
    {
        private int nbEchecs = 0;

        public FormConnexion()
        {
            InitializeComponent();
        }

        private void chkAfficher_CheckedChanged(object sender, EventArgs e)
        {
            txtMotDePasse.UseSystemPasswordChar = !chkAfficher.Checked;
        }

        private void btnConnexion_Click(object sender, EventArgs e)
        {
            try
            {
                UtilisateurBLL bll = new UtilisateurBLL();
                string login = txtLogin.Text.Trim();

                if (bll.Authentifier(login, txtMotDePasse.Text))
                {
                    nbEchecs = 0;
                    txtMotDePasse.Clear();

                    // Même principe que le TP : on cache la connexion et on ouvre l'accueil
                    this.Hide();
                    FormAccueil accueil = new FormAccueil(login);
                    accueil.ShowDialog();

                    if (accueil.Deconnecte)
                    {
                        this.Show();          // retour à l'écran de connexion
                        txtMotDePasse.Focus();
                    }
                    else
                    {
                        this.Close();         // "Quitter" : fin de l'application
                    }
                }
                else
                {
                    nbEchecs++;
                    if (nbEchecs >= 3)
                    {
                        Boite.Attention("Trop de tentatives incorrectes. L'application va se fermer.");
                        Close();
                        return;
                    }
                    Boite.Attention("Identifiant ou mot de passe incorrect.\nTentative " + nbEchecs + " sur 3.");
                    txtMotDePasse.Clear();
                    txtMotDePasse.Focus();
                }
            }
            catch (Exception ex)
            {
                Boite.Erreur(ex);
            }
        }
    }
}
