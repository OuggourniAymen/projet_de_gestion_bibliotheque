namespace GestionBibliotheque
{
    partial class FormSuiviEmprunts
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
            this.pnlCorps = new System.Windows.Forms.Panel();
            this.carteSuivi = new GestionBibliotheque.Carte();
            this.tlpListe = new System.Windows.Forms.TableLayoutPanel();
            this.tlpFiltres = new System.Windows.Forms.TableLayoutPanel();
            this.chkPeriode = new System.Windows.Forms.CheckBox();
            this.lblDu = new System.Windows.Forms.Label();
            this.dtpDebut = new System.Windows.Forms.DateTimePicker();
            this.lblAu = new System.Windows.Forms.Label();
            this.dtpFin = new System.Windows.Forms.DateTimePicker();
            this.lblMembre = new System.Windows.Forms.Label();
            this.cmbMembre = new System.Windows.Forms.ComboBox();
            this.btnFiltrer = new GestionBibliotheque.BoutonArrondi();
            this.tabEmprunts = new System.Windows.Forms.TabControl();
            this.pageEnCours = new System.Windows.Forms.TabPage();
            this.dgvEnCours = new System.Windows.Forms.DataGridView();
            this.pageRetard = new System.Windows.Forms.TabPage();
            this.dgvRetard = new System.Windows.Forms.DataGridView();
            this.pageHistorique = new System.Windows.Forms.TabPage();
            this.dgvHistorique = new System.Windows.Forms.DataGridView();
            this.tlpBas = new System.Windows.Forms.TableLayoutPanel();
            this.lblLegende = new System.Windows.Forms.Label();
            this.btnExporter = new GestionBibliotheque.BoutonArrondi();
            this.btnFermer = new GestionBibliotheque.BoutonArrondi();
            this.pnlTrait = new System.Windows.Forms.Panel();
            this.pnlEntete = new System.Windows.Forms.Panel();
            this.lblIcone = new System.Windows.Forms.Label();
            this.lblTitre = new System.Windows.Forms.Label();
            this.lblSousTitre = new System.Windows.Forms.Label();
            this.pnlLisere = new System.Windows.Forms.Panel();
            this.pnlCorps.SuspendLayout();
            this.carteSuivi.SuspendLayout();
            this.tlpListe.SuspendLayout();
            this.tlpFiltres.SuspendLayout();
            this.tabEmprunts.SuspendLayout();
            this.pageEnCours.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEnCours)).BeginInit();
            this.pageRetard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRetard)).BeginInit();
            this.pageHistorique.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistorique)).BeginInit();
            this.tlpBas.SuspendLayout();
            this.pnlEntete.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlCorps
            // 
            this.pnlCorps.Controls.Add(this.carteSuivi);
            this.pnlCorps.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCorps.Name = "pnlCorps";
            this.pnlCorps.Padding = new System.Windows.Forms.Padding(16);
            this.pnlCorps.TabIndex = 0;
            // 
            // carteSuivi
            // 
            this.carteSuivi.Controls.Add(this.tlpListe);
            this.carteSuivi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.carteSuivi.Name = "carteSuivi";
            this.carteSuivi.Padding = new System.Windows.Forms.Padding(18, 16, 18, 16);
            this.carteSuivi.TabIndex = 0;
            // 
            // tlpListe
            // 
            this.tlpListe.ColumnCount = 1;
            this.tlpListe.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpListe.Controls.Add(this.tlpFiltres, 0, 0);
            this.tlpListe.Controls.Add(this.tabEmprunts, 0, 1);
            this.tlpListe.Controls.Add(this.tlpBas, 0, 2);
            this.tlpListe.BackColor = System.Drawing.Color.White;
            this.tlpListe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpListe.Name = "tlpListe";
            this.tlpListe.TabIndex = 0;
            this.tlpListe.RowCount = 3;
            this.tlpListe.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpListe.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpListe.RowStyles.Add(new System.Windows.Forms.RowStyle());
            // 
            // tlpFiltres
            // 
            this.tlpFiltres.ColumnCount = 8;
            this.tlpFiltres.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tlpFiltres.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tlpFiltres.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.tlpFiltres.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tlpFiltres.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.tlpFiltres.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tlpFiltres.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpFiltres.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tlpFiltres.Controls.Add(this.chkPeriode, 0, 0);
            this.tlpFiltres.Controls.Add(this.lblDu, 1, 0);
            this.tlpFiltres.Controls.Add(this.dtpDebut, 2, 0);
            this.tlpFiltres.Controls.Add(this.lblAu, 3, 0);
            this.tlpFiltres.Controls.Add(this.dtpFin, 4, 0);
            this.tlpFiltres.Controls.Add(this.lblMembre, 5, 0);
            this.tlpFiltres.Controls.Add(this.cmbMembre, 6, 0);
            this.tlpFiltres.Controls.Add(this.btnFiltrer, 7, 0);
            this.tlpFiltres.AutoSize = true;
            this.tlpFiltres.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tlpFiltres.BackColor = System.Drawing.Color.White;
            this.tlpFiltres.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpFiltres.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.tlpFiltres.Name = "tlpFiltres";
            this.tlpFiltres.TabIndex = 0;
            this.tlpFiltres.RowCount = 1;
            this.tlpFiltres.RowStyles.Add(new System.Windows.Forms.RowStyle());
            // 
            // chkPeriode
            // 
            this.chkPeriode.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.chkPeriode.AutoSize = true;
            this.chkPeriode.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkPeriode.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.chkPeriode.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.chkPeriode.Name = "chkPeriode";
            this.chkPeriode.TabIndex = 0;
            this.chkPeriode.Text = "Filtrer par période :";
            this.chkPeriode.CheckedChanged += new System.EventHandler(this.chkPeriode_CheckedChanged);
            // 
            // lblDu
            // 
            this.lblDu.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblDu.AutoSize = true;
            this.lblDu.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblDu.ForeColor = System.Drawing.Color.FromArgb((int)(((byte)(105))), (int)(((byte)(114))), (int)(((byte)(133))));
            this.lblDu.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblDu.Name = "lblDu";
            this.lblDu.TabIndex = 1;
            this.lblDu.Text = "DU";
            // 
            // dtpDebut
            // 
            this.dtpDebut.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.dtpDebut.Enabled = false;
            this.dtpDebut.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpDebut.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDebut.Margin = new System.Windows.Forms.Padding(0);
            this.dtpDebut.Name = "dtpDebut";
            this.dtpDebut.Size = new System.Drawing.Size(300, 25);
            this.dtpDebut.TabIndex = 2;
            // 
            // lblAu
            // 
            this.lblAu.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblAu.AutoSize = true;
            this.lblAu.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblAu.ForeColor = System.Drawing.Color.FromArgb((int)(((byte)(105))), (int)(((byte)(114))), (int)(((byte)(133))));
            this.lblAu.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblAu.Name = "lblAu";
            this.lblAu.TabIndex = 3;
            this.lblAu.Text = "AU";
            // 
            // dtpFin
            // 
            this.dtpFin.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.dtpFin.Enabled = false;
            this.dtpFin.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpFin.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFin.Margin = new System.Windows.Forms.Padding(0);
            this.dtpFin.Name = "dtpFin";
            this.dtpFin.Size = new System.Drawing.Size(300, 25);
            this.dtpFin.TabIndex = 4;
            // 
            // lblMembre
            // 
            this.lblMembre.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblMembre.AutoSize = true;
            this.lblMembre.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblMembre.ForeColor = System.Drawing.Color.FromArgb((int)(((byte)(105))), (int)(((byte)(114))), (int)(((byte)(133))));
            this.lblMembre.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblMembre.Name = "lblMembre";
            this.lblMembre.TabIndex = 5;
            this.lblMembre.Text = "MEMBRE";
            // 
            // cmbMembre
            // 
            this.cmbMembre.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbMembre.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMembre.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbMembre.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbMembre.Margin = new System.Windows.Forms.Padding(0);
            this.cmbMembre.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.cmbMembre.Name = "cmbMembre";
            this.cmbMembre.Size = new System.Drawing.Size(300, 25);
            this.cmbMembre.TabIndex = 6;
            // 
            // btnFiltrer
            // 
            this.btnFiltrer.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnFiltrer.Icone = "\uE721";
            this.btnFiltrer.Margin = new System.Windows.Forms.Padding(4);
            this.btnFiltrer.Margin = new System.Windows.Forms.Padding(0);
            this.btnFiltrer.Name = "btnFiltrer";
            this.btnFiltrer.Size = new System.Drawing.Size(140, 40);
            this.btnFiltrer.Style = GestionBibliotheque.StyleBouton.Primaire;
            this.btnFiltrer.TabIndex = 7;
            this.btnFiltrer.Text = "&Filtrer";
            this.btnFiltrer.Click += new System.EventHandler(this.btnFiltrer_Click);
            // 
            // tabEmprunts
            // 
            this.tabEmprunts.Controls.Add(this.pageEnCours);
            this.tabEmprunts.Controls.Add(this.pageRetard);
            this.tabEmprunts.Controls.Add(this.pageHistorique);
            this.tabEmprunts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabEmprunts.DrawMode = System.Windows.Forms.TabDrawMode.OwnerDrawFixed;
            this.tabEmprunts.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.tabEmprunts.ItemSize = new System.Drawing.Size(180, 38);
            this.tabEmprunts.Name = "tabEmprunts";
            this.tabEmprunts.Size = new System.Drawing.Size(800, 400);
            this.tabEmprunts.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.tabEmprunts.TabIndex = 1;
            this.tabEmprunts.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.tabEmprunts_DrawItem);
            // 
            // pageEnCours
            // 
            this.pageEnCours.Controls.Add(this.dgvEnCours);
            this.pageEnCours.BackColor = System.Drawing.Color.White;
            this.pageEnCours.Name = "pageEnCours";
            this.pageEnCours.Padding = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.pageEnCours.Size = new System.Drawing.Size(792, 354);
            this.pageEnCours.TabIndex = 0;
            this.pageEnCours.Text = "En cours";
            // 
            // dgvEnCours
            // 
            this.dgvEnCours.AllowUserToAddRows = false;
            this.dgvEnCours.BackgroundColor = System.Drawing.Color.White;
            this.dgvEnCours.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvEnCours.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvEnCours.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvEnCours.MultiSelect = false;
            this.dgvEnCours.Name = "dgvEnCours";
            this.dgvEnCours.ReadOnly = true;
            this.dgvEnCours.RowHeadersVisible = false;
            this.dgvEnCours.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvEnCours.Size = new System.Drawing.Size(600, 300);
            this.dgvEnCours.TabIndex = 0;
            this.dgvEnCours.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.grille_DataBindingComplete);
            // 
            // pageRetard
            // 
            this.pageRetard.Controls.Add(this.dgvRetard);
            this.pageRetard.BackColor = System.Drawing.Color.White;
            this.pageRetard.Name = "pageRetard";
            this.pageRetard.Padding = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.pageRetard.Size = new System.Drawing.Size(792, 354);
            this.pageRetard.TabIndex = 1;
            this.pageRetard.Text = "En retard";
            // 
            // dgvRetard
            // 
            this.dgvRetard.AllowUserToAddRows = false;
            this.dgvRetard.BackgroundColor = System.Drawing.Color.White;
            this.dgvRetard.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvRetard.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRetard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvRetard.MultiSelect = false;
            this.dgvRetard.Name = "dgvRetard";
            this.dgvRetard.ReadOnly = true;
            this.dgvRetard.RowHeadersVisible = false;
            this.dgvRetard.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRetard.Size = new System.Drawing.Size(600, 300);
            this.dgvRetard.TabIndex = 0;
            this.dgvRetard.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.grille_DataBindingComplete);
            // 
            // pageHistorique
            // 
            this.pageHistorique.Controls.Add(this.dgvHistorique);
            this.pageHistorique.BackColor = System.Drawing.Color.White;
            this.pageHistorique.Name = "pageHistorique";
            this.pageHistorique.Padding = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.pageHistorique.Size = new System.Drawing.Size(792, 354);
            this.pageHistorique.TabIndex = 2;
            this.pageHistorique.Text = "Historique";
            // 
            // dgvHistorique
            // 
            this.dgvHistorique.AllowUserToAddRows = false;
            this.dgvHistorique.BackgroundColor = System.Drawing.Color.White;
            this.dgvHistorique.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvHistorique.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvHistorique.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvHistorique.MultiSelect = false;
            this.dgvHistorique.Name = "dgvHistorique";
            this.dgvHistorique.ReadOnly = true;
            this.dgvHistorique.RowHeadersVisible = false;
            this.dgvHistorique.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvHistorique.Size = new System.Drawing.Size(600, 300);
            this.dgvHistorique.TabIndex = 0;
            this.dgvHistorique.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.grille_DataBindingComplete);
            // 
            // tlpBas
            // 
            this.tlpBas.ColumnCount = 3;
            this.tlpBas.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpBas.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tlpBas.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tlpBas.Controls.Add(this.lblLegende, 0, 0);
            this.tlpBas.Controls.Add(this.btnExporter, 1, 0);
            this.tlpBas.Controls.Add(this.btnFermer, 2, 0);
            this.tlpBas.AutoSize = true;
            this.tlpBas.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tlpBas.BackColor = System.Drawing.Color.White;
            this.tlpBas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpBas.Margin = new System.Windows.Forms.Padding(0, 12, 0, 0);
            this.tlpBas.Name = "tlpBas";
            this.tlpBas.TabIndex = 2;
            this.tlpBas.RowCount = 1;
            this.tlpBas.RowStyles.Add(new System.Windows.Forms.RowStyle());
            // 
            // lblLegende
            // 
            this.lblLegende.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblLegende.AutoSize = true;
            this.lblLegende.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblLegende.ForeColor = System.Drawing.Color.FromArgb((int)(((byte)(105))), (int)(((byte)(114))), (int)(((byte)(133))));
            this.lblLegende.Name = "lblLegende";
            this.lblLegende.TabIndex = 0;
            this.lblLegende.Text = "Rouge : en retard   ·   Orange : rendu en retard";
            // 
            // btnExporter
            // 
            this.btnExporter.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnExporter.Icone = "\uE896";
            this.btnExporter.Margin = new System.Windows.Forms.Padding(4);
            this.btnExporter.Name = "btnExporter";
            this.btnExporter.Size = new System.Drawing.Size(280, 40);
            this.btnExporter.Style = GestionBibliotheque.StyleBouton.Accent;
            this.btnExporter.TabIndex = 1;
            this.btnExporter.Text = "E&xporter les retards (CSV)";
            this.btnExporter.Click += new System.EventHandler(this.btnExporter_Click);
            // 
            // btnFermer
            // 
            this.btnFermer.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnFermer.Margin = new System.Windows.Forms.Padding(4);
            this.btnFermer.Name = "btnFermer";
            this.btnFermer.Size = new System.Drawing.Size(150, 40);
            this.btnFermer.Style = GestionBibliotheque.StyleBouton.Secondaire;
            this.btnFermer.TabIndex = 2;
            this.btnFermer.Text = "Fermer";
            this.btnFermer.Click += new System.EventHandler(this.btnFermer_Click);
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
            this.lblIcone.Text = "\uE81C";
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
            this.lblTitre.Text = "Suivi des emprunts";
            // 
            // lblSousTitre
            // 
            this.lblSousTitre.AutoSize = true;
            this.lblSousTitre.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSousTitre.ForeColor = System.Drawing.Color.FromArgb((int)(((byte)(105))), (int)(((byte)(114))), (int)(((byte)(133))));
            this.lblSousTitre.Location = new System.Drawing.Point(92, 46);
            this.lblSousTitre.Name = "lblSousTitre";
            this.lblSousTitre.TabIndex = 2;
            this.lblSousTitre.Text = "Emprunts en cours, retards et historique";
            // 
            // pnlLisere
            // 
            this.pnlLisere.BackColor = System.Drawing.Color.FromArgb((int)(((byte)(200))), (int)(((byte)(155))), (int)(((byte)(60))));
            this.pnlLisere.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlLisere.Name = "pnlLisere";
            this.pnlLisere.Size = new System.Drawing.Size(900, 4);
            this.pnlLisere.TabIndex = 3;
            // 
            // FormSuiviEmprunts
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb((int)(((byte)(243))), (int)(((byte)(245))), (int)(((byte)(250))));
            this.ClientSize = new System.Drawing.Size(1200, 700);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb((int)(((byte)(28))), (int)(((byte)(35))), (int)(((byte)(51))));
            this.MinimumSize = new System.Drawing.Size(980, 560);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Suivi des emprunts - Gestion Bibliothèque";
            this.Controls.Add(this.pnlCorps);
            this.Controls.Add(this.pnlTrait);
            this.Controls.Add(this.pnlEntete);
            this.Controls.Add(this.pnlLisere);
            this.CancelButton = this.btnFermer;
            this.Name = "FormSuiviEmprunts";
            this.Load += new System.EventHandler(this.FormSuiviEmprunts_Load);
            this.pnlEntete.ResumeLayout(false);
            this.pnlEntete.PerformLayout();
            this.tlpBas.ResumeLayout(false);
            this.tlpBas.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistorique)).EndInit();
            this.pageHistorique.ResumeLayout(false);
            this.pageHistorique.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRetard)).EndInit();
            this.pageRetard.ResumeLayout(false);
            this.pageRetard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEnCours)).EndInit();
            this.pageEnCours.ResumeLayout(false);
            this.pageEnCours.PerformLayout();
            this.tabEmprunts.ResumeLayout(false);
            this.tabEmprunts.PerformLayout();
            this.tlpFiltres.ResumeLayout(false);
            this.tlpFiltres.PerformLayout();
            this.tlpListe.ResumeLayout(false);
            this.tlpListe.PerformLayout();
            this.carteSuivi.ResumeLayout(false);
            this.carteSuivi.PerformLayout();
            this.pnlCorps.ResumeLayout(false);
            this.pnlCorps.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlCorps;
        private GestionBibliotheque.Carte carteSuivi;
        private System.Windows.Forms.TableLayoutPanel tlpListe;
        private System.Windows.Forms.TableLayoutPanel tlpFiltres;
        private System.Windows.Forms.CheckBox chkPeriode;
        private System.Windows.Forms.Label lblDu;
        private System.Windows.Forms.DateTimePicker dtpDebut;
        private System.Windows.Forms.Label lblAu;
        private System.Windows.Forms.DateTimePicker dtpFin;
        private System.Windows.Forms.Label lblMembre;
        private System.Windows.Forms.ComboBox cmbMembre;
        private GestionBibliotheque.BoutonArrondi btnFiltrer;
        private System.Windows.Forms.TabControl tabEmprunts;
        private System.Windows.Forms.TabPage pageEnCours;
        private System.Windows.Forms.DataGridView dgvEnCours;
        private System.Windows.Forms.TabPage pageRetard;
        private System.Windows.Forms.DataGridView dgvRetard;
        private System.Windows.Forms.TabPage pageHistorique;
        private System.Windows.Forms.DataGridView dgvHistorique;
        private System.Windows.Forms.TableLayoutPanel tlpBas;
        private System.Windows.Forms.Label lblLegende;
        private GestionBibliotheque.BoutonArrondi btnExporter;
        private GestionBibliotheque.BoutonArrondi btnFermer;
        private System.Windows.Forms.Panel pnlTrait;
        private System.Windows.Forms.Panel pnlEntete;
        private System.Windows.Forms.Label lblIcone;
        private System.Windows.Forms.Label lblTitre;
        private System.Windows.Forms.Label lblSousTitre;
        private System.Windows.Forms.Panel pnlLisere;
    }
}
