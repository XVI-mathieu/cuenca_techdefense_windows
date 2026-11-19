namespace cuenca_techdefense
{
    partial class FrmListeClients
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
            this.dgvListeClients = new GrilleTD();
            this.lblClients = new System.Windows.Forms.Label();
            this.cbClients = new System.Windows.Forms.ComboBox();
            this.lblNom = new System.Windows.Forms.Label();
            this.txtNom = new System.Windows.Forms.TextBox();
            this.lblPrenom = new System.Windows.Forms.Label();
            this.txtPrenom = new System.Windows.Forms.TextBox();
            this.btnAjouter = new BoutonTD();
            this.btnModifier = new BoutonTD();
            this.btnSupprimer = new BoutonTD();
            this.btnCommandesClient = new BoutonTD();
            ((System.ComponentModel.ISupportInitialize)(this.dgvListeClients)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvListeClients
            // 
            this.dgvListeClients.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.dgvListeClients.ReadOnly = true;
            this.dgvListeClients.Location = new System.Drawing.Point(14, 60);
            this.dgvListeClients.Name = "dgvListeClients";
            this.dgvListeClients.Size = new System.Drawing.Size(1120, 438);
            this.dgvListeClients.TabIndex = 0;
            // 
            // lblClients
            // 
            this.lblClients.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.lblClients.AutoSize = true;
            this.lblClients.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblClients.Location = new System.Drawing.Point(14, 521);
            this.lblClients.Name = "lblClients";
            this.lblClients.Size = new System.Drawing.Size(50, 23);
            this.lblClients.TabIndex = 1;
            this.lblClients.Text = "Client :";
            // 
            // cbClients
            // 
            this.cbClients.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.cbClients.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
            this.cbClients.FormattingEnabled = true;
            this.cbClients.Location = new System.Drawing.Point(111, 517);
            this.cbClients.Name = "cbClients";
            this.cbClients.Size = new System.Drawing.Size(256, 23);
            this.cbClients.TabIndex = 1;
            this.cbClients.SelectedIndexChanged += new System.EventHandler(this.cbClients_SelectedIndexChanged);
            // 
            // lblNom
            // 
            this.lblNom.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.lblNom.AutoSize = true;
            this.lblNom.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblNom.Location = new System.Drawing.Point(397, 521);
            this.lblNom.Name = "lblNom";
            this.lblNom.Size = new System.Drawing.Size(44, 23);
            this.lblNom.TabIndex = 2;
            this.lblNom.Text = "Nom :";
            // 
            // txtNom
            // 
            this.txtNom.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.txtNom.Location = new System.Drawing.Point(467, 517);
            this.txtNom.Name = "txtNom";
            this.txtNom.Size = new System.Drawing.Size(186, 23);
            this.txtNom.TabIndex = 2;
            // 
            // lblPrenom
            // 
            this.lblPrenom.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.lblPrenom.AutoSize = true;
            this.lblPrenom.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblPrenom.Location = new System.Drawing.Point(672, 521);
            this.lblPrenom.Name = "lblPrenom";
            this.lblPrenom.Size = new System.Drawing.Size(63, 23);
            this.lblPrenom.TabIndex = 3;
            this.lblPrenom.Text = "Prénom :";
            // 
            // txtPrenom
            // 
            this.txtPrenom.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.txtPrenom.Location = new System.Drawing.Point(775, 517);
            this.txtPrenom.Name = "txtPrenom";
            this.txtPrenom.Size = new System.Drawing.Size(186, 23);
            this.txtPrenom.TabIndex = 3;
            // 
            // btnAjouter
            // 
            this.btnAjouter.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.btnAjouter.Location = new System.Drawing.Point(14, 565);
            this.btnAjouter.Name = "btnAjouter";
            this.btnAjouter.Size = new System.Drawing.Size(163, 44);
            this.btnAjouter.TabIndex = 4;
            this.btnAjouter.Text = "Ajouter";
            this.btnAjouter.Click += new System.EventHandler(this.btnAjouter_Click);
            // 
            // btnModifier
            // 
            this.btnModifier.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.btnModifier.Location = new System.Drawing.Point(196, 565);
            this.btnModifier.Name = "btnModifier";
            this.btnModifier.Size = new System.Drawing.Size(163, 44);
            this.btnModifier.TabIndex = 5;
            this.btnModifier.Text = "Modifier";
            this.btnModifier.Click += new System.EventHandler(this.btnModifier_Click);
            // 
            // btnSupprimer
            // 
            this.btnSupprimer.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.btnSupprimer.Location = new System.Drawing.Point(378, 565);
            this.btnSupprimer.Name = "btnSupprimer";
            this.btnSupprimer.Size = new System.Drawing.Size(163, 44);
            this.btnSupprimer.TabIndex = 6;
            this.btnSupprimer.Text = "Supprimer";
            this.btnSupprimer.Click += new System.EventHandler(this.btnSupprimer_Click);
            // 
            // btnCommandesClient
            // 
            this.btnCommandesClient.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.btnCommandesClient.Location = new System.Drawing.Point(560, 565);
            this.btnCommandesClient.Name = "btnCommandesClient";
            this.btnCommandesClient.Size = new System.Drawing.Size(222, 44);
            this.btnCommandesClient.TabIndex = 7;
            this.btnCommandesClient.Text = "Commandes du client";
            this.btnCommandesClient.Click += new System.EventHandler(this.btnCommandesClient_Click);
            // 
            // FrmListeClients
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1148, 628);
            this.Controls.Add(this.dgvListeClients);
            this.Controls.Add(this.lblClients);
            this.Controls.Add(this.cbClients);
            this.Controls.Add(this.lblNom);
            this.Controls.Add(this.txtNom);
            this.Controls.Add(this.lblPrenom);
            this.Controls.Add(this.txtPrenom);
            this.Controls.Add(this.btnAjouter);
            this.Controls.Add(this.btnModifier);
            this.Controls.Add(this.btnSupprimer);
            this.Controls.Add(this.btnCommandesClient);
            this.Name = "FrmListeClients";
            this.Text = "Liste des clients";
            this.Load += new System.EventHandler(this.FrmListeClients_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvListeClients)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private GrilleTD                      dgvListeClients;
        private System.Windows.Forms.Label    lblClients;
        private System.Windows.Forms.ComboBox cbClients;
        private System.Windows.Forms.Label    lblNom;
        private System.Windows.Forms.TextBox  txtNom;
        private System.Windows.Forms.Label    lblPrenom;
        private System.Windows.Forms.TextBox  txtPrenom;
        private BoutonTD                      btnAjouter;
        private BoutonTD                      btnModifier;
        private BoutonTD                      btnSupprimer;
        private BoutonTD                      btnCommandesClient;
    }
}
