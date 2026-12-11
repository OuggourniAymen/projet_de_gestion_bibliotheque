namespace GestionBibliotheque
{
    partial class FormLivres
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
            this.tlpDisposition = new System.Windows.Forms.TableLayoutPanel();
            this.carteFiche = new GestionBibliotheque.Carte();
            this.carteListe = new GestionBibliotheque.Carte();
            this.tlpFiche = new System.Windows.Forms.TableLayoutPanel();
            this.lblTitreLivre = new System.Windows.Forms.Label();
            this.txtTitre = new System.Windows.Forms.TextBox();
            this.lblAuteur = new System.Windows.Forms.Label();
            this.cmbAuteur = new System.Windows.Forms.ComboBox();
            this.lblCategorie = new System.Windows.Forms.Label();
            this.cmbCategorie = new System.Windows.Forms.ComboBox();
            this.lblAnnee = new System.Windows.Forms.Label();
            this.numAnnee = new System.Windows.Forms.NumericUpDown();
            this.lblPrix = new System.Windows.Forms.Label();
            this.numPrix = new System.Windows.Forms.NumericUpDown();
            this.lblExemplaires = new System.Windows.Forms.Label();
            this.numExemplaires = new System.Windows.Forms.NumericUpDown();
            this.tlpBoutons = new System.Windows.Forms.TableLayoutPanel();
            this.btnAjouter = new GestionBibliotheque.BoutonArrondi();
            this.btnModifier = new GestionBibliotheque.BoutonArrondi();
            this.btnSupprimer = new GestionBibliotheque.BoutonArrondi();
            this.btnNouveau = new GestionBibliotheque.BoutonArrondi();
            this.tlpListe = new System.Windows.Forms.TableLayoutPanel();
            this.tlpRecherche = new System.Windows.Forms.TableLayoutPanel();
            this.lblRechTitre = new System.Windows.Forms.Label();
            this.lblRechAuteur = new System.Windows.Forms.Label();
            this.lblRechCategorie = new System.Windows.Forms.Label();
            this.lblRechAnnee = new System.Windows.Forms.Label();
            this.txtRechTitre = new System.Windows.Forms.TextBox();
            this.cmbRechAuteur = new System.Windows.Forms.ComboBox();
            this.cmbRechCategorie = new System.Windows.Forms.ComboBox();
            this.txtRechAnnee = new System.Windows.Forms.TextBox();
            this.flpActions = new System.Windows.Forms.FlowLayoutPanel();
            this.chkDisponibles = new System.Windows.Forms.CheckBox();
            this.btnRechercher = new GestionBibliotheque.BoutonArrondi();
            this.btnReinitialiser = new GestionBibliotheque.BoutonArrondi();
            this.dgvLivres = new System.Windows.Forms.DataGridView();
            this.pnlTrait = new System.Windows.Forms.Panel();
            this.pnlEntete = new System.Windows.Forms.Panel();
            this.lblIcone = new System.Windows.Forms.Label();
            this.lblTitre = new System.Windows.Forms.Label();
            this.lblSousTitre = new System.Windows.Forms.Label();
            this.pnlLisere = new System.Windows.Forms.Panel();
            this.tlpDisposition.SuspendLayout();
            this.carteFiche.SuspendLayout();
            this.carteListe.SuspendLayout();
            this.tlpFiche.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numAnnee)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPrix)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numExemplaires)).BeginInit();
            this.tlpBoutons.SuspendLayout();
            this.tlpListe.SuspendLayout();
            this.tlpRecherche.SuspendLayout();
            this.flpActions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLivres)).BeginInit();
            this.pnlEntete.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlpDisposition
            // 
            this.tlpDisposition.ColumnCount = 2;
            this.tlpDisposition.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 360F));
            this.tlpDisposition.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpDisposition.Controls.Add(this.carteFiche, 0, 0);
            this.tlpDisposition.Controls.Add(this.carteListe, 1, 0);
            this.tlpDisposition.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpDisposition.Name = "tlpDisposition";
            this.tlpDisposition.Padding = new System.Windows.Forms.Padding(12);
            this.tlpDisposition.TabIndex = 0;
            this.tlpDisposition.RowCount = 1;
            this.tlpDisposition.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            // 
            // carteFiche
            // 
            this.carteFiche.Controls.Add(this.tlpFiche);
            this.carteFiche.AutoScroll = true;
            this.carteFiche.Dock = System.Windows.Forms.DockStyle.Fill;
            this.carteFiche.Margin = new System.Windows.Forms.Padding(6);
            this.carteFiche.Name = "carteFiche";
            this.carteFiche.TabIndex = 0;
            this.carteFiche.Titre = "Fiche livre";
            // 
            // carteListe
            // 
            this.carteListe.Controls.Add(this.tlpListe);
            this.carteListe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.carteListe.Margin = new System.Windows.Forms.Padding(6);
            this.carteListe.Name = "carteListe";
            this.carteListe.TabIndex = 1;
            this.carteListe.Titre = "Catalogue";
            // 
            // tlpFiche
            // 
            this.tlpFiche.ColumnCount = 1;
            this.tlpFiche.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpFiche.Controls.Add(this.lblTitreLivre, 0, 0);
            this.tlpFiche.Controls.Add(this.txtTitre, 0, 1);
            this.tlpFiche.Controls.Add(this.lblAuteur, 0, 2);
            this.tlpFiche.Controls.Add(this.cmbAuteur, 0, 3);
            this.tlpFiche.Controls.Add(this.lblCategorie, 0, 4);
            this.tlpFiche.Controls.Add(this.cmbCategorie, 0, 5);
            this.tlpFiche.Controls.Add(this.lblAnnee, 0, 6);
            this.tlpFiche.Controls.Add(this.numAnnee, 0, 7);
            this.tlpFiche.Controls.Add(this.lblPrix, 0, 8);
            this.tlpFiche.Controls.Add(this.numPrix, 0, 9);
            this.tlpFiche.Controls.Add(this.lblExemplaires, 0, 10);
            this.tlpFiche.Controls.Add(this.numExemplaires, 0, 11);
            this.tlpFiche.Controls.Add(this.tlpBoutons, 0, 12);
            this.tlpFiche.AutoSize = true;
            this.tlpFiche.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tlpFiche.BackColor = System.Drawing.Color.White;
            this.tlpFiche.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpFiche.Margin = new System.Windows.Forms.Padding(0);
            this.tlpFiche.Name = "tlpFiche";
            this.tlpFiche.TabIndex = 0;
            this.tlpFiche.RowCount = 13;
            this.tlpFiche.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpFiche.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpFiche.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpFiche.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpFiche.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpFiche.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpFiche.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpFiche.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpFiche.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpFiche.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpFiche.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpFiche.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpFiche.RowStyles.Add(new System.Windows.Forms.RowStyle());
            // 
            // lblTitreLivre
            // 
            this.lblTitreLivre.AutoSize = true;
            this.lblTitreLivre.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblTitreLivre.ForeColor = System.Drawing.Color.FromArgb((int)(((byte)(105))), (int)(((byte)(114))), (int)(((byte)(133))));
            this.lblTitreLivre.Margin = new System.Windows.Forms.Padding(0, 10, 0, 4);
            this.lblTitreLivre.Name = "lblTitreLivre";
            this.lblTitreLivre.TabIndex = 0;
            this.lblTitreLivre.Text = "TITRE *";
            // 
            // txtTitre
            // 
            this.txtTitre.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTitre.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTitre.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtTitre.Margin = new System.Windows.Forms.Padding(0);
            this.txtTitre.Name = "txtTitre";
            this.txtTitre.Size = new System.Drawing.Size(300, 25);
            this.txtTitre.TabIndex = 1;
            // 
            // lblAuteur
            // 
            this.lblAuteur.AutoSize = true;
            this.lblAuteur.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblAuteur.ForeColor = System.Drawing.Color.FromArgb((int)(((byte)(105))), (int)(((byte)(114))), (int)(((byte)(133))));
            this.lblAuteur.Margin = new System.Windows.Forms.Padding(0, 10, 0, 4);
            this.lblAuteur.Name = "lblAuteur";
            this.lblAuteur.TabIndex = 2;
            this.lblAuteur.Text = "AUTEUR *";
            // 
            // cmbAuteur
            // 
            this.cmbAuteur.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbAuteur.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAuteur.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbAuteur.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbAuteur.Margin = new System.Windows.Forms.Padding(0);
            this.cmbAuteur.Name = "cmbAuteur";
            this.cmbAuteur.Size = new System.Drawing.Size(300, 25);
            this.cmbAuteur.TabIndex = 3;
            // 
            // lblCategorie
            // 
            this.lblCategorie.AutoSize = true;
            this.lblCategorie.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblCategorie.ForeColor = System.Drawing.Color.FromArgb((int)(((byte)(105))), (int)(((byte)(114))), (int)(((byte)(133))));
            this.lblCategorie.Margin = new System.Windows.Forms.Padding(0, 10, 0, 4);
            this.lblCategorie.Name = "lblCategorie";
            this.lblCategorie.TabIndex = 4;
            this.lblCategorie.Text = "CATÉGORIE *";
            // 
            // cmbCategorie
            // 
            this.cmbCategorie.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbCategorie.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategorie.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbCategorie.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbCategorie.Margin = new System.Windows.Forms.Padding(0);
            this.cmbCategorie.Name = "cmbCategorie";
            this.cmbCategorie.Size = new System.Drawing.Size(300, 25);
            this.cmbCategorie.TabIndex = 5;
            // 
            // lblAnnee
            // 
            this.lblAnnee.AutoSize = true;
            this.lblAnnee.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblAnnee.ForeColor = System.Drawing.Color.FromArgb((int)(((byte)(105))), (int)(((byte)(114))), (int)(((byte)(133))));
            this.lblAnnee.Margin = new System.Windows.Forms.Padding(0, 10, 0, 4);
            this.lblAnnee.Name = "lblAnnee";
            this.lblAnnee.TabIndex = 6;
            this.lblAnnee.Text = "ANNÉE DE PUBLICATION (0 = INCONNUE)";
            // 
            // numAnnee
            // 
            this.numAnnee.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.numAnnee.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.numAnnee.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.numAnnee.Margin = new System.Windows.Forms.Padding(0);
            this.numAnnee.Maximum = new decimal(new int[] { 2100, 0, 0, 0});
            this.numAnnee.Name = "numAnnee";
            this.numAnnee.Size = new System.Drawing.Size(300, 25);
            this.numAnnee.TabIndex = 7;
            // 
            // lblPrix
            // 
            this.lblPrix.AutoSize = true;
            this.lblPrix.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblPrix.ForeColor = System.Drawing.Color.FromArgb((int)(((byte)(105))), (int)(((byte)(114))), (int)(((byte)(133))));
            this.lblPrix.Margin = new System.Windows.Forms.Padding(0, 10, 0, 4);
            this.lblPrix.Name = "lblPrix";
            this.lblPrix.TabIndex = 8;
            this.lblPrix.Text = "PRIX (DH)";
            // 
            // numPrix
            // 
            this.numPrix.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.numPrix.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.numPrix.DecimalPlaces = 2;
            this.numPrix.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.numPrix.Margin = new System.Windows.Forms.Padding(0);
            this.numPrix.Maximum = new decimal(new int[] { 100000, 0, 0, 0});
            this.numPrix.Name = "numPrix";
            this.numPrix.Size = new System.Drawing.Size(300, 25);
            this.numPrix.TabIndex = 9;
            this.numPrix.ThousandsSeparator = true;
            // 
            // lblExemplaires
            // 
            this.lblExemplaires.AutoSize = true;
            this.lblExemplaires.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblExemplaires.ForeColor = System.Drawing.Color.FromArgb((int)(((byte)(105))), (int)(((byte)(114))), (int)(((byte)(133))));
            this.lblExemplaires.Margin = new System.Windows.Forms.Padding(0, 10, 0, 4);
            this.lblExemplaires.Name = "lblExemplaires";
            this.lblExemplaires.TabIndex = 10;
            this.lblExemplaires.Text = "EXEMPLAIRES DISPONIBLES EN RAYON";
            // 
            // numExemplaires
            // 
            this.numExemplaires.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.numExemplaires.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.numExemplaires.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.numExemplaires.Margin = new System.Windows.Forms.Padding(0);
            this.numExemplaires.Maximum = new decimal(new int[] { 1000, 0, 0, 0});
            this.numExemplaires.Name = "numExemplaires";
            this.numExemplaires.Size = new System.Drawing.Size(300, 25);
            this.numExemplaires.TabIndex = 11;
            // 
            // tlpBoutons
            // 
            this.tlpBoutons.ColumnCount = 2;
            this.tlpBoutons.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpBoutons.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpBoutons.Controls.Add(this.btnAjouter, 0, 0);
            this.tlpBoutons.Controls.Add(this.btnModifier, 1, 0);
            this.tlpBoutons.Controls.Add(this.btnSupprimer, 0, 1);
            this.tlpBoutons.Controls.Add(this.btnNouveau, 1, 1);
            this.tlpBoutons.AutoSize = true;
            this.tlpBoutons.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tlpBoutons.BackColor = System.Drawing.Color.White;
            this.tlpBoutons.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpBoutons.Margin = new System.Windows.Forms.Padding(0, 18, 0, 0);
            this.tlpBoutons.Name = "tlpBoutons";
            this.tlpBoutons.TabIndex = 12;
            this.tlpBoutons.RowCount = 2;
            this.tlpBoutons.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpBoutons.RowStyles.Add(new System.Windows.Forms.RowStyle());
            // 
            // btnAjouter
            // 
            this.btnAjouter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnAjouter.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnAjouter.Icone = "\uE710";
            this.btnAjouter.Margin = new System.Windows.Forms.Padding(4);
            this.btnAjouter.Name = "btnAjouter";
            this.btnAjouter.Size = new System.Drawing.Size(150, 40);
            this.btnAjouter.Style = GestionBibliotheque.StyleBouton.Primaire;
            this.btnAjouter.TabIndex = 0;
            this.btnAjouter.Text = "&Ajouter";
            this.btnAjouter.Click += new System.EventHandler(this.btnAjouter_Click);
            // 
            // btnModifier
            // 
            this.btnModifier.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnModifier.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnModifier.Icone = "\uE70F";
            this.btnModifier.Margin = new System.Windows.Forms.Padding(4);
            this.btnModifier.Name = "btnModifier";
            this.btnModifier.Size = new System.Drawing.Size(150, 40);
            this.btnModifier.Style = GestionBibliotheque.StyleBouton.Secondaire;
            this.btnModifier.TabIndex = 1;
            this.btnModifier.Text = "&Modifier";
            this.btnModifier.Click += new System.EventHandler(this.btnModifier_Click);
            // 
            // btnSupprimer
            // 
            this.btnSupprimer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSupprimer.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnSupprimer.Icone = "\uE74D";
            this.btnSupprimer.Margin = new System.Windows.Forms.Padding(4);
            this.btnSupprimer.Name = "btnSupprimer";
            this.btnSupprimer.Size = new System.Drawing.Size(150, 40);
            this.btnSupprimer.Style = GestionBibliotheque.StyleBouton.Danger;
            this.btnSupprimer.TabIndex = 2;
            this.btnSupprimer.Text = "&Supprimer";
            this.btnSupprimer.Click += new System.EventHandler(this.btnSupprimer_Click);
            // 
            // btnNouveau
            // 
            this.btnNouveau.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnNouveau.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnNouveau.Icone = "\uE894";
            this.btnNouveau.Margin = new System.Windows.Forms.Padding(4);
            this.btnNouveau.Name = "btnNouveau";
            this.btnNouveau.Size = new System.Drawing.Size(150, 40);
            this.btnNouveau.Style = GestionBibliotheque.StyleBouton.Secondaire;
            this.btnNouveau.TabIndex = 3;
            this.btnNouveau.Text = "&Nouveau";
            this.btnNouveau.Click += new System.EventHandler(this.btnNouveau_Click);
            // 
            // tlpListe
            // 
            this.tlpListe.ColumnCount = 1;
            this.tlpListe.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpListe.Controls.Add(this.tlpRecherche, 0, 0);
            this.tlpListe.Controls.Add(this.dgvLivres, 0, 1);
            this.tlpListe.BackColor = System.Drawing.Color.White;
            this.tlpListe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpListe.Name = "tlpListe";
            this.tlpListe.TabIndex = 0;
            this.tlpListe.RowCount = 2;
            this.tlpListe.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpListe.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            // 
            // tlpRecherche
            // 
            this.tlpRecherche.ColumnCount = 4;
            this.tlpRecherche.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.tlpRecherche.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.tlpRecherche.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpRecherche.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 15F));
            this.tlpRecherche.Controls.Add(this.lblRechTitre, 0, 0);
            this.tlpRecherche.Controls.Add(this.lblRechAuteur, 1, 0);
            this.tlpRecherche.Controls.Add(this.lblRechCategorie, 2, 0);
            this.tlpRecherche.Controls.Add(this.lblRechAnnee, 3, 0);
            this.tlpRecherche.Controls.Add(this.txtRechTitre, 0, 1);
            this.tlpRecherche.Controls.Add(this.cmbRechAuteur, 1, 1);
            this.tlpRecherche.Controls.Add(this.cmbRechCategorie, 2, 1);
            this.tlpRecherche.Controls.Add(this.txtRechAnnee, 3, 1);
            this.tlpRecherche.Controls.Add(this.flpActions, 0, 2);
            this.tlpRecherche.AutoSize = true;
            this.tlpRecherche.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tlpRecherche.BackColor = System.Drawing.Color.White;
            this.tlpRecherche.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpRecherche.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.tlpRecherche.Name = "tlpRecherche";
            this.tlpRecherche.TabIndex = 0;
            this.tlpRecherche.RowCount = 3;
            this.tlpRecherche.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpRecherche.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpRecherche.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpRecherche.SetColumnSpan(this.flpActions, 4);
            // 
            // lblRechTitre
            // 
            this.lblRechTitre.AutoSize = true;
            this.lblRechTitre.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblRechTitre.ForeColor = System.Drawing.Color.FromArgb((int)(((byte)(105))), (int)(((byte)(114))), (int)(((byte)(133))));
            this.lblRechTitre.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblRechTitre.Name = "lblRechTitre";
            this.lblRechTitre.TabIndex = 0;
            this.lblRechTitre.Text = "TITRE";
            // 
            // lblRechAuteur
            // 
            this.lblRechAuteur.AutoSize = true;
            this.lblRechAuteur.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblRechAuteur.ForeColor = System.Drawing.Color.FromArgb((int)(((byte)(105))), (int)(((byte)(114))), (int)(((byte)(133))));
            this.lblRechAuteur.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblRechAuteur.Name = "lblRechAuteur";
            this.lblRechAuteur.TabIndex = 1;
            this.lblRechAuteur.Text = "AUTEUR";
            // 
            // lblRechCategorie
            // 
            this.lblRechCategorie.AutoSize = true;
            this.lblRechCategorie.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblRechCategorie.ForeColor = System.Drawing.Color.FromArgb((int)(((byte)(105))), (int)(((byte)(114))), (int)(((byte)(133))));
            this.lblRechCategorie.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblRechCategorie.Name = "lblRechCategorie";
            this.lblRechCategorie.TabIndex = 2;
            this.lblRechCategorie.Text = "CATÉGORIE";
            // 
            // lblRechAnnee
            // 
            this.lblRechAnnee.AutoSize = true;
            this.lblRechAnnee.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblRechAnnee.ForeColor = System.Drawing.Color.FromArgb((int)(((byte)(105))), (int)(((byte)(114))), (int)(((byte)(133))));
            this.lblRechAnnee.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblRechAnnee.Name = "lblRechAnnee";
            this.lblRechAnnee.TabIndex = 3;
            this.lblRechAnnee.Text = "ANNÉE";
            // 
            // txtRechTitre
            // 
            this.txtRechTitre.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtRechTitre.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtRechTitre.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtRechTitre.Margin = new System.Windows.Forms.Padding(0);
            this.txtRechTitre.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.txtRechTitre.Name = "txtRechTitre";
            this.txtRechTitre.PlaceholderText = "Titre...";
            this.txtRechTitre.Size = new System.Drawing.Size(300, 25);
            this.txtRechTitre.TabIndex = 4;
            // 
            // cmbRechAuteur
            // 
            this.cmbRechAuteur.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbRechAuteur.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRechAuteur.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbRechAuteur.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbRechAuteur.Margin = new System.Windows.Forms.Padding(0);
            this.cmbRechAuteur.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.cmbRechAuteur.Name = "cmbRechAuteur";
            this.cmbRechAuteur.Size = new System.Drawing.Size(300, 25);
            this.cmbRechAuteur.TabIndex = 5;
            // 
            // cmbRechCategorie
            // 
            this.cmbRechCategorie.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbRechCategorie.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRechCategorie.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbRechCategorie.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbRechCategorie.Margin = new System.Windows.Forms.Padding(0);
            this.cmbRechCategorie.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.cmbRechCategorie.Name = "cmbRechCategorie";
            this.cmbRechCategorie.Size = new System.Drawing.Size(300, 25);
            this.cmbRechCategorie.TabIndex = 6;
            // 
            // txtRechAnnee
            // 
            this.txtRechAnnee.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtRechAnnee.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtRechAnnee.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtRechAnnee.Margin = new System.Windows.Forms.Padding(0);
            this.txtRechAnnee.Name = "txtRechAnnee";
            this.txtRechAnnee.PlaceholderText = "Ex. 1949";
            this.txtRechAnnee.Size = new System.Drawing.Size(300, 25);
            this.txtRechAnnee.TabIndex = 7;
            // 
            // flpActions
            // 
            this.flpActions.Controls.Add(this.chkDisponibles);
            this.flpActions.Controls.Add(this.btnRechercher);
            this.flpActions.Controls.Add(this.btnReinitialiser);
            this.flpActions.AutoSize = true;
            this.flpActions.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flpActions.BackColor = System.Drawing.Color.White;
            this.flpActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpActions.Margin = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.flpActions.Name = "flpActions";
            this.flpActions.TabIndex = 8;
            // 
            // chkDisponibles
            // 
            this.chkDisponibles.AutoSize = true;
            this.chkDisponibles.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkDisponibles.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.chkDisponibles.Margin = new System.Windows.Forms.Padding(0, 12, 20, 0);
            this.chkDisponibles.Name = "chkDisponibles";
            this.chkDisponibles.TabIndex = 0;
            this.chkDisponibles.Text = "Disponibles uniquement";
            this.chkDisponibles.CheckedChanged += new System.EventHandler(this.chkDisponibles_CheckedChanged);
            // 
            // btnRechercher
            // 
            this.btnRechercher.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnRechercher.Icone = "\uE721";
            this.btnRechercher.Margin = new System.Windows.Forms.Padding(4);
            this.btnRechercher.Name = "btnRechercher";
            this.btnRechercher.Size = new System.Drawing.Size(150, 40);
            this.btnRechercher.Style = GestionBibliotheque.StyleBouton.Primaire;
            this.btnRechercher.TabIndex = 1;
            this.btnRechercher.Text = "&Rechercher";
            this.btnRechercher.Click += new System.EventHandler(this.btnRechercher_Click);
            // 
            // btnReinitialiser
            // 
            this.btnReinitialiser.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnReinitialiser.Icone = "\uE894";
            this.btnReinitialiser.Margin = new System.Windows.Forms.Padding(4);
            this.btnReinitialiser.Name = "btnReinitialiser";
            this.btnReinitialiser.Size = new System.Drawing.Size(150, 40);
            this.btnReinitialiser.Style = GestionBibliotheque.StyleBouton.Secondaire;
            this.btnReinitialiser.TabIndex = 2;
            this.btnReinitialiser.Text = "Réinitialiser";
            this.btnReinitialiser.Click += new System.EventHandler(this.btnReinitialiser_Click);
            // 
            // dgvLivres
            // 
            this.dgvLivres.AllowUserToAddRows = false;
            this.dgvLivres.BackgroundColor = System.Drawing.Color.White;
            this.dgvLivres.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvLivres.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLivres.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvLivres.MultiSelect = false;
            this.dgvLivres.Name = "dgvLivres";
            this.dgvLivres.ReadOnly = true;
            this.dgvLivres.RowHeadersVisible = false;
            this.dgvLivres.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLivres.Size = new System.Drawing.Size(600, 300);
            this.dgvLivres.TabIndex = 1;
            this.dgvLivres.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvLivres_CellClick);
            // 
            // pnlTrait
            // 
            this.pnlTrait.BackColor = System.Drawing.Color.FromArgb((int)(((byte)(225))), (int)(((byte)(229))), (int)(((byte)(238))));
            this.pnlTrait.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTrait.Name = "pnlTrait";
            this.pnlTrait.Size = new System.Drawing.Size(900, 1);
            this.pnlTrait.TabIndex = 1;
            // 
            // pnlEntete
            // 
            this.pnlEntete.Controls.Add(this.lblIcone);
            this.pnlEntete.Controls.Add(this.lblTitre);
            this.pnlEntete.Controls.Add(this.lblSousTitre);
            this.pnlEntete.BackColor = System.Drawing.Color.White;
            this.pnlEntete.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlEntete.Name = "pnlEntete";
            this.pnlEntete.Size = new System.Drawing.Size(900, 80);
            this.pnlEntete.TabIndex = 2;
            // 
            // lblIcone
            // 
            this.lblIcone.BackColor = System.Drawing.Color.FromArgb((int)(((byte)(228))), (int)(((byte)(233))), (int)(((byte)(241))));
            this.lblIcone.Font = new System.Drawing.Font("Segoe MDL2 Assets", 14F);
            this.lblIcone.ForeColor = System.Drawing.Color.FromArgb((int)(((byte)(37))), (int)(((byte)(72))), (int)(((byte)(140))));
            this.lblIcone.Location = new System.Drawing.Point(28, 16);
            this.lblIcone.Name = "lblIcone";
            this.lblIcone.Size = new System.Drawing.Size(48, 48);
            this.lblIcone.TabIndex = 0;
            this.lblIcone.Text = "\uE8F1";
            this.lblIcone.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTitre
            // 
            this.lblTitre.AutoSize = true;
            this.lblTitre.Font = new System.Drawing.Font("Segoe UI Semibold", 16F);
            this.lblTitre.ForeColor = System.Drawing.Color.FromArgb((int)(((byte)(28))), (int)(((byte)(35))), (int)(((byte)(51))));
            this.lblTitre.Location = new System.Drawing.Point(90, 12);
            this.lblTitre.Name = "lblTitre";
            this.lblTitre.TabIndex = 1;
            this.lblTitre.Text = "Gestion des livres";
            // 
            // lblSousTitre
            // 
            this.lblSousTitre.AutoSize = true;
            this.lblSousTitre.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSousTitre.ForeColor = System.Drawing.Color.FromArgb((int)(((byte)(105))), (int)(((byte)(114))), (int)(((byte)(133))));
            this.lblSousTitre.Location = new System.Drawing.Point(92, 46);
            this.lblSousTitre.Name = "lblSousTitre";
            this.lblSousTitre.TabIndex = 2;
            this.lblSousTitre.Text = "Le catalogue de la bibliothèque";
            // 
            // pnlLisere
            // 
            this.pnlLisere.BackColor = System.Drawing.Color.FromArgb((int)(((byte)(200))), (int)(((byte)(155))), (int)(((byte)(60))));
            this.pnlLisere.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlLisere.Name = "pnlLisere";
            this.pnlLisere.Size = new System.Drawing.Size(900, 4);
            this.pnlLisere.TabIndex = 3;
            // 
            // FormLivres
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb((int)(((byte)(243))), (int)(((byte)(245))), (int)(((byte)(250))));
            this.ClientSize = new System.Drawing.Size(1250, 720);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb((int)(((byte)(28))), (int)(((byte)(35))), (int)(((byte)(51))));
            this.MinimumSize = new System.Drawing.Size(1000, 600);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gestion des livres - Gestion Bibliothèque";
            this.Controls.Add(this.tlpDisposition);
            this.Controls.Add(this.pnlTrait);
            this.Controls.Add(this.pnlEntete);
            this.Controls.Add(this.pnlLisere);
            this.AcceptButton = this.btnRechercher;
            this.Name = "FormLivres";
            this.Load += new System.EventHandler(this.FormLivres_Load);
            this.pnlEntete.ResumeLayout(false);
            this.pnlEntete.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLivres)).EndInit();
            this.flpActions.ResumeLayout(false);
            this.flpActions.PerformLayout();
            this.tlpRecherche.ResumeLayout(false);
            this.tlpRecherche.PerformLayout();
            this.tlpListe.ResumeLayout(false);
            this.tlpListe.PerformLayout();
            this.tlpBoutons.ResumeLayout(false);
            this.tlpBoutons.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numExemplaires)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPrix)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAnnee)).EndInit();
            this.tlpFiche.ResumeLayout(false);
            this.tlpFiche.PerformLayout();
            this.carteListe.ResumeLayout(false);
            this.carteListe.PerformLayout();
            this.carteFiche.ResumeLayout(false);
            this.carteFiche.PerformLayout();
            this.tlpDisposition.ResumeLayout(false);
            this.tlpDisposition.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpDisposition;
        private GestionBibliotheque.Carte carteFiche;
        private GestionBibliotheque.Carte carteListe;
        private System.Windows.Forms.TableLayoutPanel tlpFiche;
        private System.Windows.Forms.Label lblTitreLivre;
        private System.Windows.Forms.TextBox txtTitre;
        private System.Windows.Forms.Label lblAuteur;
        private System.Windows.Forms.ComboBox cmbAuteur;
        private System.Windows.Forms.Label lblCategorie;
        private System.Windows.Forms.ComboBox cmbCategorie;
        private System.Windows.Forms.Label lblAnnee;
        private System.Windows.Forms.NumericUpDown numAnnee;
        private System.Windows.Forms.Label lblPrix;
        private System.Windows.Forms.NumericUpDown numPrix;
        private System.Windows.Forms.Label lblExemplaires;
        private System.Windows.Forms.NumericUpDown numExemplaires;
        private System.Windows.Forms.TableLayoutPanel tlpBoutons;
        private GestionBibliotheque.BoutonArrondi btnAjouter;
        private GestionBibliotheque.BoutonArrondi btnModifier;
        private GestionBibliotheque.BoutonArrondi btnSupprimer;
        private GestionBibliotheque.BoutonArrondi btnNouveau;
        private System.Windows.Forms.TableLayoutPanel tlpListe;
        private System.Windows.Forms.TableLayoutPanel tlpRecherche;
        private System.Windows.Forms.Label lblRechTitre;
        private System.Windows.Forms.Label lblRechAuteur;
        private System.Windows.Forms.Label lblRechCategorie;
        private System.Windows.Forms.Label lblRechAnnee;
        private System.Windows.Forms.TextBox txtRechTitre;
        private System.Windows.Forms.ComboBox cmbRechAuteur;
        private System.Windows.Forms.ComboBox cmbRechCategorie;
        private System.Windows.Forms.TextBox txtRechAnnee;
        private System.Windows.Forms.FlowLayoutPanel flpActions;
        private System.Windows.Forms.CheckBox chkDisponibles;
        private GestionBibliotheque.BoutonArrondi btnRechercher;
        private GestionBibliotheque.BoutonArrondi btnReinitialiser;
        private System.Windows.Forms.DataGridView dgvLivres;
        private System.Windows.Forms.Panel pnlTrait;
        private System.Windows.Forms.Panel pnlEntete;
        private System.Windows.Forms.Label lblIcone;
        private System.Windows.Forms.Label lblTitre;
        private System.Windows.Forms.Label lblSousTitre;
        private System.Windows.Forms.Panel pnlLisere;
    }
}
