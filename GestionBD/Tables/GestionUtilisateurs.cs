using System;
using System.Data;
using System.Security.Cryptography;
using System.Text;

namespace GestionBD.MySQL
{
    /// <summary>Connexion et inscription des utilisateurs (mot de passe stocké en SHA-1).</summary>
    public class GestionUtilisateurs
    {
        #region Actions (INSERT, UPDATE, DELETE)

        /// <summary>
        /// Inscrit un nouvel utilisateur (compte normal, isAdmin = 0).
        /// Lève une exception si le login est déjà utilisé.
        /// </summary>
        public static void inscrire(string login, string motDePasse, string email)
        {
            double existe = GestionBoutique.getResultatRequeteScalaire(
                "SELECT COUNT(*) FROM utilisateur WHERE login = @login",
                GestionBoutique.param("@login", login));
            if (existe > 0)
            {
                throw new InvalidOperationException("Ce login est déjà utilisé, choisissez-en un autre.");
            }

            GestionBoutique.executerRequeteAction(
                "INSERT INTO utilisateur (login, passe, email, isAdmin, role) VALUES (@login, @passe, @email, 0, 'lecteur')",
                GestionBoutique.param("@login", login),
                GestionBoutique.param("@passe", hashSHA1(motDePasse)),
                GestionBoutique.param("@email", email));
        }

        #endregion

        #region Outils

        /// <summary>
        /// Convertit un mot de passe en clair en hash SHA1 (format utilisé dans la BDD,
        /// identique à celui du site web : ne pas changer l'un sans l'autre).
        /// </summary>
        /// <param name="motDePasse">Mot de passe en clair</param>
        /// <returns>Hash SHA1 en minuscules</returns>
        public static string hashSHA1(string motDePasse)
        {
            using (SHA1 sha1 = SHA1.Create())
            {
                byte[] bytes = sha1.ComputeHash(Encoding.UTF8.GetBytes(motDePasse));
                StringBuilder sb = new StringBuilder();
                foreach (byte b in bytes)
                    sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }

        /// <summary>
        /// Vérifie les identifiants de l'utilisateur dans la base de données.
        /// Retourne null si login/mot de passe incorrects ou si le compte est celui d'un client (accès réservé aux employés),
        /// sinon retourne la ligne de l'utilisateur (avec le champ isAdmin).
        /// </summary>
        /// <param name="login">Login saisi par l'utilisateur</param>
        /// <param name="motDePasse">Mot de passe en clair saisi par l'utilisateur</param>
        /// <returns>DataRow de l'utilisateur ou null</returns>
        public static DataRow seConnecter(string login, string motDePasse)
        {
            DataTable dt = GestionBoutique.getTuplesRequeteSelect(
                "SELECT * FROM utilisateur WHERE login = @login AND passe = @passe AND typeCompte = 'employe'",
                "ConnexionUtilisateur",
                GestionBoutique.param("@login", login),
                GestionBoutique.param("@passe", hashSHA1(motDePasse)));

            if (dt.Rows.Count == 1)
                return dt.Rows[0];
            else
                return null;
        }

        #endregion
    }
}
