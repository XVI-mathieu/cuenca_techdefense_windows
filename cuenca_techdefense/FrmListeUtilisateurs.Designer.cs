namespace cuenca_techdefense
{
    partial class FrmListeUtilisateurs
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
            this.dgvListeUtilisateurs = new GrilleTD();
            this.lblLogin = new System.Windows.Forms.Label();
            this.txtLogin = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.chkIsAdmin = new System.Windows.Forms.CheckBox();
            this.btnPromouvoir = new BoutonTD();
            this.btnRetirerAdmin = new BoutonTD();
            this.btnReinitialiseMdp = new BoutonTD();
            this.btnSupprimer = new BoutonTD();
            this.btnActualiser = new BoutonTD();
            this.cbRole = new System.Windows.Forms.ComboBox();
            this.btnAppliquerRole = new BoutonTD();
            ((System.ComponentModel.ISupportInitialize)(this.dgvListeUtilisateurs)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvListeUtilisateurs
            // 
            this.dgvListeUtilisateurs.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.dgvListeUtilisateurs.ReadOnly = true;
            this.dgvListeUtilisateurs.MultiSelect = false;
            this.dgvListeUtilisateurs.Location = new System.Drawing.Point(12, 101);
            this.dgvListeUtilisateurs.Name = "dgvListeUtilisateurs";
            this.dgvListeUtilisateurs.Size = new System.Drawing.Size(780, 280);
            this.dgvListeUtilisateurs.TabIndex = 1;
            this.dgvListeUtilisateurs.SelectionChanged += new System.EventHandler(this.dgvListeUtilisateurs_SelectionChanged);
            // 
            // lblLogin
            // 
            this.lblLogin.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.lblLogin.Location = new System.Drawing.Point(12, 401);
            this.lblLogin.Name = "lblLogin";
            this.lblLogin.Size = new System.Drawing.Size(80, 23);
            this.lblLogin.TabIndex = 2;
            this.lblLogin.Text = "Login :";
            this.lblLogin.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtLogin
            // 
            this.txtLogin.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.txtLogin.ReadOnly = true;
            this.txtLogin.Location = new System.Drawing.Point(100, 401);
            this.txtLogin.Name = "txtLogin";
            this.txtLogin.Size = new System.Drawing.Size(160, 23);
            this.txtLogin.TabIndex = 3;
            // 
            // lblEmail
            // 
            this.lblEmail.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.lblEmail.Location = new System.Drawing.Point(275, 401);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(59, 23);
            this.lblEmail.TabIndex = 4;
            this.lblEmail.Text = "Email :";
            this.lblEmail.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtEmail
            // 
            this.txtEmail.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.txtEmail.ReadOnly = true;
            this.txtEmail.Location = new System.Drawing.Point(340, 401);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(250, 23);
            this.txtEmail.TabIndex = 5;
            // 
            // chkIsAdmin
            // 
            this.chkIsAdmin.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.chkIsAdmin.Enabled = false;
            this.chkIsAdmin.UseVisualStyleBackColor = true;
            this.chkIsAdmin.Location = new System.Drawing.Point(610, 403);
            this.chkIsAdmin.Name = "chkIsAdmin";
            this.chkIsAdmin.Size = new System.Drawing.Size(80, 20);
            this.chkIsAdmin.TabIndex = 6;
            this.chkIsAdmin.Text = "Admin";
            // 
            // btnPromouvoir
            // 
            this.btnPromouvoir.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.btnPromouvoir.Location = new System.Drawing.Point(12, 441);
            this.btnPromouvoir.Name = "btnPromouvoir";
            this.btnPromouvoir.Size = new System.Drawing.Size(150, 30);
            this.btnPromouvoir.TabIndex = 7;
            this.btnPromouvoir.Text = "Promouvoir Admin";
            this.btnPromouvoir.Click += new System.EventHandler(this.btnPromouvoir_Click);
            // 
            // btnRetirerAdmin
            // 
            this.btnRetirerAdmin.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.btnRetirerAdmin.Location = new System.Drawing.Point(175, 441);
            this.btnRetirerAdmin.Name = "btnRetirerAdmin";
            this.btnRetirerAdmin.Size = new System.Drawing.Size(150, 30);
            this.btnRetirerAdmin.TabIndex = 8;
            this.btnRetirerAdmin.Text = "Retirer Admin";
            this.btnRetirerAdmin.Click += new System.EventHandler(this.btnRetirerAdmin_Click);
            // 
            // btnReinitialiseMdp
            // 
            this.btnReinitialiseMdp.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.btnReinitialiseMdp.Location = new System.Drawing.Point(338, 441);
            this.btnReinitialiseMdp.Name = "btnReinitialiseMdp";
            this.btnReinitialiseMdp.Size = new System.Drawing.Size(170, 30);
            this.btnReinitialiseMdp.TabIndex = 9;
            this.btnReinitialiseMdp.Text = "Réinitialiser MDP";
            this.btnReinitialiseMdp.Click += new System.EventHandler(this.btnReinitialiseMdp_Click);
            // 
            // btnSupprimer
            // 
            this.btnSupprimer.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.btnSupprimer.Location = new System.Drawing.Point(522, 441);
            this.btnSupprimer.Name = "btnSupprimer";
            this.btnSupprimer.Size = new System.Drawing.Size(130, 30);
            this.btnSupprimer.TabIndex = 10;
            this.btnSupprimer.Text = "Supprimer";
            this.btnSupprimer.Click += new System.EventHandler(this.btnSupprimer_Click);
            // 
            // btnActualiser
            // 
            this.btnActualiser.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.btnActualiser.Location = new System.Drawing.Point(666, 441);
            this.btnActualiser.Name = "btnActualiser";
            this.btnActualiser.Size = new System.Drawing.Size(126, 30);
            this.btnActualiser.TabIndex = 11;
            this.btnActualiser.Text = "Actualiser";
            this.btnActualiser.Click += new System.EventHandler(this.btnActualiser_Click);
            // 
            // cbRole
            // 
            this.cbRole.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.cbRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbRole.FormattingEnabled = true;
            this.cbRole.Items.AddRange(new object[] {
            "lecteur",
            "gestionnaire",
            "admin"});
            this.cbRole.Location = new System.Drawing.Point(205, 554);
            this.cbRole.Name = "cbRole";
            this.cbRole.Size = new System.Drawing.Size(174, 23);
            this.cbRole.TabIndex = 12;
            // 
            // btnAppliquerRole
            // 
            this.btnAppliquerRole.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.btnAppliquerRole.Location = new System.Drawing.Point(14, 548);
            this.btnAppliquerRole.Name = "btnAppliquerRole";
            this.btnAppliquerRole.Size = new System.Drawing.Size(175, 35);
            this.btnAppliquerRole.TabIndex = 13;
            this.btnAppliquerRole.Text = "Appliquer le rôle";
            this.btnAppliquerRole.Click += new System.EventHandler(this.btnAppliquerRole_Click);
            // 
            // FrmListeUtilisateurs
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(808, 606);
            this.Controls.Add(this.dgvListeUtilisateurs);
            this.Controls.Add(this.lblLogin);
            this.Controls.Add(this.txtLogin);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.chkIsAdmin);
            this.Controls.Add(this.btnPromouvoir);
            this.Controls.Add(this.btnRetirerAdmin);
            this.Controls.Add(this.btnReinitialiseMdp);
            this.Controls.Add(this.btnSupprimer);
            this.Controls.Add(this.btnActualiser);
            this.Controls.Add(this.cbRole);
            this.Controls.Add(this.btnAppliquerRole);
            this.Name = "FrmListeUtilisateurs";
            this.Text = "Gestion Utilisateurs";
            this.Load += new System.EventHandler(this.FrmListeUtilisateurs_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvListeUtilisateurs)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private GrilleTD                      dgvListeUtilisateurs;
        private System.Windows.Forms.Label    lblLogin;
        private System.Windows.Forms.TextBox  txtLogin;
        private System.Windows.Forms.Label    lblEmail;
        private System.Windows.Forms.TextBox  txtEmail;
        private System.Windows.Forms.CheckBox chkIsAdmin;
        private BoutonTD                      btnPromouvoir;
        private BoutonTD                      btnRetirerAdmin;
        private BoutonTD                      btnReinitialiseMdp;
        private BoutonTD                      btnSupprimer;
        private BoutonTD                      btnActualiser;
        private System.Windows.Forms.ComboBox cbRole;
        private BoutonTD                      btnAppliquerRole;
    }
}
