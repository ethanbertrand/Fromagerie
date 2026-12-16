namespace Fromagerie
{
    public static class Session
    {
        public static int IdUtilisateur { get; set; }
        public static string NomUtilisateur { get; set; }
        public static string Role { get; set; }

        public static bool EstConnecte
        {
            get { return IdUtilisateur > 0; }
        }


        public static void Deconnecter()
        {
            IdUtilisateur = 0;
            NomUtilisateur = null;
            Role = null;
            FromagesPanierSauvegarde.SessionPanier.Vider();   // vide la mémoire, pas la BDD
        }
    }
}