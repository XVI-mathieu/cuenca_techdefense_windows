namespace cuenca_techdefense
{
    partial class FrmHistoriquePrix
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
            this.grille = new GrilleTD();
            this.lblInfo = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.grille)).BeginInit();
            this.SuspendLayout();
            // 
            // grille
            // 
            this.grille.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grille.ReadOnly = true;
            this.grille.Location = new System.Drawing.Point(0, 46);
            this.grille.Name = "grille";
            this.grille.Size = new System.Drawing.Size(720, 386);
            this.grille.TabIndex = 0;
            // 
            // lblInfo
            // 
            this.lblInfo.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblInfo.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.lblInfo.Location = new System.Drawing.Point(0, 432);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(720, 34);
            this.lblInfo.TabIndex = 1;
                        this.lblInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // FrmHistoriquePrix
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(720, 466);
            this.Controls.Add(this.grille);
            this.Controls.Add(this.lblInfo);
            this.MinimumSize = new System.Drawing.Size(480, 300);
            this.Name = "FrmHistoriquePrix";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Historique des prix";
            ((System.ComponentModel.ISupportInitialize)(this.grille)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private GrilleTD                   grille;
        private System.Windows.Forms.Label lblInfo;
    }
}
