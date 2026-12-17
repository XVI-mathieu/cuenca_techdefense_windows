using System;
using System.Data;

namespace GestionBD.MySQL
{
    /// <summary>Accès aux données de la table fournisseur.</summary>
    public class GestionFournisseurs
    {
        #region Consultation (SELECT)

        /// <summary>
        /// Retourne la liste de tous les fournisseurs
        /// </summary>
        public static DataTable getTuples()
        {
            return GestionBoutique.getTuplesRequeteSelect("SELECT * FROM fournisseur", "getFournisseurs");
        }

        /// <summary>
        /// Retourne le fournisseur correspondant à l'id fourni
        /// </summary>
        public static DataRow getTupleById(int idFournisseur)
        {
            return GestionBoutique.getTuplesRequeteSelect(
                "SELECT * FROM fournisseur WHERE id = @id",
                "getFournisseurById",
                GestionBoutique.param("@id", idFournisseur)).Rows[0];
        }

        /// <summary>
        /// Retourne la liste nom + id des fournisseurs (pour les ComboBox)
        /// </summary>
        public static DataTable getPatronymes()
        {
            return GestionBoutique.getTuplesRequeteSelect(
                "SELECT id, UPPER(nom) AS Patronyme FROM fournisseur",
                "PatronymesFournisseurs");
        }

        /// <summary>
        /// Retourne le nombre de fournisseurs
        /// </summary>
        public static int getNbTuples()
        {
            return Convert.ToInt32(GestionBoutique.getResultatRequeteScalaire("SELECT COUNT(*) FROM fournisseur"));
        }

        #endregion

        #region Actions (INSERT, UPDATE, DELETE)

        /// <summary>
        /// Ajoute un fournisseur
        /// </summary>
        public static void ajouter(string nom, string rue, string codePostal, string ville, string tel, string email)
        {
            GestionBoutique.executerRequeteAction(
                "INSERT INTO fournisseur (nom, rue, codePostal, ville, tel, email) " +
                "VALUES (@nom, @rue, @codePostal, @ville, @tel, @email)",
                GestionBoutique.param("@nom", nom),
                GestionBoutique.param("@rue", rue),
                GestionBoutique.param("@codePostal", GestionClients.codePostalOuNull(codePostal)),
                GestionBoutique.param("@ville", ville),
                GestionBoutique.param("@tel", tel),
                GestionBoutique.param("@email", email));
        }

        /// <summary>
        /// Modifie les informations d'un fournisseur
        /// </summary>
        public static void modifier(int id, string nom, string rue, string codePostal, string ville, string tel, string email)
        {
            GestionBoutique.executerRequeteAction(
                "UPDATE fournisseur SET nom = @nom, rue = @rue, codePostal = @codePostal, " +
                "ville = @ville, tel = @tel, email = @email WHERE id = @id",
                GestionBoutique.param("@nom", nom),
                GestionBoutique.param("@rue", rue),
                GestionBoutique.param("@codePostal", GestionClients.codePostalOuNull(codePostal)),
                GestionBoutique.param("@ville", ville),
                GestionBoutique.param("@tel", tel),
                GestionBoutique.param("@email", email),
                GestionBoutique.param("@id", id));
        }

        /// <summary>
        /// Supprime un fournisseur : ses produits sont conservés, ils n'ont simplement plus de fournisseur.
        /// </summary>
        public static void supprimer(int id)
        {
            GestionBoutique.commencerTransaction();
            try
            {
                GestionBoutique.executerRequeteAction("UPDATE produit SET idFournisseur = NULL WHERE idFournisseur = @id", GestionBoutique.param("@id", id));
                GestionBoutique.executerRequeteAction("DELETE FROM fournisseur WHERE id = @id", GestionBoutique.param("@id", id));
                GestionBoutique.validerTransaction();
            }
            catch (Exception)
            {
                GestionBoutique.annulerTransaction();
                throw;
            }
        }

        /// <summary>Nombre de produits fournis par ce fournisseur</summary>
        public static int getNbProduits(int idFournisseur)
        {
            return Convert.ToInt32(GestionBoutique.getResultatRequeteScalaire(
                "SELECT COUNT(*) FROM produit WHERE idFournisseur = @id", GestionBoutique.param("@id", idFournisseur)));
        }

        #endregion
    }
}
