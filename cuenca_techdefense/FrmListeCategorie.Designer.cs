namespace cuenca_techdefense
{
    partial class FrmListeCategorie
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur Windows Form

        private void InitializeComponent()
        {
            this.lblCategorie = new System.Windows.Forms.Label();
            this.cbCategorie = new System.Windows.Forms.ComboBox();
            this.lblLibelle = new System.Windows.Forms.Label();
            this.txtLibelle = new System.Windows.Forms.TextBox();
            this.btnAjouter = new BoutonTD();
            this.btnModifier = new BoutonTD();
            this.btnSupprimer = new BoutonTD();
            this.dgvListeCategorie = new GrilleTD();
            ((System.ComponentModel.ISupportInitialize)(this.dgvListeCategorie)).BeginInit();
            this.SuspendLayout();
            // 
            // lblCategorie
            // 
            this.lblCategorie.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.lblCategorie.AutoSize = true;
            this.lblCategorie.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCategorie.Location = new System.Drawing.Point(14, 520);
            this.lblCategorie.Name = "lblCategorie";
            this.lblCategorie.Size = new System.Drawing.Size(75, 23);
            this.lblCategorie.TabIndex = 7;
            this.lblCategorie.Text = "Categorie :";
            // 
            // cbCategorie
            // 
            this.cbCategorie.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.cbCategorie.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
            this.cbCategorie.FormattingEnabled = true;
            this.cbCategorie.Location = new System.Drawing.Point(128, 520);
            this.cbCategorie.Name = "cbCategorie";
            this.cbCategorie.Size = new System.Drawing.Size(256, 23);
            this.cbCategorie.TabIndex = 8;
            this.cbCategorie.SelectedIndexChanged += new System.EventHandler(this.cbCategorie_SelectedIndexChanged);
            // 
            // lblLibelle
            // 
            this.lblLibelle.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.lblLibelle.AutoSize = true;
            this.lblLibelle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblLibelle.Location = new System.Drawing.Point(397, 520);
            this.lblLibelle.Name = "lblLibelle";
            this.lblLibelle.Size = new System.Drawing.Size(44, 23);
            this.lblLibelle.TabIndex = 9;
            this.lblLibelle.Text = "Nom :";
            // 
            // txtLibelle
            // 
            this.txtLibelle.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.txtLibelle.Location = new System.Drawing.Point(467, 516);
            this.txtLibelle.Name = "txtLibelle";
            this.txtLibelle.Size = new System.Drawing.Size(186, 23);
            this.txtLibelle.TabIndex = 10;
            // 
            // btnAjouter
            // 
            this.btnAjouter.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.btnAjouter.Location = new System.Drawing.Point(14, 564);
            this.btnAjouter.Name = "btnAjouter";
            this.btnAjouter.Size = new System.Drawing.Size(163, 44);
            this.btnAjouter.TabIndex = 13;
            this.btnAjouter.Text = "Ajouter";
            this.btnAjouter.Click += new System.EventHandler(this.btnAjouter_Click);
            // 
            // btnModifier
            // 
            this.btnModifier.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.btnModifier.Location = new System.Drawing.Point(196, 564);
            this.btnModifier.Name = "btnModifier";
            this.btnModifier.Size = new System.Drawing.Size(163, 44);
            this.btnModifier.TabIndex = 14;
            this.btnModifier.Text = "Modifier";
            this.btnModifier.Click += new System.EventHandler(this.btnModifier_Click);
            // 
            // btnSupprimer
            // 
            this.btnSupprimer.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.btnSupprimer.Location = new System.Drawing.Point(378, 564);
            this.btnSupprimer.Name = "btnSupprimer";
            this.btnSupprimer.Size = new System.Drawing.Size(163, 44);
            this.btnSupprimer.TabIndex = 15;
            this.btnSupprimer.Text = "Supprimer";
            this.btnSupprimer.Click += new System.EventHandler(this.btnSupprimer_Click);
            // 
            // dgvListeCategorie
            // 
            this.dgvListeCategorie.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.dgvListeCategorie.ReadOnly = true;
            this.dgvListeCategorie.Location = new System.Drawing.Point(14, 60);
            this.dgvListeCategorie.Name = "dgvListeCategorie";
            this.dgvListeCategorie.Size = new System.Drawing.Size(1120, 438);
            this.dgvListeCategorie.TabIndex = 1;
            this.dgvListeCategorie.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvListeCategorie_CellContentClick);
            // 
            // FrmListeCategorie
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1148, 628);
            this.Controls.Add(this.lblCategorie);
            this.Controls.Add(this.cbCategorie);
            this.Controls.Add(this.lblLibelle);
            this.Controls.Add(this.txtLibelle);
            this.Controls.Add(this.btnAjouter);
            this.Controls.Add(this.btnModifier);
            this.Controls.Add(this.btnSupprimer);
            this.Controls.Add(this.dgvListeCategorie);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmListeCategorie";
            this.Text = "Liste des catégories";
            this.Load += new System.EventHandler(this.FrmListeCategorie_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvListeCategorie)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label    lblCategorie;
        private System.Windows.Forms.ComboBox cbCategorie;
        private System.Windows.Forms.Label    lblLibelle;
        private System.Windows.Forms.TextBox  txtLibelle;
        private BoutonTD                      btnAjouter;
        private BoutonTD                      btnModifier;
        private BoutonTD                      btnSupprimer;
        private GrilleTD                      dgvListeCategorie;
    }
}
