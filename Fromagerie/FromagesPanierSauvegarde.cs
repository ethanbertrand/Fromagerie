using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq; 
using System.Text;

namespace Fromagerie
{
    public class FromagesPanierSauvegarde
    {


        public int IdFromage { get; set; }
        public string nomDuFromage { get; set; }
        public decimal Poids { get; set; }
        public decimal Quantite { get; set; }
        public decimal prix_kg { get; set; }

        //table Achat | id -> id de la commande | id_1 -> id du fromage 

        public decimal PoidsTotal => Quantite;
        public decimal Total => prix_kg * Quantite;



        public static class SessionPanier
        {
            // Cette liste reste en mémoire tant que l'application est ouverte
            // pour stocker les info du fromage sélectionné dans le catalogue et les ajouter au panier
            public static List<FromagesPanierSauvegarde> Articles { get; } = new List<FromagesPanierSauvegarde>();


            public static void AjouterOuAugmenter(FromagesPanierSauvegarde nouvelArticle)
            {
                var existant = Articles.FirstOrDefault(a => a.IdFromage == nouvelArticle.IdFromage);
                if (existant != null)
                {
                    existant.Quantite += nouvelArticle.Quantite;
                }
                else
                {
                    Articles.Add(nouvelArticle);
                }
                Sauvegarder();
            }


            public static void Vider()
            {
                Articles.Clear();
            }

            private static int IdStatutPanier(MySqlConnection conn)
            {
                using (var cmd = new MySqlCommand("SELECT id FROM Statut WHERE Statut = 'Non commandé'", conn))
                    return Convert.ToInt32(cmd.ExecuteScalar());
            }

            // Charger le panier du client connecté depuis la BDD
            public static void Charger()
            {
                Articles.Clear();
                if (!Session.EstConnecte) return;

                using (var conn = new MySqlConnection(Global.ConnectionString))
                {
                    conn.Open();
                    int idStatut = IdStatutPanier(conn);

                    string requete = @"
                SELECT f.id, f.nom, f.Poids, f.prix_kg, a.Quantite
                FROM Commande c
                INNER JOIN Achat a ON a.id = c.id
                INNER JOIN Fromage f ON f.id = a.id_1
                WHERE c.id_2 = @idClient AND c.id_statut = @statut";

                    using (var cmd = new MySqlCommand(requete, conn))
                    {
                        cmd.Parameters.AddWithValue("@idClient", Session.IdUtilisateur);
                        cmd.Parameters.AddWithValue("@statut", idStatut);

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Articles.Add(new FromagesPanierSauvegarde
                                {
                                    IdFromage = Convert.ToInt32(reader["id"]),
                                    nomDuFromage = reader["nom"].ToString(),
                                    Poids = Convert.ToDecimal(reader["Poids"]),
                                    prix_kg = Convert.ToDecimal(reader["prix_kg"]),
                                    Quantite = Convert.ToDecimal(reader["Quantite"])
                                });
                            }
                        }
                    }
                }
            }

            // Enregistre le panier actuel en BDD (à appeler après chaque modification)

            public static void Sauvegarder()
            {
                if (!Session.EstConnecte) return;

                try
                {
                    using (var conn = new MySqlConnection(Global.ConnectionString))
                    {
                        conn.Open();
                        int idStatut = IdStatutPanier(conn);

                        using (var tx = conn.BeginTransaction())
                        {
                            // permet de trouver la commande "Non commandé"
                            int idCommande;
                            using (var cmdSelect = new MySqlCommand(
                                "SELECT id FROM Commande WHERE id_2 = @idClient AND id_statut = @statut LIMIT 1", conn, tx))
                            {
                                cmdSelect.Parameters.AddWithValue("@idClient", Session.IdUtilisateur);
                                cmdSelect.Parameters.AddWithValue("@statut", idStatut);
                                object resultat = cmdSelect.ExecuteScalar();

                                if (resultat != null)
                                {
                                    idCommande = Convert.ToInt32(resultat);
                                }
                                else
                                {
                                    using (var cmdInsert = new MySqlCommand(
                                        "INSERT INTO Commande (prix_total, id_2, id_statut, dateheure) VALUES (0, @idClient, @statut, NOW())", conn, tx))
                                    {
                                        cmdInsert.Parameters.AddWithValue("@idClient", Session.IdUtilisateur);
                                        cmdInsert.Parameters.AddWithValue("@statut", idStatut);
                                        cmdInsert.ExecuteNonQuery();
                                        idCommande = (int)cmdInsert.LastInsertedId;
                                    }
                                }
                            }


                            // permet de supprimer et de remettre les fromages
                            using (var cmdRendre = new MySqlCommand(
                                    @"UPDATE Fromage f INNER JOIN Achat a ON a.id_1 = f.id SET f.Poids = f.Poids + a.Quantite WHERE a.id = @idCommande", conn, tx))
                            {
                                cmdRendre.Parameters.AddWithValue("@idCommande", idCommande);
                                cmdRendre.ExecuteNonQuery();
                            }

                            using (var cmdDelete = new MySqlCommand("DELETE FROM Achat WHERE id = @idCommande", conn, tx))
                            {
                                cmdDelete.Parameters.AddWithValue("@idCommande", idCommande);
                                cmdDelete.ExecuteNonQuery();
                            }

                            foreach (var article in Articles)
                            {
                                using (var cmdAchat = new MySqlCommand(
                                    "INSERT INTO Achat (id, id_1, Quantite) VALUES (@idCommande, @idFromage, @qte)", conn, tx))
                                {
                                    cmdAchat.Parameters.AddWithValue("@idCommande", idCommande);
                                    cmdAchat.Parameters.AddWithValue("@idFromage", article.IdFromage);
                                    cmdAchat.Parameters.AddWithValue("@qte", article.Quantite);
                                    cmdAchat.ExecuteNonQuery();
                                }
                            }

                            // 3. Maj le prix total
                            using (var cmdTotal = new MySqlCommand(
                                "UPDATE Commande SET prix_total = @total WHERE id = @idCommande", conn, tx))
                            {
                                cmdTotal.Parameters.AddWithValue("@total", Articles.Sum(a => a.Total));
                                cmdTotal.Parameters.AddWithValue("@idCommande", idCommande);
                                cmdTotal.ExecuteNonQuery();
                            }

                            tx.Commit();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message + "\n\n" + ex.InnerException?.Message);
                }
            }

        }
    }
}
