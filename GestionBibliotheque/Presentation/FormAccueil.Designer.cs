namespace GestionBibliotheque
{
    partial class FormAccueil
    {
        /// <summary>
        /// Variable nécessaire au concepteur.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Nettoyage des ressources utilisées.
        /// </summary>
        /// <param name="disposing">true si les ressources managées doivent être supprimées ; sinon, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur Windows Form

        /// <summary>
        /// Méthode requise pour la prise en charge du concepteur - ne modifiez pas
        /// le contenu de cette méthode avec l'éditeur de code.
        /// </summary>
        private void InitializeComponent()
        {
            this.tlpPrincipal = new System.Windows.Forms.TableLayoutPanel();
            this.lblBonjour = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();
            this.tlpChiffres = new System.Windows.Forms.TableLayoutPanel();
            this.carteLivres = new GestionBibliotheque.CarteChiffre();
            this.carteMembres = new GestionBibliotheque.CarteChiffre();
            this.carteEnCours = new GestionBibliotheque.CarteChiffre();
            this.carteRetards = new GestionBibliotheque.CarteChiffre();
            this.lblAcces = new System.Windows.Forms.Label();
            this.tlpTuiles = new System.Windows.Forms.TableLayoutPanel();
            this.tuileTableauBord = new GestionBibliotheque.Tuile();
            this.tuileMembres = new GestionBibliotheque.Tuile();
            this.tuileAuteurs = new GestionBibliotheque.Tuile();
            this.tuileCategories = new GestionBibliotheque.Tuile();
            this.tuileLivres = new GestionBibliotheque.Tuile();
            this.tuileNouvelEmprunt = new GestionBibliotheque.Tuile();
            this.tuileRetour = new GestionBibliotheque.Tuile();
            this.tuileSuivi = new GestionBibliotheque.Tuile();
            this.lblPied = new System.Windows.Forms.Label();
            this.pnlBarre = new System.Windows.Forms.Panel();
            this.btnMenuSuivi = new GestionBibliotheque.BoutonMenu();
            this.btnMenuRetour = new GestionBibliotheque.BoutonMenu();
            this.btnMenuNouvelEmprunt = new GestionBibliotheque.BoutonMenu();
            this.btnMenuLivres = new GestionBibliotheque.BoutonMenu();
            this.btnMenuCategories = new GestionBibliotheque.BoutonMenu();
            this.btnMenuAuteurs = new GestionBibliotheque.BoutonMenu();
            this.btnMenuMembres = new GestionBibliotheque.BoutonMenu();
            this.btnMenuTableauBord = new GestionBibliotheque.BoutonMenu();
            this.lblNavigation = new System.Windows.Forms.Label();
            this.pnlLogo = new GestionBibliotheque.PanneauLogo();
            this.lblUtilisateur = new System.Windows.Forms.Label();
            this.btnDeconnexion = new GestionBibliotheque.BoutonMenu();
            this.menuPrincipal = new System.Windows.Forms.MenuStrip();
            this.mnuFichier = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTableauBord = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSeparateur = new System.Windows.Forms.ToolStripSeparator();
            this.mnuDeconnexion = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQuitter = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuGestion = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuMembres = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuAuteurs = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuCategories = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuLivres = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuEmprunts = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuNouvelEmprunt = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuRetour = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSuivi = new System.Windows.Forms.ToolStripMenuItem();
            this.tlpPrincipal.SuspendLayout();
            this.tlpChiffres.SuspendLayout();
            this.tlpTuiles.SuspendLayout();
            this.pnlBarre.SuspendLayout();
            this.menuPrincipal.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlpPrincipal
            // 
            this.tlpPrincipal.ColumnCount = 1;
            this.tlpPrincipal.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpPrincipal.Controls.Add(this.lblBonjour, 0, 0);
            this.tlpPrincipal.Controls.Add(this.lblDate, 0, 1);
            this.tlpPrincipal.Controls.Add(this.tlpChiffres, 0, 2);
            this.tlpPrincipal.Controls.Add(this.lblAcces, 0, 3);
            this.tlpPrincipal.Controls.Add(this.tlpTuiles, 0, 4);
            this.tlpPrincipal.Controls.Add(this.lblPied, 0, 5);
            this.tlpPrincipal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpPrincipal.Name = "tlpPrincipal";
            this.tlpPrincipal.Padding = new System.Windows.Forms.Padding(28, 20, 28, 16);
            this.tlpPrincipal.TabIndex = 0;
            this.tlpPrincipal.RowCount = 6;
            this.tlpPrincipal.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpPrincipal.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpPrincipal.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.tlpPrincipal.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpPrincipal.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpPrincipal.RowStyles.Add(new System.Windows.Forms.RowStyle());
            // 
            // lblBonjour
            // 
            this.lblBonjour.AutoSize = true;
            this.lblBonjour.Font = new System.Drawing.Font("Segoe UI Semibold", 20F);
            this.lblBonjour.ForeColor = System.Drawing.Color.FromArgb((int)(((byte)(28))), (int)(((byte)(35))), (int)(((byte)(51))));
            this.lblBonjour.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.lblBonjour.Name = "lblBonjour";
            this.lblBonjour.TabIndex = 0;
            this.lblBonjour.Text = "Bonjour";
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblDate.ForeColor = System.Drawing.Color.FromArgb((int)(((byte)(105))), (int)(((byte)(114))), (int)(((byte)(133))));
            this.lblDate.Margin = new System.Windows.Forms.Padding(10, 2, 0, 12);
            this.lblDate.Name = "lblDate";
            this.lblDate.TabIndex = 1;
            this.lblDate.Text = "Bienvenue dans votre espace de gestion";
            // 
            // tlpChiffres
            // 
            this.tlpChiffres.ColumnCount = 4;
            this.tlpChiffres.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpChiffres.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpChiffres.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpChiffres.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpChiffres.Controls.Add(this.carteLivres, 0, 0);
            this.tlpChiffres.Controls.Add(this.carteMembres, 1, 0);
            this.tlpChiffres.Controls.Add(this.carteEnCours, 2, 0);
            this.tlpChiffres.Controls.Add(this.carteRetards, 3, 0);
            this.tlpChiffres.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpChiffres.Margin = new System.Windows.Forms.Padding(0);
            this.tlpChiffres.Name = "tlpChiffres";
            this.tlpChiffres.TabIndex = 2;
            this.tlpChiffres.RowCount = 1;
            this.tlpChiffres.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            // 
            // carteLivres
            // 
            this.carteLivres.Couleur = System.Drawing.Color.FromArgb((int)(((byte)(37))), (int)(((byte)(72))), (int)(((byte)(140))));
            this.carteLivres.Dock = System.Windows.Forms.DockStyle.Fill;
            this.carteLivres.Icone = "\uE8F1";
            this.carteLivres.Legende = "Livres au catalogue";
            this.carteLivres.Margin = new System.Windows.Forms.Padding(8);
            this.carteLivres.Name = "carteLivres";
            this.carteLivres.TabIndex = 0;
            // 
            // carteMembres
            // 
            this.carteMembres.Couleur = System.Drawing.Color.FromArgb((int)(((byte)(0))), (int)(((byte)(128))), (int)(((byte)(140))));
            this.carteMembres.Dock = System.Windows.Forms.DockStyle.Fill;
            this.carteMembres.Icone = "\uE716";
            this.carteMembres.Legende = "Membres inscrits";
            this.carteMembres.Margin = new System.Windows.Forms.Padding(8);
            this.carteMembres.Name = "carteMembres";
            this.carteMembres.TabIndex = 1;
            // 
            // carteEnCours
            // 
            this.carteEnCours.Couleur = System.Drawing.Color.FromArgb((int)(((byte)(200))), (int)(((byte)(155))), (int)(((byte)(60))));
            this.carteEnCours.Dock = System.Windows.Forms.DockStyle.Fill;
            this.carteEnCours.Icone = "\uE736";
            this.carteEnCours.Legende = "Emprunts en cours";
            this.carteEnCours.Margin = new System.Windows.Forms.Padding(8);
            this.carteEnCours.Name = "carteEnCours";
            this.carteEnCours.TabIndex = 2;
            // 
            // carteRetards
            // 
            this.carteRetards.Couleur = System.Drawing.Color.FromArgb((int)(((byte)(185))), (int)(((byte)(40))), (int)(((byte)(50))));
            this.carteRetards.Dock = System.Windows.Forms.DockStyle.Fill;
            this.carteRetards.Icone = "\uE7BA";
            this.carteRetards.Legende = "Emprunts en retard";
            this.carteRetards.Margin = new System.Windows.Forms.Padding(8);
            this.carteRetards.Name = "carteRetards";
            this.carteRetards.TabIndex = 3;
            // 
            // lblAcces
            // 
            this.lblAcces.AutoSize = true;
            this.lblAcces.Font = new System.Drawing.Font("Segoe UI Semibold", 11.5F);
            this.lblAcces.ForeColor = System.Drawing.Color.FromArgb((int)(((byte)(28))), (int)(((byte)(35))), (int)(((byte)(51))));
            this.lblAcces.Margin = new System.Windows.Forms.Padding(8, 16, 0, 4);
            this.lblAcces.Name = "lblAcces";
            this.lblAcces.TabIndex = 3;
            this.lblAcces.Text = "Accès rapide";
            // 
            // tlpTuiles
            // 
            this.tlpTuiles.ColumnCount = 4;
            this.tlpTuiles.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpTuiles.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpTuiles.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpTuiles.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpTuiles.Controls.Add(this.tuileTableauBord, 0, 0);
            this.tlpTuiles.Controls.Add(this.tuileMembres, 1, 0);
            this.tlpTuiles.Controls.Add(this.tuileAuteurs, 2, 0);
            this.tlpTuiles.Controls.Add(this.tuileCategories, 3, 0);
            this.tlpTuiles.Controls.Add(this.tuileLivres, 0, 1);
            this.tlpTuiles.Controls.Add(this.tuileNouvelEmprunt, 1, 1);
            this.tlpTuiles.Controls.Add(this.tuileRetour, 2, 1);
            this.tlpTuiles.Controls.Add(this.tuileSuivi, 3, 1);
            this.tlpTuiles.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpTuiles.Margin = new System.Windows.Forms.Padding(0);
            this.tlpTuiles.Name = "tlpTuiles";
            this.tlpTuiles.TabIndex = 4;
            this.tlpTuiles.RowCount = 2;
            this.tlpTuiles.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpTuiles.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            // 
            // tuileTableauBord
            // 
            this.tuileTableauBord.Couleur = System.Drawing.Color.FromArgb((int)(((byte)(200))), (int)(((byte)(155))), (int)(((byte)(60))));
            this.tuileTableauBord.Description = "Chiffres clés, top 5 et graphique par catégorie";
            this.tuileTableauBord.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tuileTableauBord.Icone = "\uE9D2";
            this.tuileTableauBord.Margin = new System.Windows.Forms.Padding(8);
            this.tuileTableauBord.Name = "tuileTableauBord";
            this.tuileTableauBord.TabIndex = 0;
            this.tuileTableauBord.Titre = "Tableau de bord";
            this.tuileTableauBord.Click += new System.EventHandler(this.OuvrirTableauBord);
            // 
            // tuileMembres
            // 
            this.tuileMembres.Couleur = System.Drawing.Color.FromArgb((int)(((byte)(0))), (int)(((byte)(128))), (int)(((byte)(140))));
            this.tuileMembres.Description = "Inscrire, rechercher et consulter l'historique";
            this.tuileMembres.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tuileMembres.Icone = "\uE716";
            this.tuileMembres.Margin = new System.Windows.Forms.Padding(8);
            this.tuileMembres.Name = "tuileMembres";
            this.tuileMembres.TabIndex = 1;
            this.tuileMembres.Titre = "Membres";
            this.tuileMembres.Click += new System.EventHandler(this.OuvrirMembres);
            // 
            // tuileAuteurs
            // 
            this.tuileAuteurs.Couleur = System.Drawing.Color.FromArgb((int)(((byte)(105))), (int)(((byte)(70))), (int)(((byte)(160))));
            this.tuileAuteurs.Description = "Gérer les auteurs et leur nombre de livres";
            this.tuileAuteurs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tuileAuteurs.Icone = "\uE70F";
            this.tuileAuteurs.Margin = new System.Windows.Forms.Padding(8);
            this.tuileAuteurs.Name = "tuileAuteurs";
            this.tuileAuteurs.TabIndex = 2;
            this.tuileAuteurs.Titre = "Auteurs";
            this.tuileAuteurs.Click += new System.EventHandler(this.OuvrirAuteurs);
            // 
            // tuileCategories
            // 
            this.tuileCategories.Couleur = System.Drawing.Color.FromArgb((int)(((byte)(105))), (int)(((byte)(70))), (int)(((byte)(160))));
            this.tuileCategories.Description = "Classer les ouvrages par rayon";
            this.tuileCategories.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tuileCategories.Icone = "\uE8EC";
            this.tuileCategories.Margin = new System.Windows.Forms.Padding(8);
            this.tuileCategories.Name = "tuileCategories";
            this.tuileCategories.TabIndex = 3;
            this.tuileCategories.Titre = "Catégories";
            this.tuileCategories.Click += new System.EventHandler(this.OuvrirCategories);
            // 
            // tuileLivres
            // 
            this.tuileLivres.Couleur = System.Drawing.Color.FromArgb((int)(((byte)(37))), (int)(((byte)(72))), (int)(((byte)(140))));
            this.tuileLivres.Description = "Catalogue et recherche multicritère";
            this.tuileLivres.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tuileLivres.Icone = "\uE8F1";
            this.tuileLivres.Margin = new System.Windows.Forms.Padding(8);
            this.tuileLivres.Name = "tuileLivres";
            this.tuileLivres.TabIndex = 4;
            this.tuileLivres.Titre = "Livres";
            this.tuileLivres.Click += new System.EventHandler(this.OuvrirLivres);
            // 
            // tuileNouvelEmprunt
            // 
            this.tuileNouvelEmprunt.Couleur = System.Drawing.Color.FromArgb((int)(((byte)(30))), (int)(((byte)(125))), (int)(((byte)(80))));
            this.tuileNouvelEmprunt.Description = "Prêter un livre à un membre";
            this.tuileNouvelEmprunt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tuileNouvelEmprunt.Icone = "\uE736";
            this.tuileNouvelEmprunt.Margin = new System.Windows.Forms.Padding(8);
            this.tuileNouvelEmprunt.Name = "tuileNouvelEmprunt";
            this.tuileNouvelEmprunt.TabIndex = 5;
            this.tuileNouvelEmprunt.Titre = "Nouvel emprunt";
            this.tuileNouvelEmprunt.Click += new System.EventHandler(this.OuvrirNouvelEmprunt);
            // 
            // tuileRetour
            // 
            this.tuileRetour.Couleur = System.Drawing.Color.FromArgb((int)(((byte)(30))), (int)(((byte)(125))), (int)(((byte)(80))));
            this.tuileRetour.Description = "Enregistrer le retour d'un livre";
            this.tuileRetour.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tuileRetour.Icone = "\uE7A7";
            this.tuileRetour.Margin = new System.Windows.Forms.Padding(8);
            this.tuileRetour.Name = "tuileRetour";
            this.tuileRetour.TabIndex = 6;
            this.tuileRetour.Titre = "Retour";
            this.tuileRetour.Click += new System.EventHandler(this.OuvrirRetour);
            // 
            // tuileSuivi
            // 
            this.tuileSuivi.Couleur = System.Drawing.Color.FromArgb((int)(((byte)(185))), (int)(((byte)(40))), (int)(((byte)(50))));
            this.tuileSuivi.Description = "Retards, historique et export CSV";
            this.tuileSuivi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tuileSuivi.Icone = "\uE81C";
            this.tuileSuivi.Margin = new System.Windows.Forms.Padding(8);
            this.tuileSuivi.Name = "tuileSuivi";
            this.tuileSuivi.TabIndex = 7;
            this.tuileSuivi.Titre = "Suivi & export";
            this.tuileSuivi.Click += new System.EventHandler(this.OuvrirSuivi);
            // 
            // lblPied
            // 
            this.lblPied.AutoSize = true;
            this.lblPied.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblPied.ForeColor = System.Drawing.Color.FromArgb((int)(((byte)(105))), (int)(((byte)(114))), (int)(((byte)(133))));
            this.lblPied.Margin = new System.Windows.Forms.Padding(8, 8, 0, 0);
            this.lblPied.Name = "lblPied";
            this.lblPied.TabIndex = 5;
            this.lblPied.Text = "ENSA Tétouan · Génie Informatique 2 · Projet C# 2026-2027";
            // 
            // pnlBarre
            // 
            this.pnlBarre.Controls.Add(this.btnMenuSuivi);
            this.pnlBarre.Controls.Add(this.btnMenuRetour);
            this.pnlBarre.Controls.Add(this.btnMenuNouvelEmprunt);
            this.pnlBarre.Controls.Add(this.btnMenuLivres);
            this.pnlBarre.Controls.Add(this.btnMenuCategories);
            this.pnlBarre.Controls.Add(this.btnMenuAuteurs);
            this.pnlBarre.Controls.Add(this.btnMenuMembres);
            this.pnlBarre.Controls.Add(this.btnMenuTableauBord);
            this.pnlBarre.Controls.Add(this.lblNavigation);
            this.pnlBarre.Controls.Add(this.pnlLogo);
            this.pnlBarre.Controls.Add(this.lblUtilisateur);
            this.pnlBarre.Controls.Add(this.btnDeconnexion);
            this.pnlBarre.BackColor = System.Drawing.Color.FromArgb((int)(((byte)(20))), (int)(((byte)(33))), (int)(((byte)(61))));
            this.pnlBarre.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlBarre.Name = "pnlBarre";
            this.pnlBarre.Size = new System.Drawing.Size(250, 700);
            this.pnlBarre.TabIndex = 1;
            // 
            // btnMenuSuivi
            // 
            this.btnMenuSuivi.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnMenuSuivi.Icone = "\uE81C";
            this.btnMenuSuivi.Name = "btnMenuSuivi";
            this.btnMenuSuivi.Size = new System.Drawing.Size(250, 44);
            this.btnMenuSuivi.TabIndex = 0;
            this.btnMenuSuivi.Text = "Suivi & export";
            this.btnMenuSuivi.Click += new System.EventHandler(this.OuvrirSuivi);
            // 
            // btnMenuRetour
            // 
            this.btnMenuRetour.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnMenuRetour.Icone = "\uE7A7";
            this.btnMenuRetour.Name = "btnMenuRetour";
            this.btnMenuRetour.Size = new System.Drawing.Size(250, 44);
            this.btnMenuRetour.TabIndex = 1;
            this.btnMenuRetour.Text = "Retour";
            this.btnMenuRetour.Click += new System.EventHandler(this.OuvrirRetour);
            // 
            // btnMenuNouvelEmprunt
            // 
            this.btnMenuNouvelEmprunt.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnMenuNouvelEmprunt.Icone = "\uE736";
            this.btnMenuNouvelEmprunt.Name = "btnMenuNouvelEmprunt";
            this.btnMenuNouvelEmprunt.Size = new System.Drawing.Size(250, 44);
            this.btnMenuNouvelEmprunt.TabIndex = 2;
            this.btnMenuNouvelEmprunt.Text = "Nouvel emprunt";
            this.btnMenuNouvelEmprunt.Click += new System.EventHandler(this.OuvrirNouvelEmprunt);
            // 
            // btnMenuLivres
            // 
            this.btnMenuLivres.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnMenuLivres.Icone = "\uE8F1";
            this.btnMenuLivres.Name = "btnMenuLivres";
            this.btnMenuLivres.Size = new System.Drawing.Size(250, 44);
            this.btnMenuLivres.TabIndex = 3;
            this.btnMenuLivres.Text = "Livres";
            this.btnMenuLivres.Click += new System.EventHandler(this.OuvrirLivres);
            // 
            // btnMenuCategories
            // 
            this.btnMenuCategories.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnMenuCategories.Icone = "\uE8EC";
            this.btnMenuCategories.Name = "btnMenuCategories";
            this.btnMenuCategories.Size = new System.Drawing.Size(250, 44);
            this.btnMenuCategories.TabIndex = 4;
            this.btnMenuCategories.Text = "Catégories";
            this.btnMenuCategories.Click += new System.EventHandler(this.OuvrirCategories);
            // 
            // btnMenuAuteurs
            // 
            this.btnMenuAuteurs.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnMenuAuteurs.Icone = "\uE70F";
            this.btnMenuAuteurs.Name = "btnMenuAuteurs";
            this.btnMenuAuteurs.Size = new System.Drawing.Size(250, 44);
            this.btnMenuAuteurs.TabIndex = 5;
            this.btnMenuAuteurs.Text = "Auteurs";
            this.btnMenuAuteurs.Click += new System.EventHandler(this.OuvrirAuteurs);
            // 
            // btnMenuMembres
            // 
            this.btnMenuMembres.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnMenuMembres.Icone = "\uE716";
            this.btnMenuMembres.Name = "btnMenuMembres";
            this.btnMenuMembres.Size = new System.Drawing.Size(250, 44);
            this.btnMenuMembres.TabIndex = 6;
            this.btnMenuMembres.Text = "Membres";
            this.btnMenuMembres.Click += new System.EventHandler(this.OuvrirMembres);
            // 
            // btnMenuTableauBord
            // 
            this.btnMenuTableauBord.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnMenuTableauBord.Icone = "\uE9D2";
            this.btnMenuTableauBord.Name = "btnMenuTableauBord";
            this.btnMenuTableauBord.Size = new System.Drawing.Size(250, 44);
            this.btnMenuTableauBord.TabIndex = 7;
            this.btnMenuTableauBord.Text = "Tableau de bord";
            this.btnMenuTableauBord.Click += new System.EventHandler(this.OuvrirTableauBord);
            // 
            // lblNavigation
            // 
            this.lblNavigation.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblNavigation.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblNavigation.ForeColor = System.Drawing.Color.FromArgb((int)(((byte)(130))), (int)(((byte)(145))), (int)(((byte)(175))));
            this.lblNavigation.Name = "lblNavigation";
            this.lblNavigation.Padding = new System.Windows.Forms.Padding(22, 0, 0, 0);
            this.lblNavigation.Size = new System.Drawing.Size(250, 30);
            this.lblNavigation.TabIndex = 8;
            this.lblNavigation.Text = "NAVIGATION";
            this.lblNavigation.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlLogo
            // 
            this.pnlLogo.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlLogo.Name = "pnlLogo";
            this.pnlLogo.Size = new System.Drawing.Size(250, 110);
            this.pnlLogo.TabIndex = 9;
            // 
            // lblUtilisateur
            // 
            this.lblUtilisateur.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblUtilisateur.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblUtilisateur.ForeColor = System.Drawing.Color.FromArgb((int)(((byte)(160))), (int)(((byte)(175))), (int)(((byte)(205))));
            this.lblUtilisateur.Name = "lblUtilisateur";
            this.lblUtilisateur.Padding = new System.Windows.Forms.Padding(22, 0, 0, 0);
            this.lblUtilisateur.Size = new System.Drawing.Size(250, 34);
            this.lblUtilisateur.TabIndex = 10;
            this.lblUtilisateur.Text = "Connecté : admin";
            this.lblUtilisateur.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnDeconnexion
            // 
            this.btnDeconnexion.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnDeconnexion.Icone = "\uE7E8";
            this.btnDeconnexion.Name = "btnDeconnexion";
            this.btnDeconnexion.Size = new System.Drawing.Size(250, 44);
            this.btnDeconnexion.TabIndex = 11;
            this.btnDeconnexion.Text = "Déconnexion";
            this.btnDeconnexion.Click += new System.EventHandler(this.Deconnexion);
            // 
            // menuPrincipal
            // 
            this.menuPrincipal.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuFichier, this.mnuGestion, this.mnuEmprunts});
            this.menuPrincipal.BackColor = System.Drawing.Color.White;
            this.menuPrincipal.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.menuPrincipal.Name = "menuPrincipal";
            this.menuPrincipal.TabIndex = 2;
            // 
            // mnuFichier
            // 
            this.mnuFichier.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuTableauBord, this.mnuSeparateur, this.mnuDeconnexion, this.mnuQuitter});
            this.mnuFichier.Name = "mnuFichier";
            this.mnuFichier.Size = new System.Drawing.Size(260, 26);
            this.mnuFichier.Text = "&Fichier";
            // 
            // mnuTableauBord
            // 
            this.mnuTableauBord.Name = "mnuTableauBord";
            this.mnuTableauBord.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.T)));
            this.mnuTableauBord.Size = new System.Drawing.Size(260, 26);
            this.mnuTableauBord.Text = "Tableau de bord";
            this.mnuTableauBord.Click += new System.EventHandler(this.OuvrirTableauBord);
            // 
            // mnuSeparateur
            // 
            this.mnuSeparateur.Name = "mnuSeparateur";
            this.mnuSeparateur.Size = new System.Drawing.Size(257, 6);
            // 
            // mnuDeconnexion
            // 
            this.mnuDeconnexion.Name = "mnuDeconnexion";
            this.mnuDeconnexion.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.D)));
            this.mnuDeconnexion.Size = new System.Drawing.Size(260, 26);
            this.mnuDeconnexion.Text = "Déconnexion";
            this.mnuDeconnexion.Click += new System.EventHandler(this.Deconnexion);
            // 
            // mnuQuitter
            // 
            this.mnuQuitter.Name = "mnuQuitter";
            this.mnuQuitter.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Q)));
            this.mnuQuitter.Size = new System.Drawing.Size(260, 26);
            this.mnuQuitter.Text = "Quitter";
            this.mnuQuitter.Click += new System.EventHandler(this.Quitter);
            // 
            // mnuGestion
            // 
            this.mnuGestion.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuMembres, this.mnuAuteurs, this.mnuCategories, this.mnuLivres});
            this.mnuGestion.Name = "mnuGestion";
            this.mnuGestion.Size = new System.Drawing.Size(260, 26);
            this.mnuGestion.Text = "&Gestion";
            // 
            // mnuMembres
            // 
            this.mnuMembres.Name = "mnuMembres";
            this.mnuMembres.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.M)));
            this.mnuMembres.Size = new System.Drawing.Size(260, 26);
            this.mnuMembres.Text = "Membres";
            this.mnuMembres.Click += new System.EventHandler(this.OuvrirMembres);
            // 
            // mnuAuteurs
            // 
            this.mnuAuteurs.Name = "mnuAuteurs";
            this.mnuAuteurs.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.U)));
            this.mnuAuteurs.Size = new System.Drawing.Size(260, 26);
            this.mnuAuteurs.Text = "Auteurs";
            this.mnuAuteurs.Click += new System.EventHandler(this.OuvrirAuteurs);
            // 
            // mnuCategories
            // 
            this.mnuCategories.Name = "mnuCategories";
            this.mnuCategories.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.K)));
            this.mnuCategories.Size = new System.Drawing.Size(260, 26);
            this.mnuCategories.Text = "Catégories";
            this.mnuCategories.Click += new System.EventHandler(this.OuvrirCategories);
            // 
            // mnuLivres
            // 
            this.mnuLivres.Name = "mnuLivres";
            this.mnuLivres.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.L)));
            this.mnuLivres.Size = new System.Drawing.Size(260, 26);
            this.mnuLivres.Text = "Livres";
            this.mnuLivres.Click += new System.EventHandler(this.OuvrirLivres);
            // 
            // mnuEmprunts
            // 
            this.mnuEmprunts.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuNouvelEmprunt, this.mnuRetour, this.mnuSuivi});
            this.mnuEmprunts.Name = "mnuEmprunts";
            this.mnuEmprunts.Size = new System.Drawing.Size(260, 26);
            this.mnuEmprunts.Text = "&Emprunts";
            // 
            // mnuNouvelEmprunt
            // 
            this.mnuNouvelEmprunt.Name = "mnuNouvelEmprunt";
            this.mnuNouvelEmprunt.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.E)));
            this.mnuNouvelEmprunt.Size = new System.Drawing.Size(260, 26);
            this.mnuNouvelEmprunt.Text = "Nouvel emprunt";
            this.mnuNouvelEmprunt.Click += new System.EventHandler(this.OuvrirNouvelEmprunt);
            // 
            // mnuRetour
            // 
            this.mnuRetour.Name = "mnuRetour";
            this.mnuRetour.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.R)));
            this.mnuRetour.Size = new System.Drawing.Size(260, 26);
            this.mnuRetour.Text = "Retour d'un livre";
            this.mnuRetour.Click += new System.EventHandler(this.OuvrirRetour);
            // 
            // mnuSuivi
            // 
            this.mnuSuivi.Name = "mnuSuivi";
            this.mnuSuivi.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S)));
            this.mnuSuivi.Size = new System.Drawing.Size(260, 26);
            this.mnuSuivi.Text = "Suivi et export";
            this.mnuSuivi.Click += new System.EventHandler(this.OuvrirSuivi);
            // 
            // FormAccueil
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb((int)(((byte)(243))), (int)(((byte)(245))), (int)(((byte)(250))));
            this.ClientSize = new System.Drawing.Size(1200, 720);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.MinimumSize = new System.Drawing.Size(1000, 680);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Accueil - Gestion Bibliothèque";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Controls.Add(this.tlpPrincipal);
            this.Controls.Add(this.pnlBarre);
            this.Controls.Add(this.menuPrincipal);
            this.MainMenuStrip = this.menuPrincipal;
            this.Name = "FormAccueil";
            this.Load += new System.EventHandler(this.FormAccueil_Load);
            this.menuPrincipal.ResumeLayout(false);
            this.menuPrincipal.PerformLayout();
            this.pnlBarre.ResumeLayout(false);
            this.pnlBarre.PerformLayout();
            this.tlpTuiles.ResumeLayout(false);
            this.tlpTuiles.PerformLayout();
            this.tlpChiffres.ResumeLayout(false);
            this.tlpChiffres.PerformLayout();
            this.tlpPrincipal.ResumeLayout(false);
            this.tlpPrincipal.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpPrincipal;
        private System.Windows.Forms.Label lblBonjour;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.TableLayoutPanel tlpChiffres;
        private GestionBibliotheque.CarteChiffre carteLivres;
        private GestionBibliotheque.CarteChiffre carteMembres;
        private GestionBibliotheque.CarteChiffre carteEnCours;
        private GestionBibliotheque.CarteChiffre carteRetards;
        private System.Windows.Forms.Label lblAcces;
        private System.Windows.Forms.TableLayoutPanel tlpTuiles;
        private GestionBibliotheque.Tuile tuileTableauBord;
        private GestionBibliotheque.Tuile tuileMembres;
        private GestionBibliotheque.Tuile tuileAuteurs;
        private GestionBibliotheque.Tuile tuileCategories;
        private GestionBibliotheque.Tuile tuileLivres;
        private GestionBibliotheque.Tuile tuileNouvelEmprunt;
        private GestionBibliotheque.Tuile tuileRetour;
        private GestionBibliotheque.Tuile tuileSuivi;
        private System.Windows.Forms.Label lblPied;
        private System.Windows.Forms.Panel pnlBarre;
        private GestionBibliotheque.BoutonMenu btnMenuSuivi;
        private GestionBibliotheque.BoutonMenu btnMenuRetour;
        private GestionBibliotheque.BoutonMenu btnMenuNouvelEmprunt;
        private GestionBibliotheque.BoutonMenu btnMenuLivres;
        private GestionBibliotheque.BoutonMenu btnMenuCategories;
        private GestionBibliotheque.BoutonMenu btnMenuAuteurs;
        private GestionBibliotheque.BoutonMenu btnMenuMembres;
        private GestionBibliotheque.BoutonMenu btnMenuTableauBord;
        private System.Windows.Forms.Label lblNavigation;
        private GestionBibliotheque.PanneauLogo pnlLogo;
        private System.Windows.Forms.Label lblUtilisateur;
        private GestionBibliotheque.BoutonMenu btnDeconnexion;
        private System.Windows.Forms.MenuStrip menuPrincipal;
        private System.Windows.Forms.ToolStripMenuItem mnuFichier;
        private System.Windows.Forms.ToolStripMenuItem mnuTableauBord;
        private System.Windows.Forms.ToolStripSeparator mnuSeparateur;
        private System.Windows.Forms.ToolStripMenuItem mnuDeconnexion;
        private System.Windows.Forms.ToolStripMenuItem mnuQuitter;
        private System.Windows.Forms.ToolStripMenuItem mnuGestion;
        private System.Windows.Forms.ToolStripMenuItem mnuMembres;
        private System.Windows.Forms.ToolStripMenuItem mnuAuteurs;
        private System.Windows.Forms.ToolStripMenuItem mnuCategories;
        private System.Windows.Forms.ToolStripMenuItem mnuLivres;
        private System.Windows.Forms.ToolStripMenuItem mnuEmprunts;
        private System.Windows.Forms.ToolStripMenuItem mnuNouvelEmprunt;
        private System.Windows.Forms.ToolStripMenuItem mnuRetour;
        private System.Windows.Forms.ToolStripMenuItem mnuSuivi;
    }
}
