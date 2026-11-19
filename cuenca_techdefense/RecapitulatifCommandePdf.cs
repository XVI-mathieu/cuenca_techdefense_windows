using System;
using System.Data;
using System.Globalization;
using GestionBD.MySQL;

namespace cuenca_techdefense
{
    /// <summary>
    /// Génère le récapitulatif PDF d'une commande : coordonnées du client, lignes, total
    /// (le total vient de la fonction stockée fn_total_commande via GestionCommandes.getTotal).
    /// </summary>
    internal static class RecapitulatifCommandePdf
    {
        private static readonly CultureInfo FR = CultureInfo.GetCultureInfo("fr-FR");
        private const int LIGNES_PAR_PAGE = 22;

        // Palette du site : bleu #002395, rouge #ED2939
        private static void bleu(out int r, out int g, out int b) { r = 0; g = 35; b = 149; }

        private static string montant(object valeur)
        {
            // espaces insécables étroits remplacés : le PDF (WinAnsi) ne sait pas les afficher
            string s = Convert.ToDecimal(valeur).ToString("N2", FR).Replace(' ', ' ').Replace(' ', ' ');
            return s + " €";
        }

        private static string dateLisible(object valeur)
        {
            DateTime d;
            return DateTime.TryParse(Convert.ToString(valeur), FR, DateTimeStyles.None, out d) ? d.ToString("dd/MM/yyyy", FR) : Convert.ToString(valeur);
        }

        /// <summary>Crée le fichier PDF de la commande.</summary>
        /// <param name="idCommande">Identifiant de la commande</param>
        /// <param name="chemin">Fichier à créer</param>
        public static void Generer(int idCommande, string chemin)
        {
            DataRow commande = GestionCommandes.getDetailClient(idCommande);
            DataTable lignes = GestionCommandes.getLignes(idCommande);
            double total = GestionCommandes.getTotal(idCommande);

            int nbPages = Math.Max(1, (int)Math.Ceiling(lignes.Rows.Count / (double)LIGNES_PAR_PAGE));
            PdfSimple pdf = new PdfSimple();
            int r, g, b; bleu(out r, out g, out b);

            for (int page = 0; page < nbPages; page++)
            {
                pdf.NouvellePage();
                // Bandeau de titre
                pdf.Rectangle(0, 0, PdfSimple.LARGEUR, 70, r, g, b);
                pdf.Rectangle(0, 70, PdfSimple.LARGEUR, 4, 237, 41, 57);
                pdf.Texte(40, 24, 24, true, "TechDefense", 255, 255, 255, false);
                pdf.Texte(555, 30, 13, false, "Récapitulatif de commande", 255, 255, 255, true);

                float y = 100;
                if (page == 0)
                {
                    pdf.Texte(40, y, 16, true, "Commande n° " + idCommande, r, g, b, false);
                    pdf.Texte(555, y + 2, 11, false, "Date : " + dateLisible(commande["date"]), 60, 60, 60, true);

                    // Bloc client
                    pdf.Rectangle(40, 128, 515, 76, 240, 243, 252);
                    pdf.Rectangle(40, 128, 4, 76, 237, 41, 57);
                    pdf.Texte(56, 136, 9, true, "CLIENT", r, g, b, false);
                    pdf.Texte(56, 150, 12, true, (Convert.ToString(commande["prenom"]) + " " + Convert.ToString(commande["nom"]).ToUpperInvariant()).Trim());
                    string adresse = (Convert.ToString(commande["rue"]) + ", " + Convert.ToString(commande["codePostal"]) + " " + Convert.ToString(commande["ville"])).Trim(' ', ',');
                    pdf.Texte(56, 168, 10, false, adresse);
                    string contact = (Convert.ToString(commande["email"]) + "   " + Convert.ToString(commande["tel"])).Trim();
                    pdf.Texte(56, 183, 10, false, contact, 80, 80, 80, false);
                    y = 226;
                }
                else
                {
                    pdf.Texte(40, y, 12, true, "Commande n° " + idCommande + " (suite)", r, g, b, false);
                    y = 130;
                }

                // En-tête du tableau
                pdf.Rectangle(40, y, 515, 22, r, g, b);
                pdf.Texte(48, y + 5, 10, true, "Produit", 255, 255, 255, false);
                pdf.Texte(370, y + 5, 10, true, "Prix unitaire", 255, 255, 255, true);
                pdf.Texte(444, y + 5, 10, true, "Qté", 255, 255, 255, true);
                pdf.Texte(547, y + 5, 10, true, "Sous-total", 255, 255, 255, true);
                y += 22;

                int debut = page * LIGNES_PAR_PAGE;
                int fin = Math.Min(lignes.Rows.Count, debut + LIGNES_PAR_PAGE);
                for (int i = debut; i < fin; i++)
                {
                    DataRow l = lignes.Rows[i];
                    if ((i - debut) % 2 == 1) { pdf.Rectangle(40, y, 515, 20, 246, 247, 252); }
                    pdf.Texte(48, y + 5, 10, false, Convert.ToString(l["produit"]));
                    pdf.Texte(370, y + 5, 10, false, montant(l["prix"]), 30, 30, 30, true);
                    pdf.Texte(444, y + 5, 10, false, Convert.ToString(l["quantite"]), 30, 30, 30, true);
                    pdf.Texte(547, y + 5, 10, true, montant(l["total"]), 30, 30, 30, true);
                    y += 20;
                }
                pdf.Ligne(40, y, 555, y, 1, r, g, b);

                // Total sur la dernière page
                if (page == nbPages - 1)
                {
                    pdf.Rectangle(335, y + 14, 220, 34, 240, 243, 252);
                    pdf.Texte(345, y + 24, 11, true, "Total de la commande", 60, 60, 60, false);
                    pdf.Texte(547, y + 22, 14, true, montant(total), 237, 41, 57, true);
                }

                // Pied de page
                pdf.Ligne(40, 800, 555, 800, 0.5f, 180, 180, 180);
                pdf.Texte(40, 808, 8, false, "TechDefense : document généré le " + DateTime.Now.ToString("dd/MM/yyyy HH:mm", FR) + " par l'application Back Office", 120, 120, 120, false);
                pdf.Texte(555, 808, 8, false, "Page " + (page + 1) + " / " + nbPages, 120, 120, 120, true);
            }
            pdf.Enregistrer(chemin, "Commande " + idCommande + " - TechDefense");
        }
    }
}
