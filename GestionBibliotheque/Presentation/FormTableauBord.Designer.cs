namespace GestionBibliotheque
{
    partial class FormTableauBord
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
            this.carteLivres = new GestionBibliotheque.CarteChiffre();
            this.carteMembres = new GestionBibliotheque.CarteChiffre();
            this.carteEnCours = new GestionBibliotheque.CarteChiffre();
            this.carteRetards = new GestionBibliotheque.CarteChiffre();
            this.carteTop = new GestionBibliotheque.Carte();
            this.dgvTop5 = new System.Windows.Forms.DataGridView();
            this.carteGraphique = new GestionBibliotheque.Carte();
            this.pnlGraphique = new System.Windows.Forms.Panel();
            this.pnlTrait = new System.Windows.Forms.Panel();
            this.pnlEntete = new System.Windows.Forms.Panel();
            this.lblIcone = new System.Windows.Forms.Label();
            this.lblTitre = new System.Windows.Forms.Label();
            this.lblSousTitre = new System.Windows.Forms.Label();
            this.pnlLisere = new System.Windows.Forms.Panel();
            this.tlpDisposition.SuspendLayout();
            this.carteTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTop5)).BeginInit();
            this.carteGraphique.SuspendLayout();
            this.pnlEntete.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlpDisposition
            // 
            this.tlpDisposition.ColumnCount = 4;
            this.tlpDisposition.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpDisposition.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpDisposition.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpDisposition.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpDisposition.Controls.Add(this.carteLivres, 0, 0);
            this.tlpDisposition.Controls.Add(this.carteMembres, 1, 0);
            this.tlpDisposition.Controls.Add(this.carteEnCours, 2, 0);
            this.tlpDisposition.Controls.Add(this.carteRetards, 3, 0);
            this.tlpDisposition.Controls.Add(this.carteTop, 0, 1);
            this.tlpDisposition.Controls.Add(this.carteGraphique, 2, 1);
            this.tlpDisposition.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpDisposition.Name = "tlpDisposition";
            this.tlpDisposition.Padding = new System.Windows.Forms.Padding(12);
            this.tlpDisposition.TabIndex = 0;
            this.tlpDisposition.RowCount = 2;
            this.tlpDisposition.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.tlpDisposition.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpDisposition.SetColumnSpan(this.carteTop, 2);
            this.tlpDisposition.SetColumnSpan(this.carteGraphique, 2);
            // 
            // carteLivres
            // 
            this.carteLivres.Couleur = System.Drawing.Color.FromArgb((int)(((byte)(37))), (int)(((byte)(72))), (int)(((byte)(140))));
            this.carteLivres.Dock = System.Windows.Forms.DockStyle.Fill;
            this.carteLivres.Icone = "\uE8F1";
            this.carteLivres.Legende = "Livres au catalogue";
            this.carteLivres.Margin = new System.Windows.Forms.Padding(6);
            this.carteLivres.Name = "carteLivres";
            this.carteLivres.TabIndex = 0;
            // 
            // carteMembres
            // 
            this.carteMembres.Couleur = System.Drawing.Color.FromArgb((int)(((byte)(0))), (int)(((byte)(128))), (int)(((byte)(140))));
            this.carteMembres.Dock = System.Windows.Forms.DockStyle.Fill;
            this.carteMembres.Icone = "\uE716";
            this.carteMembres.Legende = "Membres inscrits";
            this.carteMembres.Margin = new System.Windows.Forms.Padding(6);
            this.carteMembres.Name = "carteMembres";
            this.carteMembres.TabIndex = 1;
            // 
            // carteEnCours
            // 
            this.carteEnCours.Couleur = System.Drawing.Color.FromArgb((int)(((byte)(200))), (int)(((byte)(155))), (int)(((byte)(60))));
            this.carteEnCours.Dock = System.Windows.Forms.DockStyle.Fill;
            this.carteEnCours.Icone = "\uE736";
            this.carteEnCours.Legende = "Emprunts en cours";
            this.carteEnCours.Margin = new System.Windows.Forms.Padding(6);
            this.carteEnCours.Name = "carteEnCours";
            this.carteEnCours.TabIndex = 2;
            // 
            // carteRetards
            // 
            this.carteRetards.Couleur = System.Drawing.Color.FromArgb((int)(((byte)(185))), (int)(((byte)(40))), (int)(((byte)(50))));
            this.carteRetards.Dock = System.Windows.Forms.DockStyle.Fill;
            this.carteRetards.Icone = "\uE7BA";
            this.carteRetards.Legende = "Emprunts en retard";
            this.carteRetards.Margin = new System.Windows.Forms.Padding(6);
            this.carteRetards.Name = "carteRetards";
            this.carteRetards.TabIndex = 3;
            // 
            // carteTop
            // 
            this.carteTop.Controls.Add(this.dgvTop5);
            this.carteTop.Dock = System.Windows.Forms.DockStyle.Fill;
            this.carteTop.Margin = new System.Windows.Forms.Padding(6);
            this.carteTop.Name = "carteTop";
            this.carteTop.TabIndex = 4;
            this.carteTop.Titre = "Top 5 des livres les plus empruntés";
            // 
            // dgvTop5
            // 
            this.dgvTop5.AllowUserToAddRows = false;
            this.dgvTop5.BackgroundColor = System.Drawing.Color.White;
            this.dgvTop5.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvTop5.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTop5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTop5.MultiSelect = false;
            this.dgvTop5.Name = "dgvTop5";
            this.dgvTop5.ReadOnly = true;
            this.dgvTop5.RowHeadersVisible = false;
            this.dgvTop5.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTop5.Size = new System.Drawing.Size(600, 300);
            this.dgvTop5.TabIndex = 0;
            // 
            // carteGraphique
            // 
            this.carteGraphique.Controls.Add(this.pnlGraphique);
            this.carteGraphique.Dock = System.Windows.Forms.DockStyle.Fill;
            this.carteGraphique.Margin = new System.Windows.Forms.Padding(6);
            this.carteGraphique.Name = "carteGraphique";
            this.carteGraphique.TabIndex = 5;
            this.carteGraphique.Titre = "Nombre de livres par catégorie";
            // 
            // pnlGraphique
            // 
            this.pnlGraphique.BackColor = System.Drawing.Color.White;
            this.pnlGraphique.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGraphique.Name = "pnlGraphique";
            this.pnlGraphique.TabIndex = 0;
            this.pnlGraphique.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlGraphique_Paint);
            this.pnlGraphique.Resize += new System.EventHandler(this.pnlGraphique_Resize);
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
            this.lblIcone.Text = "\uE9D2";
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
            this.lblTitre.Text = "Tableau de bord";
            // 
            // lblSousTitre
            // 
            this.lblSousTitre.AutoSize = true;
            this.lblSousTitre.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSousTitre.ForeColor = System.Drawing.Color.FromArgb((int)(((byte)(105))), (int)(((byte)(114))), (int)(((byte)(133))));
            this.lblSousTitre.Location = new System.Drawing.Point(92, 46);
            this.lblSousTitre.Name = "lblSousTitre";
            this.lblSousTitre.TabIndex = 2;
            this.lblSousTitre.Text = "La bibliothèque en chiffres";
            // 
            // pnlLisere
            // 
            this.pnlLisere.BackColor = System.Drawing.Color.FromArgb((int)(((byte)(200))), (int)(((byte)(155))), (int)(((byte)(60))));
            this.pnlLisere.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlLisere.Name = "pnlLisere";
            this.pnlLisere.Size = new System.Drawing.Size(900, 4);
            this.pnlLisere.TabIndex = 3;
            // 
            // FormTableauBord
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb((int)(((byte)(243))), (int)(((byte)(245))), (int)(((byte)(250))));
            this.ClientSize = new System.Drawing.Size(1150, 700);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb((int)(((byte)(28))), (int)(((byte)(35))), (int)(((byte)(51))));
            this.MinimumSize = new System.Drawing.Size(900, 600);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Tableau de bord - Gestion Bibliothèque";
            this.Controls.Add(this.tlpDisposition);
            this.Controls.Add(this.pnlTrait);
            this.Controls.Add(this.pnlEntete);
            this.Controls.Add(this.pnlLisere);
            this.Name = "FormTableauBord";
            this.Load += new System.EventHandler(this.FormTableauBord_Load);
            this.pnlEntete.ResumeLayout(false);
            this.pnlEntete.PerformLayout();
            this.carteGraphique.ResumeLayout(false);
            this.carteGraphique.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTop5)).EndInit();
            this.carteTop.ResumeLayout(false);
            this.carteTop.PerformLayout();
            this.tlpDisposition.ResumeLayout(false);
            this.tlpDisposition.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpDisposition;
        private GestionBibliotheque.CarteChiffre carteLivres;
        private GestionBibliotheque.CarteChiffre carteMembres;
        private GestionBibliotheque.CarteChiffre carteEnCours;
        private GestionBibliotheque.CarteChiffre carteRetards;
        private GestionBibliotheque.Carte carteTop;
        private System.Windows.Forms.DataGridView dgvTop5;
        private GestionBibliotheque.Carte carteGraphique;
        private System.Windows.Forms.Panel pnlGraphique;
        private System.Windows.Forms.Panel pnlTrait;
        private System.Windows.Forms.Panel pnlEntete;
        private System.Windows.Forms.Label lblIcone;
        private System.Windows.Forms.Label lblTitre;
        private System.Windows.Forms.Label lblSousTitre;
        private System.Windows.Forms.Panel pnlLisere;
    }
}
