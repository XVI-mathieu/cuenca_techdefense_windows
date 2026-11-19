namespace cuenca_techdefense
{
    partial class FrmListeFournisseurs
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
            this.cbFournisseurs = new System.Windows.Forms.ComboBox();
            this.lblNom = new System.Windows.Forms.Label();
            this.txtNom = new System.Windows.Forms.TextBox();
            this.lblVille = new System.Windows.Forms.Label();
            this.txtVille = new System.Windows.Forms.TextBox();
            this.btnAjouter = new BoutonTD();
            this.btnModifier = new BoutonTD();
            this.btnSupprimer = new BoutonTD();
            this.dgvListeFournisseurs = new GrilleTD();
            ((System.ComponentModel.ISupportInitialize)(this.dgvListeFournisseurs)).BeginInit();
            this.SuspendLayout();
            // 
            // cbFournisseurs
            // 
            this.cbFournisseurs.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbFournisseurs.FormattingEnabled = true;
            this.cbFournisseurs.Location = new System.Drawing.Point(12, 101);
            this.cbFournisseurs.Name = "cbFournisseurs";
            this.cbFournisseurs.Size = new System.Drawing.Size(300, 23);
            this.cbFournisseurs.TabIndex = 1;
            this.cbFournisseurs.SelectedIndexChanged += new System.EventHandler(this.cbFournisseurs_SelectedIndexChanged);
            // 
            // lblNom
            // 
            this.lblNom.Location = new System.Drawing.Point(330, 101);
            this.lblNom.Name = "lblNom";
            this.lblNom.Size = new System.Drawing.Size(59, 23);
            this.lblNom.TabIndex = 2;
            this.lblNom.Text = "Nom :";
            this.lblNom.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtNom
            // 
            this.txtNom.ReadOnly = true;
            this.txtNom.Location = new System.Drawing.Point(400, 101);
            this.txtNom.Name = "txtNom";
            this.txtNom.Size = new System.Drawing.Size(180, 23);
            this.txtNom.TabIndex = 3;
            // 
            // lblVille
            // 
            this.lblVille.Location = new System.Drawing.Point(600, 101);
            this.lblVille.Name = "lblVille";
            this.lblVille.Size = new System.Drawing.Size(50, 23);
            this.lblVille.TabIndex = 4;
            this.lblVille.Text = "Ville :";
            this.lblVille.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtVille
            // 
            this.txtVille.ReadOnly = true;
            this.txtVille.Location = new System.Drawing.Point(654, 101);
            this.txtVille.Name = "txtVille";
            this.txtVille.Size = new System.Drawing.Size(130, 23);
            this.txtVille.TabIndex = 5;
            // 
            // btnAjouter
            // 
            this.btnAjouter.Location = new System.Drawing.Point(12, 141);
            this.btnAjouter.Name = "btnAjouter";
            this.btnAjouter.Size = new System.Drawing.Size(100, 30);
            this.btnAjouter.TabIndex = 6;
            this.btnAjouter.Text = "Ajouter";
            this.btnAjouter.Click += new System.EventHandler(this.btnAjouter_Click);
            // 
            // btnModifier
            // 
            this.btnModifier.Location = new System.Drawing.Point(125, 141);
            this.btnModifier.Name = "btnModifier";
            this.btnModifier.Size = new System.Drawing.Size(100, 30);
            this.btnModifier.TabIndex = 7;
            this.btnModifier.Text = "Modifier";
            this.btnModifier.Click += new System.EventHandler(this.btnModifier_Click);
            // 
            // btnSupprimer
            // 
            this.btnSupprimer.Location = new System.Drawing.Point(238, 141);
            this.btnSupprimer.Name = "btnSupprimer";
            this.btnSupprimer.Size = new System.Drawing.Size(100, 30);
            this.btnSupprimer.TabIndex = 8;
            this.btnSupprimer.Text = "Supprimer";
            this.btnSupprimer.Click += new System.EventHandler(this.btnSupprimer_Click);
            // 
            // dgvListeFournisseurs
            // 
            this.dgvListeFournisseurs.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.dgvListeFournisseurs.ReadOnly = true;
            this.dgvListeFournisseurs.Location = new System.Drawing.Point(12, 186);
            this.dgvListeFournisseurs.Name = "dgvListeFournisseurs";
            this.dgvListeFournisseurs.Size = new System.Drawing.Size(770, 340);
            this.dgvListeFournisseurs.TabIndex = 9;
            // 
            // FrmListeFournisseurs
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(800, 546);
            this.Controls.Add(this.cbFournisseurs);
            this.Controls.Add(this.lblNom);
            this.Controls.Add(this.txtNom);
            this.Controls.Add(this.lblVille);
            this.Controls.Add(this.txtVille);
            this.Controls.Add(this.btnAjouter);
            this.Controls.Add(this.btnModifier);
            this.Controls.Add(this.btnSupprimer);
            this.Controls.Add(this.dgvListeFournisseurs);
            this.Name = "FrmListeFournisseurs";
            this.Text = "Fournisseurs";
            this.Load += new System.EventHandler(this.FrmListeFournisseurs_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvListeFournisseurs)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.ComboBox cbFournisseurs;
        private System.Windows.Forms.Label    lblNom;
        private System.Windows.Forms.TextBox  txtNom;
        private System.Windows.Forms.Label    lblVille;
        private System.Windows.Forms.TextBox  txtVille;
        private BoutonTD                      btnAjouter;
        private BoutonTD                      btnModifier;
        private BoutonTD                      btnSupprimer;
        private GrilleTD                      dgvListeFournisseurs;
    }
}
