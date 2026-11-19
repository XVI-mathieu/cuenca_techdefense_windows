namespace cuenca_techdefense
{
    partial class FrmCommandesClient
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
            this.lblTotal = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.grille)).BeginInit();
            this.SuspendLayout();
            // 
            // grille
            // 
            this.grille.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grille.ReadOnly = true;
            this.grille.Location = new System.Drawing.Point(0, 46);
            this.grille.Name = "grille";
            this.grille.Size = new System.Drawing.Size(560, 346);
            this.grille.TabIndex = 0;
            // 
            // lblTotal
            // 
            this.lblTotal.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblTotal.Padding = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.lblTotal.Location = new System.Drawing.Point(0, 392);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(560, 34);
            this.lblTotal.TabIndex = 1;
                        this.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // FrmCommandesClient
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(560, 426);
            this.Controls.Add(this.grille);
            this.Controls.Add(this.lblTotal);
            this.MinimumSize = new System.Drawing.Size(420, 280);
            this.Name = "FrmCommandesClient";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Commandes du client";
            ((System.ComponentModel.ISupportInitialize)(this.grille)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private GrilleTD                   grille;
        private System.Windows.Forms.Label lblTotal;
    }
}
