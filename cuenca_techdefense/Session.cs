namespace cuenca_techdefense
{
    /// <summary>
    /// Utilisateur actuellement connecté à l'application et son rôle.
    /// Rôles : « lecteur » (consultation), « gestionnaire » (catalogue, clients, commandes), « admin » (+ utilisateurs).
    /// Les droits sont appliqués deux fois : dans l'interface (Droits) ET par le compte MySQL du rôle
    /// (voir GestionBoutique.seReconnecterPourRole).
    /// </summary>
    internal static class Session
    {
        /// <summary>Login de l'utilisateur connecté (vide si personne).</summary>
        public static string Login { get; private set; }

        /// <summary>Rôle de l'utilisateur connecté (vide si personne).</summary>
        public static string Role { get; private set; }

        static Session()
        {
            Login = "";
            Role = "";
        }

        public static bool EstConnecte { get { return Role != ""; } }

        /// <summary>Peut ajouter, modifier et supprimer dans le catalogue, les clients et les commandes.</summary>
        public static bool PeutModifier { get { return Role == "gestionnaire" || Role == "admin"; } }

        /// <summary>Peut gérer les comptes utilisateurs.</summary>
        public static bool PeutAdministrer { get { return Role == "admin"; } }

        public static void Ouvrir(string login, string role)
        {
            Login = login;
            Role = role;
        }

        public static void Fermer()
        {
            Login = "";
            Role = "";
        }
    }
}
