using System;
using System.Drawing;
using System.Windows.Forms;

namespace cuenca_techdefense
{
    // Contrôles « maison » aux couleurs de TechDefense. Comme leur apparence est écrite dans leur constructeur,
    // Visual Studio les affiche à la conception exactement comme l'application les montre à l'exécution.

    #region FormTD : formulaire de base avec le bandeau titre

    /// <summary>
    /// Formulaire de base de toutes les fenêtres : fond, police et bandeau titre bleu/rouge.
    /// Le titre du bandeau est le Text du formulaire. Les formulaires qui en héritent affichent ce bandeau
    /// dans le Designer (héritage visuel) : leurs contrôles sont placés sous les 46 pixels du bandeau.
    /// </summary>
    public class FormTD : Form
    {
        /// <summary>Hauteur du bandeau titre en pixels.</summary>
        public const int HAUTEUR_BANDEAU = 46;

        private readonly Panel bandeau;
        private readonly Label lblTitreBandeau;

        /// <summary>Construit le fond, la police et le bandeau (titre + liseret rouge + bouton Fermer).</summary>
        public FormTD()
        {
            BackColor = ThemeTechDefense.GrisClair;
            ForeColor = ThemeTechDefense.GrisTexte;
            Font = ThemeTechDefense.Police(9F);

            bandeau = new Panel { Name = "bandeauTD", Dock = DockStyle.Top, Height = HAUTEUR_BANDEAU, BackColor = ThemeTechDefense.Bleu };
            Panel liseret = new Panel { Name = "liseretTD", Dock = DockStyle.Bottom, Height = 3, BackColor = ThemeTechDefense.Rouge };

            lblTitreBandeau = new Label
            {
                Name = "lblTitreTD",
                Dock = DockStyle.Fill,
                ForeColor = ThemeTechDefense.Blanc,
                BackColor = Color.Transparent,
                Font = ThemeTechDefense.PoliceTitre(13F),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(14, 0, 0, 0)
            };

            // Une « page » (Dock = Fill, sans bordure) n'a plus de barre de titre : le bandeau porte alors le bouton Fermer
            Label fermer = new Label
            {
                Name = "lblFermerTD",
                Dock = DockStyle.Right,
                Width = 110,
                Text = "✕  Fermer",
                ForeColor = ThemeTechDefense.Blanc,
                BackColor = Color.Transparent,
                Font = ThemeTechDefense.Police(9.5F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor = Cursors.Hand,
                Visible = false
            };
            fermer.Click += (s, e) => Close();
            fermer.MouseEnter += (s, e) => fermer.BackColor = ThemeTechDefense.Rouge;
            fermer.MouseLeave += (s, e) => fermer.BackColor = Color.Transparent;
            DockChanged += (s, e) => fermer.Visible = Dock == DockStyle.Fill;

            bandeau.Controls.Add(lblTitreBandeau);
            bandeau.Controls.Add(fermer);
            bandeau.Controls.Add(liseret);
            Controls.Add(bandeau);
        }

        /// <summary>
        /// Garde le bandeau « au fond » de la pile des contrôles : les contrôles ancrés (Fill, Bottom...) sont placés
        /// avant lui et ne passent donc pas sous le bandeau.
        /// </summary>
        protected override void OnControlAdded(ControlEventArgs e)
        {
            base.OnControlAdded(e);
            if (bandeau != null && e.Control != bandeau) bandeau.SendToBack();
        }

        /// <summary>Le titre du bandeau suit le Text du formulaire.</summary>
        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            if (lblTitreBandeau != null) lblTitreBandeau.Text = Text;
        }

        /// <summary>À l'exécution seulement : logo de l'application et droits de l'utilisateur (boutons d'écriture masqués pour un lecteur).</summary>
        protected override void OnLoad(EventArgs e)
        {
            if (!DesignMode)
            {
                if (ThemeTechDefense.Icone != null) Icon = ThemeTechDefense.Icone;
                Droits.Appliquer(this);
            }
            base.OnLoad(e);
        }
    }

    #endregion

    #region BoutonTD : bouton plat bleu, rouge pour les actions dangereuses

    /// <summary>
    /// Bouton plat : bleu, ou rouge quand son texte annonce une action dangereuse (Supprimer, Annuler, Fermer, Quitter).
    /// Désactivé, il devient gris clair.
    /// </summary>
    public class BoutonTD : Button
    {
        public BoutonTD()
        {
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            UseVisualStyleBackColor = false;
            ForeColor = ThemeTechDefense.Blanc;
            Font = ThemeTechDefense.Police(9F, FontStyle.Bold);
            Cursor = Cursors.Hand;
            MettreAJourCouleurs();
        }

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            MettreAJourCouleurs();
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            MettreAJourCouleurs();
        }

        /// <summary>Choisit les couleurs selon le texte du bouton et son état (actif ou non).</summary>
        private void MettreAJourCouleurs()
        {
            string t = (Text ?? "").ToLowerInvariant();
            bool danger = t.Contains("supprim") || t.Contains("annul") || t.Contains("fermer") || t.Contains("quitter");

            BackColor = !Enabled ? ThemeTechDefense.BleuClair : danger ? ThemeTechDefense.Rouge : ThemeTechDefense.Bleu;
            Color survol = danger ? ThemeTechDefense.RougeFonce : ThemeTechDefense.BleuFonce;
            FlatAppearance.MouseOverBackColor = survol;
            FlatAppearance.MouseDownBackColor = survol;
        }
    }

    #endregion

    #region GrilleTD : grille de données stylée

    /// <summary>
    /// Grille de données aux couleurs de TechDefense. Après chaque chargement de données, ses colonnes sont mises en forme
    /// (titres lisibles, prix en euros, clés étrangères masquées).
    /// </summary>
    public class GrilleTD : DataGridView
    {
        public GrilleTD()
        {
            ThemeTechDefense.StyleGrille(this);
        }
    }

    #endregion

    #region Éléments de la fenêtre principale

    /// <summary>Bande tricolore bleu / blanc / rouge (liseret du bandeau de la fenêtre principale).</summary>
    public class PanelTricolore : Panel
    {
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            int tiers = Width / 3;
            using (SolidBrush bleu = new SolidBrush(ThemeTechDefense.Bleu))
            using (SolidBrush blanc = new SolidBrush(ThemeTechDefense.Blanc))
            using (SolidBrush rouge = new SolidBrush(ThemeTechDefense.Rouge))
            {
                e.Graphics.FillRectangle(bleu, 0, 0, tiers, Height);
                e.Graphics.FillRectangle(blanc, tiers, 0, tiers, Height);
                e.Graphics.FillRectangle(rouge, 2 * tiers, 0, Width - 2 * tiers, Height);
            }
        }
    }

    /// <summary>Barre de menus horizontale bleu foncé, survol rouge ; le texte des sous-menus est foncé sur fond blanc.</summary>
    public class MenuTD : MenuStrip
    {
        public MenuTD()
        {
            Dock = DockStyle.Top;
            LayoutStyle = ToolStripLayoutStyle.HorizontalStackWithOverflow;
            BackColor = ThemeTechDefense.BleuFonce;
            ForeColor = ThemeTechDefense.Blanc;
            Font = ThemeTechDefense.Police(9.5F, FontStyle.Bold);
            Padding = new Padding(10, 4, 0, 4);
            Renderer = new RenduMenuTD();
        }

        /// <summary>Texte blanc dans la barre, foncé dans les menus déroulants.</summary>
        private class RenduMenuTD : ToolStripProfessionalRenderer
        {
            public RenduMenuTD() : base(new CouleursMenuTD()) { }

            protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
            {
                e.TextColor = e.Item.OwnerItem == null ? ThemeTechDefense.Blanc : ThemeTechDefense.GrisTexte;
                if (e.Item.OwnerItem != null) e.TextFont = ThemeTechDefense.Police(9F);
                base.OnRenderItemText(e);
            }
        }

        /// <summary>Couleurs de survol et de bordure du menu.</summary>
        private class CouleursMenuTD : ProfessionalColorTable
        {
            public CouleursMenuTD() { UseSystemColors = false; }
            public override Color MenuItemSelected              { get { return ThemeTechDefense.Rouge; } }
            public override Color MenuItemSelectedGradientBegin { get { return ThemeTechDefense.Rouge; } }
            public override Color MenuItemSelectedGradientEnd   { get { return ThemeTechDefense.Rouge; } }
            public override Color MenuItemPressedGradientBegin  { get { return ThemeTechDefense.Rouge; } }
            public override Color MenuItemPressedGradientMiddle { get { return ThemeTechDefense.Rouge; } }
            public override Color MenuItemPressedGradientEnd    { get { return ThemeTechDefense.Rouge; } }
            public override Color MenuItemBorder                { get { return ThemeTechDefense.Rouge; } }
            public override Color MenuBorder                    { get { return ThemeTechDefense.BleuClair; } }
            public override Color ToolStripDropDownBackground   { get { return ThemeTechDefense.Blanc; } }
            public override Color ImageMarginGradientBegin      { get { return ThemeTechDefense.BleuPale; } }
            public override Color ImageMarginGradientMiddle     { get { return ThemeTechDefense.BleuPale; } }
            public override Color ImageMarginGradientEnd        { get { return ThemeTechDefense.BleuPale; } }
            public override Color MenuStripGradientBegin        { get { return ThemeTechDefense.BleuFonce; } }
            public override Color MenuStripGradientEnd          { get { return ThemeTechDefense.BleuFonce; } }
            public override Color SeparatorDark                 { get { return ThemeTechDefense.BleuClair; } }
        }
    }

    #endregion
}
