using System;
using System.Data;

namespace GestionBD.MySQL
{
    /// <summary>Accès aux données de la table categorie.</summary>
    public class GestionCategorie
    {
        #region Consultation (SELECT)

        /// <summary>
        /// Retourne la liste de toutes les catégories
        /// </summary>
        /// <returns></returns>
        public static DataTable getTuples()
        {
            return GestionBoutique.getTuplesRequeteSelect("select * from categorie", "getCategorie");
        }

        /// <summary>
        /// Retourne la catégorie correspondant à l'id fourni
        /// </summary>
        /// <returns></returns>
        public static DataRow getTupleById(int idCategorie)
        {
            return GestionBoutique.getTuplesRequeteSelect(
                "select * from categorie where id = @id", "getCategorieById",
                GestionBoutique.param("@id", idCategorie)).Rows[0];
        }

        /// <summary>
        /// Retourne la liste id + libellé des catégories (pour les ComboBox)
        /// </summary>
        /// <returns></returns>
        public static DataTable getPatronymes()
        {
            return GestionBoutique.getTuplesRequeteSelect("SELECT id, libelle FROM categorie", "TousLesPatronymesCategories");
        }

        /// <summary>
        /// Retourne le nombre de catégories
        /// </summary>
        /// <returns></returns>
        public static int getNbTuples()
        {
            return Convert.ToInt32(GestionBoutique.getResultatRequeteScalaire("select count(*) from categorie"));
        }

        #endregion

        #region Actions (INSERT, UPDATE, DELETE)

        /// <summary>
        /// Ajoute une catégorie
        /// </summary>
        /// <param name="libelle">Libellé de la catégorie</param>
        public static void ajouter(string libelle)
        {
            GestionBoutique.executerRequeteAction(
                "INSERT INTO categorie (libelle) VALUES (@libelle)",
                GestionBoutique.param("@libelle", libelle));
        }

        /// <summary>
        /// Modifie le libellé d'une catégorie
        /// </summary>
        /// <param name="id">Identifiant de la catégorie à modifier</param>
        /// <param name="libelle">Nouveau libellé</param>
        public static void modifier(int id, string libelle)
        {
            GestionBoutique.executerRequeteAction(
                "UPDATE categorie SET libelle = @libelle WHERE id = @id",
                GestionBoutique.param("@libelle", libelle),
                GestionBoutique.param("@id", id));
        }

        /// <summary>
        /// Supprime une catégorie, ses produits et les lignes de commande de ces produits (en cascade, dans une transaction).
        /// </summary>
        /// <param name="id">Identifiant de la catégorie à supprimer</param>
        public static void supprimer(int id)
        {
            GestionBoutique.commencerTransaction();
            try
            {
                DataTable produits = GestionBoutique.getTuplesRequeteSelect(
                    "SELECT id FROM produit WHERE idCategorie = @id", "ProduitsDeLaCategorie",
                    GestionBoutique.param("@id", id));
                int[] ids = new int[produits.Rows.Count];
                for (int i = 0; i < ids.Length; i++)
                {
                    ids[i] = Convert.ToInt32(produits.Rows[i]["id"]);
                }
                foreach (int idProduit in ids)
                {
                    GestionProduits.supprimer(idProduit);   // transaction imbriquée : comptée, validée à la fin
                }
                GestionBoutique.executerRequeteAction("DELETE FROM categorie WHERE id = @id", GestionBoutique.param("@id", id));
                GestionBoutique.validerTransaction();
            }
            catch (Exception)
            {
                GestionBoutique.annulerTransaction();
                throw;
            }
        }

        /// <summary>
        /// Nombre de produits d'une catégorie (affiché dans la confirmation de suppression)
        /// </summary>
        public static int getNbProduits(int idCategorie)
        {
            return Convert.ToInt32(GestionBoutique.getResultatRequeteScalaire(
                "SELECT COUNT(*) FROM produit WHERE idCategorie = @id", GestionBoutique.param("@id", idCategorie)));
        }

        #endregion
    }
}
