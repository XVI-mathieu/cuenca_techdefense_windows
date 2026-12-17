using System;
using System.Data;

namespace GestionBD.MySQL
{
    /// <summary>Accès aux données de la table produit.</summary>
    public class GestionProduits
    {
        #region Consultation (SELECT)

        /// <summary>
        /// Retourne la liste de tous les Produits
        /// </summary>
        /// <returns></returns>
        public static DataTable getTuples()
        {
            return GestionBoutique.getTuplesRequeteSelect(
                "SELECT p.id, p.nom, p.description, p.prix, p.stock, p.image, c.libelle AS categorie, f.nom AS fournisseur, " +
                "p.idCategorie, p.idFournisseur " +
                "FROM produit p LEFT JOIN categorie c ON p.idCategorie = c.id " +
                "LEFT JOIN fournisseur f ON p.idFournisseur = f.id ORDER BY p.id",
                "getProduit");
        }

        /// <summary>
        /// Retourne le Produit correspondant à l'id fourni
        /// </summary>
        /// <returns></returns>
        public static DataRow getTupleById(int idProduit)
        {
            return GestionBoutique.getTuplesRequeteSelect(
                "select * from produit where id = @id", "getProduitById",
                GestionBoutique.param("@id", idProduit)).Rows[0];
        }

        /// <summary>
        /// Retourne la liste des Patronymes de Produits : id et NOM prix)
        /// </summary>
        /// <returns></returns>
        public static DataTable getPatronymes()
        {
            return GestionBoutique.getTuplesRequeteSelect(
                "SELECT id, CONCAT(UPPER(nom),' - ',prix,' € (stock : ',stock,')') AS Patronyme FROM produit ORDER BY nom",
                "TousLesPatronymesProduits");
        }

        /// <summary>
        /// Recherche des produits par mot-clé (nom, description ou catégorie)
        /// </summary>
        /// <param name="motCle">Texte recherché</param>
        public static DataTable rechercher(string motCle)
        {
            return GestionBoutique.getTuplesRequeteSelect(
                "SELECT p.id, p.nom, p.prix, p.stock, c.libelle AS categorie, f.nom AS fournisseur, p.description FROM produit p " +
                "LEFT JOIN categorie c ON p.idCategorie = c.id " +
                "LEFT JOIN fournisseur f ON p.idFournisseur = f.id " +
                "WHERE p.nom LIKE @motCle OR p.description LIKE @motCle OR c.libelle LIKE @motCle OR f.nom LIKE @motCle " +
                "ORDER BY p.nom",
                "RechercheProduits",
                GestionBoutique.param("@motCle", "%" + motCle + "%"));
        }

        /// <summary>
        /// Historique des changements de prix, alimenté automatiquement par le TRIGGER trg_produit_prix_historique
        /// (vide si les objets serveur ne sont pas installés).
        /// </summary>
        public static DataTable getHistoriquePrix()
        {
            try
            {
                return GestionBoutique.getTuplesRequeteSelect(
                    "SELECT h.dateModif AS Date, p.nom AS Produit, h.ancienPrix AS AncienPrix, h.nouveauPrix AS NouveauPrix, h.utilisateur AS Par " +
                    "FROM historique_prix h LEFT JOIN produit p ON p.id = h.idProduit ORDER BY h.dateModif DESC, h.id DESC LIMIT 200",
                    "getHistoriquePrix");
            }
            catch (Exception ex)
            {
                if (!GestionBoutique.objetServeurAbsent(ex)) { throw; }
                return new DataTable("getHistoriquePrix");
            }
        }

        /// <summary>
        /// Retourne le nombre de produits
        /// </summary>
        /// <returns></returns>
        public static int getNbTuples()
        {
            return Convert.ToInt32(GestionBoutique.getResultatRequeteScalaire("select count(*) from produit"));
        }

        #endregion

        #region Actions (INSERT, UPDATE, DELETE)

        /// <summary>
        /// Ajoute un produit
        /// </summary>
        /// <param name="nom">Nom du produit</param>
        /// <param name="description">Description du produit</param>
        /// <param name="prix">Prix du produit</param>
        /// <param name="image">Chemin ou nom de l'image</param>
        /// <param name="idCategorie">Identifiant de la catégorie</param>
        /// <param name="idFournisseur">Identifiant du fournisseur</param>
        /// <param name="stock">Quantité disponible en stock</param>
        public static void ajouter(string nom, string description, decimal prix, string image, int? idCategorie, int? idFournisseur, int stock)
        {
            GestionBoutique.executerRequeteAction(
                "INSERT INTO produit (nom, description, prix, image, idCategorie, idFournisseur, stock) " +
                "VALUES (@nom, @description, @prix, @image, @idCategorie, @idFournisseur, @stock)",
                GestionBoutique.param("@stock", stock),
                GestionBoutique.param("@nom", nom),
                GestionBoutique.param("@description", description),
                GestionBoutique.param("@prix", prix),
                GestionBoutique.param("@image", image),
                GestionBoutique.param("@idCategorie", idCategorie),
                GestionBoutique.param("@idFournisseur", idFournisseur));
        }

        /// <summary>
        /// Modifie les informations d'un produit
        /// </summary>
        /// <param name="id">Identifiant du produit à modifier</param>
        /// <param name="nom">Nom du produit</param>
        /// <param name="description">Description du produit</param>
        /// <param name="prix">Prix du produit</param>
        /// <param name="image">Chemin ou nom de l'image</param>
        /// <param name="idCategorie">Identifiant de la catégorie</param>
        /// <param name="idFournisseur">Identifiant du fournisseur</param>
        /// <param name="stock">Quantité disponible en stock</param>
        public static void modifier(int id, string nom, string description, decimal prix, string image, int? idCategorie, int? idFournisseur, int stock)
        {
            GestionBoutique.executerRequeteAction(
                "UPDATE produit SET nom = @nom, description = @description, prix = @prix, image = @image, " +
                "idCategorie = @idCategorie, idFournisseur = @idFournisseur, stock = @stock WHERE id = @id",
                GestionBoutique.param("@stock", stock),
                GestionBoutique.param("@nom", nom),
                GestionBoutique.param("@description", description),
                GestionBoutique.param("@prix", prix),
                GestionBoutique.param("@image", image),
                GestionBoutique.param("@idCategorie", idCategorie),
                GestionBoutique.param("@idFournisseur", idFournisseur),
                GestionBoutique.param("@id", id));
        }

        /// <summary>
        /// Supprime un produit, ses lignes de commande et son historique de prix (en cascade, dans une transaction).
        /// </summary>
        /// <param name="id">Identifiant du produit à supprimer</param>
        public static void supprimer(int id)
        {
            GestionBoutique.commencerTransaction();
            try
            {
                GestionBoutique.executerRequeteAction("DELETE FROM lignedecommande WHERE idProduit = @id", GestionBoutique.param("@id", id));
                supprimerHistorique(id);
                GestionBoutique.executerRequeteAction("DELETE FROM produit WHERE id = @id", GestionBoutique.param("@id", id));
                GestionBoutique.validerTransaction();
            }
            catch (Exception)
            {
                GestionBoutique.annulerTransaction();
                throw;
            }
        }

        /// <summary>
        /// Efface l'historique de prix d'un produit (ignoré si le compte n'a pas ce droit : l'historique est un journal).
        /// </summary>
        internal static void supprimerHistorique(int idProduit)
        {
            try
            {
                GestionBoutique.executerRequeteAction("DELETE FROM historique_prix WHERE idProduit = @id", GestionBoutique.param("@id", idProduit));
            }
            catch (Exception ex)
            {
                if (!GestionBoutique.objetServeurAbsent(ex) && !GestionBoutique.droitsInsuffisants(ex)) { throw; }
            }
        }

        #endregion
    }
}
