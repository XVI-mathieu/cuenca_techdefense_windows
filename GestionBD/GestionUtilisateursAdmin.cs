using System;
using System.Data;

namespace GestionBD.MySQL
{
    /// <summary>Gestion des comptes utilisateurs par un administrateur (rôles, mots de passe).</summary>
    public class GestionUtilisateursAdmin
    {
        #region Champs et propriétés

        private const string MESSAGE_DERNIER_ADMIN = "Impossible : il doit toujours rester au moins un administrateur.";

        #endregion

        #region Consultation (SELECT)

        /// <summary>
        /// Retourne la liste de tous les utilisateurs (sans les mots de passe)
        /// </summary>
        public static DataTable getTuples()
        {
            return GestionBoutique.getTuplesRequeteSelect(
                "SELECT id, login, email, isAdmin, role, typeCompte, idClient FROM utilisateur",
                "getUtilisateurs");
        }

        /// <summary>
        /// Retourne un utilisateur par son id
        /// </summary>
        public static DataRow getTupleById(int idUtilisateur)
        {
            return GestionBoutique.getTuplesRequeteSelect(
                "SELECT id, login, email, isAdmin, role FROM utilisateur WHERE id = @id",
                "getUtilisateurById",
                GestionBoutique.param("@id", idUtilisateur)).Rows[0];
        }

        /// <summary>
        /// Vrai si l'utilisateur est le seul administrateur restant
        /// (on ne doit ni le supprimer ni lui retirer ses droits)
        /// </summary>
        private static bool estDernierAdmin(int id)
        {
            double estAdmin = GestionBoutique.getResultatRequeteScalaire(
                "SELECT COUNT(*) FROM utilisateur WHERE id = @id AND isAdmin = 1",
                GestionBoutique.param("@id", id));
            double nbAdmins = GestionBoutique.getResultatRequeteScalaire(
                "SELECT COUNT(*) FROM utilisateur WHERE isAdmin = 1");
            return estAdmin > 0 && nbAdmins <= 1;
        }

        #endregion

        #region Actions (INSERT, UPDATE, DELETE)

        /// <summary>
        /// Passe un utilisateur en mode admin (isAdmin = 1)
        /// </summary>
        public static void promouvoirAdmin(int id)
        {
            GestionBoutique.executerRequeteAction(
                "UPDATE utilisateur SET isAdmin = 1, role = 'admin' WHERE id = @id",
                GestionBoutique.param("@id", id));
        }

        /// <summary>
        /// Retire les droits admin d'un utilisateur (isAdmin = 0)
        /// </summary>
        public static void retirerAdmin(int id)
        {
            if (estDernierAdmin(id))
            {
                throw new InvalidOperationException(MESSAGE_DERNIER_ADMIN);
            }
            GestionBoutique.executerRequeteAction(
                "UPDATE utilisateur SET isAdmin = 0, role = 'gestionnaire' WHERE id = @id",
                GestionBoutique.param("@id", id));
        }

        /// <summary>
        /// Change le rôle d'un utilisateur : lecteur (consultation), gestionnaire (catalogue, clients, commandes) ou admin.
        /// Le champ isAdmin (utilisé aussi par le site web) est tenu à jour.
        /// </summary>
        public static void changerRole(int id, string role)
        {
            if (role != "lecteur" && role != "gestionnaire" && role != "admin")
            {
                throw new ArgumentException("Rôle inconnu : " + role);
            }
            if (role != "admin" && estDernierAdmin(id))
            {
                throw new InvalidOperationException(MESSAGE_DERNIER_ADMIN);
            }
            GestionBoutique.executerRequeteAction(
                "UPDATE utilisateur SET role = @role, isAdmin = @admin WHERE id = @id",
                GestionBoutique.param("@role", role),
                GestionBoutique.param("@admin", role == "admin" ? 1 : 0),
                GestionBoutique.param("@id", id));
        }

        /// <summary>
        /// Supprime un utilisateur
        /// </summary>
        public static void supprimer(int id)
        {
            if (estDernierAdmin(id))
            {
                throw new InvalidOperationException(MESSAGE_DERNIER_ADMIN);
            }
            GestionBoutique.executerRequeteAction(
                "DELETE FROM utilisateur WHERE id = @id",
                GestionBoutique.param("@id", id));
        }

        /// <summary>
        /// Modifie le login et l'email d'un utilisateur
        /// </summary>
        public static void modifier(int id, string login, string email)
        {
            GestionBoutique.executerRequeteAction(
                "UPDATE utilisateur SET login = @login, email = @email WHERE id = @id",
                GestionBoutique.param("@login", login),
                GestionBoutique.param("@email", email),
                GestionBoutique.param("@id", id));
        }

        /// <summary>
        /// Réinitialise le mot de passe d'un utilisateur
        /// </summary>
        public static void reinitialiserMotDePasse(int id, string nouveauMotDePasse)
        {
            GestionBoutique.executerRequeteAction(
                "UPDATE utilisateur SET passe = @passe WHERE id = @id",
                GestionBoutique.param("@passe", GestionUtilisateurs.hashSHA1(nouveauMotDePasse)),
                GestionBoutique.param("@id", id));
        }

        #endregion
    }
}
