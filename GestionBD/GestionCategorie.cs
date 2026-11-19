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
        /// Supprime une catégorie
        /// </summary>
        /// <param name="id">Identifiant de la catégorie à supprimer</param>
        public static void supprimer(int id)
        {
            // Remarque : Si l'on veut que la suppression supprime aussi les produits associés
            // Il faut alors ajouter sur les clés étrangères "ON DELETE CASCADE"

            GestionBoutique.executerRequeteAction("DELETE FROM categorie WHERE id = @id", GestionBoutique.param("@id", id));
        }

        #endregion
    }
}
