using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace cuenca_techdefense
{
    /// <summary>
    /// Générateur de PDF minimal (texte, traits, rectangles) sans bibliothèque externe.
    /// Polices Helvetica / Helvetica-Bold (intégrées à tout lecteur PDF), encodage WinAnsi (accents et €).
    /// Les coordonnées sont en points depuis le COIN HAUT-GAUCHE de la page (A4 = 595 x 842).
    /// </summary>
    internal class PdfSimple
    {
        public const float LARGEUR = 595f;
        public const float HAUTEUR = 842f;

        private readonly List<StringBuilder> pages = new List<StringBuilder>();
        private StringBuilder courante;
        private static readonly Encoding win1252 = Encoding.GetEncoding(1252);

        // Largeurs des caractères ASCII 32..126 de Helvetica (en 1/1000 d'em), pour l'alignement à droite
        private static readonly int[] LARGEURS =
        {
            278, 278, 355, 556, 556, 889, 667, 191, 333, 333, 389, 584, 278, 333, 278, 278,
            556, 556, 556, 556, 556, 556, 556, 556, 556, 556, 278, 278, 584, 584, 584, 556,
            1015, 667, 667, 722, 722, 667, 611, 778, 722, 278, 500, 667, 556, 833, 722, 778,
            667, 778, 722, 667, 611, 722, 667, 944, 667, 667, 611, 278, 278, 278, 469, 556,
            333, 556, 556, 500, 556, 556, 278, 556, 556, 222, 222, 500, 222, 833, 556, 556,
            556, 556, 333, 500, 278, 556, 500, 722, 500, 500, 500, 334, 260, 334, 584
        };

        public int NombrePages { get { return pages.Count; } }

        /// <summary>Démarre une nouvelle page.</summary>
        public void NouvellePage()
        {
            courante = new StringBuilder();
            pages.Add(courante);
        }

        private static string nombre(float v)
        {
            return v.ToString("0.##", CultureInfo.InvariantCulture);
        }

        private static string couleur(int r, int g, int b)
        {
            return nombre(r / 255f) + " " + nombre(g / 255f) + " " + nombre(b / 255f);
        }

        private static string echapper(string texte)
        {
            return texte.Replace("\\", "\\\\").Replace("(", "\\(").Replace(")", "\\)");
        }

        /// <summary>Largeur approximative d'un texte (points).</summary>
        public static float Largeur(string texte, float taille, bool gras)
        {
            float total = 0;
            string decompose = texte.Normalize(NormalizationForm.FormD);
            foreach (char c in decompose)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark) { continue; }
                total += (c >= 32 && c <= 126) ? LARGEURS[c - 32] : 556;
            }
            return total * taille / 1000f * (gras ? 1.06f : 1f);
        }

        /// <summary>Écrit un texte. Si alignDroite est vrai, x est le bord DROIT du texte.</summary>
        public void Texte(float x, float yHaut, float taille, bool gras, string texte, int r, int g, int b, bool alignDroite)
        {
            if (string.IsNullOrEmpty(texte)) { return; }
            if (alignDroite) { x -= Largeur(texte, taille, gras); }
            float y = HAUTEUR - yHaut - taille;       // baseline en repère PDF (origine en bas)
            courante.Append("BT ").Append(couleur(r, g, b)).Append(" rg /").Append(gras ? "F2" : "F1").Append(' ')
                    .Append(nombre(taille)).Append(" Tf ").Append(nombre(x)).Append(' ').Append(nombre(y))
                    .Append(" Td (").Append(echapper(texte)).Append(") Tj ET\n");
        }

        public void Texte(float x, float yHaut, float taille, bool gras, string texte)
        {
            Texte(x, yHaut, taille, gras, texte, 30, 30, 30, false);
        }

        /// <summary>Rectangle plein.</summary>
        public void Rectangle(float x, float yHaut, float largeur, float hauteur, int r, int g, int b)
        {
            courante.Append(couleur(r, g, b)).Append(" rg ").Append(nombre(x)).Append(' ')
                    .Append(nombre(HAUTEUR - yHaut - hauteur)).Append(' ').Append(nombre(largeur)).Append(' ')
                    .Append(nombre(hauteur)).Append(" re f\n");
        }

        /// <summary>Trait horizontal ou oblique.</summary>
        public void Ligne(float x1, float y1Haut, float x2, float y2Haut, float epaisseur, int r, int g, int b)
        {
            courante.Append(nombre(epaisseur)).Append(" w ").Append(couleur(r, g, b)).Append(" RG ")
                    .Append(nombre(x1)).Append(' ').Append(nombre(HAUTEUR - y1Haut)).Append(" m ")
                    .Append(nombre(x2)).Append(' ').Append(nombre(HAUTEUR - y2Haut)).Append(" l S\n");
        }

        /// <summary>Assemble le document (en-tête, objets, table des références) et l'enregistre.</summary>
        public void Enregistrer(string chemin, string titre)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                List<long> positions = new List<long>();
                Action<string> ecrire = delegate (string s) { byte[] o = win1252.GetBytes(s); ms.Write(o, 0, o.Length); };
                Action<int, string> objet = delegate (int numero, string corps)
                {
                    while (positions.Count < numero) { positions.Add(0); }
                    positions[numero - 1] = ms.Position;
                    ecrire(numero + " 0 obj\n" + corps + "\nendobj\n");
                };

                ecrire("%PDF-1.4\n");
                int nbPages = pages.Count;
                // 1 catalogue, 2 liste des pages, 3-4 polices, puis (page, contenu) par page
                objet(1, "<< /Type /Catalog /Pages 2 0 R >>");
                StringBuilder kids = new StringBuilder();
                for (int i = 0; i < nbPages; i++) { kids.Append(5 + i * 2).Append(" 0 R "); }
                objet(2, "<< /Type /Pages /Kids [" + kids + "] /Count " + nbPages + " >>");
                objet(3, "<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica /Encoding /WinAnsiEncoding >>");
                objet(4, "<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica-Bold /Encoding /WinAnsiEncoding >>");
                for (int i = 0; i < nbPages; i++)
                {
                    int numPage = 5 + i * 2, numContenu = 6 + i * 2;
                    objet(numPage, "<< /Type /Page /Parent 2 0 R /MediaBox [0 0 " + nombre(LARGEUR) + " " + nombre(HAUTEUR) + "] " +
                                   "/Resources << /Font << /F1 3 0 R /F2 4 0 R >> >> /Contents " + numContenu + " 0 R >>");
                    string flux = pages[i].ToString();
                    int longueur = win1252.GetByteCount(flux);
                    objet(numContenu, "<< /Length " + longueur + " >>\nstream\n" + flux + "endstream");
                }
                int infoNum = 5 + nbPages * 2;
                objet(infoNum, "<< /Title (" + echapper(titre) + ") /Producer (TechDefense Back Office) >>");

                long debutXref = ms.Position;
                ecrire("xref\n0 " + (positions.Count + 1) + "\n0000000000 65535 f \n");
                foreach (long p in positions) { ecrire(p.ToString("D10") + " 00000 n \n"); }
                ecrire("trailer\n<< /Size " + (positions.Count + 1) + " /Root 1 0 R /Info " + infoNum + " 0 R >>\nstartxref\n" + debutXref + "\n%%EOF\n");
                File.WriteAllBytes(chemin, ms.ToArray());
            }
        }
    }
}
