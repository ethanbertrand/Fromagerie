
using System;
using System.Collections.Generic;
using System.Text;
using System.Data.SqlClient;

namespace Fromagerie
{
    public static class Global
    {
        // Chaîne de connexion accessible partout
        public static string ConnectionString { get; set; } =
            "Server=192.168.56.10;Database=fromagerie;Uid=ethan;Pwd=Ethanb@91630;";

        // Utilisateur connecté
        public static string UtilisateurCourant { get; set; }

        // Identifiant de l'acheteur connecté
        public static int idAcheteur { get; set; }

        // Identifiant de la commande en cours
        public static int idCommande { get; set; }
    }

    internal class global
    {
    }
}
